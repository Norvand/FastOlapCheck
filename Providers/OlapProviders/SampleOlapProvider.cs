using System.Data;
using System.Drawing;
using System.Globalization;
using System.Security.AccessControl;
using FastReport.Olap.Cube;
using FastReport.Olap.Format;
using FastReport.Olap.Slice;
using FastReport.Olap.Types;
using FastReport.Olap.Web;

namespace OlapCheck.Providers.OlapProviders;


/// <inheritdoc/>
internal class SampleOlapProvider : ISampleOlapProvider
{
    /// <inheritdoc />
    public WebGrid ConfigureOlap()
    {
        Cube cube = new Cube();

        Slice slice = new Slice()
        {
            Cube = cube
        };

        WebGrid grid = new WebSliceGrid
        {
            Slice = slice
        };

        LoadDataCube(cube, slice);

        return grid;
    }

    private void LoadDataCube(Cube cube, Slice slice)
    {
        cube.Active = false;
        cube.SourceType = SourceType.DataSource;
        cube.DataSource = new DataSource();

        DataTable dataTable = new DataTable();

        SetData(dataTable);

        DTDataSet dataSet = new DTDataSet();
        dataSet.DataTable = dataTable;

        cube.DataSource.DataSet = dataSet;

        // Загрузить поля куба из источника данных
        cube.DataSource.AddFields();

        /*
        cube.CubeFields.Add(DataType.Int, "DATE1", "Дата");
        cube.CubeFields.Add(DataType.Int, "REGN", "Регномер");
        cube.CubeFields.Add(DataType.String, "STATUS");
        cube.CubeFields.Add(DataType.String, "NAMER");
        cube.CubeFields.Add(DataType.String, "ADRES");
        cube.CubeFields.Add(DataType.String, "TELEFON");
        */

        cube.Open();

        //Начать изменение структуры среза
        slice.BeginUpdate();

        #region Measures

        MeasureField AddMeasureField(string name, string caption)
        {
            var sliceDateField = slice.SliceFields.GetFieldByName(name);
            var measureIndex = slice.MeasuresContainer.AddMeasure(new MeasureField(slice, AggregateFunction.First, sliceDateField, sliceDateField, null, name, caption, true));
            return slice.MeasuresContainer.GetMeasureField(measureIndex);
        }

        AddMeasureField("REGN", "Номер регистрации");
        AddMeasureField("STATUS", "Статус");

        var nameMeasure = AddMeasureField("NAMER", "Название");
        nameMeasure.Width = 1000; // не работает?
        nameMeasure.CaptionWidth = 1000; // не работает?
        nameMeasure.Alignment = Alignment.Left;

        AddMeasureField("ADRES", "Адрес");
        AddMeasureField("TELEFON", "Телефон");

        #endregion Measures

        #region Y

        //Добавить поля в контейнер оси Y
        var dateField = slice.SliceFields.GetFieldByName("DATE1");
        slice.YAxisContainer.AddSliceField(dateField);

        var regnField = slice.SliceFields.GetFieldByName("REGN");
        slice.YAxisContainer.AddSliceField(regnField);

        var nameField = slice.SliceFields.GetFieldByName("NAMER");
        slice.YAxisContainer.AddSliceField(nameField);

        #endregion Y

        #region X

        // Добавить поле в контейнер оси X
        slice.XAxisContainer.AddMeasuresField();

        #endregion X

        // Настройки оформления
        #region Display

        #region Slice fields

        var field = slice.SliceFields.GetFieldByName("DATE1");
        field.Caption = "Дата";

        field = slice.SliceFields.GetFieldByName("REGN");
        field.DisplayFormat = new CustomFormat { Format = "G" };
        field.Caption = "Регнормер";

        field = slice.SliceFields.GetFieldByName("NAMER");
        field.Width = 1000; // не работает?
        field.PopupWidth = 1000; // не работает?
        field.Caption = "Наименование";

        field = slice.SliceFields.GetFieldByName("STATUS");
        field.Caption = "Статус";

        field = slice.SliceFields.GetFieldByName("ADRES");
        field.Caption = "Адрес";

        field = slice.SliceFields.GetFieldByName("TELEFON");
        field.Caption = "Телефон";

        #endregion Slice fields

        slice.HideTotalForSingleValue = true; // не работает?
        slice.BindCaptionWidth = true; // default false

        // скрываем итоги
        slice.XAxisContainer.SetTotalPosition(TotalPosition.Hide);
        slice.YAxisContainer.SetTotalPosition(TotalPosition.Hide);

        // скрываем итоговые итоги
        slice.XAxisContainer.GrandTotalPosition = TotalPosition.Hide;
        slice.YAxisContainer.GrandTotalPosition = TotalPosition.Hide;

        //slice.SetColWidth(3, 1000); // не работает?

        #endregion Display

        //Закончить обновление структуры среза
        slice.EndUpdate();

        cube.Active = true;
    }

    private void SetData(DataTable table)
    {
        table.Clear();

        table.Columns.Add("DATE1", typeof(DateTime));       // Дата
        table.Columns.Add("REGN", typeof(int));            // Номер регистрации (целое число)
        table.Columns.Add("STATUS", typeof(string));       // Статус (строка)
        table.Columns.Add("NAMER", typeof(string));        // Название (строка)
        table.Columns.Add("ADRES", typeof(string));        // Адрес (строка)
        table.Columns.Add("TELEFON", typeof(string));      // Телефон (строка)

        //  "DATE1|REGN|STATUS|NAMER|ADRES|TELEFON",
        string[] csvData =
        [
            "01.02.2007|3343|АКЦ|ЗАО НКО \"ПКД\"|121019, г. Москва, ул. Волхонка, д.18/2|202-66-21",
            "01.02.2007|1436|ООО|КБ \"БИ-СИ-ДИ-БАНК\" ООО|125047,  г. Москва, 1-я Брестская ул., д.62/25 стр.3|251-7009, 251-7298",
            "01.02.2007|1483|ООО|ООО КБ \"ЯРБАНК\"|660049, г. Красноярск, ул. Ленина, 35|63-29-12, 65-08-01",
            "01.02.2007|1255|ООО|ООО Банк \"Пошехонский\"|152850, Ярославская область, г.Пошехонье, ул.Любимская,  д.20а|2-12-51, 2-22-66, 25-38-13",
            "01.02.2007|2729|ООО|ООО КБ \"Развитие\"|369000,  Карачаево-Черкесская республика, г.Черкесск, ул. Красноармейская, 64|5-15-90, 5-20-86, 5-52-27, 5-67-78",
            "01.02.2007|3304|АКЦ|НКО ЗАО \"ВМТ\"|123242,  г. Москва, ул. Большая Грузинская, д. 12, стр. 2|(495) 509-70-54",
            "01.02.2007|3146|ООО|ООО КБ \"СТРОЙКРЕДИТИНВЕСТ\"|105120,  г. Москва, Костомаровский переулок, д.6|917-78-89",
            "01.02.2007|2769|АКЦ|ОАО КБ \"Жилстройбанк\"|123001, г. Москва, Вспольный пер., дом 18, строение 1|153-12-01, 200-16-93, 200-17-72",
            "01.02.2007|2965|ООО|КБ \"СОЮЗПРОМБАНК\" ООО|123056, г. Москва, Малый Тишинский переулок, д.23, стр.1|253-06-24, 253-07-96",
            "01.02.2007|3403|АКЦ|ЗАО КБ \"РУСНАРБАНК\"|107078, г. Москва, Красноворотский проезд, д. 3|(095) 755-60-94"
        ];

        foreach (var line in csvData)
        {
            var values = line.Split('|');

            DateTime date = DateTime.ParseExact(values[0], "dd.MM.yyyy", CultureInfo.InvariantCulture);
            int regn = int.Parse(values[1]);

            table.Rows.Add(
                date,          // DATE1
                regn,          // REGN
                values[2],     // STATUS
                values[3],     // NAMER
                values[4],     // ADRES
                values[5]      // TELEFON
            );
        }
    }
}
