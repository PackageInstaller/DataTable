using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

public class AdvParamStructTbl
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public AdvParamData.FileType fileType;

		public _003C_003Ec__DisplayClass8_0()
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
	private sealed class _003C_003Ec__DisplayClass8_1
	{
		public KeyValuePair<string, AdvParamStruct> keyValue;

		public _003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass8_1()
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
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public AdvParamStructTbl _003C_003E4__this;

		public AdvParamData.FileType fileType;

		public _003C_003Ec__DisplayClass9_0()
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
	private sealed class _003C_003Ec__DisplayClass9_1
	{
		public string key;

		public _003C_003Ec__DisplayClass9_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass9_1()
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
			CS_0024_003C_003E8__locals1._003C_003E4__this.Tbl.get_Item(key).Read(x, CS_0024_003C_003E8__locals1.fileType);
		}
	}

	private Dictionary<string, AdvParamStruct> tbl = new Dictionary<string, AdvParamStruct>();

	private const int Version = 0;

	public Dictionary<string, AdvParamStruct> Tbl => tbl;

	public void AddSingle(StringGrid grid)
	{
		if (!Tbl.TryGetValue("", out var value))
		{
			value = new AdvParamStruct();
			Tbl.Add("", value);
		}
		value.AddData(grid);
	}

	public void AddTbl(StringGrid grid)
	{
		if (grid.Rows.Count < 3)
		{
			Debug.LogError(grid.Name + " is not Param Sheet");
			return;
		}
		StringGridRow names = grid.Rows.get_Item(0);
		StringGridRow types = grid.Rows.get_Item(1);
		StringGridRow fileTypes = grid.Rows.get_Item(2);
		AdvParamStruct header = new AdvParamStruct(names, types, fileTypes);
		for (int i = 3; i < grid.Rows.Count; i++)
		{
			StringGridRow stringGridRow = grid.Rows.get_Item(i);
			if (!stringGridRow.IsEmptyOrCommantOut)
			{
				AdvParamStruct value = new AdvParamStruct(header, stringGridRow);
				string text = stringGridRow.Strings[0];
				if (Tbl.ContainsKey(text))
				{
					stringGridRow.ToErrorString(text + " is already contains ");
				}
				else
				{
					Tbl.Add(text, value);
				}
			}
		}
	}

	internal AdvParamStructTbl Clone()
	{
		AdvParamStructTbl advParamStructTbl = new AdvParamStructTbl();
		foreach (KeyValuePair<string, AdvParamStruct> item in Tbl)
		{
			advParamStructTbl.Tbl.Add(item.Key, item.Value.Clone());
		}
		return advParamStructTbl;
	}

	internal void InitDefaultNormal(AdvParamStructTbl src)
	{
		foreach (KeyValuePair<string, AdvParamStruct> item in src.Tbl)
		{
			if (Tbl.TryGetValue(item.Key, out var value))
			{
				value.InitDefaultNormal(item.Value);
			}
			else
			{
				Debug.LogError("Param: " + item.Key + "  is not found in default param");
			}
		}
	}

	public void Write(BinaryWriter writer, AdvParamData.FileType fileType)
	{
		_003C_003Ec__DisplayClass8_0 obj = new _003C_003Ec__DisplayClass8_0();
		obj.fileType = fileType;
		writer.Write(0);
		writer.Write(Tbl.Count);
		using Dictionary<string, AdvParamStruct>.Enumerator enumerator = Tbl.GetEnumerator();
		while (enumerator.MoveNext())
		{
			_003C_003Ec__DisplayClass8_1 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass8_1();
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
		_003C_003Ec__DisplayClass9_0 obj = new _003C_003Ec__DisplayClass9_0();
		obj._003C_003E4__this = this;
		obj.fileType = fileType;
		int num = reader.ReadInt32();
		if (num < 0 || num > 0)
		{
			Debug.LogError(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.UnknownVersion, num));
			return;
		}
		int num2 = reader.ReadInt32();
		for (int i = 0; i < num2; i++)
		{
			_003C_003Ec__DisplayClass9_1 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass9_1();
			CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1 = obj;
			CS_0024_003C_003E8__locals6.key = reader.ReadString();
			if (Tbl.ContainsKey(CS_0024_003C_003E8__locals6.key))
			{
				reader.LLINGPAECFD((BinaryReader x) =>
				{
					CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1._003C_003E4__this.Tbl.get_Item(CS_0024_003C_003E8__locals6.key).Read(x, CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1.fileType);
				});
			}
			else
			{
				reader.KENEAECJMIJ();
			}
		}
	}
}
