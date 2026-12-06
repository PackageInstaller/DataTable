using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Utage;

[Serializable]
public class AdvParamManager : AdvSettingBase
{
	public class IoInerface : IBinaryIO
	{
		private AdvParamData.FileType FileType { get; set; }

		private AdvParamManager Param { get; set; }

		public string SaveKey => "ParamManagerIoInerface";

		public IoInerface(AdvParamManager param, AdvParamData.FileType fileType)
		{
			Param = param;
			FileType = fileType;
		}

		public void OnWrite(BinaryWriter writer)
		{
			Param.Write(writer, FileType);
		}

		public void OnRead(BinaryReader reader)
		{
			Param.Read(reader, FileType);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass51_0
	{
		public AdvParamData.FileType fileType;

		public _003C_003Ec__DisplayClass51_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass51_1
	{
		public KeyValuePair<string, AdvParamStructTbl> keyValue;

		public _003C_003Ec__DisplayClass51_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass51_1()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CWrite_003Eb__0(BinaryWriter x)
		{
			keyValue.Value.Write(x, CS_0024_003C_003E8__locals1.fileType);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass52_0
	{
		public AdvParamManager _003C_003E4__this;

		public AdvParamData.FileType fileType;

		public _003C_003Ec__DisplayClass52_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass52_1
	{
		public string key;

		public _003C_003Ec__DisplayClass52_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass52_1()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CRead_003Eb__0(BinaryReader x)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.StructTbl.get_Item(key).Read(x, CS_0024_003C_003E8__locals1.fileType);
		}
	}

	public const string DefaultSheetName = "Param";

	private const string KeyPattern = "(.+)\\[(.+)\\]\\.(.+)";

	private static readonly Regex KeyRegix = new Regex("(.+)\\[(.+)\\]\\.(.+)", RegexOptions.IgnorePatternWhitespace);

	private Dictionary<string, AdvParamStructTbl> structTbl = new Dictionary<string, AdvParamStructTbl>();

	private const int Version = 0;

	private IoInerface systemData;

	private IoInerface defaultData;

	public bool IsInit { get; protected set; }

	public Dictionary<string, AdvParamStructTbl> StructTbl => structTbl;

	public bool HasChangedSystemParam { get; set; }

	public AdvParamManager DefaultParameter { get; set; }

	public IoInerface SystemData
	{
		get
		{
			if (systemData == null)
			{
				systemData = new IoInerface(this, AdvParamData.FileType.System);
			}
			return systemData;
		}
	}

	public IoInerface DefaultData
	{
		get
		{
			if (defaultData == null)
			{
				defaultData = new IoInerface(this, AdvParamData.FileType.Default);
			}
			return defaultData;
		}
	}

	internal static bool ParseKey(string key, out string structName, out string indexKey, out string valueKey)
	{
		structName = (indexKey = (valueKey = ""));
		if (!key.Contains("["))
		{
			return false;
		}
		Match match = KeyRegix.Match(key);
		if (!match.Success)
		{
			return false;
		}
		structName = match.Groups.get_Item(1).Value + "{}";
		indexKey = match.Groups.get_Item(2).Value;
		valueKey = match.Groups.get_Item(3).Value;
		return true;
	}

	private bool TryGetParamData(string key, out AdvParamData data)
	{
		data = null;
		if (!ParseKey(key, out var structName, out var indexKey, out var valueKey))
		{
			return GetDefault()?.Tbl.TryGetValue(key, out data) ?? false;
		}
		if (!TryGetParamTbl(structName, indexKey, out var paramStruct))
		{
			return false;
		}
		return paramStruct.Tbl.TryGetValue(valueKey, out data);
	}

	public bool TryGetParamTbl(string structName, string indexKey, out AdvParamStruct paramStruct)
	{
		paramStruct = null;
		if (!StructTbl.ContainsKey(structName))
		{
			return false;
		}
		if (!StructTbl.get_Item(structName).Tbl.ContainsKey(indexKey))
		{
			return false;
		}
		paramStruct = StructTbl.get_Item(structName).Tbl.get_Item(indexKey);
		return true;
	}

	public AdvParamStruct GetDefault()
	{
		if (!StructTbl.ContainsKey("Param"))
		{
			return null;
		}
		return StructTbl.get_Item("Param").Tbl.get_Item("");
	}

	protected override void OnParseGrid(StringGrid grid)
	{
		if (GridList.Count == 0)
		{
			Debug.LogError("Old Version Reimport Excel Scenario Data");
			return;
		}
		string sheetName = grid.SheetName;
		if (!StructTbl.TryGetValue(sheetName, out var value))
		{
			value = new AdvParamStructTbl();
			StructTbl.Add(sheetName, value);
		}
		if (sheetName == "Param")
		{
			value.AddSingle(grid);
		}
		else
		{
			value.AddTbl(grid);
		}
	}

	internal void InitDefaultAll(AdvParamManager src)
	{
		DefaultParameter = src;
		StructTbl.Clear();
		foreach (KeyValuePair<string, AdvParamStructTbl> item in src.StructTbl)
		{
			StructTbl.Add(item.Key, item.Value.Clone());
		}
		IsInit = true;
	}

	internal void InitDefaultNormal(AdvParamManager src)
	{
		foreach (KeyValuePair<string, AdvParamStructTbl> item in src.StructTbl)
		{
			if (StructTbl.TryGetValue(item.Key, out var value))
			{
				value.InitDefaultNormal(item.Value);
			}
			else
			{
				Debug.LogError("Param: " + item.Key + "  is not found in default param");
			}
		}
	}

	public int GetParameterInt(string key)
	{
		return SafeFindParamData(key)?.IntValue ?? 0;
	}

	public void SetParameterInt(string key, int value)
	{
		SetParameter(key, value);
	}

	public float GetParameterFloat(string key)
	{
		return SafeFindParamData(key)?.FloatValue ?? 0f;
	}

	public void SetParameterFloat(string key, float value)
	{
		SetParameter(key, value);
	}

	public bool GetParameterBoolean(string key)
	{
		return SafeFindParamData(key)?.BoolValue ?? false;
	}

	public void SetParameterBoolean(string key, bool value)
	{
		SetParameter(key, value);
	}

	public string GetParameterString(string key)
	{
		AdvParamData advParamData = SafeFindParamData(key);
		if (advParamData == null)
		{
			return "";
		}
		return advParamData.StringValue;
	}

	public void SetParameterString(string key, string value)
	{
		SetParameter(key, value);
	}

	private AdvParamData SafeFindParamData(string key)
	{
		if (!TryGetParamData(key, out var data))
		{
			Debug.LogErrorFormat("{0} is not found in parameter", key);
			return null;
		}
		return data;
	}

	public T GetParameter<T>(string key)
	{
		return (T)GetParameter(key);
	}

	public void SetParameter<T>(string key, T value)
	{
		SetParameter(key, (object)value);
	}

	public void SetParameter(string key, object parameter)
	{
		if (!TrySetParameter(key, parameter))
		{
			Debug.LogError(key + " is not parameter name");
		}
	}

	public bool TrySetParameter(string key, object parameter)
	{
		if (!CheckSetParameterSub(key, parameter, out var data))
		{
			return false;
		}
		data.Parameter = parameter;
		if (data.SaveFileType == AdvParamData.FileType.System)
		{
			HasChangedSystemParam = true;
		}
		return true;
	}

	public bool TryGetParameter(string key, out object parameter)
	{
		if (TryGetParamData(key, out var data))
		{
			parameter = data.Parameter;
			return true;
		}
		parameter = null;
		return false;
	}

	public bool CheckSetParameter(string key, object parameter)
	{
		AdvParamData data;
		return CheckSetParameterSub(key, parameter, out data);
	}

	public object GetParameter(string key)
	{
		if (TryGetParameter(key, out var parameter))
		{
			return parameter;
		}
		return null;
	}

	public ExpressionParser CreateExpression(string exp)
	{
		return new ExpressionParser(exp, GetParameter, CheckSetParameter);
	}

	public object CalcExpressionNotSetParam(string exp)
	{
		ExpressionParser expressionParser = CreateExpression(exp);
		if (string.IsNullOrEmpty(expressionParser.ErrorMsg))
		{
			return expressionParser.CalcExp(GetParameter, CheckSetParameter);
		}
		throw new Exception(expressionParser.ErrorMsg);
	}

	public object CalcExpression(ExpressionParser exp)
	{
		return exp.CalcExp(GetParameter, TrySetParameter);
	}

	public float CalcExpressionFloat(ExpressionParser exp)
	{
		object obj = exp.CalcExp(GetParameter, TrySetParameter);
		if (obj.GetType() == typeof(int))
		{
			return (int)obj;
		}
		if (obj.GetType() == typeof(float))
		{
			return (float)obj;
		}
		Debug.LogError("Float Cast error : " + exp.Exp);
		return 0f;
	}

	public int CalcExpressionInt(ExpressionParser exp)
	{
		object obj = exp.CalcExp(GetParameter, TrySetParameter);
		if (obj.GetType() == typeof(int))
		{
			return (int)obj;
		}
		if (obj.GetType() == typeof(float))
		{
			return (int)(float)obj;
		}
		Debug.LogError("Int Cast error : " + exp.Exp);
		return 0;
	}

	public ExpressionParser CreateExpressionBoolean(string exp)
	{
		return new ExpressionParser(exp, GetParameter, CheckSetParameter, isBoolean: true);
	}

	public bool CalcExpressionBoolean(ExpressionParser exp)
	{
		bool result = exp.CalcExpBoolean(GetParameter, TrySetParameter);
		if (!string.IsNullOrEmpty(exp.ErrorMsg))
		{
			Debug.LogError(exp.ErrorMsg);
		}
		return result;
	}

	public bool CalcExpressionBoolean(string exp)
	{
		return CalcExpressionBoolean(CreateExpressionBoolean(exp));
	}

	private bool CheckSetParameterSub(string key, object parameter, out AdvParamData data)
	{
		if (!TryGetParamData(key, out data))
		{
			return false;
		}
		if (data.SaveFileType == AdvParamData.FileType.Const)
		{
			return false;
		}
		if ((data.Type == AdvParamData.ParamType.Bool || parameter is bool) && (data.Type != AdvParamData.ParamType.Bool || !(parameter is bool)))
		{
			return false;
		}
		if (parameter is string && data.Type != AdvParamData.ParamType.String)
		{
			return false;
		}
		if (data.Type == AdvParamData.ParamType.String && parameter is bool)
		{
			return false;
		}
		return true;
	}

	public void Write(BinaryWriter writer, AdvParamData.FileType fileType)
	{
		_003C_003Ec__DisplayClass51_0 obj = new _003C_003Ec__DisplayClass51_0();
		obj.fileType = fileType;
		writer.Write(0);
		writer.Write(StructTbl.Count);
		using Dictionary<string, AdvParamStructTbl>.Enumerator enumerator = StructTbl.GetEnumerator();
		while (enumerator.MoveNext())
		{
			_003C_003Ec__DisplayClass51_1 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass51_1();
			CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1 = obj;
			CS_0024_003C_003E8__locals5.keyValue = enumerator.Current;
			writer.Write(CS_0024_003C_003E8__locals5.keyValue.Key);
			writer.DDMIGMGFADP((BinaryWriter x) =>
			{
				CS_0024_003C_003E8__locals5.keyValue.Value.Write(x, CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1.fileType);
			});
		}
	}

	public void Read(BinaryReader reader, AdvParamData.FileType fileType)
	{
		_003C_003Ec__DisplayClass52_0 obj = new _003C_003Ec__DisplayClass52_0();
		obj._003C_003E4__this = this;
		obj.fileType = fileType;
		if (obj.fileType == AdvParamData.FileType.Default)
		{
			InitDefaultNormal(DefaultParameter);
		}
		int num = reader.ReadInt32();
		if (num < 0 || num > 0)
		{
			Debug.LogError(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.UnknownVersion, num));
			return;
		}
		int num2 = reader.ReadInt32();
		for (int i = 0; i < num2; i++)
		{
			_003C_003Ec__DisplayClass52_1 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass52_1();
			CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1 = obj;
			CS_0024_003C_003E8__locals6.key = reader.ReadString();
			if (StructTbl.ContainsKey(CS_0024_003C_003E8__locals6.key))
			{
				reader.LLINGPAECFD((BinaryReader x) =>
				{
					CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1._003C_003E4__this.StructTbl.get_Item(CS_0024_003C_003E8__locals6.key).Read(x, CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1.fileType);
				});
			}
			else
			{
				reader.KENEAECJMIJ();
			}
		}
	}
}
