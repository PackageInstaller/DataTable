using System.Runtime.CompilerServices;

namespace Utage;

public class AdvTextureSettingData : AdvSettingDictinoayItemBase
{
	public delegate void ParseCustomFileTypeRootDir(string fileType, ref string rootDir);

	public enum Type
	{
		Bg,
		Event,
		Sprite,
		BgPrefab
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass25_0
	{
		public AdvTextureSettingData _003C_003E4__this;

		public AdvSettingDataManager dataManager;

		public _003C_003Ec__DisplayClass25_0()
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

	private string thumbnailName;

	public Type TextureType { get; private set; }

	public AdvGraphicInfoList Graphic { get; private set; }

	public string ThumbnailPath { get; private set; }

	public int ThumbnailVersion { get; private set; }

	public string CgCategory { get; private set; }

	public override bool InitFromStringGridRow(StringGridRow row)
	{
		RowData = row;
		string text = AdvParser.ParseCell<string>(row, AdvColumnName.Label);
		InitKey(text);
		TextureType = AdvParser.ParseCell<Type>(row, AdvColumnName.Type);
		Graphic = new AdvGraphicInfoList(text);
		thumbnailName = AdvParser.ParseCellOptional(row, AdvColumnName.Thumbnail, "");
		ThumbnailVersion = AdvParser.ParseCellOptional(row, AdvColumnName.ThumbnailVersion, 0);
		CgCategory = AdvParser.ParseCellOptional(row, AdvColumnName.CgCategolly, "");
		AddGraphicInfo(row);
		return true;
	}

	internal void BootInit(AdvSettingDataManager dataManager)
	{
		_003C_003Ec__DisplayClass25_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass25_0();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.dataManager = dataManager;
		Graphic.BootInit((string fileName, string fileType) => CS_0024_003C_003E8__locals6._003C_003E4__this.FileNameToPath(fileName, fileType, CS_0024_003C_003E8__locals6.dataManager.BootSetting), CS_0024_003C_003E8__locals6.dataManager);
		ThumbnailPath = CS_0024_003C_003E8__locals6.dataManager.BootSetting.ThumbnailDirInfo.FileNameToPath(thumbnailName);
		if (!string.IsNullOrEmpty(ThumbnailPath))
		{
			AssetFileManager.GetFileCreateIfMissing(ThumbnailPath);
		}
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
		return TextureType switch
		{
			Type.Event => settingData.EventDirInfo.FileNameToPath(fileName), 
			Type.Sprite => settingData.SpriteDirInfo.FileNameToPath(fileName), 
			Type.BgPrefab => settingData.BgPrefabDirInfo.FileNameToPath(fileName), 
			_ => settingData.BgDirInfo.FileNameToPath(fileName), 
		};
	}

	internal void AddGraphicInfo(StringGridRow row)
	{
		Graphic.Add("Texture", row, this);
	}
}
