using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

public class AdvCharacterSettingData : AdvSettingDictinoayItemBase
{
	public delegate void ParseCustomFileTypeRootDir(string fileType, ref string rootDir);

	public class IconInfo
	{
		public enum Type
		{
			None,
			IconImage,
			DicingPattern,
			RectImage
		}

		public Type IconType { get; internal set; }

		public string FileName { get; internal set; }

		public AssetFile File { get; set; }

		public Rect IconRect { get; internal set; }

		public string IconSubFileName { get; internal set; }

		public IconInfo(StringGridRow row)
		{
			FileName = AdvParser.ParseCellOptional(row, AdvColumnName.Icon, "");
			if (!string.IsNullOrEmpty(FileName))
			{
				if (!AdvParser.IsEmptyCell(row, AdvColumnName.IconSubFileName))
				{
					IconType = Type.DicingPattern;
					IconSubFileName = AdvParser.ParseCell<string>(row, AdvColumnName.IconSubFileName);
				}
				else
				{
					IconType = Type.IconImage;
				}
			}
			else if (!AdvParser.IsEmptyCell(row, AdvColumnName.IconRect))
			{
				float[] array = row.ParseCellArray<float>(AdvColumnName.IconRect.QuickToString());
				if (array.Length == 4)
				{
					IconType = Type.RectImage;
					IconRect = new Rect(array[0], array[1], array[2], array[3]);
				}
				else
				{
					Debug.LogError(row.ToErrorString("IconRect. Array size is not 4"));
				}
			}
			else
			{
				IconType = Type.None;
			}
		}

		public void BootInit(Func<string, string> FileNameToPath)
		{
			if (!string.IsNullOrEmpty(FileName))
			{
				File = AssetFileManager.GetFileCreateIfMissing(FileNameToPath(FileName));
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public AdvCharacterSettingData _003C_003E4__this;

		public AdvSettingDataManager dataManager;

		public _003C_003Ec__DisplayClass19_0()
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

		internal string _003CBootInit_003Eb__0(string fileName, string fileType)
		{
			return _003C_003E4__this.FileNameToPath(fileName, fileType, dataManager.BootSetting);
		}
	}

	public static ParseCustomFileTypeRootDir CallbackParseCustomFileTypeRootDir;

	private string name;

	private string pattern;

	private string nameText;

	private AdvGraphicInfoList graphic;

	public string Name => name;

	public string Pattern => pattern;

	public string NameText => nameText;

	public AdvGraphicInfoList Graphic => graphic;

	public AdvFaceIconInfo Icon => Graphic.Main.Icon;

	public override bool InitFromStringGridRow(StringGridRow row)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 44 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Invalid branch target*/;
	}

	internal void Init(string name, string pattern, string nameText, StringGridRow row)
	{
		this.name = name;
		this.pattern = pattern;
		RowData = row;
		InitKey(AdvCharacterSetting.ToDataKey(name, pattern));
		this.nameText = nameText;
		graphic = new AdvGraphicInfoList(Key);
		if (!AdvParser.IsEmptyCell(row, AdvColumnName.FileName) || !AdvParser.IsEmptyCell(row, AdvColumnName.FileName1))
		{
			AddGraphicInfo(row);
		}
	}

	internal void BootInit(AdvSettingDataManager dataManager)
	{
		_003C_003Ec__DisplayClass19_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass19_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.dataManager = dataManager;
		Graphic.BootInit((string fileName, string fileType) => CS_0024_003C_003E8__locals5._003C_003E4__this.FileNameToPath(fileName, fileType, CS_0024_003C_003E8__locals5.dataManager.BootSetting), CS_0024_003C_003E8__locals5.dataManager);
	}

	private string FileNameToPath(string fileName, string fileType, AdvBootSetting settingData)
	{
		string rootDir = null;
		if (CallbackParseCustomFileTypeRootDir != null)
		{
			CallbackParseCustomFileTypeRootDir(fileType, ref rootDir);
			if (rootDir != null)
			{
				return FilePathUtil.Combine(settingData.ResourceDir, rootDir, fileName);
			}
		}
		return settingData.CharacterDirInfo.FileNameToPath(fileName);
	}

	internal void AddGraphicInfo(StringGridRow row)
	{
		Graphic.Add("Character", row, this);
	}
}
