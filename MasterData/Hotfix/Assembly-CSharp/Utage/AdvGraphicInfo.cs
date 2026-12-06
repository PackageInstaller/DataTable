using System;
using System.IO;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

namespace Utage;

public class AdvGraphicInfo : IAssetFileSettingData
{
	public delegate void CreateCustom(string fileType, ref Type type);

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass123_0
	{
		public AdvSettingDataManager dataManager;

		public _003C_003Ec__DisplayClass123_0()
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

		internal string _003CBootInit_003Eb__0(string fileName)
		{
			return dataManager.BootSetting.CharacterDirInfo.FileNameToPath(fileName);
		}
	}

	public const string TypeCharacter = "Character";

	public const string TypeTexture = "Texture";

	public const string TypeParticle = "Particle";

	public const string TypeCapture = "Capture";

	public const string TypeVideo = "Video";

	public const string TypeText = "Text";

	public static CreateCustom CallbackCreateCustom;

	public static Func<string, bool> CallbackExpression;

	public const string FileType2D = "2D";

	public const string FileTypeAvatar = "Avatar";

	public const string FileTypeDicing = "Dicing";

	public const string FileTypeVideo = "Video";

	public const string FileType2DPrefab = "2DPrefab";

	public const string FileTypeParticle = "Particle";

	public const string FileType3D = "3D";

	public const string FileType3DPrefab = "3DPrefab";

	public const string FileTypeCustom = "Custom";

	public const string FileTypeCustom2D = "Custom2D";

	public const string FileTypeCustom2DBg = "Custom2DBg";

	public const string FileTypeCustom2DSoundOnly = "SoundOnly";

	public const string FileTypeCustom2DCommunication = "Communication";

	public const string FileTypeOverridePrefab = "OverridePrefab";

	public const string FileTypeTextGroup = "TextGroup";

	private AssetFile file;

	private AdvRenderTextureSetting renderTextureSetting = new AdvRenderTextureSetting();

	private const int SaveVersion = 0;

	public string DataType { get; protected set; }

	private int Index { get; set; }

	public string Key { get; protected set; }

	public string FileType { get; protected set; }

	public StringGridRow RowData { get; protected set; }

	public IAdvSettingData SettingData { get; protected set; }

	public string FileName { get; protected set; }

	public string FileName1 { get; protected set; }

	public AssetFile File
	{
		get
		{
			return file;
		}
		set
		{
			file = value;
		}
	}

	public Vector2 Pivot { get; private set; }

	public bool EnablePivot0 { get; private set; }

	public Vector2 Pivot0 { get; private set; }

	public Vector3 Scale { get; private set; }

	public Vector3 Position { get; private set; }

	public float MaskHeight { get; private set; }

	public string SubFileName { get; private set; }

	public string AnimationState { get; private set; }

	public AdvAnimationData AnimationData { get; private set; }

	public AdvEyeBlinkData EyeBlinkData { get; set; }

	public AdvLipSynchData LipSynchData { get; private set; }

	public bool Loop { get; private set; }

	public bool CheckConditionalExpression
	{
		get
		{
			if (CallbackExpression == null)
			{
				Debug.LogError("GraphicInfo CallbackExpression is nul");
				return false;
			}
			return CallbackExpression(ConditionalExpression);
		}
	}

	public string ConditionalExpression { get; private set; }

	public AdvRenderTextureSetting RenderTextureSetting => renderTextureSetting;

	public AdvFaceIconInfo Icon { get; private set; }

	internal bool IsUguiComponentType
	{
		get
		{
			string fileType = FileType;
			if (fileType == "OverridePrefab")
			{
				return true;
			}
			return GetComponentType().IsSubclassOf(typeof(AdvGraphicObjectUguiBase));
		}
	}

	public AdvGraphicInfo(string dataType, int index, string key, StringGridRow row, IAdvSettingData advSettindData)
	{
		DataType = dataType;
		Index = index;
		Key = key;
		SettingData = advSettindData;
		RowData = row;
		string dataType2 = DataType;
		if (dataType2 == "Particle")
		{
			FileType = "Particle";
		}
		else
		{
			FileType = AdvParser.ParseCellOptional(row, AdvColumnName.FileType, "");
		}
		FileName = AdvParser.ParseCell<string>(row, AdvColumnName.FileName);
		FileName1 = AdvParser.ParseCellOptional(row, AdvColumnName.FileName1, "");
		string oldValue = ((FileType == "Custom") ? "/Character/" : "/Character/CHA");
		string newValue = ((FileType == "Custom") ? "/Character_Custom/" : "/Character_Custom/CHA");
		FileName = FileName.Replace(oldValue, newValue);
		FileName1 = FileName1.Replace(oldValue, newValue);
		try
		{
			Pivot = ParserUtil.ParsePivotOptional(AdvParser.ParseCellOptional(row, AdvColumnName.Pivot, ""), new Vector2(0.5f, 0.5f));
		}
		catch (Exception ex)
		{
			Debug.LogError(row.ToErrorString(ex.Message));
		}
		try
		{
			string text = AdvParser.ParseCellOptional(row, AdvColumnName.Pivot0, "");
			EnablePivot0 = !string.IsNullOrEmpty(text) || text != "NoUse";
			if (EnablePivot0)
			{
				Pivot0 = ParserUtil.ParsePivotOptional(text, new Vector2(0.5f, 0.5f));
			}
			else
			{
				Pivot0 = new Vector2(0.5f, 0.5f);
			}
		}
		catch (Exception ex2)
		{
			Debug.LogError(row.ToErrorString(ex2.Message));
		}
		try
		{
			Scale = ParserUtil.ParseScale3DOptional(AdvParser.ParseCellOptional(row, AdvColumnName.Scale, ""), Vector3.one);
		}
		catch (Exception ex3)
		{
			Debug.LogError(row.ToErrorString(ex3.Message));
		}
		Vector3 position = default;
		position.x = AdvParser.ParseCellOptional(row, AdvColumnName.X, 0f);
		position.y = AdvParser.ParseCellOptional(row, AdvColumnName.Y, 0f);
		position.z = AdvParser.ParseCellOptional(row, AdvColumnName.Z, 0f);
		Position = position;
		SubFileName = AdvParser.ParseCellOptional(row, AdvColumnName.SubFileName, "");
		AnimationState = AdvParser.ParseCellOptional(row, AdvColumnName.AnimationState, "");
		MaskHeight = AdvParser.ParseCellOptional(row, AdvColumnName.MaskHeight, 0f);
		ConditionalExpression = AdvParser.ParseCellOptional(row, AdvColumnName.Conditional, "");
		RenderTextureSetting.Parse(row);
		Loop = row.ParseCellOptional("Loop", defaultVal: true);
		Icon = new AdvFaceIconInfo(row);
	}

	public AdvGraphicInfo(string dataType, string key, string fileType)
	{
		DataType = dataType;
		Key = key;
		FileType = fileType;
		FileName = "";
		FileName1 = "";
		Pivot = new Vector2(0.5f, 0.5f);
		EnablePivot0 = false;
		Pivot0 = new Vector2(0.5f, 0.5f);
		Scale = Vector3.one;
		Position = Vector3.zero;
		ConditionalExpression = "";
		SubFileName = "";
		AnimationState = "";
		Loop = true;
	}

	public void BootInit(Func<string, string, string> FileNameToPath, AdvSettingDataManager dataManager)
	{
		_003C_003Ec__DisplayClass123_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass123_0();
		CS_0024_003C_003E8__locals5.dataManager = dataManager;
		if (Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 0 || string.IsNullOrEmpty(FileName1))
		{
			File = AssetFileManager.GetFileCreateIfMissing(FileNameToPath(FileName, FileType), this);
		}
		else
		{
			File = AssetFileManager.GetFileCreateIfMissing(FileNameToPath(FileName1, FileType), this);
		}
		string text = AdvParser.ParseCellOptional(RowData, AdvColumnName.Animation, "");
		if (!string.IsNullOrEmpty(text))
		{
			AnimationData = CS_0024_003C_003E8__locals5.dataManager.AnimationSetting.Find(text);
			if (AnimationData == null)
			{
				Debug.LogError(RowData.ToErrorString("Animation [ " + text + " ] is not found"));
			}
		}
		string text2 = AdvParser.ParseCellOptional(RowData, AdvColumnName.EyeBlink, "");
		if (!string.IsNullOrEmpty(text2))
		{
			if (CS_0024_003C_003E8__locals5.dataManager.EyeBlinkSetting.Dictionary.TryGetValue(text2, out var value))
			{
				EyeBlinkData = value;
			}
			else
			{
				Debug.LogError(RowData.ToErrorString("EyeBlinkLabel [ " + text2 + " ] is not found"));
			}
		}
		string text3 = AdvParser.ParseCellOptional(RowData, AdvColumnName.LipSynch, "");
		if (!string.IsNullOrEmpty(text3))
		{
			if (CS_0024_003C_003E8__locals5.dataManager.LipSynchSetting.Dictionary.TryGetValue(text3, out var value2))
			{
				LipSynchData = value2;
			}
			else
			{
				Debug.LogError(RowData.ToErrorString("LipSynchLabel [ " + text3 + " ] is not found"));
			}
		}
		Icon.BootInit((string fileName) => CS_0024_003C_003E8__locals5.dataManager.BootSetting.CharacterDirInfo.FileNameToPath(fileName));
	}

	internal bool TryGetAdvGraphicObjectPrefab(out GameObject prefab)
	{
		prefab = null;
		if (File == null)
		{
			return false;
		}
		if (File.FileType != AssetFileType.UnityObject)
		{
			return false;
		}
		GameObject gameObject = File.UnityObject as GameObject;
		if (gameObject == null)
		{
			return false;
		}
		if (gameObject.GetComponent<AdvGraphicObject>() == null)
		{
			return false;
		}
		prefab = gameObject;
		return true;
	}

	internal Type GetComponentType()
	{
		if (CallbackCreateCustom != null)
		{
			Type type = null;
			CallbackCreateCustom(FileType, ref type);
			if (type != null)
			{
				return type;
			}
		}
		switch (FileType)
		{
		case "3D":
		case "3DPrefab":
			return typeof(AdvGraphicObject3DPrefab);
		case "Particle":
			return typeof(AdvGraphicObjectParticle);
		case "2DPrefab":
			return typeof(AdvGraphicObject2DPrefab);
		case "Custom":
			return typeof(AdvGraphicObjectCustom);
		case "Avatar":
			return typeof(AdvGraphicObjectAvatar);
		case "Dicing":
			return typeof(AdvGraphicObjectDicing);
		case "Video":
			return typeof(AdvGraphicObjectVideo);
		case "Custom2D":
			return typeof(AdvGraphicObjectCustom2D);
		case "Custom2DBg":
			return typeof(AdvGraphicObjectCustom2DBg);
		case "SoundOnly":
			return typeof(AdvGraphicObjectCustom2DSoundOnly);
		case "Communication":
			return typeof(AdvGraphicObjectCustom2DComm);
		case "TextGroup":
			return typeof(AdvGraphicObjectTextGroup);
		default:
			return typeof(AdvGraphicObjectRawImage);
		}
	}

	internal bool IsOverridePrefab()
	{
		string fileType = FileType;
		if (fileType == "OverridePrefab")
		{
			return true;
		}
		return false;
	}

	internal bool CheckFailedCrossFade(AdvGraphicInfo target)
	{
		if (target.FileType != FileType)
		{
			return true;
		}
		if (!target.EnablePivot0 && target.Pivot0 != Pivot0)
		{
			return true;
		}
		return false;
	}

	public void OnWrite(BinaryWriter writer)
	{
		writer.Write(0);
		writer.Write(DataType);
		writer.Write(Key);
		writer.Write(Index);
	}

	public static AdvGraphicInfo ReadGraphicInfo(AdvEngine engine, BinaryReader reader)
	{
		int num = reader.ReadInt32();
		if (num < 0 || num > 0)
		{
			Debug.LogError(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.UnknownVersion, num));
			return null;
		}
		string text = reader.ReadString();
		string text2 = reader.ReadString();
		int num2 = reader.ReadInt32();
		AdvGraphicInfoList advGraphicInfoList;
		switch (text)
		{
		case "Character":
			advGraphicInfoList = engine.DataManager.SettingDataManager.CharacterSetting.KeyToGraphicInfo(text2);
			break;
		case "Particle":
			return engine.DataManager.SettingDataManager.ParticleSetting.LabelToGraphic(text2);
		case "Texture":
			advGraphicInfoList = engine.DataManager.SettingDataManager.TextureSetting.LabelToGraphic(text2);
			break;
		case "Capture":
			Debug.LogError("Caputure image not support on save");
			return null;
		default:
			return new AdvGraphicInfo(text, text2, "2D");
		}
		if (advGraphicInfoList != null && num2 < advGraphicInfoList.InfoList.Count)
		{
			return advGraphicInfoList.InfoList.get_Item(num2);
		}
		return null;
	}
}
