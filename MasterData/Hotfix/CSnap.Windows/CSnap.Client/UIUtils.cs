#define LOG_PUBLISH
#define LOG_WARNING
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Setting;
using CustomGamePlay;
using DG.Tweening;
using Entitas;
using Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using cfg;
using cfg.GamePlay;
using cfg.client;
using cfg.common;
using com.csnap.framework.asset;

namespace CSnap.Client;

public static class UIUtils
{
	private enum LoadingStatus
	{
		Normal,
		Canceled
	}

	private class LoadRequest
	{
		public LoadingStatus Status { get; set; }

		public void Reset()
		{
			Status = LoadingStatus.Normal;
		}
	}

	private static class LoadRequestPool
	{
		private static readonly Stack<LoadRequest> s_Pool = new Stack<LoadRequest>(128);

		private static int _usingCounter = 0;

		public static LoadRequest Get()
		{
			_usingCounter++;
			if (s_Pool.Count > 0)
			{
				return s_Pool.Pop();
			}
			return new LoadRequest();
		}

		public static void Release(LoadRequest request)
		{
			if (request != null)
			{
				_usingCounter--;
				request.Reset();
				s_Pool.Push(request);
			}
		}

		public static void Clear()
		{
			s_Pool.Clear();
		}
	}

	public enum Language
	{
		ZhCn,
		En,
		Ru,
		Thai,
		Indonesian
	}

	public struct LobbyVoiceData
	{
		public VoiceConfig tbVoice;

		public Vector2Int weightRange;
	}

	public enum TreasureChestTag
	{
		None,
		Little,
		Lots,
		Huge
	}

	private static bool asyncLoadDebug = false;

	private static Action<IUserAsset, object> _AfterLoadSprite = AfterLoadSprite;

	private static Action<IUserAsset, object> _AfterLoadTexture = AfterLoadTexture;

	private static Action<IUserAsset, object> _AfterLoadSpriteForRenderer = AfterLoadSpriteForRenderer;

	private static readonly Dictionary<object, LoadRequest> SLoadingTasks = new Dictionary<object, LoadRequest>();

	private static StringBuilder s_sb = new StringBuilder();

	public const string KCOLOR_GROUP_SELF = "b5ff47";

	public const string KCOLOR_GROUP_BLUE = "00ffd9";

	public const string KCOLOR_GROUP_RED = "ff6f6f";

	public const string KCOLOR_AVATAR_BLUE = "75d4ff";

	public const string KCOLOR_AVATAR_SELF = "b5ff47";

	public const string KCOLOR_AVATAR_RED = "ff7c7c";

	public const string KCOLOR_BATTLERECORD_NAME_SELF = "92ffff";

	public const string KCOLOR_BATTLERECORD_NAME_OTHER = "DBDBDB";

	public const string KCOLOR_LOBBYDIFFICULT_EASY = "d9d9d9";

	public const string KCOLOR_LOBBYDIFFICULT_NORMAL = "00ffd8";

	public const string KCOLOR_LOBBYDIFFICULT_HARD = "ff5422";

	public const string CommonItemAtlasPath = "Assets/GameRes/UI/Common/Atlas/Com/item/";

	public const string BattleStoreBDAtlasPath = "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/";

	public const string CommonBtnAtlasPath = "Assets/GameRes/UI/Common/Atlas/home/";

	public const string CommonAboutBDAtlasPath = "Assets/GameRes/UI/Common/Atlas/BD/";

	public const string CommonBDAtlasPath = "Assets/GameRes/UI/Common/Atlas/iconBD/";

	public const string MailIconPath = "Assets/GameRes/UI/Lobby/Atlas/Mail/";

	public const string BattleUIAtlasPath = "Assets/GameRes/UI/Battle/Atlas/controllerUI/";

	public const string KRESOURCES_COMMON_ITEM = "ResourcesCommonItem";

	public const string KRETURN_BUTTON_COMMON_ITEM = "ReturnButtonCommonItem";

	public static int s_LayerDefault = LayerMask.NameToLayer("Default");

	public static int s_LayerPawn = LayerMask.NameToLayer("GamePlay/Layer_Pawn");

	public const string KROLE_TRAIN_AUDIO_EVENT = "play_ots14_hello_jp";

	public const string KROLE_UPGRADE_AUDIO_EVENT = "play_ui_character_upgrade";

	public const int K_TROOP_CAPTAIN_INDEX = 0;

	public const int K_UI_PLAYER_COLOR_MAX_NUM = 5;

	public const int K_UI_SKINTYPE_ROLE = 0;

	public const int K_UI_SKINTYPE_WEAPON = 1;

	public const int K_UI_SKINTYPE_MELEE_WEAPON = 2;

	public const int K_UI_SKINTYPE_DECORATION = 3;

	public const int K_UI_SKINTYPE_TRAILINGEFFECT = 4;

	public const int K_UI_SKINENTRY_NORMAL = 0;

	public const int K_UI_SKINENTRY_SKIP = 1;

	public const uint K_UI_ARAM_GROUP_BLUE = 1u;

	public const uint K_UI_ARAM_GROUP_RED = 2u;

	public const int KTIPS_STATE_ENTER = 0;

	public const int KTIPS_STATE_DURATION = 1;

	public const int KTIPS_STATE_EXIT = 2;

	public const int KTIPS_STATE_FINISH = 3;

	public const float K_UI_SKILLFORBIDDEN_ALPHA = 0.15f;

	public static string[] s_ARY_UI_PLAYER_COLOR = new string[5] { "#5edabb", "#5cc8fc", "#7a5cfc", "#d9bb2e", "#fc915c" };

	public static string[] s_ROLE_HEAD_BG_COLOR = new string[4] { "fffa99", "99976b", "9db0b2", "364a4c" };

	private static Tween _pathTween;

	private static Tween _rotateTween;

	private static Tween _fovTween;

	public const int KATTRIBUTE_MAXHP = 4;

	public const int KATTRIBUTE_MAXARMOR = 6;

	public const int KATTRIBUTE_WEAPON_BASEDAMAGE = 9004;

	public const int Weapon_ClipAmmoCount = 1005;

	public const int Weapon_ArmorDamage = 1017;

	public const int Weapon_WeaknessDamage = 1018;

	public const int Weapon_ReloadSpeed = 1009;

	public const string ValueChangedSign = " *";

	private const string DefaultLocalCurrencySymbol = "$";

	private static readonly Regex EmojiRegex = new Regex("\\p{So}|\\p{Cs}", RegexOptions.Compiled);

	private const string MaterialGIFPath = "Assets/GameRes/UI/Common/Materials/mat_gif_2.mat";

	private const string MaterialStaticGIFPath = "Assets/GameRes/UI/Common/Materials/mat_gifStatic_2.mat";

	private static Material _gifMaterial;

	private static Material _staticGifMaterial;

	public static Color32 Color_525251 => new Color32(82, 82, 81, byte.MaxValue);

	public static Color32 Color_484848 => new Color32(72, 72, 72, byte.MaxValue);

	public static Color32 Color_7f7f7f => new Color32(127, 127, 127, byte.MaxValue);

	public static Color32 Color_b0b0b0 => new Color32(176, 176, 176, byte.MaxValue);

	public static Color32 Color_fd643b => new Color32(253, 100, 59, byte.MaxValue);

	public static Color32 Color_f4feff => new Color32(244, 254, byte.MaxValue, byte.MaxValue);

	public static Color32 Color_f85023 => new Color32(248, 80, 35, byte.MaxValue);

	public static Color32 Color_f4534d => new Color32(244, 83, 77, byte.MaxValue);

	public static Color32 Color_c2d6d8 => new Color32(194, 214, 216, 179);

	public static Color32 Color_QualityGold => new Color32(byte.MaxValue, 108, 0, byte.MaxValue);

	public static Color32 Color_e3db75_Bg => new Color32(227, 216, 62, byte.MaxValue);

	public static Color32 Color_QualityPurple => new Color32(138, 0, byte.MaxValue, byte.MaxValue);

	public static Color32 Color_bc9efa_Bg => new Color32(188, 158, 250, byte.MaxValue);

	public static Color32 Color_QualityBlue => new Color32(0, 146, byte.MaxValue, byte.MaxValue);

	public static Color32 Color_97c2e3_Bg => new Color32(151, 194, 227, byte.MaxValue);

	public static Color32 Color_QualityGreen => new Color32(100, 218, 54, byte.MaxValue);

	public static Color32 Color_QualityWhite => new Color32(120, 120, 120, byte.MaxValue);

	public static Color32 Color_fc8104 => new Color32(252, 129, 4, byte.MaxValue);

	public static Color32 Color_987ae4 => new Color32(152, 122, 228, byte.MaxValue);

	public static Color32 Color_25bafb => new Color32(37, 186, 251, byte.MaxValue);

	public static Color32 Color_abc842 => new Color32(171, 200, 66, byte.MaxValue);

	public static Color32 Color_ffb700 => new Color32(byte.MaxValue, 183, 0, byte.MaxValue);

	public static Color32 Color_c96ff6 => new Color32(201, 111, 246, byte.MaxValue);

	public static Color32 Color_7298cf => new Color32(114, 152, 207, byte.MaxValue);

	public static Color32 Color_7db084 => new Color32(125, 176, 132, byte.MaxValue);

	public static Color32 Color_00ffd9 => new Color32(0, byte.MaxValue, 217, byte.MaxValue);

	public static Color32 Color_fbda9b => new Color32(251, 218, 155, byte.MaxValue);

	public static Color32 Color_ee5555 => new Color32(238, 85, 85, 204);

	public static Color32 Color_b5ff47 => new Color32(181, byte.MaxValue, 71, byte.MaxValue);

	public static Color32 Color_ff6f6f => new Color32(byte.MaxValue, 111, 111, byte.MaxValue);

	public static Color32 Color_b6b5b5 => new Color32(182, 181, 181, byte.MaxValue);

	public static Color32 Color_c1c1c1 => new Color32(193, 193, 193, byte.MaxValue);

	public static Color32 Color_ff423a => new Color32(byte.MaxValue, 66, 58, byte.MaxValue);

	public static float TroopDragStartThreshold => PbConfigManager.GetTables().TbGameConst.Get(10012).FloatData;

	public static float TroopDragThreshold => PbConfigManager.GetTables().TbGameConst.Get(10013).FloatData;

	public static Material GifMaterial
	{
		get
		{
			if (_gifMaterial == null)
			{
				Material material = (GameStateAdapter.IsLoadingBattleOrInBattleGame ? AssetFacade4Battle.LoadAsset<Material>("Assets/GameRes/UI/Common/Materials/mat_gif_2.mat") : AssetFacade4Lobby.LoadAsset<Material>("Assets/GameRes/UI/Common/Materials/mat_gif_2.mat"));
				if (material != null)
				{
					_gifMaterial = UnityEngine.Object.Instantiate(material);
				}
			}
			return _gifMaterial;
		}
	}

	public static Material StaticGifMaterial
	{
		get
		{
			if (_staticGifMaterial == null)
			{
				Material material = (GameStateAdapter.IsLoadingBattleOrInBattleGame ? AssetFacade4Battle.LoadAsset<Material>("Assets/GameRes/UI/Common/Materials/mat_gifStatic_2.mat") : AssetFacade4Lobby.LoadAsset<Material>("Assets/GameRes/UI/Common/Materials/mat_gifStatic_2.mat"));
				if (material != null)
				{
					_staticGifMaterial = UnityEngine.Object.Instantiate(material);
				}
			}
			return _staticGifMaterial;
		}
	}

	public static void OnShutDown()
	{
		foreach (LoadRequest value in SLoadingTasks.Values)
		{
			value.Status = LoadingStatus.Canceled;
		}
		SLoadingTasks.Clear();
		LoadRequestPool.Clear();
	}

	private static LoadRequest RegisterLoadRequest(object targetUIComponent)
	{
		LoadRequest loadRequest = LoadRequestPool.Get();
		if (SLoadingTasks.TryGetValue(targetUIComponent, out var value))
		{
			value.Status = LoadingStatus.Canceled;
			SLoadingTasks.set_Item(targetUIComponent, loadRequest);
		}
		else
		{
			SLoadingTasks.Add(targetUIComponent, loadRequest);
		}
		return loadRequest;
	}

	public static void SetImageAsync(int cfgId, Image image, bool small = false, bool setNativeSize = false)
	{
		if (image == null)
		{
			return;
		}
		Icon icon = PbConfigManager.GetTables().TBIcon.Get(cfgId);
		if (icon == null)
		{
			if (cfgId > 0)
			{
				CSnapLogInstance.ErrorAdditional($"[UIUtils][Async]图片id在Icon表中不存在，IconId:{cfgId}");
			}
			image.sprite = null;
			return;
		}
		string text = (small ? icon.IconPath : icon.SpritePath);
		if (small && string.IsNullOrEmpty(text))
		{
			text = icon.SpritePath;
			CSnapLogInstance.WarningAdditional($"[UIUtils][Async]SetImage Failed ! No small icon, cfgId:{cfgId}");
		}
		if (string.IsNullOrEmpty(text))
		{
			CSnapLogInstance.WarningAdditional($"[UIUtils][Async]图片id在Icon表中path为空，IconId:{cfgId}");
			image.sprite = null;
		}
		else
		{
			LoadRequest item = RegisterLoadRequest(image);
			AssetFacadeAdapter.AsyncLoadSprite(text, _AfterLoadSprite, (image, item, setNativeSize));
		}
	}

	public static void SetImageAsync(int cfgId, RawImage image, bool setNativeSize = false)
	{
		if (image == null)
		{
			return;
		}
		Icon icon = PbConfigManager.GetTables().TBIcon.Get(cfgId);
		if (icon == null)
		{
			if (cfgId > 0)
			{
				CSnapLogInstance.Error($"[UIUtils][Async]图片id在Icon表中不存在，IconId:{cfgId}");
			}
			image.texture = null;
			return;
		}
		string texturePath = icon.TexturePath;
		if (string.IsNullOrEmpty(texturePath))
		{
			CSnapLogInstance.Warning($"[UIUtils][Async]图片id在Icon表中path为空，IconId:{cfgId}");
			image.texture = null;
		}
		else
		{
			LoadRequest item = RegisterLoadRequest(image);
			AssetFacadeAdapter.AsyncLoadTexture(texturePath, _AfterLoadTexture, (image, item, setNativeSize));
		}
	}

	public static void SetImageAsync(string path, Image image, bool setNativeSize = false)
	{
		if (!(image == null))
		{
			if (string.IsNullOrEmpty(path))
			{
				CSnapLogInstance.Warning($"[UIUtils][Async]为Image {image} 设置sp发生错误，path为空");
				image.sprite = null;
			}
			else
			{
				LoadRequest item = RegisterLoadRequest(image);
				AssetFacadeAdapter.AsyncLoadSprite(path, _AfterLoadSprite, (image, item, setNativeSize));
			}
		}
	}

	public static void SetImageAsync(string path, RawImage image, bool setNativeSize = false)
	{
		if (!(image == null))
		{
			if (string.IsNullOrEmpty(path))
			{
				CSnapLogInstance.Warning($"[UIUtils][Async]为rawImage {image} 设置tex发生错误，path为空");
				image.texture = null;
			}
			else
			{
				LoadRequest item = RegisterLoadRequest(image);
				AssetFacadeAdapter.AsyncLoadTexture(path, _AfterLoadTexture, (image, item, setNativeSize));
			}
		}
	}

	public static bool SetImageAsync(int cfgId, SpriteRenderer renderer)
	{
		if (renderer == null)
		{
			CSnapLogInstance.Warning("[UIUtils][Async]SetImageAsync called with a null SpriteRenderer.");
			return false;
		}
		Icon icon = PbConfigManager.GetTables().TBIcon.Get(cfgId);
		if (icon == null)
		{
			if (cfgId > 0)
			{
				CSnapLogInstance.ErrorAdditional($"[UIUtils][Async]图片id在Icon表中不存在，IconId:{cfgId}");
			}
			renderer.sprite = null;
			return false;
		}
		string spritePath = icon.SpritePath;
		if (string.IsNullOrEmpty(spritePath))
		{
			CSnapLogInstance.WarningAdditional($"[UIUtils][Async]图片id在Icon表中path为空，IconId:{cfgId}");
			renderer.sprite = null;
			return false;
		}
		if (SLoadingTasks.TryGetValue(renderer, out var value))
		{
			value.Status = LoadingStatus.Canceled;
		}
		LoadRequest loadRequest = LoadRequestPool.Get();
		SLoadingTasks.set_Item((object)renderer, loadRequest);
		AssetFacadeAdapter.AsyncLoadSprite(spritePath, _AfterLoadSpriteForRenderer, (renderer, loadRequest));
		return true;
	}

	private static void AfterLoadSprite(IUserAsset iUserAsset, object param)
	{
		if (!(param is ITuple { Length: 3 } tuple) || !(tuple.get_Item(0) is Image image) || !(tuple.get_Item(1) is LoadRequest loadRequest) || !(tuple.get_Item(2) is bool flag))
		{
			iUserAsset?.Release();
			CSnapLogInstance.Warning($"[UIUtils][Async]Image加载资源失败，回调参数错误:{param?.GetType()}");
			return;
		}
		try
		{
			LoadRequest value;
			if (image == null || loadRequest.Status == LoadingStatus.Canceled)
			{
				if (asyncLoadDebug)
				{
					iUserAsset?.GetAssetObject<Sprite>();
				}
				iUserAsset?.Release();
			}
			else if (SLoadingTasks.TryGetValue(image, out value) && value == loadRequest)
			{
				SLoadingTasks.Remove(image);
				if (iUserAsset != null && iUserAsset.Error == BundleAssetError.None)
				{
					Sprite assetObject = iUserAsset.GetAssetObject<Sprite>();
					if (assetObject != null)
					{
						image.sprite = assetObject;
						if (flag)
						{
							image.SetNativeSize();
						}
						if (!asyncLoadDebug)
						{
						}
					}
					else
					{
						CSnapLogInstance.Warning($"[UIUtils][Async]Sprite资源加载成功但对象为空, Error:{iUserAsset?.Error}");
						iUserAsset?.Release();
					}
				}
				else
				{
					CSnapLogInstance.Warning($"[UIUtils][Async]Image加载资源失败，请检查路径资源是否存在, Error:{iUserAsset?.Error}");
					iUserAsset?.Release();
				}
			}
			else
			{
				CSnapLogInstance.Warning($"[UIUtils][Async]当前RequestStatus状态:{loadRequest.Status}，但不是taskDict中当前的task，请检查逻辑");
			}
		}
		finally
		{
			LoadRequestPool.Release(loadRequest);
		}
	}

	private static void AfterLoadTexture(IUserAsset iUserAsset, object param)
	{
		if (!(param is ITuple { Length: 3 } tuple) || !(tuple.get_Item(0) is RawImage rawImage) || !(tuple.get_Item(1) is LoadRequest loadRequest) || !(tuple.get_Item(2) is bool flag))
		{
			iUserAsset?.Release();
			CSnapLogInstance.Warning($"[UIUtils][Async]RawImage加载资源失败，回调参数错误:{param?.GetType()}");
			return;
		}
		try
		{
			LoadRequest value;
			if (rawImage == null || loadRequest.Status == LoadingStatus.Canceled)
			{
				if (asyncLoadDebug)
				{
					iUserAsset?.GetAssetObject<Texture>();
				}
				iUserAsset?.Release();
			}
			else if (SLoadingTasks.TryGetValue(rawImage, out value) && value == loadRequest)
			{
				SLoadingTasks.Remove(rawImage);
				if (iUserAsset != null && iUserAsset.Error == BundleAssetError.None)
				{
					Texture assetObject = iUserAsset.GetAssetObject<Texture>();
					if (assetObject != null)
					{
						rawImage.texture = assetObject;
						if (flag)
						{
							rawImage.SetNativeSize();
						}
						if (!asyncLoadDebug)
						{
						}
					}
					else
					{
						CSnapLogInstance.Warning($"[UIUtils][Async]Texture资源加载成功但对象为空, Error:{iUserAsset?.Error}");
						iUserAsset?.Release();
					}
				}
				else
				{
					CSnapLogInstance.Warning($"[UIUtils][Async]Image加载资源失败，请检查路径资源是否存在, Error:{iUserAsset?.Error}");
					iUserAsset?.Release();
				}
			}
			else
			{
				CSnapLogInstance.Warning($"[UIUtils][Async]当前RequestStatus状态:{loadRequest.Status}，但不是taskDict中当前的task，请检查逻辑");
			}
		}
		finally
		{
			LoadRequestPool.Release(loadRequest);
		}
	}

	private static void AfterLoadSpriteForRenderer(IUserAsset iUserAsset, object param)
	{
		if (!(param is ITuple { Length: 2 } tuple) || !(tuple.get_Item(0) is SpriteRenderer spriteRenderer) || !(tuple.get_Item(1) is LoadRequest loadRequest))
		{
			iUserAsset?.Release();
			return;
		}
		try
		{
			LoadRequest value;
			if (spriteRenderer == null || loadRequest.Status == LoadingStatus.Canceled)
			{
				if (asyncLoadDebug)
				{
					iUserAsset?.GetAssetObject<Sprite>();
				}
				iUserAsset?.Release();
			}
			else if (SLoadingTasks.TryGetValue(spriteRenderer, out value) && value == loadRequest)
			{
				SLoadingTasks.Remove(spriteRenderer);
				if (iUserAsset != null && iUserAsset.Error == BundleAssetError.None)
				{
					Sprite assetObject = iUserAsset.GetAssetObject<Sprite>();
					if (assetObject != null)
					{
						spriteRenderer.sprite = assetObject;
						if (!asyncLoadDebug)
						{
						}
					}
				}
				else
				{
					iUserAsset?.Release();
					CSnapLogInstance.Warning($"[UIUtils][Async]SpriteRenderer加载资源失败, Error:{iUserAsset?.Error}");
				}
			}
			else
			{
				CSnapLogInstance.Warning($"[UIUtils][Async]当前RequestStatus状态:{loadRequest.Status}，但不是taskDict中当前的task，请检查逻辑");
			}
		}
		finally
		{
			LoadRequestPool.Release(loadRequest);
		}
	}

	public static int GetItemDefaultValue(SettingItemData settingItemData)
	{
		if (PlayerPrefs.GetInt(XGameSettingDefine.KXGame_SelectedCharacterForCustomSettings, 0) == 0)
		{
			return settingItemData.GetInitialValue(getDefault: true, 0);
		}
		return settingItemData.GetInitialValue(getDefault: false, 0);
	}

	public static void RefreshCachedSyncKeyDict()
	{
		foreach (SettingWindowSubPageData item in ModelSetting.AllConfigData.get_Item(0))
		{
			foreach (SettingItemData itemData in item.itemDataList)
			{
				if (!string.IsNullOrEmpty(itemData.SourcePlayerPrefsName))
				{
					switch (GameSettingManager.GetPrefsSettingScope(itemData.SourcePlayerPrefsName))
					{
					case GameSettingManager.ESettingScope.CommonOnly:
					case GameSettingManager.ESettingScope.RoleOnly:
						continue;
					}
					GameSettingManager.RefreshCachedSyncKeyList(itemData.SourcePlayerPrefsName);
				}
			}
		}
	}

	public static void ClearCachedSyncKeyList()
	{
		GameSettingManager._cachedNeedSyncKeyDict.Clear();
	}

	public static Dictionary<string, int> CollectAllOperationCustomSetting()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		List<int> list = new List<int>();
		list.Add(0);
		foreach (RoleBaseConfig data in PbConfigManager.GetTables().TbRoleBase.DataList)
		{
			list.Add(data.Id);
		}
		foreach (SettingWindowSubPageData item in ModelSetting.AllConfigData.get_Item(0))
		{
			foreach (SettingItemData itemData in item.itemDataList)
			{
				if (string.IsNullOrEmpty(itemData.SourcePlayerPrefsName))
				{
					continue;
				}
				GameSettingManager.ESettingScope prefsSettingScope = GameSettingManager.GetPrefsSettingScope(itemData.SourcePlayerPrefsName);
				for (int i = 0; i < list.Count; i++)
				{
					int num = list.get_Item(i);
					bool flag = num == 0;
					switch (prefsSettingScope)
					{
					case GameSettingManager.ESettingScope.RoleOnly:
						if (flag)
						{
							continue;
						}
						break;
					case GameSettingManager.ESettingScope.CommonOnly:
						if (!flag)
						{
							continue;
						}
						break;
					}
					string playerPrefsWithUserId = MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(itemData.SourcePlayerPrefsName, num);
					if (!dictionary.ContainsKey(playerPrefsWithUserId))
					{
						int value = PlayerPrefs.GetInt(playerPrefsWithUserId, MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(itemData.SourcePlayerPrefsName, getDefault: true, num));
						dictionary.Add(playerPrefsWithUserId, value);
					}
				}
			}
		}
		return dictionary;
	}

	public static Dictionary<string, int> CollectRoleOperationCustomSetting(int roleId)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (SettingWindowSubPageData item in ModelSetting.AllConfigData.get_Item(0))
		{
			foreach (SettingItemData itemData in item.itemDataList)
			{
				if (string.IsNullOrEmpty(itemData.SourcePlayerPrefsName))
				{
					continue;
				}
				GameSettingManager.ESettingScope prefsSettingScope = GameSettingManager.GetPrefsSettingScope(itemData.SourcePlayerPrefsName);
				bool flag = roleId == 0;
				switch (prefsSettingScope)
				{
				case GameSettingManager.ESettingScope.RoleOnly:
					if (flag)
					{
						continue;
					}
					break;
				case GameSettingManager.ESettingScope.CommonOnly:
					if (!flag)
					{
						continue;
					}
					break;
				}
				string playerPrefsWithUserId = MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(itemData.SourcePlayerPrefsName, roleId);
				if (!dictionary.ContainsKey(itemData.SourcePlayerPrefsName))
				{
					int value = PlayerPrefs.GetInt(playerPrefsWithUserId, MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(itemData.SourcePlayerPrefsName, getDefault: true, roleId));
					dictionary.Add(itemData.SourcePlayerPrefsName, value);
				}
			}
		}
		return dictionary;
	}

	public static void ApplyRoleOperationCustomSetting(Dictionary<string, int> collectedSettingDict)
	{
		foreach (KeyValuePair<string, int> item in collectedSettingDict)
		{
			PlayerPrefs.SetInt(item.Key, item.Value);
		}
	}

	public static void ApplyOperationCustomSettingToTargetRoles(List<int> targetRoleIdList, Dictionary<string, int> collectedSettingDict)
	{
		for (int i = 0; i < targetRoleIdList.Count; i++)
		{
			int value = targetRoleIdList.get_Item(i);
			foreach (KeyValuePair<string, int> item in collectedSettingDict)
			{
				PlayerPrefs.SetInt(GameSettingManager.RoleHasPrefsConfig(item.Key) ? MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(item.Key, value) : MonoSingleton<GameSettingManager>.Instance.GetPlayerPrefsWithUserId(item.Key, 0), item.Value);
			}
		}
	}

	public static void SetActive(GameObject go, bool flag)
	{
		if (!(go == null) && go.activeSelf != flag)
		{
			go.SetActive(flag);
		}
	}

	public static bool SetImage(int cfgId, Image image, bool small = false)
	{
		Icon icon = PbConfigManager.GetTables().TBIcon.Get(cfgId);
		if (icon == null)
		{
			if (cfgId > 0)
			{
				CSnapLogInstance.Error($"图片id在Icon表中不存在，IconId:{cfgId}");
			}
			return false;
		}
		string text;
		if (small)
		{
			text = icon.IconPath;
			if (string.IsNullOrEmpty(text))
			{
				text = icon.SpritePath;
				CSnapLogInstance.WarningAdditional($"SetImage Failed ! No small icon, cfgId:{cfgId}");
			}
		}
		else
		{
			text = icon.SpritePath;
		}
		if (string.IsNullOrEmpty(text))
		{
			CSnapLogInstance.WarningAdditional($"图片id在Icon表中path为空，IconId:{cfgId}");
			return false;
		}
		Sprite sprite = AssetFacadeAdapter.LoadSprite(text);
		bool flag = sprite != null;
		if (flag)
		{
			image.sprite = sprite;
			return flag;
		}
		CSnapLogInstance.WarningAdditional("Image加载资源失败，请检查路径资源是否存在, ResPath:" + text);
		return flag;
	}

	public static bool SetImage(int cfgId, SpriteRenderer image)
	{
		Icon icon = PbConfigManager.GetTables().TBIcon.Get(cfgId);
		if (icon == null)
		{
			CSnapLogInstance.WarningAdditional($"图片id在Icon表中不存在，IconId:{cfgId}");
			return false;
		}
		if (string.IsNullOrEmpty(icon.SpritePath))
		{
			CSnapLogInstance.WarningAdditional($"图片id在Icon表中SpritePath为空，IconId:{cfgId}");
			return false;
		}
		Sprite sprite = AssetFacadeAdapter.LoadSprite(icon.SpritePath);
		bool flag = sprite != null;
		if (flag)
		{
			image.sprite = sprite;
			return flag;
		}
		CSnapLogInstance.WarningAdditional("SpriteRenderer加载资源失败，请检查路径资源是否存在, ResPath:" + icon.SpritePath);
		return flag;
	}

	public static bool SetImage(string path, RawImage rawImage)
	{
		Texture texture = AssetFacadeAdapter.LoadAsset<Texture>(path);
		bool flag = texture != null;
		if (flag)
		{
			if (rawImage != null)
			{
				rawImage.texture = texture;
				return flag;
			}
		}
		else
		{
			CSnapLogInstance.WarningAdditional("RawImage加载资源失败，请检查路径资源是否存在, ResPath:" + path);
		}
		return flag;
	}

	public static bool SetImage(string path, Image image)
	{
		Sprite sprite = AssetFacadeAdapter.LoadSprite(path);
		bool flag = sprite != null;
		if (flag)
		{
			image.sprite = sprite;
			return flag;
		}
		CSnapLogInstance.WarningAdditional("Image加载资源失败，请检查路径资源是否存在, ResPath:" + path);
		return flag;
	}

	public static bool SetImage(int cfgId, RawImage rawImage)
	{
		Icon icon = PbConfigManager.GetTables().TBIcon.Get(cfgId);
		if (icon == null)
		{
			CSnapLogInstance.WarningAdditional($"图片id在Icon表中不存在，IconId:{cfgId}");
			return false;
		}
		if (string.IsNullOrEmpty(icon.TexturePath))
		{
			CSnapLogInstance.WarningAdditional($"图片id在Icon表中TexturePath为空，IconId:{cfgId}");
			return false;
		}
		Texture texture = AssetFacadeAdapter.LoadAsset<Texture>(icon.TexturePath);
		bool flag = texture != null;
		if (flag)
		{
			rawImage.texture = texture;
			return flag;
		}
		CSnapLogInstance.WarningAdditional("RawImage加载资源失败，请检查路径资源是否存在, ResPath:" + icon.TexturePath);
		return flag;
	}

	public static string GetImagePath(int cfgId, bool small = false)
	{
		Icon icon = PbConfigManager.GetTables().TBIcon.Get(cfgId);
		if (icon == null)
		{
			if (cfgId > 0)
			{
				CSnapLogInstance.ErrorAdditional($"图片id在Icon表中不存在，IconId:{cfgId}");
			}
			return string.Empty;
		}
		string text;
		if (small)
		{
			text = icon.IconPath;
			if (string.IsNullOrEmpty(text))
			{
				text = icon.SpritePath;
				CSnapLogInstance.WarningAdditional($"SetImage Failed ! No small icon, cfgId:{cfgId}");
			}
		}
		else
		{
			text = icon.SpritePath;
		}
		if (string.IsNullOrEmpty(text))
		{
			CSnapLogInstance.WarningAdditional($"图片id在Icon表中path为空，IconId:{cfgId}");
			return string.Empty;
		}
		return text;
	}

	public static void SetColor(Image image, string hex)
	{
		ColorUtility.TryParseHtmlString(hex, out var color);
		image.color = color;
	}

	public static void SetImageQuality(Image image, int quality)
	{
		if (!(image == null))
		{
			Color32 qualityColor = GetQualityColor(quality);
			qualityColor.a = (byte)(255f * image.color.a);
			image.color = qualityColor;
		}
	}

	public static void SetImageStarQuality(Image img, int quality, bool isBig = false)
	{
		if (!(img == null))
		{
			Sprite qualityStar = MonoSingleton<LobbyFactory>.Instance.GetQualityStar(quality, isBig);
			if (!(qualityStar == null))
			{
				img.sprite = qualityStar;
			}
		}
	}

	public static ulong GetQualityName(EItemQuality quality)
	{
		return quality switch
		{
			EItemQuality.Golden => Util.EnumValue(LocalizationConst.LANGUAGE_ID_ITEM_QUALITY.Epic), 
			EItemQuality.Purple => Util.EnumValue(LocalizationConst.LANGUAGE_ID_ITEM_QUALITY.Legendary), 
			EItemQuality.Blue => Util.EnumValue(LocalizationConst.LANGUAGE_ID_ITEM_QUALITY.Rare), 
			EItemQuality.Green => Util.EnumValue(LocalizationConst.LANGUAGE_ID_ITEM_QUALITY.Common), 
			_ => Util.EnumValue(LocalizationConst.LANGUAGE_ID_ITEM_QUALITY.White), 
		};
	}

	private static Language GetCurrentLanguage()
	{
		return RuntimeSetting<LocalizationSetting>.inst.languageSelectType.ToLower() switch
		{
			"zh_cn" => Language.ZhCn, 
			"ru" => Language.Ru, 
			"thai" => Language.Thai, 
			"indonesian" => Language.Indonesian, 
			_ => Language.En, 
		};
	}

	private static string GetLocalizedPath(int cfgId)
	{
		ImageLocalization imageLocalization = PbConfigManager.GetTables().TbImageLocalization.Get(cfgId);
		if (imageLocalization == null)
		{
			CSnapLogInstance.ErrorAdditional($"图片id在Icon表中不存在，IconId:{cfgId}");
			return null;
		}
		string text = GetCurrentLanguage() switch
		{
			Language.ZhCn => imageLocalization.ZhCn, 
			Language.En => imageLocalization.En, 
			Language.Ru => imageLocalization.Ru, 
			Language.Thai => imageLocalization.Thai, 
			Language.Indonesian => imageLocalization.Indonesian, 
			_ => imageLocalization.En, 
		};
		if (string.IsNullOrEmpty(text))
		{
			CSnapLogInstance.WarningAdditional($"图片id在Icon表中path为空，IconId:{cfgId}");
			return null;
		}
		return text;
	}

	public static bool SetImageLocalization(int cfgId, Image image)
	{
		string localizedPath = GetLocalizedPath(cfgId);
		if (localizedPath == null)
		{
			return false;
		}
		Sprite sprite = AssetFacadeAdapter.LoadSprite(localizedPath);
		if (sprite != null)
		{
			image.sprite = sprite;
			return true;
		}
		CSnapLogInstance.WarningAdditional("Image加载资源失败，请检查路径资源是否存在, ResPath:" + localizedPath);
		return false;
	}

	public static bool SetImageLocalization(int cfgId, RawImage image)
	{
		string localizedPath = GetLocalizedPath(cfgId);
		if (localizedPath == null)
		{
			return false;
		}
		Texture texture = AssetFacadeAdapter.LoadAsset<Texture>(localizedPath);
		if (texture != null)
		{
			image.texture = texture;
			return true;
		}
		CSnapLogInstance.WarningAdditional("Image加载资源失败，请检查路径资源是否存在, ResPath:" + localizedPath);
		return false;
	}

	public static void SetImageColor(Image image, string hex)
	{
		if (!(image == null))
		{
			Color color = StringToColor(hex);
			float a = image.color.a;
			color.a = a;
			image.color = color;
		}
	}

	public static void SetImageColor(Image image, string hex, float a)
	{
		if (!(image == null))
		{
			Color color = StringToColor(hex);
			color.a = a;
			image.color = color;
		}
	}

	public static void SetRawImageColor(RawImage rawImage, string hex)
	{
		if (!(rawImage == null))
		{
			Color color = StringToColor(hex);
			rawImage.color = color;
		}
	}

	public static void SetImageAlpha(Image image, float a)
	{
		if (!(image == null))
		{
			Color color = image.color;
			color.a = a;
			image.color = color;
		}
	}

	public static void SetRawImageAlpha(RawImage image, float a)
	{
		if (!(image == null))
		{
			Color color = image.color;
			color.a = a;
			image.color = color;
		}
	}

	public static void SetTextColor(TMP_Text text, string hex)
	{
		if (!(text == null))
		{
			Color color = StringToColor(hex);
			text.color = color;
		}
	}

	public static Color StringToColor(string hex)
	{
		if (string.IsNullOrEmpty(hex))
		{
			return default;
		}
		int num = int.Parse(hex, NumberStyles.AllowHexSpecifier);
		int num2 = 0xFF & num;
		int num3 = 0xFF00 & num;
		num3 >>= 8;
		return new Color((float)((0xFF0000 & num) >> 16) / 255f, (float)num3 / 255f, (float)num2 / 255f, 1f);
	}

	public static string GetTextCost(int costId, int costNum, string color = "ff7272")
	{
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		if (model != null)
		{
			if (model.GetItemCount(costId) >= costNum)
			{
				return GetNumText(costNum);
			}
			return GetNumTextNoCost(costNum, color);
		}
		return GetNumText(costNum);
	}

	public static string GetNumTextNoCost(int costNum, string color = "ff7272")
	{
		return $"<color=#{color}>{GetNumText(costNum)}</color>";
	}

	public static string GetTextCostTwoShow(int costId, int costNum)
	{
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		if (model != null)
		{
			long itemCount = model.GetItemCount(costId);
			if (itemCount >= costNum)
			{
				return GetNumText(itemCount) + "/" + GetNumText(costNum);
			}
			return "<color=#ff7272>" + GetNumText(itemCount) + "</color>/" + GetNumText(costNum);
		}
		return GetNumText(costNum);
	}

	public static string GetNumText(string numText)
	{
		if (long.TryParse(numText, out var result))
		{
			return GetNumText(result);
		}
		return numText;
	}

	public static string GetNumText(int num)
	{
		return GetNumText((long)num);
	}

	public static string GetNumText(long num)
	{
		if (num <= 999999)
		{
			return LongToStringCache.ToStringCached(num);
		}
		string text;
		string languageText;
		if (num <= 999999999)
		{
			text = ((decimal)num / 1000000m).ToString("F15", CultureInfo.InvariantCulture);
			languageText = GetLanguageText(110003);
		}
		else
		{
			text = ((decimal)num / 1000000000m).ToString("F15", CultureInfo.InvariantCulture);
			languageText = GetLanguageText(110004);
		}
		int num2 = text.IndexOf('.');
		if (num2 >= 0)
		{
			int length = Mathf.Min(num2 + 2, text.Length);
			text = text.Substring(0, length);
		}
		return text + languageText;
	}

	public static string GetLanguageText(int? _languageId)
	{
		if (!_languageId.HasValue)
		{
			return string.Empty;
		}
		if (LocalizationManager.Instance.TryGetLanguage((ulong)_languageId.Value, out var value))
		{
			return value;
		}
		return string.Empty;
	}

	public static bool IsUIOpen()
	{
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("SettingWindowController"))
		{
			return false;
		}
		return true;
	}

	public static WeaponPersistenceConfigComponentData GetWeaponConfigData(int weaponId)
	{
		return WeaponTypeUtil.GetWeaponPersistenceConfigData(PbConfigManager.GetTables(), weaponId);
	}

	public static Color32 GetQualityColor(int quality, bool isBg = false)
	{
		return GetQualityColor((EItemQuality)quality, isBg);
	}

	public static Color32 GetQualityColor(EItemQuality quality, bool isBg = false)
	{
		switch (quality)
		{
		case EItemQuality.Golden:
			if (!isBg)
			{
				return Color_QualityGold;
			}
			return Color_e3db75_Bg;
		case EItemQuality.Purple:
			if (!isBg)
			{
				return Color_QualityPurple;
			}
			return Color_bc9efa_Bg;
		case EItemQuality.Blue:
			if (!isBg)
			{
				return Color_QualityBlue;
			}
			return Color_97c2e3_Bg;
		case EItemQuality.Green:
			return Color_QualityGreen;
		case EItemQuality.White:
			return Color_QualityWhite;
		default:
			return Color.white;
		}
	}

	public static string GetQualityColor(EItemQuality quality)
	{
		return quality switch
		{
			EItemQuality.Golden => "FF8400", 
			EItemQuality.Purple => "B786FF", 
			EItemQuality.Blue => "25BAFB", 
			EItemQuality.Green => "ABCB42", 
			_ => "DADBE2", 
		};
	}

	public static string GetQualityHexColor(EItemQuality quality)
	{
		return quality switch
		{
			EItemQuality.Golden => "fffd7f", 
			EItemQuality.Purple => "b6b2ff", 
			EItemQuality.Blue => "7fc8ff", 
			EItemQuality.Green => "73e5bf", 
			_ => "b1b1b1", 
		};
	}

	public static void GetQualitySprite(Image bg, int quality)
	{
		Sprite sprite = AssetFacadeAdapter.LoadSprite(quality switch
		{
			1 => "Assets/GameRes/UI/Common/Atlas/Com/item/" + "Com_Item_QualityBg1", 
			2 => "Assets/GameRes/UI/Common/Atlas/Com/item/" + "Com_Item_QualityBg2", 
			3 => "Assets/GameRes/UI/Common/Atlas/Com/item/" + "Com_Item_QualityBg3", 
			4 => "Assets/GameRes/UI/Common/Atlas/Com/item/" + "Com_Item_QualityBg4", 
			5 => "Assets/GameRes/UI/Common/Atlas/Com/item/" + "Com_Item_QualityBg5", 
			_ => "Assets/GameRes/UI/Common/Atlas/Com/item/" + "Com_Item_QualityBg1", 
		} + ".png");
		if (sprite != null)
		{
			bg.sprite = sprite;
		}
	}

	public static void SetBDQualityImg(Image dec, int quality, bool isRole = false)
	{
		switch (quality)
		{
		case 5:
			if (isRole)
			{
				SetImageAsync(15008, dec);
			}
			else
			{
				SetImageAsync(15004, dec);
			}
			break;
		case 4:
			if (isRole)
			{
				SetImageAsync(15007, dec);
			}
			else
			{
				SetImageAsync(15003, dec);
			}
			break;
		case 3:
			if (isRole)
			{
				SetImageAsync(15006, dec);
			}
			else
			{
				SetImageAsync(15002, dec);
			}
			break;
		default:
			if (isRole)
			{
				SetImageAsync(15005, dec);
			}
			else
			{
				SetImageAsync(15001, dec);
			}
			break;
		}
	}

	public static Vector3 GetWorldPosScreenPosWithMainCamera(Vector3 worldPos)
	{
		Entity cameraEntity = CameraUtil.GetCameraEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (cameraEntity != null)
		{
			Camera camera = cameraEntity.GetEntityActor<CameraEntityActor4Client>()?.Camera;
			if (camera != null)
			{
				return camera.WorldToScreenPoint(worldPos);
			}
		}
		return Vector3.zero;
	}

	public static string GetUITimeFormat(float time)
	{
		string format = "{0}s";
		if (time >= 1f)
		{
			return string.Format(format, IntToStringCache.ToStringCached(Mathf.CeilToInt(time)));
		}
		return string.Format(format, time.ToString("F1"));
	}

	public static VoiceConfig GetRoleEnqueueVoice(int voiceGroupId)
	{
		foreach (VoiceConfig data in PbConfigManager.GetTables().TbVoiceConfig.DataList)
		{
			if (data.Group == voiceGroupId && data.TriggerType == 1)
			{
				return data;
			}
		}
		return null;
	}

	public static void GetRoleDialogVoice(int voiceGroupId, ref List<LobbyVoiceData> list)
	{
		int num = 1;
		foreach (VoiceConfig data in PbConfigManager.GetTables().TbVoiceConfig.DataList)
		{
			if (data.Group == voiceGroupId && data.TriggerType == 7)
			{
				LobbyVoiceData item = new LobbyVoiceData
				{
					tbVoice = data,
					weightRange = new Vector2Int(num, num + data.VoiceProbability)
				};
				num += data.VoiceProbability + 1;
				list.Add(item);
			}
		}
	}

	public static void PlayRoleEnqueueVoice(int roleId)
	{
		VoiceConfig roleEnqueueVoice = GetRoleEnqueueVoice(PbConfigManager.GetTables().TbRoleBase.Get(roleId).VoiceConfigGroupIndex);
		if (roleEnqueueVoice != null)
		{
			AudioManager.Instance.PostVOXEvent(roleEnqueueVoice.Voice);
		}
	}

	public static void PlayRoleDialogVoice(int roleId)
	{
		List<LobbyVoiceData> list = CollectionPool<List<LobbyVoiceData>, LobbyVoiceData>.Get();
		GetRoleDialogVoice(PbConfigManager.GetTables().TbRoleBase.Get(roleId).VoiceConfigGroupIndex, ref list);
		int num = UnityEngine.Random.Range(1, 10001);
		foreach (LobbyVoiceData item in list)
		{
			Vector2Int weightRange = item.weightRange;
			if (weightRange.x >= num)
			{
				weightRange = item.weightRange;
				if (weightRange.y <= num)
				{
					AudioManager.Instance.PostVOXEvent(item.tbVoice.Voice);
					return;
				}
			}
		}
		CollectionPool<List<LobbyVoiceData>, LobbyVoiceData>.Release(list);
	}

	public static float CalculateFOV(float originalFOV)
	{
		float num = (float)(1920 * Screen.height) / (float)(1080 * Screen.width);
		if (num < 1f)
		{
			return originalFOV;
		}
		return Mathf.Atan(Mathf.Tan(originalFOV * (MathF.PI / 180f) * 0.5f) * num) * 2f * 57.29578f;
	}

	public static void DoCamera(FormationCamera tbCamera, bool isTween, float duration, bool correct = false)
	{
		if (tbCamera == null)
		{
			return;
		}
		RoleDetailsGoController.Instance.ChangeLobbyCamera();
		if (_pathTween != null)
		{
			_pathTween.Kill();
			_pathTween = null;
		}
		if (_rotateTween != null)
		{
			_rotateTween.Kill();
			_rotateTween = null;
		}
		if (_fovTween != null)
		{
			_fovTween.Kill();
			_fovTween = null;
		}
		if (!(Camera.main != null))
		{
			return;
		}
		float num = (correct ? CalculateFOV(tbCamera.Fov) : tbCamera.Fov);
		if (isTween)
		{
			if (tbCamera.Position != null && tbCamera.Position.Length >= 3)
			{
				_pathTween = Camera.main.transform.DOLocalPath(new Vector3[1]
				{
					new Vector3(tbCamera.Position[0], tbCamera.Position[1], tbCamera.Position[2])
				}, duration).SetEase(Ease.OutExpo);
			}
			if (tbCamera.Rotation != null && tbCamera.Rotation.Length >= 3)
			{
				_rotateTween = Camera.main.transform.DOLocalRotate(new Vector3(tbCamera.Rotation[0], tbCamera.Rotation[1], tbCamera.Rotation[2]), duration).SetEase(Ease.OutExpo);
			}
			if (tbCamera.Fov != 0f)
			{
				_fovTween = Camera.main.DOFieldOfView(num, duration);
			}
		}
		else
		{
			if (tbCamera.Position != null && tbCamera.Position.Length >= 3)
			{
				Camera.main.transform.localPosition = new Vector3(tbCamera.Position[0], tbCamera.Position[1], tbCamera.Position[2]);
			}
			if (tbCamera.Rotation != null && tbCamera.Rotation.Length >= 3)
			{
				Camera.main.transform.localEulerAngles = new Vector3(tbCamera.Rotation[0], tbCamera.Rotation[1], tbCamera.Rotation[2]);
			}
			if (tbCamera.Fov != 0f)
			{
				Camera.main.fieldOfView = num;
			}
		}
	}

	public static void DoCamera(FormationCamera tbCamera, bool correct = false)
	{
		if (tbCamera == null)
		{
			return;
		}
		RoleDetailsGoController.Instance.ChangeLobbyCamera();
		if (_pathTween != null)
		{
			_pathTween.Kill();
			_pathTween = null;
		}
		if (_rotateTween != null)
		{
			_rotateTween.Kill();
			_rotateTween = null;
		}
		if (_fovTween != null)
		{
			_fovTween.Kill();
			_fovTween = null;
		}
		if (!(Camera.main != null))
		{
			return;
		}
		float num = (correct ? CalculateFOV(tbCamera.Fov) : tbCamera.Fov);
		if (tbCamera.TransitionTime != null && tbCamera.TransitionTime.Length != 0)
		{
			if (tbCamera.Position != null && tbCamera.Position.Length >= 3)
			{
				float duration = ((tbCamera.TransitionTime.Length >= 1) ? ((float)tbCamera.TransitionTime[0] * 0.001f) : 1f);
				Ease ease = ((tbCamera.TransitionType.Length >= 1) ? TbCameraTransType2Ease(tbCamera.TransitionType[0]) : Ease.OutExpo);
				_pathTween = Camera.main.transform.DOLocalPath(new Vector3[1]
				{
					new Vector3(tbCamera.Position[0], tbCamera.Position[1], tbCamera.Position[2])
				}, duration).SetEase(ease);
			}
			if (tbCamera.Rotation != null && tbCamera.Rotation.Length >= 3)
			{
				float duration = ((tbCamera.TransitionTime.Length >= 2) ? ((float)tbCamera.TransitionTime[1] * 0.001f) : 1f);
				Ease ease = ((tbCamera.TransitionType.Length >= 2) ? TbCameraTransType2Ease(tbCamera.TransitionType[1]) : Ease.OutExpo);
				_rotateTween = Camera.main.transform.DOLocalRotate(new Vector3(tbCamera.Rotation[0], tbCamera.Rotation[1], tbCamera.Rotation[2]), duration).SetEase(ease);
			}
			if (tbCamera.Fov != 0f)
			{
				float duration = ((tbCamera.TransitionTime.Length >= 3) ? ((float)tbCamera.TransitionTime[2] * 0.001f) : 1f);
				Ease ease = ((tbCamera.TransitionType.Length >= 3) ? TbCameraTransType2Ease(tbCamera.TransitionType[2]) : Ease.OutExpo);
				_fovTween = Camera.main.DOFieldOfView(num, duration).SetEase(ease);
			}
		}
		else
		{
			if (tbCamera.Position != null && tbCamera.Position.Length >= 3)
			{
				Camera.main.transform.localPosition = new Vector3(tbCamera.Position[0], tbCamera.Position[1], tbCamera.Position[2]);
			}
			if (tbCamera.Rotation != null && tbCamera.Rotation.Length >= 3)
			{
				Camera.main.transform.localEulerAngles = new Vector3(tbCamera.Rotation[0], tbCamera.Rotation[1], tbCamera.Rotation[2]);
			}
			if (tbCamera.Fov != 0f)
			{
				Camera.main.fieldOfView = num;
			}
		}
	}

	private static Ease TbCameraTransType2Ease(int type)
	{
		return type switch
		{
			1 => Ease.OutExpo, 
			2 => Ease.InExpo, 
			3 => Ease.Linear, 
			_ => Ease.OutExpo, 
		};
	}

	public static void DoTimelineCamera(FormationCamera tbCamera, LobbyMemberGObjInfo gObjInfo, bool instant = false)
	{
		if (_pathTween != null)
		{
			_pathTween.Kill();
			_pathTween = null;
		}
		if (_rotateTween != null)
		{
			_rotateTween.Kill();
			_rotateTween = null;
		}
		if (_fovTween != null)
		{
			_fovTween.Kill();
			_fovTween = null;
		}
		if (Camera.main != null)
		{
			Ease ease = Ease.OutExpo;
			if (!instant)
			{
				ease = gObjInfo.role.animatorState.easeType switch
				{
					1 => Ease.OutExpo, 
					2 => Ease.InExpo, 
					3 => Ease.Linear, 
					_ => Ease.OutExpo, 
				};
			}
			float duration = (instant ? 0f : gObjInfo.role.animatorState.posTime);
			float duration2 = (instant ? 0f : gObjInfo.role.animatorState.rotTime);
			float duration3 = (instant ? 0f : gObjInfo.role.animatorState.fovTime);
			if (tbCamera.Position != null && tbCamera.Position.Length >= 3)
			{
				_pathTween = Camera.main.transform.DOLocalPath(new Vector3[1]
				{
					new Vector3(tbCamera.Position[0], tbCamera.Position[1], tbCamera.Position[2])
				}, duration).SetEase(ease);
			}
			if (tbCamera.Rotation != null && tbCamera.Rotation.Length >= 3)
			{
				_rotateTween = Camera.main.transform.DOLocalRotate(new Vector3(tbCamera.Rotation[0], tbCamera.Rotation[1], tbCamera.Rotation[2]), duration2).SetEase(ease);
			}
			if (tbCamera.Fov != 0f)
			{
				_fovTween = Camera.main.DOFieldOfView(tbCamera.Fov, duration3).SetEase(ease);
			}
		}
	}

	public static void DoTimelineCamera(FormationCamera tbCamera, LobbyMemberGObjInfo gObjInfo, Action<float> fovCallback)
	{
		if (_pathTween != null)
		{
			_pathTween.Kill();
			_pathTween = null;
		}
		if (_rotateTween != null)
		{
			_rotateTween.Kill();
			_rotateTween = null;
		}
		if (_fovTween != null)
		{
			_fovTween.Kill();
			_fovTween = null;
		}
		if (!(Camera.main != null))
		{
			return;
		}
		Ease ease = Ease.OutExpo;
		ease = gObjInfo.role.animatorState.easeType switch
		{
			1 => Ease.OutExpo, 
			2 => Ease.InExpo, 
			3 => Ease.Linear, 
			_ => Ease.OutExpo, 
		};
		if (tbCamera.Position != null && tbCamera.Position.Length >= 3)
		{
			_pathTween = Camera.main.transform.DOLocalPath(new Vector3[1]
			{
				new Vector3(tbCamera.Position[0], tbCamera.Position[1], tbCamera.Position[2])
			}, gObjInfo.role.animatorState.posTime).SetEase(ease);
		}
		if (tbCamera.Rotation != null && tbCamera.Rotation.Length >= 3)
		{
			_rotateTween = Camera.main.transform.DOLocalRotate(new Vector3(tbCamera.Rotation[0], tbCamera.Rotation[1], tbCamera.Rotation[2]), gObjInfo.role.animatorState.rotTime).SetEase(ease);
		}
		if (tbCamera.Fov != 0f)
		{
			_fovTween = DOTween.To(() => Camera.main.fieldOfView, (float fov) =>
			{
				Camera.main.fieldOfView = fov;
				fovCallback?.Invoke(fov);
			}, tbCamera.Fov, gObjInfo.role.animatorState.fovTime).SetEase(ease);
		}
	}

	public static bool GetPathTweenComplete()
	{
		if (_pathTween != null && _pathTween.IsActive())
		{
			return _pathTween.IsComplete();
		}
		return true;
	}

	public static void SetPathTweenCallBack(TweenCallback callBack)
	{
		if (_pathTween != null)
		{
			_pathTween.onComplete = callBack;
		}
	}

	public static void CalculateUIPanelPosition(RectTransform rootTransform, RectTransform panelTransform, RectTransform targetTransform, float horizontalSpacing = 20f, float margin = 50f)
	{
		Vector2 vector = rootTransform.InverseTransformPoint(targetTransform.position);
		bool flag = vector.x > 0f;
		bool flag2 = vector.y > 0f;
		int num = 0;
		if (!flag)
		{
			num += 2;
			if (!flag2)
			{
				num++;
			}
		}
		else if (flag2)
		{
			num++;
		}
		Vector3[] array = new Vector3[4];
		targetTransform.GetWorldCorners(array);
		Vector2 vector2 = rootTransform.InverseTransformPoint(array[num]);
		if (flag)
		{
			vector2.x -= horizontalSpacing;
		}
		else
		{
			vector2.x += horizontalSpacing;
		}
		float num2 = 0f;
		float num3 = 0f;
		Vector2 vector3 = vector2;
		if (flag)
		{
			vector3.x -= panelTransform.rect.width;
			if (rootTransform.rect.xMin + margin > vector3.x)
			{
				num2 = rootTransform.rect.xMin + margin - vector3.x;
			}
		}
		else
		{
			vector3.x += panelTransform.rect.width;
			if (rootTransform.rect.xMax - margin < vector3.x)
			{
				num2 = rootTransform.rect.xMax - margin - vector3.x;
			}
		}
		if (flag2)
		{
			vector3.y -= panelTransform.rect.width;
			if (rootTransform.rect.yMin + margin > vector3.y)
			{
				num3 = rootTransform.rect.yMin + margin - vector3.y;
			}
		}
		else
		{
			vector3.y += panelTransform.rect.height;
			if (rootTransform.rect.yMax - margin < vector3.y)
			{
				num3 = vector3.y - rootTransform.rect.yMax - margin;
			}
		}
		vector2.x += num2;
		vector2.y += num3;
		if (flag)
		{
			vector2.x -= panelTransform.rect.width;
		}
		if (!flag2)
		{
			vector2.y += panelTransform.rect.height;
		}
		panelTransform.pivot = Vector2.up;
		panelTransform.anchoredPosition = vector2;
	}

	public static void CalculateUIPanelPositionTemplate(RectTransform rootTransform, RectTransform panelTransform, RectTransform targetTransform, float offsetX, float offsetY)
	{
		Vector2 vector = (Vector2)rootTransform.InverseTransformPoint(targetTransform.position) + targetTransform.rect.size * (new Vector2(0f, 1f) - targetTransform.pivot);
		panelTransform.anchoredPosition = vector + new Vector2(offsetX, offsetY);
	}

	public static void DoCopyUID(string uid)
	{
		GUIUtility.systemCopyBuffer = uid;
		MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7205uL);
	}

	public static string ClientDisplayUserName(string serverName)
	{
		if (serverName == null)
		{
			return null;
		}
		int num = serverName.IndexOf('#');
		if (num < 0)
		{
			return serverName;
		}
		return serverName.Substring(0, num);
	}

	public static string TimeSpan2String(TimeSpan timeSpan)
	{
		StringBuilder stringBuilder = new StringBuilder();
		return TimeSpan2StringAbbreviations(timeSpan);
	}

	public static string TimeSpan2StringAbbreviations(TimeSpan timeSpan)
	{
		StringBuilder stringBuilder = new StringBuilder();
		LocalizationManager.Instance.TryGetLanguage(8187uL, out var value);
		LocalizationManager.Instance.TryGetLanguage(8188uL, out var value2);
		LocalizationManager.Instance.TryGetLanguage(8189uL, out var value3);
		LocalizationManager.Instance.TryGetLanguage(8190uL, out var value4);
		int num = 0;
		if (timeSpan.Days > 0)
		{
			stringBuilder.Append(string.Format(value, timeSpan.Days));
			num++;
		}
		if (timeSpan.Hours > 0)
		{
			stringBuilder.Append(string.Format(value2, timeSpan.Hours));
			num++;
		}
		if (num < 2 && timeSpan.Minutes > 0)
		{
			stringBuilder.Append(string.Format(value3, timeSpan.Minutes));
			num++;
		}
		if (num < 2 && (num == 0 || timeSpan.Seconds > 0))
		{
			stringBuilder.Append(string.Format(value4, timeSpan.Seconds));
			num++;
		}
		return stringBuilder.ToString();
	}

	public static string TimeSpan2StringNoUnit(TimeSpan timeSpan)
	{
		timeSpan = timeSpan.Duration();
		int num = (int)timeSpan.TotalHours;
		if (num > 0)
		{
			return $"{num:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
		}
		return $"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
	}

	public static string TimeSpan2StringWithUnit(TimeSpan timeSpan)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (timeSpan.Days > 0)
		{
			stringBuilder.Append($"{timeSpan.Days}d ");
		}
		if (timeSpan.Days > 0 || timeSpan.Hours > 0)
		{
			stringBuilder.Append($"{timeSpan.Hours}h ");
		}
		if (timeSpan.Days > 0 || timeSpan.Hours > 0 || timeSpan.Minutes > 0)
		{
			stringBuilder.Append($"{timeSpan.Minutes}m ");
		}
		stringBuilder.Append($"{timeSpan.Seconds}s");
		return stringBuilder.ToString().Trim();
	}

	public static string TimeSpan2StringShort(TimeSpan timeSpan)
	{
		LocalizationManager.Instance.TryGetLanguage(208uL, out var value);
		LocalizationManager.Instance.TryGetLanguage(209uL, out var value2);
		LocalizationManager.Instance.TryGetLanguage(210uL, out var value3);
		LocalizationManager.Instance.TryGetLanguage(211uL, out var value4);
		if (timeSpan.Days > 0)
		{
			return $"{timeSpan.Days}{value}";
		}
		if (timeSpan.Hours > 0)
		{
			return $"{timeSpan.Hours}{value2}";
		}
		if (timeSpan.Minutes > 0)
		{
			return $"{timeSpan.Minutes}{value3}";
		}
		if (timeSpan.Seconds >= 0)
		{
			return $"{timeSpan.Seconds}{value4}";
		}
		return "";
	}

	public static string TimeSpan2StringNoSeconds(TimeSpan timeSpan)
	{
		LocalizationManager.Instance.TryGetLanguage(208uL, out var value);
		LocalizationManager.Instance.TryGetLanguage(209uL, out var value2);
		LocalizationManager.Instance.TryGetLanguage(210uL, out var value3);
		LocalizationManager.Instance.TryGetLanguage(211uL, out var _);
		if (timeSpan.Days > 0)
		{
			return $"{timeSpan.Days}{value}";
		}
		if (timeSpan.Hours > 0)
		{
			return $"{timeSpan.Hours}{value2}";
		}
		if (timeSpan.Minutes > 0)
		{
			return $"{timeSpan.Minutes}{value3}";
		}
		return $"{1}{value3}";
	}

	public static string Number2String(int num)
	{
		return GetNumText(num);
	}

	public static string Number2String(long num)
	{
		return GetNumText(num);
	}

	public static string SetColorText(string text, string color)
	{
		s_sb.Clear();
		s_sb.AppendFormat("<color=#" + color + ">" + text + "</color>");
		return s_sb.ToString();
	}

	public static string GetLocalizationFormat(ulong fotmat, params ulong[] param)
	{
		if (LocalizationManager.Instance.TryGetLanguage(fotmat, out var value))
		{
			string[] array = new string[param.Length];
			int i = 0;
			for (int num = array.Length; i < num; i++)
			{
				LocalizationManager.Instance.TryGetLanguage(param[i], out array[i]);
			}
			string format = value;
			object[] args = array;
			return string.Format(format, args);
		}
		return string.Empty;
	}

	public static string Num2Wan(long num)
	{
		if (Mathf.Abs(num) >= 1000f)
		{
			s_sb.Length = 0;
			int num2 = Mathf.FloorToInt((float)num / 100f);
			int num3 = Mathf.Abs(num2 % 10);
			if (num3 > 0)
			{
				s_sb.Append(num2 / 10);
				s_sb.Append(".");
				s_sb.Append(num3);
			}
			else
			{
				s_sb.Append(num2 / 10);
			}
			s_sb.Append("k");
			return s_sb.ToString();
		}
		return LongToStringCache.ToStringCached(num);
	}

	public static bool IsInServerWeekdays(long unixTimestamp, List<int> weekdaysList)
	{
		DateTime dateTime = DateTimeOffset.FromUnixTimeSeconds(unixTimestamp).ToOffset(TimeSpan.FromSeconds(Util.GetServerTimeZone())).DateTime;
		int num = (int)dateTime.DayOfWeek;
		if (dateTime.Hour < 4)
		{
			num = (num - 1 + 7) % 7;
		}
		num = ((num == 0) ? 7 : num);
		return weekdaysList.Contains(num);
	}

	public static void GetRoleGradeAttributeDic(int roleId, int grade, ref Dictionary<int, int> dic)
	{
		if (dic == null)
		{
			dic = new Dictionary<int, int>();
		}
		else
		{
			dic.Clear();
		}
		if (grade == 0)
		{
			GetRoleInitAttribute(roleId, ref dic);
			return;
		}
		Tables tables = PbConfigManager.GetTables();
		RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get(roleId);
		if (roleBaseConfig != null)
		{
			RoleGrade roleGrade = tables.TbRoleGrade.Get(roleId, grade);
			if (roleGrade != null)
			{
				GetRoleGradeAttributeDic(roleBaseConfig, roleGrade, ref dic);
			}
		}
	}

	public static void GetRoleGradeAttributeDic(RoleBaseConfig tbRoleBase, RoleGrade tbRoleGrade, ref Dictionary<int, int> dic)
	{
		if (dic == null)
		{
			dic = new Dictionary<int, int>();
		}
		else
		{
			dic.Clear();
		}
		if (tbRoleBase == null || tbRoleGrade == null)
		{
			return;
		}
		if (tbRoleGrade == null)
		{
			GetRoleInitAttribute(tbRoleBase, null, ref dic);
			return;
		}
		PbConfigManager.GetTables();
		dic.set_Item(4, tbRoleGrade.MaxHealth);
		dic.set_Item(6, tbRoleGrade.MaxArmor);
		WeaponBase weaponBase = PbConfigManager.GetTables().TbWeaponBase.Get(tbRoleBase.InitEquip.get_Item(0));
		if (weaponBase != null)
		{
			dic.set_Item(9004, weaponBase.BaseDamage);
		}
	}

	public static void GetRoleInitAttribute(int roleId, ref Dictionary<int, int> dic)
	{
		if (dic == null)
		{
			dic = new Dictionary<int, int>();
		}
		else
		{
			dic.Clear();
		}
		Tables tables = PbConfigManager.GetTables();
		RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get(roleId);
		if (roleBaseConfig != null)
		{
			PlayerInitPropertyConfig playerInitPropertyConfig = tables.TBPlayerInitPropertyConfig.Get(roleBaseConfig.DefaultProperty);
			if (playerInitPropertyConfig != null)
			{
				GetRoleInitAttribute(roleBaseConfig, playerInitPropertyConfig, ref dic);
			}
		}
	}

	public static void GetRoleInitAttribute(RoleBaseConfig tbRoleBase, PlayerInitPropertyConfig tbInitProp, ref Dictionary<int, int> dic)
	{
		if (dic == null)
		{
			dic = new Dictionary<int, int>();
		}
		else
		{
			dic.Clear();
		}
		if (tbRoleBase == null)
		{
			return;
		}
		if (tbInitProp == null)
		{
			tbInitProp = PbConfigManager.GetTables().TBPlayerInitPropertyConfig.Get(tbRoleBase.DefaultProperty);
		}
		if (tbInitProp != null)
		{
			PbConfigManager.GetTables();
			dic.set_Item(4, tbInitProp.MaxHealth);
			dic.set_Item(6, tbInitProp.MaxArmor);
			WeaponBase weaponBase = PbConfigManager.GetTables().TbWeaponBase.Get(tbRoleBase.InitEquip.get_Item(0));
			if (weaponBase != null)
			{
				dic.set_Item(9004, weaponBase.BaseDamage);
			}
		}
	}

	public static void GetWeaponInitAttribute(int roleId, ref Dictionary<int, int> dic)
	{
		if (dic == null)
		{
			dic = new Dictionary<int, int>();
		}
		else
		{
			dic.Clear();
		}
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		if (roleBaseConfig == null)
		{
			return;
		}
		WeaponBase weaponBase = PbConfigManager.GetTables().TbWeaponBase.Get(roleBaseConfig.InitEquip.get_Item(0));
		if (weaponBase != null)
		{
			RoleGrade roleGrade = PbConfigManager.GetTables().TbRoleGrade.Get(roleId, 0);
			if (roleGrade == null)
			{
				dic.set_Item(1005, weaponBase.ClipAmmoCountRate);
			}
			else
			{
				dic.set_Item(1005, weaponBase.ClipAmmoCountRate + roleGrade.ClipAmmoCountRate);
			}
			dic.set_Item(1017, weaponBase.WeaponArmorDamageRate);
			dic.set_Item(1018, weaponBase.WeaponWeaknessDamageRate);
			dic.set_Item(1009, weaponBase.ReloadSpeedRateShow);
		}
	}

	public static void GetWeaponAttrWithGrad(int roleId, int grade, ref Dictionary<int, int> dic)
	{
		if (dic == null)
		{
			dic = new Dictionary<int, int>();
		}
		else
		{
			dic.Clear();
		}
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleId);
		RoleGrade roleGrade = PbConfigManager.GetTables().TbRoleGrade.Get(roleId, grade);
		if (roleGrade == null)
		{
			return;
		}
		Dictionary<int, int> dic2 = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		GetWeaponInitAttribute(roleId, ref dic2);
		if (dic2 != null)
		{
			RoleGrade roleGrade2 = PbConfigManager.GetTables().TbRoleGrade.Get(roleId, 0);
			WeaponBase weaponBase = PbConfigManager.GetTables().TbWeaponBase.Get(roleBaseConfig.InitEquip.get_Item(0));
			if (roleGrade2 == null || weaponBase == null)
			{
				dic.set_Item(1005, GetAttrAddValue(dic2.get_Item(1005), roleGrade.ClipAmmoCountRate));
			}
			else
			{
				dic.set_Item(1005, GetAttrAddValue(weaponBase.ClipAmmoCountRate, roleGrade.ClipAmmoCountRate));
			}
			dic.set_Item(1017, GetAttrMultiValue(dic2.get_Item(1017), roleGrade.WeaponArmorDamageRate));
			dic.set_Item(1018, GetAttrMultiValue(dic2.get_Item(1018), roleGrade.WeaponWeaknessDamageRate));
			dic.set_Item(1009, GetAttrMultiValue(dic2.get_Item(1009), roleGrade.ReloadSpeedRateShow));
		}
		static int GetAttrAddValue(int initVal, int addVal)
		{
			return initVal + addVal;
		}
		static int GetAttrMultiValue(int initVal, int rate)
		{
			return initVal * rate / 1000;
		}
	}

	public static FUICDData GetUICDData(uint entityId, EAbilitySlotType slotType)
	{
		return GetUICDData(AbilityUtils.GetAbilitySlotAbility(MonoSingleton<UIViewManager>.Instance.GetWorld(), entityId, slotType) as AbilityBase);
	}

	public static FUICDData GetUICDData(AbilityBase abilityBase)
	{
		if (abilityBase != null)
		{
			FUICDData result = default;
			abilityBase.GetAbilityCfg();
			int maxUsageCount = abilityBase.GetCDModule().MaxUsageCount;
			int num = (result.curCount = abilityBase.GetCDModule().GetUsageCount());
			result.maxCount = maxUsageCount;
			result.curCDTime = abilityBase.GetCDModule().GetRemainCDTime();
			result.maxCDTime = abilityBase.GetCDModule().GetCDTime();
			result.curPublicCDTime = abilityBase.GetCDModule().GetPublicCDTime();
			result.isFreeze = abilityBase.GetCDModule().IsCdFrozen;
			if (num <= 0)
			{
				result.cdType = 2;
			}
			else if (num < maxUsageCount)
			{
				result.cdType = 1;
			}
			else
			{
				result.cdType = 0;
			}
			return result;
		}
		return default;
	}

	public static AbilityConfig GetSkillAbCfg(World world, uint entityId, EAbilitySlotType slotType)
	{
		IAbilityCore abilitySlotAbility = AbilityUtils.GetAbilitySlotAbility(world, entityId, slotType);
		if (abilitySlotAbility != null)
		{
			AbilityCfg abilityCfg = abilitySlotAbility.GetAbilityCfg();
			if (abilityCfg != null)
			{
				return PbConfigManager.GetTables().TbAbilityConfig.Get(abilityCfg.AbilityID, abilityCfg.Level);
			}
		}
		return null;
	}

	public static AbilityPhaseConfig GetShowAbilityPhaseCfg(World world, uint entityId, EAbilitySlotType slotType)
	{
		if (AbilityUtils.GetAbilitySlotAbility(world, entityId, slotType) is AbilityBase abilityBase)
		{
			IAbilityPhase currentShowAbilityPhase = abilityBase.GetCurrentShowAbilityPhase();
			if (currentShowAbilityPhase != null)
			{
				return PbConfigManager.GetTables().TbAbilityPhaseConfig.Get(currentShowAbilityPhase.AbilityPhaseID);
			}
		}
		return null;
	}

	public static int CommonItemSort(int a, int b)
	{
		if (a == b)
		{
			return 0;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(a);
		ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(b);
		if (itemsBase == null || itemsBase2 == null)
		{
			CSnapLogInstance.Error($"当前id查询不到配表，a:{a}  b:{b}");
			return a - b;
		}
		if (itemsBase.Quality != itemsBase2.Quality)
		{
			return itemsBase2.Quality - itemsBase.Quality;
		}
		return a - b;
	}

	public static int CommonRewardItemSort(RewardData aData, RewardData bData)
	{
		uint id = aData.id;
		int id2 = (int)bData.id;
		return CommonItemSort((int)id, id2);
	}

	public static List<RewardData> ItemsShow2RewardDataList(int[][] itemMap, int itemType)
	{
		List<RewardData> list = new List<RewardData>();
		foreach (int[] array in itemMap)
		{
			list.Add(new RewardData((uint)array[0], array[1]));
		}
		return list;
	}

	public static void SetAnchorLeftTop(RectTransform rectTrans)
	{
		if (rectTrans != null)
		{
			rectTrans.anchorMin = new Vector2(0f, 1f);
			rectTrans.anchorMax = new Vector2(0f, 1f);
		}
	}

	public static void SetAnchorRightBottom(RectTransform rectTrans)
	{
		if (rectTrans != null)
		{
			rectTrans.anchorMin = new Vector2(1f, 0f);
			rectTrans.anchorMax = new Vector2(1f, 0f);
		}
	}

	public static void SetAnchorFullRect(RectTransform rectTrans, bool withOffset = true)
	{
		if (rectTrans != null)
		{
			rectTrans.anchorMin = Vector2.zero;
			rectTrans.anchorMax = Vector2.one;
			if (withOffset)
			{
				rectTrans.offsetMin = Vector2.zero;
				rectTrans.offsetMax = Vector2.zero;
			}
		}
	}

	public static void SetAnchorWidthMidStretch(RectTransform rectTrans)
	{
		if (rectTrans != null)
		{
			rectTrans.anchorMin = new Vector2(0f, 0.5f);
			rectTrans.anchorMax = new Vector2(1f, 0.5f);
			rectTrans.offsetMin = new Vector2(0f, rectTrans.offsetMin.y);
			rectTrans.offsetMax = new Vector2(0f, rectTrans.offsetMax.y);
		}
	}

	public static void ResetRectTransLeftMid(RectTransform rectTrans)
	{
		if (rectTrans != null)
		{
			rectTrans.pivot = new Vector2(0f, 0.5f);
			rectTrans.anchorMin = new Vector2(0f, 0.5f);
			rectTrans.anchorMax = new Vector2(0f, 0.5f);
			rectTrans.anchoredPosition = Vector2.zero;
		}
	}

	public static void ResetRectTransMidCenter(RectTransform rectTrans)
	{
		if (rectTrans != null)
		{
			rectTrans.pivot = new Vector2(0.5f, 0.5f);
			rectTrans.anchorMin = new Vector2(0.5f, 0.5f);
			rectTrans.anchorMax = new Vector2(0.5f, 0.5f);
			rectTrans.anchoredPosition = Vector2.zero;
		}
	}

	public static Rect GetScreenRect(RectTransform rectTransform, Canvas canvas = null)
	{
		if (rectTransform == null)
		{
			return new Rect(0f, 0f, Screen.width, Screen.height);
		}
		if (canvas == null)
		{
			canvas = rectTransform.GetComponentInParent<Canvas>();
		}
		if (canvas == null)
		{
			Debug.LogWarning("Canvas not found, using full screen rect");
			return new Rect(0f, 0f, Screen.width, Screen.height);
		}
		Vector3[] array = new Vector3[4];
		rectTransform.GetWorldCorners(array);
		if (canvas.renderMode == RenderMode.ScreenSpaceOverlay || (canvas.renderMode == RenderMode.ScreenSpaceCamera && canvas.worldCamera == null))
		{
			return WorldCornersToScreenRectOverlay(array);
		}
		if (canvas.renderMode == RenderMode.ScreenSpaceCamera && canvas.worldCamera != null)
		{
			return WorldCornersToScreenRectCamera(array, canvas.worldCamera);
		}
		return WorldCornersToScreenRectWorld(array, Camera.main);
	}

	private static Rect WorldCornersToScreenRectOverlay(Vector3[] worldCorners)
	{
		Vector2 vector = worldCorners[0];
		Vector2 vector2 = worldCorners[2];
		return new Rect(vector.x, vector.y, vector2.x - vector.x, vector2.y - vector.y);
	}

	private static Rect WorldCornersToScreenRectCamera(Vector3[] worldCorners, Camera camera)
	{
		Vector2 vector = camera.WorldToScreenPoint(worldCorners[0]);
		Vector2 vector2 = camera.WorldToScreenPoint(worldCorners[2]);
		return new Rect(vector.x, vector.y, vector2.x - vector.x, vector2.y - vector.y);
	}

	private static Rect WorldCornersToScreenRectWorld(Vector3[] worldCorners, Camera camera)
	{
		if (camera == null)
		{
			Debug.LogWarning("Main camera not found, using first active camera");
			camera = ((Camera.allCameras.Length != 0) ? Camera.allCameras[0] : null);
			if (camera == null)
			{
				return new Rect(0f, 0f, Screen.width, Screen.height);
			}
		}
		Vector2 vector = camera.WorldToScreenPoint(worldCorners[0]);
		Vector2 vector2 = camera.WorldToScreenPoint(worldCorners[2]);
		return new Rect(vector.x, vector.y, vector2.x - vector.x, vector2.y - vector.y);
	}

	public static string GetLocalCurrencySymbol()
	{
		ModelLogin model = ModelFacade4All.GetModel<ModelLogin>();
		if (model == null)
		{
			return "$";
		}
		if (model.LocalZoneId <= 0)
		{
			return "$";
		}
		RegisterRegions registerRegions = PbConfigManager.GetTables().TbRegisterRegions.Get(model.LocalZoneId);
		if (registerRegions == null)
		{
			return "$";
		}
		return registerRegions.Currency;
	}

	public static bool IsEmoji(char c)
	{
		return EmojiRegex.IsMatch(c.ToString());
	}

	public static int CalculateMixedLength(string text)
	{
		int num = 0;
		for (int i = 0; i < text.Length; i++)
		{
			char c = text.get_Chars(i);
			num += ((!IsChinese(c)) ? 1 : 2);
		}
		return num;
	}

	public static bool IsChinese(char c)
	{
		bool num = (c >= '一' && c <= '鿿') || (c >= '㐀' && c <= '䶿');
		bool flag = (c >= '\u3040' && c <= 'ゟ') || (c >= '゠' && c <= 'ヿ');
		bool flag2 = c >= '가' && c <= '힣';
		return num | flag | flag2;
	}

	public static void Dispose()
	{
	}
}
