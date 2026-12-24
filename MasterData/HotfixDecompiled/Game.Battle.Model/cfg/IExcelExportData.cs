namespace cfg
{
	public interface IExcelExportData
	{
		TableBase Table { get; }

		int OwnerId { get; }

		string ExportDataName { get; }

		string OwnerName { get; }

		string IndexString { get; }

		string IndexKey { get; }

		string ExportFileName => ((IExcelExportData)(this)).OwnerName;

		string ExportJsonTableName => ZString.Concat((string)(((TableBase)(((IExcelExportData)(this)).Table)).NameSpace.ToLower()), (string)("_"), (string)(((System.Type)(((IExcelExportData)(this)).Table.GetType())).GetNiceName().ToLower()), (string)(".json"));

		string ExportJsonFilePath => ZString.Concat((string)(((TableBase)(((IExcelExportData)(this)).Table)).NameSpace), (string)("."), (string)(((System.Type)(((IExcelExportData)(this)).Table.GetType())).GetNiceName()));

		string ExportJsonOneFileName => ZString.Concat((string)(((IExcelExportData)(this)).IndexKey), (string)(".json"));

		string FinalFileName
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((IExcelExportData)(this)).ExportJsonTableName;
					case 1:
						return ZString.Concat((string)(((IExcelExportData)(this)).ExportFileName), (string)(".xlsx"));
					case 2:
						return ZString.Concat((string)(((IExcelExportData)(this)).ExportJsonFilePath), (string)("/"), (string)(((IExcelExportData)(this)).ExportJsonOneFileName));
					}
					num = ((IExcelExportData)(this)).ExportMode switch
					{
						EExportMode.JsonFile => 2, 
						EExportMode.Excel => 1, 
						EExportMode.Json => 0, 
						_ => throw new ArgumentOutOfRangeException(), 
					};
				}
			}
		}

		bool ServerGroup => (byte)(0) != 0;

		System.Type TableValueType => GetType();

		EExportMode ExportMode => (EExportMode)(0);

		string GetSchema(string input)
		{
			int num = 3;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array4;
				string[] array6;
				int num3;
				string text;
				switch (num)
				{
				case 2:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					text = "group=\"c,s\"";
					goto IL_00c3;
				case 1:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					text = "";
					goto IL_00c3;
				case 0:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[ExprUtility.Add((2018297415), (-2018297411))] = " index=\"";
						array[5] = ((IExcelExportData)(this)).IndexString;
						array[6] = "\" define_from_file=\"false\" value=\"";
						array[7] = ((System.Type)(((IExcelExportData)(this)).TableValueType)).GetNiceName();
						array[8] = "\" input=\"";
						array[9] = input;
						array[10] = "\"/>";
						return string.Concat(array);
					}
					IL_00c3:
					obj = text;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 0;
					continue;
				}
				string[] array8 = new string[11];
				array8[0] = "<table name=\"";
				array8[1] = ((System.Type)(((IExcelExportData)(this)).Table.GetType())).GetNiceName();
				array8[2] = "\" ";
				int num5 = 3;
				if (!((IExcelExportData)(this)).ServerGroup)
				{
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 1;
				}
				else
				{
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 2;
				}
			}
		}

		void OnExport()
		{
		}
	}
}
