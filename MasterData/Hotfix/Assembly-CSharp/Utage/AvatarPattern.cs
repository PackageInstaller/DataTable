using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[Serializable]
public class AvatarPattern
{
	[Serializable]
	public class PartternData
	{
		public string tag;

		public string patternName;

		public PartternData()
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
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public string tag;

		public _003C_003Ec__DisplayClass7_0()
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

		internal bool _003CSetPatternName_003Eb__0(PartternData x)
		{
			return x.tag == tag;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public string tag;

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

		internal bool _003CGetPatternName_003Eb__0(PartternData x)
		{
			return x.tag == tag;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public KeyValuePair<string, int> keyValue;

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

		internal bool _003CSetPattern_003Eb__0(PartternData x)
		{
			return x.tag == keyValue.Key;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public AvatarData.Category category;

		public _003C_003Ec__DisplayClass13_0()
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

		internal bool _003CRebuild_003Eb__0(PartternData x)
		{
			return x.tag == category.Tag;
		}
	}

	[SerializeField]
	private List<PartternData> avatarPatternDataList = new List<PartternData>();

	[SerializeField]
	private List<string> optionPatternNameList = new List<string>();

	public List<PartternData> DataList => avatarPatternDataList;

	public List<string> OptionPatternNameList => optionPatternNameList;

	public void SetPatternName(string tag, string patternName)
	{
		_003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass7_0();
		CS_0024_003C_003E8__locals3.tag = tag;
		PartternData partternData = DataList.Find((PartternData x) => x.tag == CS_0024_003C_003E8__locals3.tag);
		if (partternData == null)
		{
			Debug.LogError($"Unknown Pattern [{patternName}], tag[{CS_0024_003C_003E8__locals3.tag}] ");
		}
		else
		{
			partternData.patternName = patternName;
		}
	}

	public string GetPatternName(string tag)
	{
		_003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass8_0();
		CS_0024_003C_003E8__locals2.tag = tag;
		PartternData partternData = DataList.Find((PartternData x) => x.tag == CS_0024_003C_003E8__locals2.tag);
		if (partternData != null)
		{
			return partternData.patternName;
		}
		return "";
	}

	internal void SetPattern(StringGridRow rowData)
	{
		using Dictionary<string, int>.Enumerator enumerator = rowData.Grid.ColumnIndexTbl.GetEnumerator();
		while (enumerator.MoveNext())
		{
			_003C_003Ec__DisplayClass9_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass9_0();
			CS_0024_003C_003E8__locals4.keyValue = enumerator.Current;
			PartternData partternData = DataList.Find((PartternData x) => x.tag == CS_0024_003C_003E8__locals4.keyValue.Key);
			if (partternData != null)
			{
				if (CS_0024_003C_003E8__locals4.keyValue.Value < rowData.Strings.Length)
				{
					partternData.patternName = rowData.Strings[CS_0024_003C_003E8__locals4.keyValue.Value];
				}
				else
				{
					partternData.patternName = "";
				}
			}
		}
	}

	public void SetOptionEnable(string optionName, bool enable)
	{
		if (enable)
		{
			EnableOption(optionName);
		}
		else
		{
			DisableOption(optionName);
		}
	}

	public void EnableOption(string optionName)
	{
		if (!OptionPatternNameList.Contains(optionName))
		{
			OptionPatternNameList.Add(optionName);
		}
	}

	public void DisableOption(string optionName)
	{
		if (OptionPatternNameList.Contains(optionName))
		{
			OptionPatternNameList.Remove(optionName);
		}
	}

	internal bool Rebuild(AvatarData data)
	{
		if (data == null)
		{
			return false;
		}
		bool result = false;
		using List<AvatarData.Category>.Enumerator enumerator = data.categories.GetEnumerator();
		while (enumerator.MoveNext())
		{
			_003C_003Ec__DisplayClass13_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass13_0();
			CS_0024_003C_003E8__locals3.category = enumerator.Current;
			PartternData partternData = DataList.Find((PartternData x) => x.tag == CS_0024_003C_003E8__locals3.category.Tag);
			if (partternData == null)
			{
				partternData = new PartternData();
				partternData.tag = CS_0024_003C_003E8__locals3.category.Tag;
				DataList.Add(partternData);
				result = true;
			}
		}
		return result;
	}
}
