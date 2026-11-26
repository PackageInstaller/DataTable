using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public class AvatarController
{
	private static readonly IReadOnlyDictionary<AnimatorControllerType, string> m_AvatarAnimTypes = new Dictionary<AnimatorControllerType, string>
	{
		{
			AnimatorControllerType.World,
			"World"
		},
		{
			AnimatorControllerType.UIPreview,
			"UIPreview"
		}
	};

	private int heroId;

	private BiologyAvatar m_BiologyData;

	private PlayableAnimator m_Animator;

	private AnimatorController m_controller;

	private bool m_isControllerCopy;

	private AnimatorControllerType m_AnimType = AnimatorControllerType.World;

	private string[] m_loadStateNames;

	private AssetOperation m_AniClipTemplateOperation;

	private List<AssetOperation> m_clipHandles = new List<AssetOperation>();

	private readonly Dictionary<string, TextureCacheItem> m_textureCache = new Dictionary<string, TextureCacheItem>();

	private AssetOperation m_AnimatorControllerOperation;

	private string curClothName = "";

	private DefaultPartConfig m_defaultPartConfig;

	public long animCtrlId = -1L;

	private const string pathAblePlayerDefaultFolder = "Config/PlayableConfig/Player/{module}/";

	private const string pathAbleDefaultFolder = "Config/PlayableConfig/{module}/";

	private const string pathAnimDefaultFolder = "Character/Animator/{module}/";

	private const string Default_Stocking_Mat = "06_silk_p0_00";

	private const string Default_Eye_Mat_Male = "15_eyel_00";

	private const string Default_Eye_Mat_Female = "06_eyel_00";

	private const string Default_Hair_Mat = "00_hair_00";

	private const string Default_Eyebrow_Mat = "00_eyebrow_00";

	private bool m_dontCreateAnimator;

	private static float s_eyebrowAlpha = -1f;

	public int HeroConfigId => heroId;

	public AvatarData AvatarData { get; private set; }

	public BiologyAvatar BiologyData => m_BiologyData;

	public int Sex => AvatarData?.Sex ?? 0;

	public AnimatorController controller => m_controller;

	public AvatarController(int heroId)
	{
		this.heroId = heroId;
	}

	public void SetWardrobeColorId(EPlayerModType modType, int regionIdx, int color, string assetName)
	{
		AvatarData.SetColorId(modType, color, regionIdx);
	}

	public void SetModel(BiologyAvatar avatar, bool refreshController = true)
	{
		m_BiologyData = avatar;
		m_Animator = m_BiologyData.animator;
		RefreshModel();
		if (refreshController)
		{
			RefreshModAnimatorController(m_AnimType);
		}
		else
		{
			m_Animator.defaultAnimatorController = m_controller;
		}
	}

	public void SetDontRecreateAnimator(bool dontRecreateAnimator)
	{
		m_dontCreateAnimator = dontRecreateAnimator;
	}

	public void SetAvatarData(AvatarData data, AnimatorControllerType animType = AnimatorControllerType.World, string[] loadStateNames = null)
	{
		if (AvatarData != data)
		{
			m_defaultPartConfig = null;
			AvatarData = data;
			m_AnimType = animType;
			m_loadStateNames = loadStateNames;
			RefreshModel();
			RefreshModAnimatorController(m_AnimType);
		}
	}

	public void SetAvatarDataWithoutClothes(AvatarData data, AnimatorControllerType animType = AnimatorControllerType.World)
	{
		if (AvatarData != data)
		{
			m_defaultPartConfig = null;
			AvatarData = data;
			m_AnimType = animType;
			RefreshModAvatar();
			RefreshModAnimatorController(m_AnimType);
		}
	}

	public void RefreshModel()
	{
		if (AvatarData != null && !(m_BiologyData == null))
		{
			RefreshModAvatar();
			RefreshClothes();
			CheckHeadAvatar();
		}
	}

	private void SetCloth()
	{
		int clothId = AvatarData.GetClothId();
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(clothId);
		EPlayerModType modType = EPlayerModType.Cloth;
		string newPartName = ((AvatarData.Sex == 1) ? data.resPathM : data.resPathF);
		SetPart((!string.IsNullOrEmpty(curClothName)) ? curClothName : null, newPartName, rebuildBone: false);
		curClothName = newPartName;
		List<Color> clothColorList = GetClothColorList(clothId);
		string matParamAssetByClothIdAndSex = TDClothingItemTable.GetMatParamAssetByClothIdAndSex(clothId, AvatarData.Sex);
		if (AvatarData.Sex == 1)
		{
			if (clothColorList != null && clothColorList.Count != 0)
			{
				m_BiologyData.AddCustomMatParamAssetWithOverrideColor(matParamAssetByClothIdAndSex, clothColorList);
			}
			else
			{
				List<int> maleColor = data.maleColor;
				if (maleColor.Count > 0)
				{
					SetOnePartColor(modType, matParamAssetByClothIdAndSex, maleColor.get_Item(0));
				}
			}
		}
		else
		{
			if (clothColorList != null && clothColorList.Count != 0)
			{
				m_BiologyData.AddCustomMatParamAssetWithOverrideColor(matParamAssetByClothIdAndSex, clothColorList);
			}
			else
			{
				List<int> femaleColor = data.femaleColor;
				if (femaleColor.Count > 0)
				{
					SetOnePartColor(modType, matParamAssetByClothIdAndSex, femaleColor.get_Item(0));
				}
			}
			if (data.stocks)
			{
				m_BiologyData.RemoveCustomMatParamAsset("06_silk_p0_00");
				string text = "06_silk_p0_00";
				if (text != "")
				{
					ClothesControl.SStockingInfo silkValue = AvatarData.GetSilkValue(clothId);
					float silkFloat = AvatarManager.SilkIntToFloat(silkValue.value);
					SetMatKV(text, "_SilkDenier", AvatarManager.SilkFloatToDenier(silkFloat, silkValue.configId));
					TDClothingStocking data2 = TDBaseTable<TDClothingStockingTable, TDClothingStocking, int>.GetData(silkValue.configId);
					if (data2 != null)
					{
						Texture texture = GetTexture(data2, data2.baseMapCfg);
						if (texture != null)
						{
							SetMatKV(text, "_DiffuseMap", texture);
						}
						Texture texture2 = GetTexture(data2, data2.denierCfg);
						if (texture2 != null)
						{
							SetMatKV(text, "_DenierMap", texture2);
						}
						if (data2.mainColor != "" && ColorUtility.TryParseHtmlString(data2.mainColor, out var color))
						{
							SetMatKV(text, "_SiwaColor", color);
						}
						if (data2.fresnelMax != 0f)
						{
							SetMatKV(text, "_SiwaFresnelMax", data2.fresnelMax);
						}
						if (data2.fresnelMin != 0f)
						{
							SetMatKV(text, "_SiwaFresnelMin", data2.fresnelMin);
						}
					}
				}
			}
		}
		m_BiologyData.UpdateMatParamDict();
		CheckHeadAvatar();
	}

	private List<Color> GetClothColorList(int clothId)
	{
		List<Color> colors = new List<Color>();
		List<int> value2;
		if (AvatarData.ClothesColorPair.TryGetValue(clothId, out var value) && value.Count > 0)
		{
			foreach (ColorPair item in value)
			{
				if (ColorUtility.TryParseHtmlString(AvatarManager.ColorIntToString((int)item.colorId), out var color))
				{
					colors.Add(color);
				}
			}
		}
		else if (AvatarData.ClothesColorFormula.TryGetValue(clothId, out value2) && value2.Count >= 1)
		{
			TDColorFormula data = TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(value2.get_Item(0));
			AddColor(data.color1);
			AddColor(data.color2);
			AddColor(data.color3);
			AddColor(data.color4);
		}
		return colors;
		void AddColor(string colorStr)
		{
			if (!string.IsNullOrEmpty(colorStr) && ColorUtility.TryParseHtmlString(colorStr, out var color2))
			{
				colors.Add(color2);
			}
		}
	}

	public void RefreshModAvatar()
	{
		if (m_BiologyData == null || AvatarData == null)
		{
			return;
		}
		m_BiologyData.isSync = true;
		m_BiologyData.Init();
		ClearParts();
		Dictionary<int, PlayerModPartData> validatedAvatarPartInfo = GetValidatedAvatarPartInfo(out var colorFormula);
		if (colorFormula != null && colorFormula.part == 12 && colorFormula.sex == AvatarData.Sex)
		{
			SetPartColor(string.Empty, colorFormula.materialCfg);
		}
		foreach (KeyValuePair<int, PlayerModPartData> item in validatedAvatarPartInfo)
		{
			PlayerModPartData value = item.Value;
			if (value.typeValue == 14)
			{
				continue;
			}
			EPlayerModType typeValue = (EPlayerModType)value.typeValue;
			switch (typeValue)
			{
			case EPlayerModType.Cloth:
				SetCloth();
				break;
			case EPlayerModType.Hair:
			{
				string assetName2 = "00_hair_00";
				string defaultPartName = GetDefaultPartName(EPlayerModType.Hair);
				SetPart(null, defaultPartName, rebuildBone: false);
				SetOnePartColor(typeValue, assetName2, value.GetColorIdsToAvatar());
				break;
			}
			case EPlayerModType.Eyebrow:
			{
				string assetName = "00_eyebrow_00";
				SetPart(null, GetDefaultPartName(EPlayerModType.Eyebrow), rebuildBone: false);
				if (validatedAvatarPartInfo.TryGetValue(6, out var value2))
				{
					IReadOnlyList<int> colorIdsToAvatar = value2.GetColorIdsToAvatar();
					if (colorIdsToAvatar.Count > 1)
					{
						List<int> colorIds = new List<int>(1) { colorIdsToAvatar.get_Item(1) };
						SetOnePartColor(typeValue, assetName, colorIds);
					}
				}
				break;
			}
			case EPlayerModType.Ear:
				SetPart(null, GetWardrobeName(value.id), rebuildBone: false);
				break;
			default:
			{
				SetPart(null, GetDefaultPartName(typeValue), rebuildBone: false);
				IReadOnlyList<uint> colorFormulaIds = value.GetColorFormulaIds();
				if (colorFormulaIds.Count != 0)
				{
					SetColorFormula(-1, (int)colorFormulaIds.get_Item(0));
				}
				break;
			}
			}
		}
		if (validatedAvatarPartInfo.TryGetValue(3, out var value3))
		{
			SetEyes(value3);
		}
		foreach (EPlayerModStaticType value4 in Enum.GetValues(typeof(EPlayerModStaticType)))
		{
			SetPart(null, GetDefaultPartName(value4), rebuildBone: false);
		}
		CheckHeadAvatar();
		m_BiologyData.UpdateMatParamDict();
		m_BiologyData.UpdateFaceDirection();
	}

	private Dictionary<int, PlayerModPartData> GetValidatedAvatarPartInfo(out TDColorFormula colorFormula)
	{
		int num = ((AvatarData.Sex == 0) ? 2 : AvatarData.Sex);
		colorFormula = TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(AvatarData.Complexion);
		if (colorFormula.id == 0 || colorFormula.part != 12 || colorFormula.sex != num)
		{
			int defaultColorFormulaId = TDColorFormulaTable.GetDefaultColorFormulaId(12, num);
			colorFormula = TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(defaultColorFormulaId);
		}
		List<int> initialData = TDColorFormulaTable.GetInitialData();
		Dictionary<int, PlayerModPartData> dictionary = new Dictionary<int, PlayerModPartData>(initialData.Count);
		for (int i = 0; i < initialData.Count; i++)
		{
			TDColorFormula data = TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(initialData.get_Item(i));
			if (data.id != 0 && data.sex == num && data.part != 12 && data.part != 11)
			{
				dictionary.set_Item(data.part, new PlayerModPartData(data));
			}
		}
		Dictionary<int, PlayerModPartData> dictionary2 = new Dictionary<int, PlayerModPartData>(AvatarData.PartInfoDict.Count + dictionary.Count);
		foreach (KeyValuePair<int, PlayerModPartData> item in AvatarData.PartInfoDict)
		{
			PlayerModPartData value = item.Value;
			bool flag = value == null;
			if (value != null)
			{
				IReadOnlyList<uint> colorFormulaIds = value.GetColorFormulaIds();
				for (int j = 0; j < colorFormulaIds.Count; j++)
				{
					if (colorFormulaIds.get_Item(j) != 0)
					{
						if (colorFormulaIds.get_Item(j) > int.MaxValue)
						{
							flag = true;
							break;
						}
						TDColorFormula data2 = TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData((int)colorFormulaIds.get_Item(j));
						if (data2.id == 0 || data2.part != value.typeValue || data2.sex != num)
						{
							flag = true;
							break;
						}
					}
				}
			}
			if (!flag || dictionary.TryGetValue(value?.typeValue ?? item.Key, out value))
			{
				dictionary2.set_Item(item.Key, value);
			}
		}
		foreach (KeyValuePair<int, PlayerModPartData> item2 in dictionary)
		{
			if (!dictionary2.ContainsKey(item2.Key))
			{
				dictionary2.set_Item(item2.Key, item2.Value);
			}
		}
		return dictionary2;
	}

	public string GetHairPartNameByClothId(int clothId, int sex = 1)
	{
		if (clothId != 0)
		{
			TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(clothId);
			if (sex != 1)
			{
				return data.clothingHairF;
			}
			return data.clothingHairM;
		}
		return string.Empty;
	}

	private void SetColorFormula(int oldColorFormulaId, int newColorFormulaId, int eyeIndex = -1)
	{
		if (oldColorFormulaId > 0)
		{
			if (eyeIndex > 0)
			{
				m_BiologyData.RemoveEyeMatParamAsset(eyeIndex);
			}
			else
			{
				TDColorFormula data = TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(oldColorFormulaId);
				if (data != null && !string.IsNullOrEmpty(data.materialCfg))
				{
					m_BiologyData.RemoveCustomMatParamAsset(data.materialCfg);
				}
			}
		}
		if (newColorFormulaId <= 0)
		{
			return;
		}
		if (eyeIndex > 0)
		{
			TDColorFormula data2 = TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(newColorFormulaId);
			m_BiologyData.AddEyeMatParamAsset(data2.materialCfg, eyeIndex);
			return;
		}
		TDColorFormula data3 = TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(newColorFormulaId);
		if (data3 != null && !string.IsNullOrEmpty(data3.materialCfg))
		{
			m_BiologyData.AddCustomMatParamAsset(data3.materialCfg);
		}
	}

	public void UpdateOnePartColor(int modType, string assetName = "")
	{
		assetName = ((assetName == "") ? GetDefaultPartAssetName(modType) : assetName);
		if (assetName != "")
		{
			IReadOnlyList<int> colorIdsToAvatar = AvatarData.PartInfoDict.get_Item(modType).GetColorIdsToAvatar();
			SetOnePartColor((EPlayerModType)modType, assetName, colorIdsToAvatar);
			if (modType == 6 && colorIdsToAvatar.Count > 0)
			{
				List<int> colorIds = new List<int> { colorIdsToAvatar.get_Item(1) };
				SetOnePartColor(EPlayerModType.Eyebrow, GetDefaultPartAssetName(4), colorIds);
			}
			m_BiologyData.UpdateMatParamDict();
		}
	}

	public string GetDefaultPartAssetName(int modType)
	{
		return modType switch
		{
			6 => "00_hair_00", 
			4 => "00_eyebrow_00", 
			_ => "", 
		};
	}

	private void SetOnePartColor(EPlayerModType modType, string assetName, int colorFormulaId)
	{
		List<Color> list = new List<Color>();
		TDColorFormula data = TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(colorFormulaId);
		if (!(data != null))
		{
			return;
		}
		foreach (int colorId in data.GetColorIds())
		{
			ColorUtility.TryParseHtmlString(AvatarManager.ColorIntToString(colorId), out var color);
			list.Add(color);
		}
		m_BiologyData.AddCustomMatParamAssetWithOverrideColor(assetName, list);
	}

	private void SetOnePartColor(EPlayerModType modType, string assetName, IReadOnlyList<int> colorIds)
	{
		List<Color> list = new List<Color>();
		foreach (int colorId in colorIds)
		{
			ColorUtility.TryParseHtmlString(AvatarManager.ColorIntToString(colorId), out var color);
			if (modType == EPlayerModType.Eyebrow)
			{
				color *= color;
				color.a = GetEyebrowMaterialAlpha();
			}
			list.Add(color);
		}
		m_BiologyData.AddCustomMatParamAssetWithOverrideColor(assetName, list);
	}

	private static float GetEyebrowMaterialAlpha()
	{
		if (s_eyebrowAlpha < 0f)
		{
			MatParamAssetData matParamAssetData = new MatParamAssetData("00_eyebrow_00");
			CustomMatParam matParam = matParamAssetData.GetMatParam();
			s_eyebrowAlpha = ((matParam?.customColors != null && matParam.customColors.Length != 0) ? matParam.customColors[0].value.a : 0.76f);
			matParamAssetData.Dispose();
		}
		return s_eyebrowAlpha;
	}

	private void SetOnePartFloat(EPlayerModType modType, string assetName, List<float> value)
	{
		m_BiologyData.AddCustomMatParamAssetWithOverrideFloat(assetName, value);
	}

	private void SetMatKV<T>(string assetName, string key, T value)
	{
		m_BiologyData.AddCustomMatParamAssetWithOverrideKV(assetName, key, value);
	}

	private void SetEyeMatKV<T>(string assetName, string key, T value)
	{
		m_BiologyData.AddEyeMatParamAssetWithOverrideKV(assetName, key, value);
	}

	private Texture GetTexture(TDClothingStocking stockingConfig, string textureCfg)
	{
		if (string.IsNullOrEmpty(textureCfg))
		{
			return null;
		}
		return GetTexture(stockingConfig.GetTexturePath(textureCfg));
	}

	private Texture GetTexture(TDWardrobeEyeMat eyeMatConfig, string textureCfg)
	{
		if (string.IsNullOrEmpty(textureCfg))
		{
			return null;
		}
		return GetTexture(eyeMatConfig.GetTexturePath(textureCfg));
	}

	private Texture GetTexture(string texturePath)
	{
		if (!m_textureCache.TryGetValue(texturePath, out var value))
		{
			value = new TextureCacheItem(texturePath);
			Texture texture = value.LoadTexture();
			if (texture == null)
			{
				value.Dispose();
				return null;
			}
			m_textureCache.Add(texturePath, value);
			return texture;
		}
		return value.LoadTexture();
	}

	private void ClearTextureCache()
	{
		foreach (TextureCacheItem value in m_textureCache.Values)
		{
			value.Dispose();
		}
		m_textureCache.Clear();
	}

	public void RefreshEyes()
	{
		SetEyes();
		m_BiologyData?.UpdateMatParamDict();
	}

	public bool TryGetEyeMatColorId(bool rightEye, int channel, out int colorId)
	{
		colorId = 0;
		CustomMaterialAvatarModel customMaterialAvatarModel = m_BiologyData?.customMaterialModel;
		if (customMaterialAvatarModel == null || !customMaterialAvatarModel.TryGetEyeAssetColor(rightEye ? 1 : 0, channel, out var color))
		{
			return false;
		}
		colorId = AvatarManager.ColorStringToInt(ColorUtility.ToHtmlStringRGB(color));
		return true;
	}

	private void SetEyes()
	{
		if (!(m_BiologyData == null) && AvatarData != null && AvatarData.PartInfoDict.TryGetValue(3, out var value))
		{
			SetEyes(value);
		}
	}

	private void SetEyes(PlayerModPartData modData)
	{
		string assetName = ((AvatarData.Sex == 1) ? "15_eyel_00" : "06_eyel_00");
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(AvatarData.GetClothId());
		int num = 0;
		if (data != null && data.eyeMatIds != null)
		{
			int num2 = AvatarData.Sex - 1;
			if (num2 >= 0 && num2 < data.eyeMatIds.Count)
			{
				List<int> list = data.eyeMatIds.get_Item(num2);
				if (list != null && list.Count > 0)
				{
					num = list.get_Item(0);
				}
			}
		}
		SetEyesColor(assetName, modData);
		if (num > 0)
		{
			AddCustomEyeParam(assetName, num);
		}
	}

	private void SetEyesColor(string assetName, PlayerModPartData modData)
	{
		m_BiologyData.AddEyeMatParamAssetWithOverrideColor(assetName, modData.GetColorIds());
	}

	public void AddCustomEyeParam(string assetName, int eyeMatId)
	{
		if (m_BiologyData == null || string.IsNullOrEmpty(assetName) || eyeMatId <= 0)
		{
			return;
		}
		TDWardrobeEyeMat data = TDBaseTable<TDWardrobeEyeMatTable, TDWardrobeEyeMat, int>.GetData(eyeMatId);
		if (!(data == null))
		{
			Texture texture = GetTexture(data, data.baseMapCfg);
			if (texture != null)
			{
				SetEyeMatKV(assetName, "_DiffuseMap", texture);
			}
			Texture texture2 = GetTexture(data, data.denierCfg);
			if (texture2 != null)
			{
				SetEyeMatKV(assetName, "_HighLightTex1", texture2);
			}
			if (data.color5 != "" && ColorUtility.TryParseHtmlString(data.color5, out var color))
			{
				SetEyeMatKV(assetName, "_ColorA", color);
			}
		}
	}

	private void SetPartColor(string oldColorName, string newColorName)
	{
		m_BiologyData.RemoveCustomMatParamAsset(oldColorName);
		m_BiologyData.AddCustomMatParamAsset(newColorName);
	}

	private void SetPart(string oldPartName, string newPartName, bool rebuildBone)
	{
		if (!string.IsNullOrEmpty(oldPartName))
		{
			m_BiologyData.RemovePart(oldPartName);
		}
		if (rebuildBone)
		{
			m_BiologyData.ClearAdditionBone();
		}
		if (!string.IsNullOrEmpty(newPartName))
		{
			m_BiologyData.AddPart(newPartName);
		}
	}

	public void RefreshHeight(Transform transform, float newHeight)
	{
		transform.localScale = new Vector3(newHeight / 100f, newHeight / 100f, newHeight / 100f);
	}

	private string GetWardrobeName(int avatarId)
	{
		TDWardrobe data = TDBaseTable<TDWardrobeTable, TDWardrobe, int>.GetData(avatarId);
		if (data == null)
		{
			return string.Empty;
		}
		return data.name;
	}

	private string GetDefaultPartName(EPlayerModType modType)
	{
		return GetDefaultPartName(modType.ToString());
	}

	private string GetDefaultPartName(EPlayerModStaticType modType)
	{
		return GetDefaultPartName(modType.ToString());
	}

	private string GetDefaultPartName(string modType)
	{
		if (m_defaultPartConfig == null && m_BiologyData != null)
		{
			string prefabName = m_BiologyData.gameObject.name;
			string text = AvatarData?.GetModelPath(heroId);
			if (!string.IsNullOrEmpty(text))
			{
				int num = text.LastIndexOf('/') + 1;
				prefabName = text.Substring(num, text.Length - num - ".prefab".Length);
			}
			m_defaultPartConfig = DefaultPartConfig.Load(prefabName);
		}
		return m_defaultPartConfig?.GetPartName(modType.ToLower()) ?? string.Empty;
	}

	public void RefreshModAnimatorController(AnimatorControllerType animType = AnimatorControllerType.World)
	{
		if (!m_dontCreateAnimator && !(m_Animator == null) && AvatarData != null && m_AvatarAnimTypes.TryGetValue(animType, out var value))
		{
			ClearAnim();
			m_AnimType = animType;
			BuildAnimatorController(value, animType, bindToAnimator: true);
		}
	}

	public void LoadModAnimatorController(AvatarData avatarData, AnimatorControllerType animType = AnimatorControllerType.World)
	{
		if (m_AvatarAnimTypes.TryGetValue(animType, out var value))
		{
			ClearAnim();
			AvatarData = avatarData;
			m_AnimType = animType;
			BuildAnimatorController(value, animType, bindToAnimator: false);
		}
	}

	private void BuildAnimatorController(string module, AnimatorControllerType animType, bool bindToAnimator)
	{
		int num = 0;
		if (AvatarData.ClothesDict.TryGetValue(1, out var value) && value.Count > 0)
		{
			num = value.get_Item(0);
		}
		GetPlayerAnimPath(num, AvatarData.Sex, out var pathAble, out var pathAnim);
		pathAnim = pathAnim.Replace("{module}", module);
		pathAble = pathAble.Replace("{module}", module);
		if (num != AvatarData.Default_Cloth_ID)
		{
			m_AnimatorControllerOperation = AssetManager.Instance.LoadAssetSync<AnimatorController>(pathAble, EAssetOperationModule.Unit);
			m_controller = m_AnimatorControllerOperation.GetAsset<AnimatorController>();
			m_isControllerCopy = false;
			if (bindToAnimator)
			{
				animCtrlId = AnimatorControllerManager.GetAvatarAnimatorControllerId();
				if (animType == AnimatorControllerType.World)
				{
					AnimatorControllerManager.AddAvatarAnimatorController(animCtrlId, m_controller, StateModeTypeMask.Hero3C);
				}
				else if (m_loadStateNames == null)
				{
					MJLog.LogError("SetAvatarUIPreviewWithLoadStateNames loadStateNames 不能为空");
					AnimatorControllerManager.AddAvatarAnimatorController(animCtrlId, m_controller, StateModeTypeMask.Hero3C | StateModeTypeMask.Kibo3CGround, 0, isUseLoadTaskPool: false);
				}
				else
				{
					AnimatorControllerManager.AddAvatarAnimatorController(animCtrlId, m_controller, m_loadStateNames, isUseLoadTaskPool: false);
				}
				m_Animator.SetControllerHash(animCtrlId);
				m_Animator.defaultAnimatorController = m_controller;
			}
			return;
		}
		m_AniClipTemplateOperation = AssetManager.Instance.LoadAssetSync<AniClipTemplate>(pathAnim, EAssetOperationModule.Unit);
		m_AnimatorControllerOperation = AssetManager.Instance.LoadAssetSync<AnimatorController>(pathAble, EAssetOperationModule.Unit);
		AniClipTemplate asset = m_AniClipTemplateOperation.GetAsset<AniClipTemplate>();
		m_controller = AnimatorControllerUtility.CopyController(m_AnimatorControllerOperation.GetAsset<AnimatorController>());
		m_isControllerCopy = true;
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		if (num == AvatarData.Default_Cloth_ID)
		{
			foreach (KeyValuePair<EPlayerModType, string> item in MyPlayerDefine.AnimLayerType)
			{
				if (AvatarData.PartInfoDict.TryGetValue((int)item.Key, out var value2))
				{
					if (item.Key == EPlayerModType.Cloth && AvatarData.PartInfoDict.TryGetValue(14, out var value3))
					{
						value2 = value3;
					}
					list.Add(GetWardrobeName(value2.id));
					list2.Add(item.Value);
				}
			}
		}
		if (!(asset == null))
		{
			if (bindToAnimator)
			{
				ApplyAndBindController(asset, animType, list, list2);
			}
			else
			{
				PreloadController(asset, animType, list, list2);
			}
		}
	}

	private void PreloadController(AniClipTemplate aniClipTemplate, AnimatorControllerType animType, List<string> partNames, List<string> layerNames)
	{
		if (animType == AnimatorControllerType.World)
		{
			aniClipTemplate.ConvertAnimatorControllerReferenceClip(m_controller, partNames, layerNames, m_clipHandles);
		}
		else
		{
			aniClipTemplate.ConvertAnimatorController(m_controller, partNames, layerNames, m_clipHandles);
		}
	}

	private void ApplyAndBindController(AniClipTemplate aniClipTemplate, AnimatorControllerType animType, List<string> partNames, List<string> layerNames)
	{
		animCtrlId = AnimatorControllerManager.GetAvatarAnimatorControllerId();
		aniClipTemplate.ConvertAnimatorControllerReferenceClip(m_controller, partNames, layerNames, m_clipHandles);
		if (animType == AnimatorControllerType.World)
		{
			AnimatorControllerManager.AddAvatarAnimatorController(animCtrlId, m_controller, StateModeTypeMask.Hero3C);
		}
		else if (m_loadStateNames == null)
		{
			MJLog.LogError("SetAvatarUIPreviewWithLoadStateNames loadStateNames 不能为空");
			AnimatorControllerManager.AddAvatarAnimatorController(animCtrlId, m_controller, StateModeTypeMask.Hero3C | StateModeTypeMask.Kibo3CGround, 0, isUseLoadTaskPool: false);
		}
		else
		{
			AnimatorControllerManager.AddAvatarAnimatorController(animCtrlId, m_controller, m_loadStateNames, isUseLoadTaskPool: false);
		}
		m_Animator.SetControllerHash(animCtrlId);
		m_Animator.defaultAnimatorController = m_controller;
	}

	private void GetPlayerAnimPath(int clothId, int sex, out string pathAble, out string pathAnim)
	{
		string animatorPath = AvatarData.GetAnimatorPath(heroId);
		if (!string.IsNullOrEmpty(animatorPath))
		{
			string text = ((clothId == AvatarData.Default_Cloth_ID) ? "Config/PlayableConfig/Player/{module}/" : "Config/PlayableConfig/{module}/");
			pathAble = text + animatorPath + ".asset";
			pathAnim = "Character/Animator/{module}/" + animatorPath + ".asset";
			return;
		}
		if (clothId != 0)
		{
			MJLog.LogError("获取ast路径失败 {0} {1} {2}", heroId, clothId, sex);
		}
		if (sex == 1)
		{
			TDGame data = TDGameTable.GetData("AVATAR_PLAYABLE_PATH_MALE");
			TDGame data2 = TDGameTable.GetData("AVATAR_ANIM_TEMPLATE_PATH_MALE");
			pathAble = TDGameExtend.stringVal(data);
			pathAnim = TDGameExtend.stringVal(data2);
		}
		else
		{
			TDGame data3 = TDGameTable.GetData("AVATAR_PLAYABLE_PATH_FEMALE");
			TDGame data4 = TDGameTable.GetData("AVATAR_ANIM_TEMPLATE_PATH_FEMALE");
			pathAble = TDGameExtend.stringVal(data3);
			pathAnim = TDGameExtend.stringVal(data4);
		}
	}

	public int GetWardrobeId(EPlayerModType modType)
	{
		if (AvatarData != null)
		{
			return AvatarData.GetWardrobeId(modType);
		}
		return -1;
	}

	public void SetWardrobeId(EPlayerModType modType, int colorFormulaId)
	{
		if (AvatarData == null)
		{
			return;
		}
		AvatarData.PartInfoDict.TryGetValue((int)modType, out var value);
		switch (modType)
		{
		case EPlayerModType.Skin:
		{
			int oldColorFormulaId = AvatarData.Complexion;
			if (TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(AvatarData.Complexion) == null)
			{
				oldColorFormulaId = TDColorFormulaTable.GetDefaultColorFormulaId((int)modType, AvatarData.Sex);
			}
			SetColorFormula(oldColorFormulaId, -1);
			break;
		}
		case EPlayerModType.Cloth:
		{
			if (AvatarData.PartInfoDict.TryGetValue(14, out var value2))
			{
				value = value2;
			}
			break;
		}
		case EPlayerModType.TryOn:
			if (value == null)
			{
				AvatarData.PartInfoDict.TryGetValue(1, out value);
			}
			break;
		}
		if (modType == EPlayerModType.Eye)
		{
			int partPresetId = AvatarData.GetPartPresetId((int)modType);
			int partPresetId2 = AvatarData.GetPartPresetId((int)modType, 2);
			SetColorFormula(partPresetId, -1, 1);
			SetColorFormula(partPresetId2, -1, 2);
		}
		if (value != null)
		{
			if (value.GetColorFormulaIds().Count > 0)
			{
				SetColorFormula((int)value.GetColorFormulaIds().get_Item(0), -1);
			}
			SetPart(GetWardrobeName(value.id), null, rebuildBone: false);
		}
		AvatarData.SetColorFormulaId(modType, colorFormulaId);
		int wardrobeId = TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(colorFormulaId).wardrobeId;
		if (modType == EPlayerModType.Skin)
		{
			SetColorFormula(-1, colorFormulaId);
			m_BiologyData.UpdateMatParamDict();
		}
		else
		{
			if (modType == EPlayerModType.TryOn && wardrobeId <= 0)
			{
				modType = EPlayerModType.Cloth;
				wardrobeId = GetWardrobeId(modType);
			}
			if (wardrobeId < 0)
			{
				return;
			}
			SetPart(null, GetWardrobeName(wardrobeId), rebuildBone: false);
			if (modType == EPlayerModType.Eye)
			{
				int partPresetId3 = AvatarData.GetPartPresetId((int)modType);
				int partPresetId4 = AvatarData.GetPartPresetId((int)modType, 2);
				SetColorFormula(-1, partPresetId3, 1);
				SetColorFormula(-1, partPresetId4, 2);
			}
			else
			{
				int partPresetId5 = AvatarData.GetPartPresetId((int)modType);
				SetColorFormula(-1, partPresetId5);
				if (modType == EPlayerModType.Ear)
				{
					m_BiologyData.UpdateMatParamDict();
				}
			}
		}
		if (modType == EPlayerModType.Hair || modType == EPlayerModType.Cloth || modType == EPlayerModType.TryOn)
		{
			RefreshModAnimatorController(m_AnimType);
		}
		CheckHeadAvatar();
	}

	public void CheckHeadAvatar()
	{
		bool flag = false;
		if (AvatarData.ClothesDict.TryGetValue(2, out var value))
		{
			foreach (int item in value)
			{
				TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(item);
				if (data != null)
				{
					flag = flag || data.hideHead;
				}
			}
		}
		if (flag)
		{
			List<AvatarPart> list = new List<AvatarPart>();
			m_BiologyData.GetAvatarPartsByType(list, PartAsset.PartType.face | PartAsset.PartType.hair | PartAsset.PartType.ear);
			{
				foreach (AvatarPart item2 in list)
				{
					item2.ApplyEnable(enable: false, ERenderLayer.AvatarController);
				}
				return;
			}
		}
		RestoreHeadAvatar();
	}

	public void RestoreHeadAvatar()
	{
		List<AvatarPart> list = new List<AvatarPart>();
		m_BiologyData.GetAvatarPartsByType(list, PartAsset.PartType.face | PartAsset.PartType.hair | PartAsset.PartType.ear);
		foreach (AvatarPart item in list)
		{
			item.ApplyEnable(enable: true, ERenderLayer.AvatarController);
		}
	}

	public void SetWardrobeColor(EPlayerModType modType, int regionIdx, int color, string assetName)
	{
		AvatarData.SetColorId(modType, color, regionIdx);
	}

	public bool IsTryOn()
	{
		return AvatarData?.PartInfoDict.ContainsKey(14) ?? false;
	}

	public void RemoveTryOn()
	{
		SetWardrobeId(EPlayerModType.TryOn, -1);
	}

	private void RefreshWeapon(int weaponId, bool add)
	{
		WeaponAdditionTransmitArgs weaponAdditionTransmitArgs = ClassManager.Get<WeaponAdditionTransmitArgs>();
		weaponAdditionTransmitArgs.weaponId = weaponId;
		weaponAdditionTransmitArgs.add = add;
		EntityManager.ControllingEntity?.entity.Transmit(ETransmitType.AddWeapon, weaponAdditionTransmitArgs);
		weaponAdditionTransmitArgs.Free();
	}

	private List<float> TryGePointOffset(string posOffsetCfg)
	{
		if (!string.IsNullOrEmpty(posOffsetCfg))
		{
			List<List<float>> list = new List<List<float>>();
			string[] array = posOffsetCfg.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('#');
				List<float> list2 = new List<float>();
				for (int j = 0; j < array2.Length; j++)
				{
					list2.Add(float.Parse(array2[j]));
				}
				list.Add(list2);
			}
			if (list != null && list.Count > 0)
			{
				return list.Find((List<float> offset) =>
				{
					if (offset.Count <= 0)
					{
						return false;
					}
					foreach (List<int> value in AvatarData.ClothesDict.Values)
					{
						if (value.Contains((int)offset.get_Item(0)))
						{
							return true;
						}
					}
					return false;
				});
			}
		}
		return null;
	}

	public void RefreshClothes()
	{
		if (m_BiologyData == null || AvatarData == null)
		{
			return;
		}
		m_BiologyData.isSync = true;
		m_BiologyData.Init();
		m_BiologyData.InitClothesCtrl();
		ClearClothes();
		foreach (KeyValuePair<int, List<int>> item in AvatarData.ClothesDict)
		{
			ClothesControl.EClothesRegion key = (ClothesControl.EClothesRegion)item.Key;
			List<int> value = item.Value;
			for (int i = 0; i < value.Count; i++)
			{
				int num = value.get_Item(i);
				TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(num);
				ClothesData clothesData = ClassManager.Get<ClothesData>();
				if (data == null)
				{
					ClassManager.Free(clothesData);
					continue;
				}
				switch (key)
				{
				case ClothesControl.EClothesRegion.Cloth:
					SetCloth();
					ClassManager.Free(clothesData);
					continue;
				case ClothesControl.EClothesRegion.Weapon:
					ClassManager.Free(clothesData);
					continue;
				}
				clothesData.prefabPath = AvatarData.GetPartPath(key, num);
				if (string.IsNullOrEmpty(clothesData.prefabPath))
				{
					MJLog.LogError("Clothes prefab path empty clothid:{0} ", data.id);
					ClassManager.Free(clothesData);
					continue;
				}
				clothesData.regionName = key;
				clothesData.regionPath = data.point;
				string posOffsetCfg = ((AvatarData.Sex == 1) ? data.pointPosOffSetM : data.pointPosOffSetF);
				string posOffsetCfg2 = ((AvatarData.Sex == 1) ? data.pointrotationOffSetM : data.pointrotationOffSetF);
				string posOffsetCfg3 = ((AvatarData.Sex == 1) ? data.pointScaleM : data.pointScaleF);
				List<float> list = TryGePointOffset(posOffsetCfg);
				List<float> list2 = TryGePointOffset(posOffsetCfg2);
				List<float> list3 = TryGePointOffset(posOffsetCfg3);
				clothesData.scale = Vector3.one;
				clothesData.posOffset = Vector3.zero;
				clothesData.rotOffset = Vector3.zero;
				if (list != null && list.Count > 3)
				{
					clothesData.posOffset = new Vector3(list.get_Item(1), list.get_Item(2), list.get_Item(3));
				}
				if (list2 != null && list2.Count > 3)
				{
					clothesData.rotOffset = new Vector3(list2.get_Item(1), list2.get_Item(2), list2.get_Item(3));
				}
				if (list3 != null && list3.Count > 1)
				{
					clothesData.scale = Vector3.one * (list3.get_Item(1) / 100f);
				}
				m_BiologyData.decorateControlModel.AddClothes(clothesData);
			}
		}
	}

	public void SetClothes(int clothId)
	{
		AvatarData.SetClothesId(clothId);
		RefreshClothes();
	}

	public void SetClothColorFormula(int clothId, int colorId)
	{
		AvatarData.SetClothColorFormulaId(clothId, colorId);
		AvatarData.ResetClothColorDic(clothId);
		RefreshClothes();
	}

	public void SetClothAllChannelColors(int clothId, List<string> hexColors)
	{
		if (hexColors != null && hexColors.Count != 0)
		{
			AvatarData.ResetClothColorDic(clothId);
			List<int> list = hexColors.Select((string str) => AvatarManager.ColorStringToInt(str)).ToList();
			for (int num = 0; num < list.Count; num++)
			{
				AvatarData.SetClothColor(clothId, num, list.get_Item(num));
			}
			RefreshClothes();
		}
	}

	public void SetSilkValue(int clothId, int stockingId, int silkValue)
	{
		AvatarData.SetSilkValue(clothId, stockingId, silkValue);
		RefreshClothes();
	}

	public void RemoveClothes(int clothId)
	{
		AvatarData.RemoveClothesId(clothId);
		OnClothesRemove(clothId);
		RefreshClothes();
	}

	private void OnClothesRemove(int clothId)
	{
		RefreshWeapon(106015, add: false);
	}

	public void ResetDefualt()
	{
		if (AvatarData == null)
		{
			AvatarData = new AvatarData();
		}
		ClearClothes();
		AvatarData.SetDefaultAvatarData(AvatarData.Sex);
		RefreshModel();
		RefreshModAnimatorController(m_AnimType);
	}

	public void Clear()
	{
		if (m_BiologyData != null)
		{
			ClearParts();
			ClearClothes();
		}
		if (m_Animator != null)
		{
			ClearAnim();
		}
		ClearTextureCache();
		AvatarData = null;
		m_defaultPartConfig = null;
		m_dontCreateAnimator = false;
	}

	private void ClearParts()
	{
		m_BiologyData.ClearAllPart();
		m_BiologyData.ClearCustomMatParamAsset();
		m_BiologyData.ClearEyeMatParamAsset();
		m_BiologyData.UpdateMatParamDict();
	}

	private void ClearClothes()
	{
		m_BiologyData.decorateControlModel.ClearAllClothes();
	}

	private void ClearAnim()
	{
		if (m_AniClipTemplateOperation.IsValid)
		{
			m_AniClipTemplateOperation.Dispose();
		}
		if (animCtrlId != -1)
		{
			AnimatorControllerManager.RemoveAvatarAnimatorController(animCtrlId);
			animCtrlId = -1L;
		}
		if (m_controller != null && m_isControllerCopy)
		{
			UnityEngine.Object.Destroy(m_controller);
		}
		if (m_AnimatorControllerOperation.IsValid)
		{
			m_AnimatorControllerOperation.Dispose();
			if (m_Animator != null && m_Animator.blackBoard != null)
			{
				m_Animator.defaultAnimatorController = null;
			}
		}
		if (m_clipHandles == null)
		{
			return;
		}
		int count = m_clipHandles.Count;
		for (int i = 0; i < count; i++)
		{
			if (m_clipHandles.get_Item(i).IsValid)
			{
				m_clipHandles.get_Item(i).Dispose();
			}
		}
		m_clipHandles.Clear();
	}

	public void SetWholeAvatarEnable(bool enable)
	{
		if (m_BiologyData == null)
		{
			return;
		}
		RenderBevAgent renderBevAgent = m_BiologyData.modelControl?.renderBev;
		if (renderBevAgent != null)
		{
			if (enable)
			{
				renderBevAgent.CancelEnable(ERenderLayer.Timeline);
			}
			else
			{
				renderBevAgent.ApplyEnable(val: false, ERenderLayer.Timeline);
			}
		}
	}
}
