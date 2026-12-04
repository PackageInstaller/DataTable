#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CSnap.Client;
using CSnap.Core;
using MagicaCloth;
using Main.Client;
using Model;
using UnityEngine;
using cfg;
using cfg.GamePlay;
using cfg.XGameplay;
using cfg.client;
using cfg.common;
using com.csnap.framework.asset;

public class LobbyFactory : CSnap.Core.MonoSingleton<LobbyFactory>
{
	private int count;

	private LobbyTimelinePrefabComponent _sceneComp;

	private uint _timelinAnimOutTimer;

	private GameObject _sceneObj;

	private string _sceneHierarchyPath = "Scene/changjing/Lobby01";

	private GameObject _lobbyRoot;

	private List<Material> _lobbyMaterial;

	private List<float> _lobbyDecoMaterialAlpha;

	private List<Material> _lobbyDecoMaterial;

	private float _curRemoveTime;

	private float _hideBgTime = 0.75f;

	private string downloadingMatPath = "Assets/GameRes/GameResMobile/Lobby/Common/Material/M_PreLoadHolo.mat";

	private Material downloadingMat;

	private static GameObject s_lobbyGobjPool;

	private static Dictionary<int, List<GameObject>> s_dicMemberGobjPool = new Dictionary<int, List<GameObject>>();

	private static Dictionary<string, List<GameObject>> s_dicWeaponGobjPool = new Dictionary<string, List<GameObject>>();

	private static Dictionary<string, WeaponVariantPlanData> s_dicWeaponSkinDefaultPool = new Dictionary<string, WeaponVariantPlanData>();

	private static Dictionary<int, List<GameObject>> s_dicVFXGobjPool = new Dictionary<int, List<GameObject>>();

	private static Dictionary<int, RuntimeAnimatorController> s_dicRoleAnimOriginal = new Dictionary<int, RuntimeAnimatorController>();

	private static Dictionary<int, List<GameObject>> s_dicWeaponSkinStageEffect3D = new Dictionary<int, List<GameObject>>();

	private static Dictionary<int, List<GameObject>> s_dicWeaponSkinStageEffect2D = new Dictionary<int, List<GameObject>>();

	private static Dictionary<int, List<GameObject>> s_dicRoleAvatarDecorationGobjPool = new Dictionary<int, List<GameObject>>();

	private static Dictionary<int, List<GameObject>> s_dicUserDecorationGobjPool = new Dictionary<int, List<GameObject>>();

	private static Dictionary<int, List<GameObject>> s_dicUserCardGobjPool = new Dictionary<int, List<GameObject>>();

	private static Dictionary<string, List<GameObject>> s_dicAnimationVFXGobjPool = new Dictionary<string, List<GameObject>>();

	public static Dictionary<string, RuntimeAnimatorController> s_dicWeaponAnimOverride = new Dictionary<string, RuntimeAnimatorController>();

	private static Dictionary<Material, bool> m_BrokenOriginShaderState;

	private static Shader m_CharacterShader;

	private static Shader m_CharacterTransShader;

	private static Shader m_NoDCShader;

	public static int s_LayerFirstPerson;

	public const string KSKIN_WEAPONVFX_TRANSFORM = "Weapon";

	public const string KDECORATION_TRAILING_SOCKET = "TrailingEffect";

	private static int m_BaseMapID;

	private static int m_NormalMapID;

	private static int m_RMOMapID;

	private static Dictionary<Texture, Texture> m_ChangedTextures;

	private static Dictionary<EItemQuality, Sprite> m_qualityStarSmall;

	private static Dictionary<EItemQuality, Sprite> m_qualityStarBig;

	public void CreateLobbyPool()
	{
		if (s_lobbyGobjPool == null)
		{
			s_lobbyGobjPool = new GameObject();
			s_lobbyGobjPool.name = "LobbyPool";
			s_lobbyGobjPool.SetActive(value: false);
			s_dicMemberGobjPool.Clear();
			s_dicWeaponGobjPool.Clear();
			s_dicVFXGobjPool.Clear();
			s_dicAnimationVFXGobjPool.Clear();
			s_dicRoleAnimOriginal.Clear();
			s_dicWeaponAnimOverride.Clear();
			s_dicWeaponSkinDefaultPool.Clear();
			s_dicWeaponSkinStageEffect3D.Clear();
			s_dicWeaponSkinStageEffect2D.Clear();
			s_dicRoleAvatarDecorationGobjPool.Clear();
			s_dicUserDecorationGobjPool.Clear();
			s_dicUserCardGobjPool.Clear();
			CSnap.Core.MonoSingleton<TimelineManager>.Instance.ClearAll();
			m_NoDCShader = Shader.Find("gf_shader/vfx/NoDC");
			s_LayerFirstPerson = LayerMask.NameToLayer("GamePlay/Layer_FirstPerson");
			m_BaseMapID = Shader.PropertyToID("_BaseMap");
			m_NormalMapID = Shader.PropertyToID("_BumpMap");
			m_RMOMapID = Shader.PropertyToID("_RMOTex");
			CreateQualityTexture();
		}
		RoleDetailsGoController.Instance.ClearAll();
	}

	public void Release()
	{
		Dispose();
	}

	protected override void Dispose()
	{
		try
		{
			foreach (KeyValuePair<int, List<GameObject>> item in s_dicMemberGobjPool)
			{
				for (int i = 0; i < item.Value.Count; i++)
				{
					if (item.Value.get_Item(i) != null)
					{
						UnityEngine.Object.Destroy(item.Value.get_Item(i));
					}
				}
			}
			s_dicMemberGobjPool.Clear();
			foreach (KeyValuePair<string, List<GameObject>> item2 in s_dicWeaponGobjPool)
			{
				for (int j = 0; j < item2.Value.Count; j++)
				{
					if (item2.Value.get_Item(j) != null)
					{
						UnityEngine.Object.Destroy(item2.Value.get_Item(j));
					}
				}
			}
			s_dicWeaponGobjPool.Clear();
			foreach (KeyValuePair<int, List<GameObject>> item3 in s_dicVFXGobjPool)
			{
				for (int k = 0; k < item3.Value.Count; k++)
				{
					if (item3.Value.get_Item(k) != null)
					{
						UnityEngine.Object.Destroy(item3.Value.get_Item(k));
					}
				}
			}
			s_dicVFXGobjPool.Clear();
			foreach (KeyValuePair<string, List<GameObject>> item4 in s_dicAnimationVFXGobjPool)
			{
				for (int l = 0; l < item4.Value.Count; l++)
				{
					if (item4.Value.get_Item(l) != null)
					{
						UnityEngine.Object.Destroy(item4.Value.get_Item(l));
					}
				}
			}
			s_dicAnimationVFXGobjPool.Clear();
			s_dicRoleAnimOriginal.Clear();
			s_dicWeaponAnimOverride.Clear();
			foreach (KeyValuePair<string, WeaponVariantPlanData> item5 in s_dicWeaponSkinDefaultPool)
			{
				if (item5.Value.weaponGObj != null)
				{
					UnityEngine.Object.Destroy(item5.Value.weaponGObj);
				}
			}
			s_dicWeaponSkinDefaultPool.Clear();
			foreach (KeyValuePair<int, List<GameObject>> item6 in s_dicWeaponSkinStageEffect3D)
			{
				for (int m = 0; m < item6.Value.Count; m++)
				{
					if (item6.Value.get_Item(m) != null)
					{
						UnityEngine.Object.Destroy(item6.Value.get_Item(m));
					}
				}
			}
			s_dicWeaponSkinStageEffect3D.Clear();
			foreach (KeyValuePair<int, List<GameObject>> item7 in s_dicWeaponSkinStageEffect2D)
			{
				for (int n = 0; n < item7.Value.Count; n++)
				{
					if (item7.Value.get_Item(n) != null)
					{
						UnityEngine.Object.Destroy(item7.Value.get_Item(n));
					}
				}
			}
			s_dicWeaponSkinStageEffect2D.Clear();
			foreach (KeyValuePair<int, List<GameObject>> item8 in s_dicRoleAvatarDecorationGobjPool)
			{
				for (int num = 0; num < item8.Value.Count; num++)
				{
					if (item8.Value.get_Item(num) != null)
					{
						UnityEngine.Object.Destroy(item8.Value.get_Item(num));
					}
				}
			}
			s_dicRoleAvatarDecorationGobjPool.Clear();
			ClearDecoration();
			s_dicUserDecorationGobjPool.Clear();
			foreach (KeyValuePair<int, List<GameObject>> item9 in s_dicUserCardGobjPool)
			{
				for (int num2 = 0; num2 < item9.Value.Count; num2++)
				{
					if (item9.Value.get_Item(num2) != null)
					{
						UnityEngine.Object.Destroy(item9.Value.get_Item(num2));
					}
				}
			}
			s_dicUserCardGobjPool.Clear();
			CSnap.Core.MonoSingleton<TimelineManager>.Instance.ClearAll();
			if (_sceneComp != null)
			{
				AssetFacade4Lobby.DestroyGameObject(_sceneComp.gameObject);
			}
			ClearQualityTexture();
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
	}

	public void ClearDecoration()
	{
		foreach (KeyValuePair<int, List<GameObject>> item in s_dicUserDecorationGobjPool)
		{
			foreach (GameObject item2 in item.Value)
			{
				if (item2 != null)
				{
					UnityEngine.Object.Destroy(item2);
				}
			}
			item.Value.Clear();
		}
	}

	private void CreateQualityTexture()
	{
		ClearQualityTexture();
		if (m_qualityStarBig == null)
		{
			m_qualityStarBig = new Dictionary<EItemQuality, Sprite>();
		}
		if (m_qualityStarSmall == null)
		{
			m_qualityStarSmall = new Dictionary<EItemQuality, Sprite>();
		}
		LoadQualityIcon(EItemQuality.White);
		LoadQualityIcon(EItemQuality.Green);
		LoadQualityIcon(EItemQuality.Blue);
		LoadQualityIcon(EItemQuality.Purple);
		LoadQualityIcon(EItemQuality.Golden);
	}

	private void LoadQualityIcon(EItemQuality quality)
	{
		int num = 0;
		Icon icon = PbConfigManager.GetTables().TBIcon.Get(quality switch
		{
			EItemQuality.White => 220000, 
			EItemQuality.Green => 220001, 
			EItemQuality.Blue => 220002, 
			EItemQuality.Purple => 220003, 
			EItemQuality.Golden => 220004, 
			_ => 220000, 
		});
		if (icon != null)
		{
			m_qualityStarBig.set_Item(quality, AssetFacade4Lobby.LoadSprite(icon.SpritePath));
			m_qualityStarSmall.set_Item(quality, AssetFacade4Lobby.LoadSprite(icon.IconPath));
		}
	}

	private void ClearQualityTexture()
	{
		if (m_qualityStarBig != null)
		{
			m_qualityStarBig.Clear();
			m_qualityStarBig = null;
		}
		if (m_qualityStarSmall != null)
		{
			m_qualityStarSmall.Clear();
			m_qualityStarBig = null;
		}
	}

	public void RecycleLobbyGobj(LobbyMemberGObjInfo info, bool returnToPool = true)
	{
		if (info == null)
		{
			return;
		}
		if (info.IsRoleLoaded() && info.IsWeaponLoaded())
		{
			info.bNeedRecycle = true;
			info.ClearData();
			if (info.role != null)
			{
				RecycleRoleGobj(info.role, returnToPool);
			}
			RecycleWeaponGobj(info.weapon_1, returnToPool);
			info.weapon_1 = null;
			RecycleWeaponGobj(info.weapon_2, returnToPool);
			info.weapon_2 = null;
			RecycleRoleAD(info);
			RecycleRoleTE(info);
			info = null;
		}
		else
		{
			info.bNeedRecycle = true;
		}
	}

	public void RecycleRoleGobj(LobbyRoleGObjInfo info, bool returnToPool = true)
	{
		if (info != null)
		{
			if (info.gObj != null && info.bLoadFinished)
			{
				RecycleRoleObj(info, returnToPool);
				info = null;
			}
			else
			{
				info.bNeedRecycle = true;
			}
		}
	}

	public void RecycleRoleObj(LobbyRoleGObjInfo info, bool returnToPool = true)
	{
		info.ClearData();
		info.gObj.SetActive(value: false);
		RecycleGameObject(info.gObj, info.roleSkinIdLoaded, s_dicMemberGobjPool, s_lobbyGobjPool, returnToPool);
		if (info.roleSkinId == info.roleSkinIdLoaded)
		{
			info.bNeedRecycle = false;
		}
	}

	public void RecycleWeaponGobj(LobbyWeaponGObjInfo info, bool returnToPool = true)
	{
		if (info != null)
		{
			if (info.mainWeapon != null && info.bLoadFinished)
			{
				RecycleWeaponObj(info, returnToPool);
				info.mainWeapon = null;
				info.dualWeapon = null;
				info = null;
			}
			else
			{
				info.bNeedRecycle = true;
			}
		}
	}

	public void RecycleWeaponObj(LobbyWeaponGObjInfo info, bool returnToPool = true)
	{
		if (info.weaponSkinId == info.weaponSkinLoadedId)
		{
			info.bNeedRecycle = false;
		}
		info.ClearData();
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(info.weaponSkinLoadedId);
		if (weaponSkin == null)
		{
			return;
		}
		WeaponPersistenceConfigComponentData weaponConfigData = UIUtils.GetWeaponConfigData(weaponSkin.ResourceId);
		if (weaponConfigData == null)
		{
			return;
		}
		if (info.mainWeapon != null && info.mainWeapon.gObj != null)
		{
			info.mainWeapon.gObj.name = weaponConfigData.MeshAssetName4Lobby + " " + info.weaponSkinLoadedId;
			RecycleGameObject(info.mainWeapon.gObj, GetWeaponSkinKey(info.weaponSkinLoadedId), s_dicWeaponGobjPool, s_lobbyGobjPool, returnToPool);
		}
		if (info.bIsDual && info.dualWeapon != null && info.dualWeapon.gObj != null)
		{
			info.dualWeapon.gObj.name = weaponConfigData.MeshAssetName4Lobby + " " + info.weaponSkinLoadedId;
			RecycleGameObject(info.dualWeapon.gObj, GetWeaponSkinKey(info.weaponSkinLoadedId, bIsDual: true), s_dicWeaponGobjPool, s_lobbyGobjPool, returnToPool);
		}
		if (info.normalVFXList != null)
		{
			for (int i = 0; i < info.normalVFXList.Count; i++)
			{
				RecycleVFXGObj(info.normalVFXList.get_Item(i), returnToPool);
			}
			info.normalVFXList = null;
		}
	}

	public void RecycleVFXGObj(LobbyVFXGObjInfo info, bool returnToPool = true)
	{
		RecycleGameObject(info.gObj, info.vfxId, s_dicVFXGobjPool, s_lobbyGobjPool, returnToPool);
	}

	public void RecycleLobbyRoleAnimEffectGObj(LobbyRoleAnimationEffect info, bool returnToPool = true)
	{
		RecycleGameObject(info.gObj, info.vfxName, s_dicAnimationVFXGobjPool, s_lobbyGobjPool, returnToPool);
	}

	public void RecycleWeaponSkinStageEffect(LobbyWeaponSkinStageEffectInfo info, bool returnToPool = true)
	{
		Dictionary<int, List<GameObject>> poolDictionary = ((info.type == 0) ? s_dicWeaponSkinStageEffect3D : s_dicWeaponSkinStageEffect2D);
		RecycleGameObject(info.gObj, info.weaponSkinId, poolDictionary, s_lobbyGobjPool, returnToPool);
	}

	public void RecycleRoleAD(LobbyMemberGObjInfo info)
	{
		RecycleRoleAvatarDecoration(ref info.headAD);
		info.headAD = default;
		RecycleRoleAvatarDecoration(ref info.backAD);
		info.backAD = default;
		RecycleRoleAvatarDecoration(ref info.shoulderAD);
		info.shoulderAD = default;
	}

	public void RecycleRoleAvatarDecoration(ref LobbyRoleAvatarDecorationInfo info, bool returnToPool = true)
	{
		RecycleGameObject(info.gObj, info.id, s_dicRoleAvatarDecorationGobjPool, s_lobbyGobjPool, returnToPool);
		if (info.listVFXInfo != null)
		{
			foreach (LobbyVFXGObjInfo item in info.listVFXInfo)
			{
				RecycleVFXGObj(item);
			}
			info.listVFXInfo.Clear();
		}
		info = default;
	}

	public void RecycleRoleTE(LobbyMemberGObjInfo info)
	{
		RecycleTrailingEffectInfo(info.trailingInfo);
	}

	public void RecycleTrailingEffectInfo(LobbyRoleTrailingEffectInfo info)
	{
		if (info.listVFXInfo != null)
		{
			foreach (LobbyVFXGObjInfo item in info.listVFXInfo)
			{
				RecycleVFXGObj(item);
			}
			info.listVFXInfo.Clear();
		}
		RecycleVFXGObj(info.speedyVFXInfo);
		info.speedyVFXInfo = default;
	}

	public void RecycleUserDecorationList(List<LobbyUserDecorationInfo> info)
	{
		foreach (LobbyUserDecorationInfo item in info)
		{
			RecycleUserDecoration(item);
		}
	}

	public void RecycleUserDecoration(LobbyUserDecorationInfo info, bool returnToPool = true)
	{
		RecycleGameObject(info.gObj, info.id, s_dicUserDecorationGobjPool, s_lobbyGobjPool, returnToPool && Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 3);
	}

	public void RecycleUserCard(LobbyUserCardInfo info)
	{
		RecycleGameObject(info.gObj, info.id, s_dicUserCardGobjPool, s_lobbyGobjPool);
	}

	private void RecycleGameObject<T>(GameObject gObj, T id, Dictionary<T, List<GameObject>> poolDictionary, GameObject parentGameObject = null, bool returnToPool = true)
	{
		returnToPool = false;
		if (gObj == null)
		{
			return;
		}
		if (!returnToPool)
		{
			AssetFacade4Lobby.DestroyGameObject(gObj);
			return;
		}
		if (poolDictionary.TryGetValue(id, out var value))
		{
			value.Add(gObj);
		}
		else
		{
			value = new List<GameObject> { gObj };
			poolDictionary.set_Item(id, value);
		}
		if (parentGameObject != null)
		{
			gObj.transform.SetParent(parentGameObject.transform);
		}
	}

	public int GetRoleSkinId(int roleBaseId, int roleSkinId)
	{
		Tables tables = PbConfigManager.GetTables();
		if (roleSkinId == 0)
		{
			RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get(roleBaseId);
			if (roleBaseConfig != null)
			{
				roleSkinId = roleBaseConfig.InitialSkin;
			}
		}
		if (!HasRoleAssetLoaded(roleSkinId))
		{
			return tables.TbRoleBase.Get(roleBaseId).InitialSkin;
		}
		return roleSkinId;
	}

	public int GetWeaponId(int weaponSkinId)
	{
		if (weaponSkinId == 0)
		{
			return 0;
		}
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(weaponSkinId);
		if (weaponSkin == null)
		{
			Log.Error($"TbWeaponSkin Error : {weaponSkinId}");
			return 0;
		}
		WeaponPersistenceConfigComponentData weaponConfigData = UIUtils.GetWeaponConfigData(weaponSkin.ResourceId);
		if (weaponConfigData == null)
		{
			Log.Error($"TbWeaponPersistenceConfigInstantData Error tbWeaponSkin.ResourceId:{weaponSkin.ResourceId}");
			return 0;
		}
		if (AssetManagerSetting.LoadSetting().IsUseSubpackage() && !AssetCtrl.CanLoadTemp(weaponConfigData.MeshAssetName4Lobby))
		{
			return weaponSkin.WeaponId;
		}
		return weaponSkinId;
	}

	public void GetRoleObjAsync(int roleSkinId, Action<GameObject, bool> callBack)
	{
		if (s_dicMemberGobjPool.TryGetValue(roleSkinId, out var value) && value.Count > 0)
		{
			GameObject arg = value.get_Item(0);
			value.RemoveAt(0);
			callBack(arg, arg2: false);
		}
		else
		{
			CreateRoleObjAsync(roleSkinId, callBack);
		}
	}

	public void GetRoleGObj(int roleSkinId, Action<GameObject, bool> callBack)
	{
		if (s_dicMemberGobjPool.TryGetValue(roleSkinId, out var value) && value.Count > 0)
		{
			GameObject arg = value.get_Item(0);
			value.RemoveAt(0);
			callBack(arg, arg2: false);
		}
		else
		{
			CreateRoleObj(roleSkinId, callBack);
		}
	}

	private void CreateRoleObjAsync(int roleSkinId, Action<GameObject, bool> callBack)
	{
		bool isCreateNew = true;
		if (roleSkinId == 0)
		{
			callBack(null, isCreateNew);
			return;
		}
		Tables tables = PbConfigManager.GetTables();
		RoleSkin roleSkin = tables.TbRoleSkin.Get(roleSkinId);
		roleSkin = tables.TbRoleSkin.Get(roleSkinId);
		RoleAvatarConfig roleAvatarConfig = tables.TbRoleAvatar.Get(roleSkin.AvatarId);
		if (roleAvatarConfig == null)
		{
			Debug.LogError($"Can't find RoleAvatar by roleSkinId = {roleSkin.AvatarId}");
			callBack(null, isCreateNew);
		}
		else
		{
			AssetFacade4Lobby.AsyncInstantiateGameObject(roleAvatarConfig.Lobbyassetname, OnLoaded);
		}
		void OnLoaded(GameObject gObj, object arg)
		{
			callBack(gObj, isCreateNew);
		}
	}

	private void CreateRoleObj(int roleSkinId, Action<GameObject, bool> callBack)
	{
		bool arg = true;
		Tables tables = PbConfigManager.GetTables();
		RoleSkin roleSkin = tables.TbRoleSkin.Get(roleSkinId);
		if (roleSkin == null)
		{
			Debug.LogError($"Can't find RoleSkin by roleSkinId = {roleSkinId}");
			callBack(null, arg);
		}
		roleSkin = tables.TbRoleSkin.Get(roleSkinId);
		RoleAvatarConfig roleAvatarConfig = tables.TbRoleAvatar.Get(roleSkin.AvatarId);
		if (roleAvatarConfig == null)
		{
			Debug.LogError($"Can't find RoleAvatar by roleSkinId = {roleSkin.AvatarId}");
			callBack(null, arg);
		}
		GameObject arg2 = AssetFacade4Lobby.InstantiateGameObject(roleAvatarConfig.Lobbyassetname);
		callBack(arg2, arg);
	}

	private GameObject CreateRoleGObjCb(int roleSkinId, GameObject roleGObj)
	{
		if (roleGObj == null)
		{
			return null;
		}
		GameObject gameObject = new GameObject("collider");
		gameObject.transform.SetParent(roleGObj.transform);
		gameObject.layer = LayerMask.NameToLayer("GamePlay/Layer_Pawn");
		CapsuleCollider capsuleCollider = gameObject.AddComponent<CapsuleCollider>();
		capsuleCollider.center = new Vector3(0f, 0.75f, 0f);
		capsuleCollider.radius = 0.2f;
		capsuleCollider.height = 1.8f;
		Animator component = roleGObj.GetComponent<Animator>();
		if (component != null)
		{
			s_dicRoleAnimOriginal.set_Item(roleSkinId, component.runtimeAnimatorController);
		}
		return roleGObj;
	}

	private GameObject CreateRoleObj(int roleSkinId)
	{
		Tables tables = PbConfigManager.GetTables();
		RoleSkin roleSkin = tables.TbRoleSkin.Get(roleSkinId);
		if (roleSkin == null)
		{
			Debug.LogError($"Can't find RoleSkin by roleSkinId = {roleSkinId}");
			return null;
		}
		roleSkin = tables.TbRoleSkin.Get(roleSkinId);
		RoleAvatarConfig roleAvatarConfig = tables.TbRoleAvatar.Get(roleSkin.AvatarId);
		if (roleAvatarConfig == null)
		{
			Debug.LogError($"Can't find RoleAvatar by roleSkinId = {roleSkin.AvatarId}");
			return null;
		}
		GameObject roleGObj = AssetFacade4Lobby.InstantiateGameObject(roleAvatarConfig.Lobbyassetname);
		return CreateRoleGObjCb(roleSkinId, roleGObj);
	}

	private void CreateRoleObjAsync(int roleSkinId, Action<GameObject> callBack)
	{
		if (roleSkinId == 0)
		{
			callBack(null);
			return;
		}
		Tables tables = PbConfigManager.GetTables();
		RoleSkin roleSkin = tables.TbRoleSkin.Get(roleSkinId);
		roleSkin = tables.TbRoleSkin.Get(roleSkinId);
		RoleAvatarConfig roleAvatarConfig = tables.TbRoleAvatar.Get(roleSkin.AvatarId);
		if (roleAvatarConfig == null)
		{
			Debug.LogError($"Can't find RoleAvatar by roleSkinId = {roleSkin.AvatarId}");
			callBack(null);
		}
		else
		{
			AssetFacade4Lobby.AsyncInstantiateGameObject(roleAvatarConfig.Lobbyassetname, OnLoaded);
		}
		void OnLoaded(GameObject gObj, object arg)
		{
			CreateRoleGObjCb(roleSkinId, gObj);
			callBack(gObj);
		}
	}

	private GameObject GetRoleGObj(int roleSkinId)
	{
		return GetFromPoolOrCreate(s_dicMemberGobjPool, roleSkinId, () => CreateRoleObj(roleSkinId));
	}

	private void GetRoleObjAsync(int roleSkinId, Action<GameObject> callBack)
	{
		if (s_dicMemberGobjPool.TryGetValue(roleSkinId, out var value) && value.Count > 0)
		{
			GameObject obj = value.get_Item(0);
			value.RemoveAt(0);
			callBack(obj);
		}
		else
		{
			CreateRoleObjAsync(roleSkinId, callBack);
		}
	}

	private GameObject CreateWeaponGObjCb(int weaponSkinId, GameObject weaponGObj, bool bIsDual)
	{
		if (weaponGObj == null)
		{
			Log.Error($"LobbyWeaponError: {weaponSkinId}");
			return null;
		}
		weaponGObj.SetLayerRecursively(s_LayerFirstPerson);
		string weaponSkinKey = GetWeaponSkinKey(weaponSkinId, bIsDual);
		if (!s_dicWeaponSkinDefaultPool.ContainsKey(weaponSkinKey))
		{
			WeaponVariantPlanData weaponVariantPlanData = new WeaponVariantPlanData();
			Renderer[] componentsInChildren = weaponGObj.GetComponentsInChildren<Renderer>();
			weaponVariantPlanData.arySubArea = new string[componentsInChildren.Length];
			weaponVariantPlanData.aryMaterial = new Material[componentsInChildren.Length];
			int i = 0;
			for (int num = componentsInChildren.Length; i < num; i++)
			{
				Renderer renderer = componentsInChildren[i];
				if (renderer is MeshRenderer)
				{
					weaponVariantPlanData.arySubArea[i] = Regex.Replace(renderer.GetComponent<MeshFilter>().sharedMesh.name, "_lod.*", string.Empty);
					weaponVariantPlanData.aryMaterial[i] = renderer.sharedMaterial;
				}
				else if (renderer is SkinnedMeshRenderer)
				{
					weaponVariantPlanData.arySubArea[i] = Regex.Replace((renderer as SkinnedMeshRenderer).sharedMesh.name, "_lod.*", string.Empty);
					weaponVariantPlanData.aryMaterial[i] = renderer.sharedMaterial;
				}
			}
			s_dicWeaponSkinDefaultPool.set_Item(weaponSkinKey, weaponVariantPlanData);
		}
		return weaponGObj;
	}

	private void CreateWeaponGObj(int weaponSkinId, Action<GameObject, bool, bool> callBack, bool bIsDual)
	{
		bool arg = true;
		if (weaponSkinId == 0)
		{
			callBack(null, arg, bIsDual);
			return;
		}
		if (UIUtils.GetWeaponConfigData(PbConfigManager.GetTables().TbWeaponSkin.Get(weaponSkinId).ResourceId) == null)
		{
			callBack(null, arg, bIsDual);
			return;
		}
		GameObject arg2 = AssetFacade4Lobby.InstantiateGameObject(GetWeaponPrefabPath(weaponSkinId, bIsDual));
		callBack(arg2, arg, bIsDual);
	}

	private void CreateWeaponGObjAsync(int weaponSkinId, Action<GameObject, bool, bool> callBack, bool bIsDual)
	{
		bool isCreateNew = true;
		if (weaponSkinId == 0)
		{
			callBack(null, isCreateNew, bIsDual);
		}
		else
		{
			AssetFacade4Lobby.AsyncInstantiateGameObject(GetWeaponPrefabPath(weaponSkinId, bIsDual), OnLoaded);
		}
		void OnLoaded(GameObject gObj, object arg)
		{
			CreateWeaponGObjCb(weaponSkinId, gObj, bIsDual);
			callBack(gObj, isCreateNew, bIsDual);
		}
	}

	public WeaponDataConfig GetWeaponDataCfg(int weaponSkinId)
	{
		Tables tables = PbConfigManager.GetTables();
		WeaponSkin weaponSkin = tables.TbWeaponSkin.Get(weaponSkinId);
		if (weaponSkin == null)
		{
			return null;
		}
		return tables.TbWeaponDataConfig.Get(weaponSkin.ResourceId);
	}

	private string GetWeaponPrefabPath(int weaponSkinId, bool isDual)
	{
		WeaponDataConfig weaponDataCfg = GetWeaponDataCfg(weaponSkinId);
		if (weaponDataCfg == null)
		{
			return null;
		}
		Tables tables = PbConfigManager.GetTables();
		List<string> list = (isDual ? weaponDataCfg.LobbyPrefabL : weaponDataCfg.LobbyPrefabR);
		if (list != null && list.Count > 0)
		{
			return list.get_Item(0);
		}
		return UIUtils.GetWeaponConfigData(tables.TbWeaponSkin.Get(weaponSkinId).ResourceId).MeshAssetName4Lobby;
	}

	public string GetWeaponSocketName(int weaponSkinId, bool isDual)
	{
		WeaponDataConfig weaponDataCfg = GetWeaponDataCfg(weaponSkinId);
		if (weaponDataCfg == null)
		{
			return null;
		}
		Tables tables = PbConfigManager.GetTables();
		List<string> list = (isDual ? weaponDataCfg.LobbyPrefabL : weaponDataCfg.LobbyPrefabR);
		if (list != null && list.Count > 1)
		{
			return list.get_Item(1);
		}
		WeaponPersistenceConfigComponentData weaponConfigData = UIUtils.GetWeaponConfigData(tables.TbWeaponSkin.Get(weaponSkinId).ResourceId);
		if (!isDual)
		{
			return weaponConfigData.WeaponSocketName;
		}
		return weaponConfigData.WeaponSocketNameL;
	}

	public Dictionary<int, string> GetWeaponNormalVFXSocketName(int weaponSkinId, bool isDual)
	{
		WeaponDataConfig weaponDataCfg = GetWeaponDataCfg(weaponSkinId);
		if (weaponDataCfg == null)
		{
			return null;
		}
		PbConfigManager.GetTables();
		Dictionary<int, string> dictionary = (isDual ? weaponDataCfg.LobbyNormalVFXL : weaponDataCfg.LobbyNormalVFXR);
		if (dictionary != null && dictionary.Count > 0)
		{
			return dictionary;
		}
		return null;
	}

	public void GetWeaponGObjAsync(int weaponSkinId, Action<GameObject, bool, bool> callBack, bool bIsDual = false)
	{
		if (s_dicWeaponGobjPool.TryGetValue(GetWeaponSkinKey(weaponSkinId, bIsDual), out var value) && value.Count > 0)
		{
			GameObject arg = value.get_Item(0);
			value.RemoveAt(0);
			callBack(arg, arg2: false, bIsDual);
		}
		else
		{
			CreateWeaponGObjAsync(weaponSkinId, callBack, bIsDual);
		}
	}

	public string GetWeaponSkinKey(int weaponSkinId, bool bIsDual = false)
	{
		if (!bIsDual)
		{
			return $"{weaponSkinId}";
		}
		return $"{weaponSkinId}_Dual";
	}

	public void GetWeaponGObj(int weaponSkinId, Action<GameObject, bool, bool> callBack, bool bIsDual = false)
	{
		if (s_dicWeaponGobjPool.TryGetValue(GetWeaponSkinKey(weaponSkinId, bIsDual), out var value) && value.Count > 0)
		{
			GameObject arg = value.get_Item(0);
			value.RemoveAt(0);
			callBack(arg, arg2: false, bIsDual);
		}
		else
		{
			CreateWeaponGObj(weaponSkinId, callBack, bIsDual);
		}
	}

	private GameObject CreateNewVFXGObj(int vfxId)
	{
		if (vfxId == 0)
		{
			return null;
		}
		TBVFXBean tBVFXBean = PbConfigManager.GetTables().TBVFXConfig.Get(vfxId);
		if (tBVFXBean == null)
		{
			return null;
		}
		return AssetFacade4Lobby.InstantiateGameObject(tBVFXBean.AssetName);
	}

	private GameObject GetVFXGObj(int vfxId)
	{
		return GetFromPoolOrCreate(s_dicVFXGobjPool, vfxId, () => CreateNewVFXGObj(vfxId));
	}

	private GameObject CreateNewVFXGObjByName(string vfxName)
	{
		return AssetFacade4Lobby.InstantiateGameObject(vfxName);
	}

	private GameObject GetVfxGObjByName(string vfxName)
	{
		if (s_dicAnimationVFXGobjPool.TryGetValue(vfxName, out var value) && value.Count > 0)
		{
			GameObject result = value.get_Item(0);
			value.RemoveAt(0);
			return result;
		}
		return CreateNewVFXGObjByName(vfxName);
	}

	private GameObject CreateNewWeaponSkinStageEffect(int weaponSkinId, int type)
	{
		if (weaponSkinId == 0)
		{
			return null;
		}
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(weaponSkinId);
		if (type == 0 && !string.IsNullOrEmpty(weaponSkin.StageEffect))
		{
			return AssetFacade4Lobby.InstantiateGameObject(weaponSkin.StageEffect);
		}
		if (type == 1 && !string.IsNullOrEmpty(weaponSkin.GraphicEffect))
		{
			return AssetFacade4Lobby.InstantiateGameObject(weaponSkin.GraphicEffect);
		}
		return null;
	}

	private GameObject GetWeaponSkinStageEffect(int weaponSkinId, int type)
	{
		Dictionary<int, List<GameObject>> poolDict = ((type == 0) ? s_dicWeaponSkinStageEffect3D : s_dicWeaponSkinStageEffect2D);
		return GetFromPoolOrCreate(poolDict, weaponSkinId, () => CreateNewWeaponSkinStageEffect(weaponSkinId, type));
	}

	private GameObject CreateNewRoleAvatarDecorationInfo(int id)
	{
		AvatarDecoration avatarDecoration = PbConfigManager.GetTables().TbAvatarDecoration.Get(id);
		if (avatarDecoration != null)
		{
			GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject(avatarDecoration.LobbyResourceName);
			if (gameObject != null)
			{
				gameObject.SetLayerRecursively(s_LayerFirstPerson);
			}
			return gameObject;
		}
		Debug.LogError($"TbAvatarDecoration Null ID : {id}");
		return null;
	}

	public GameObject GetRoleAvatarDecorationGObj(int id)
	{
		return GetFromPoolOrCreate(s_dicRoleAvatarDecorationGobjPool, id, () => CreateNewRoleAvatarDecorationInfo(id));
	}

	private GameObject CreateNewUserDecoration(int id, Transform parent)
	{
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(id);
		if (decorationConfig != null)
		{
			return AssetFacadeAdapter.InstantiateGameObject(decorationConfig.Prefab, parent);
		}
		Debug.LogError($"TbDecoration Null {id}");
		return null;
	}

	private GameObject GetUserDecorationGObj(int id, Transform parent)
	{
		return GetFromPoolOrCreate(s_dicUserDecorationGobjPool, id, () => CreateNewUserDecoration(id, parent));
	}

	private GameObject CreateNewUserCard(int id, Transform parent)
	{
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(id);
		if (decorationConfig != null)
		{
			return AssetFacade4Lobby.InstantiateGameObject(decorationConfig.Prefab + "_Bg", parent);
		}
		Debug.LogError($"TbDecoration Null {id}");
		return null;
	}

	private GameObject GetUserCardGobj(int id, Transform parent)
	{
		return GetFromPoolOrCreate(s_dicUserCardGobjPool, id, () => CreateNewUserCard(id, parent));
	}

	private GameObject GetFromPoolOrCreate(Dictionary<int, List<GameObject>> poolDict, int id, Func<GameObject> createFunc)
	{
		if (poolDict.TryGetValue(id, out var value) && value.Count > 0)
		{
			GameObject result = value.get_Item(0);
			value.RemoveAt(0);
			return result;
		}
		return createFunc();
	}

	public bool HasRoleAssetLoaded(int roleSkinId)
	{
		Tables tables = PbConfigManager.GetTables();
		if (AssetManagerSetting.LoadSetting().IsUseSubpackage())
		{
			RoleSkin roleSkin = tables.TbRoleSkin.Get(roleSkinId);
			if (roleSkin != null)
			{
				return AssetCtrl.CanLoadTemp(tables.TbRoleAvatar.Get(roleSkin.AvatarId).Lobbyassetname);
			}
		}
		return true;
	}

	public LobbyMemberGObjInfo PopLobbyGobj(int roleBaseId, int roleSkinId, int weaponSkinId, Vector3 position, Vector3 rotation, Vector3 scale)
	{
		if (roleBaseId == 0)
		{
			return null;
		}
		Tables tables = PbConfigManager.GetTables();
		ModelRole model = ModelFacade4All.GetModel<ModelRole>();
		ModelSkin model2 = ModelFacade4All.GetModel<ModelSkin>();
		RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get(roleBaseId);
		bool flag = model.TryGetRole(roleBaseId, out var role);
		if (roleSkinId == 0)
		{
			roleSkinId = ((flag && role.usingSkin != 0) ? role.usingSkin : roleBaseConfig.InitialSkin);
		}
		if (weaponSkinId == 0)
		{
			weaponSkinId = ((((weaponSkinId == 0) & flag) && role.usingWeaponSkin != 0) ? role.usingWeaponSkin : roleBaseConfig.InitEquip.get_Item(0));
		}
		bool roleSkinBreaking = model2.GetRoleSkinBreaking(roleSkinId);
		return PopRoleWithWeaponGobj(roleBaseId, position, rotation, scale, roleSkinId, roleSkinBreaking, weaponSkinId);
	}

	public LobbyMemberGObjInfo PopLobbyGobjAsync(int roleBaseId, int roleSkinId, int weaponSkinId, Vector3 position, Vector3 rotation, Vector3 scale, Action<LobbyMemberGObjInfo> callback, bool loadRoleSubpackage = true, bool loadWeaponSubpackage = false)
	{
		if (roleBaseId == 0)
		{
			return null;
		}
		Tables tables = PbConfigManager.GetTables();
		ModelRole model = ModelFacade4All.GetModel<ModelRole>();
		ModelSkin model2 = ModelFacade4All.GetModel<ModelSkin>();
		RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get(roleBaseId);
		bool flag = model.TryGetRole(roleBaseId, out var role);
		if (roleSkinId == 0)
		{
			roleSkinId = ((flag && role.usingSkin != 0) ? role.usingSkin : roleBaseConfig.InitialSkin);
		}
		if (weaponSkinId == 0)
		{
			weaponSkinId = ((((weaponSkinId == 0) & flag) && role.usingWeaponSkin != 0) ? role.usingWeaponSkin : roleBaseConfig.InitEquip.get_Item(0));
		}
		bool roleSkinBreaking = model2.GetRoleSkinBreaking(roleSkinId);
		return PopRoleWithWeaponGobjAsync(roleBaseId, position, rotation, scale, roleSkinId, roleSkinBreaking, weaponSkinId, 0, callback, loadRoleSubpackage, loadWeaponSubpackage);
	}

	public LobbyMemberGObjInfo PopRoleWithWeaponGobj(int roleBaseId, Vector3 position, Vector3 rotation, Vector3 scale, int roleSkinId = 0, bool isBroken = false, int weaponSkinId = 0, int weaponSkinId_2 = 0)
	{
		Tables tables = PbConfigManager.GetTables();
		if (roleBaseId == 0)
		{
			return null;
		}
		ModelRole model = ModelFacade4All.GetModel<ModelRole>();
		ModelFacade4All.GetModel<ModelSkin>();
		RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get(roleBaseId);
		bool flag = model.TryGetRole(roleBaseId, out var role);
		if (roleSkinId == 0)
		{
			roleSkinId = ((flag && role.usingSkin != 0) ? role.usingSkin : roleBaseConfig.InitialSkin);
		}
		if (weaponSkinId == 0)
		{
			weaponSkinId = ((((weaponSkinId == 0) & flag) && role.usingWeaponSkin != 0) ? role.usingWeaponSkin : roleBaseConfig.InitEquip.get_Item(0));
		}
		return new LobbyMemberGObjInfo(roleBaseId, position, rotation, scale, roleSkinId, isBroken, weaponSkinId, weaponSkinId_2, null, bIsAsync: false, loadRoleSubpackage: false);
	}

	public void BindWeaponGobjOnRole(LobbyRoleGObjInfo roleGObjInfo, LobbyWeaponGObjInfo weaponGObjInfo)
	{
		if (roleGObjInfo.gObj != null && weaponGObjInfo.mainWeapon != null)
		{
			AddWeaponToRole(roleGObjInfo, weaponGObjInfo, isDual: false);
			if (weaponGObjInfo.bIsDual)
			{
				AddWeaponToRole(roleGObjInfo, weaponGObjInfo, isDual: true);
			}
			Animator animator = roleGObjInfo.animator;
			if (animator != null)
			{
				animator.writeDefaultValuesOnDisable = true;
				animator.Rebind();
			}
		}
	}

	private void AddWeaponToRole(LobbyRoleGObjInfo roleGObjInfo, LobbyWeaponGObjInfo weaponGObjInfo, bool isDual)
	{
		WeaponGObj weaponGObj = (isDual ? weaponGObjInfo.dualWeapon : weaponGObjInfo.mainWeapon);
		string weaponSocketName = GetWeaponSocketName(weaponGObjInfo.weaponSkinLoadedId, isDual);
		string text = (isDual ? "WeaponRoot_L" : "WeaponRoot");
		TransformSocketMap socketMap = roleGObjInfo.socketMap;
		if (weaponGObj.gObj != null && socketMap.m_SocketMap.TryGetValue(weaponSocketName, out var value))
		{
			weaponGObj.gObj.name = text;
			weaponGObj.gObj.transform.SetParent(value);
			weaponGObj.gObj.transform.localPosition = Vector3.zero;
			weaponGObj.gObj.transform.localEulerAngles = Vector3.zero;
			weaponGObj.gObj.transform.localScale = Vector3.one;
		}
		if (roleGObjInfo.fakeShadow != null && weaponGObj.socketMap != null && weaponGObj.socketMap.m_SkinedMeshRendererList.Count > 0)
		{
			for (int i = 0; i < weaponGObj.socketMap.m_SkinedMeshRendererList.Count; i++)
			{
				roleGObjInfo.fakeShadow.m_Renderers.Add(weaponGObj.socketMap.m_SkinedMeshRendererList.get_Item(i));
			}
		}
	}

	public void UnBindWeaponOnRole(LobbyWeaponGObjInfo weaponGObjInfo)
	{
		if (weaponGObjInfo.mainWeapon != null)
		{
			weaponGObjInfo.mainWeapon.gObj.transform.SetParent(s_lobbyGobjPool.transform);
			if (weaponGObjInfo.bIsDual)
			{
				weaponGObjInfo.dualWeapon.gObj.transform.SetParent(s_lobbyGobjPool.transform);
			}
		}
	}

	public LobbyMemberGObjInfo PopRoleWithWeaponGobjAsync(int roleBaseId, Vector3 position, Vector3 rotation, Vector3 scale, int roleSkinId = 0, bool isBroken = false, int weaponSkinId = 0, int weaponSkinId_2 = 0, Action<LobbyMemberGObjInfo> callback = null, bool loadRoleSubpackage = true, bool loadWeaponSubpackage = false)
	{
		PbConfigManager.GetTables();
		if (roleBaseId == 0)
		{
			callback(null);
			return null;
		}
		ModelRole model = ModelFacade4All.GetModel<ModelRole>();
		RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(roleBaseId);
		ModelFacade4All.GetModel<ModelSkin>();
		bool flag = model.TryGetRole(roleBaseId, out var role);
		if (roleSkinId == 0)
		{
			roleSkinId = ((flag && role.usingSkin != 0) ? role.usingSkin : roleBaseConfig.InitialSkin);
		}
		if (weaponSkinId == 0)
		{
			weaponSkinId = ((flag && role.usingWeaponSkin != 0) ? role.usingWeaponSkin : roleBaseConfig.InitEquip.get_Item(0));
		}
		return new LobbyMemberGObjInfo(roleBaseId, position, rotation, scale, roleSkinId, isBroken, weaponSkinId, 0, callback, bIsAsync: true, loadRoleSubpackage, loadWeaponSubpackage);
	}

	public LobbyWeaponGObjInfo PopWeaponGObjInfo(int weaponSkinId, Vector3 position, Vector3 rotation, Vector3 scale, bool bLoadDual, Action<LobbyWeaponGObjInfo> callback = null)
	{
		return PopPureWeaponGobjInfo(weaponSkinId, position, rotation, scale, bLoadDual, callback);
	}

	public void WeaponAddNormalVFX(int weaponSkinId, LobbyWeaponGObjInfo info)
	{
		if (info.mainWeapon != null)
		{
			WeaponAddNormalVFXByDual(weaponSkinId, info, isDual: false);
		}
		if (info.dualWeapon != null)
		{
			WeaponAddNormalVFXByDual(weaponSkinId, info, isDual: true);
		}
	}

	private void WeaponAddNormalVFXByDual(int weaponSkinId, LobbyWeaponGObjInfo info, bool isDual)
	{
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(weaponSkinId);
		Dictionary<int, string> weaponNormalVFXSocketName = GetWeaponNormalVFXSocketName(weaponSkinId, isDual);
		if (weaponNormalVFXSocketName != null)
		{
			foreach (int key in weaponNormalVFXSocketName.Keys)
			{
				TryAddNormalVFX(info, weaponNormalVFXSocketName.get_Item(key), key, isDual);
			}
			return;
		}
		WeaponPersistenceConfigComponentData weaponConfigData = UIUtils.GetWeaponConfigData(weaponSkin.ResourceId);
		TryAddNormalVFX(info, "Weapon", weaponConfigData.VFXKeepNormalAsset1P, isDual);
		TryAddNormalVFX(info, weaponConfigData.VFXMagazineSocketName, weaponConfigData.VFXMagazineNormalAsset1P, isDual);
	}

	private void TryAddNormalVFX(LobbyWeaponGObjInfo info, string socketName, int vfxId, bool isDual)
	{
		TransformSocketMap transformSocketMap = (isDual ? info.dualWeapon.socketMap : info.mainWeapon.socketMap);
		if (transformSocketMap != null && transformSocketMap.m_SocketMap.TryGetValue(socketName, out var value))
		{
			if (info.normalVFXList == null)
			{
				info.normalVFXList = new List<LobbyVFXGObjInfo>();
			}
			info.normalVFXList.Add(PopVFXGObj(vfxId, value, Vector3.zero, Vector3.zero, Vector3.one));
		}
	}

	public LobbyWeaponGObjInfo PopPureWeaponGobjInfo(int weaponSkinId, Vector3 position, Vector3 rotation, Vector3 scale, bool bLoadDual, Action<LobbyWeaponGObjInfo> callback = null)
	{
		return new LobbyWeaponGObjInfo(weaponSkinId, position, rotation, scale, callback, bIsAsync: false, bLoadDual);
	}

	public void RefreshWeaponSkinVariant(LobbyWeaponGObjInfo info, WeaponSkinData weaponSkin = null)
	{
		WeaponSkin weaponSkin2 = PbConfigManager.GetTables().TbWeaponSkin.Get(info.weaponSkinId);
		if (weaponSkin2 == null || weaponSkin2.VariantList == null || weaponSkin2.VariantList.Count == 0)
		{
			return;
		}
		ModelSkin model = ModelFacade4All.GetModel<ModelSkin>();
		if (weaponSkin == null)
		{
			weaponSkin = model.GetWeaponSkin(info.weaponSkinId);
		}
		if (weaponSkin != null && weaponSkin.IsUsingVariant())
		{
			int num = 0;
			int[] array = null;
			WeaponSkinVariantData weaponVariantData = weaponSkin.GetWeaponVariantData();
			num = (info.weaponVariantId = weaponVariantData?.variantId ?? 0);
			array = weaponVariantData.variantPlan.ToArray();
			WeaponSkinVariant weaponSkinVariant = PbConfigManager.GetTables().TbWeaponSkinVariant.Get(num);
			if (weaponSkinVariant != null)
			{
				if (array == null || array.Length == 0)
				{
					array = weaponSkinVariant.VariantPlan.ToArray();
				}
				RefreshWeaponSkinVariant(weaponSkinVariant.Subarea.ToArray(), array, info);
				return;
			}
		}
		else if (weaponSkin != null && weaponSkin.queueShowVariant.Count > 0)
		{
			Tables tables = PbConfigManager.GetTables();
			info.weaponVariantId = weaponSkin.queueShowVariant.Dequeue();
			WeaponSkinVariant weaponSkinVariant2 = tables.TbWeaponSkinVariant.Get(info.weaponVariantId);
			if (weaponSkinVariant2 != null)
			{
				int[] aryVariantPlay = weaponSkinVariant2.VariantPlan.ToArray();
				RefreshWeaponSkinVariant(weaponSkinVariant2.Subarea.ToArray(), aryVariantPlay, info);
				return;
			}
		}
		SetWeaponSkinFromPool(info);
	}

	public void SetWeaponSkinFromPool(LobbyWeaponGObjInfo info, int weaponId = 0)
	{
		SetWeaponSkinFromPoolByDual(info, isDual: false, weaponId);
		if (info.bIsDual)
		{
			SetWeaponSkinFromPoolByDual(info, isDual: true, weaponId);
		}
	}

	private void SetWeaponSkinFromPoolByDual(LobbyWeaponGObjInfo info, bool isDual, int weaponId = 0)
	{
		string weaponSkinKey = GetWeaponSkinKey((weaponId != 0) ? weaponId : info.weaponSkinId, isDual);
		if (s_dicWeaponSkinDefaultPool.TryGetValue(weaponSkinKey, out var value))
		{
			value.weaponGObj = (isDual ? info.dualWeapon.gObj : info.mainWeapon.gObj);
			WeaponSkinManager.SetWeaponSkin(value);
		}
	}

	public void SetWeaponSkin(string[] arySubarea, int[] aryVariantPlay, LobbyWeaponGObjInfo info)
	{
		SetWeaponSkinByDual(arySubarea, aryVariantPlay, info, bIsDual: false);
		if (info.bIsDual)
		{
			SetWeaponSkinByDual(arySubarea, aryVariantPlay, info, bIsDual: true);
		}
	}

	private void SetWeaponSkinByDual(string[] arySubarea, int[] aryVariantPlay, LobbyWeaponGObjInfo info, bool bIsDual)
	{
		WeaponVariantPlanData weaponVariantPlanData = new WeaponVariantPlanData();
		weaponVariantPlanData.weaponGObj = (bIsDual ? info.dualWeapon.gObj : info.mainWeapon.gObj);
		weaponVariantPlanData.arySubArea = arySubarea;
		weaponVariantPlanData.aryMaterial = new Material[aryVariantPlay.Length];
		int i = 0;
		for (int num = aryVariantPlay.Length; i < num; i++)
		{
			int key = aryVariantPlay[i];
			VariantTextureLibrary variantTextureLibrary = PbConfigManager.GetTables().TbVariantTextureLibrary.Get(key);
			weaponVariantPlanData.aryMaterial[i] = AssetFacadeAdapter.LoadAsset<Material>("Assets/GameRes/GameResMobile/" + variantTextureLibrary.MaterialPath);
		}
		WeaponSkinManager.SetWeaponSkin(weaponVariantPlanData);
	}

	public void RefreshWeaponSkinVariant(string[] arySubarea, int[] aryVariantPlay, LobbyWeaponGObjInfo info, int weaponSkinId = 0)
	{
		info?.SetWeaponSkinVariant(arySubarea, aryVariantPlay, weaponSkinId);
	}

	public LobbyVFXGObjInfo PopVFXGObj(int vfxId, Transform parent, Vector3 pos, Vector3 rot, Vector3 scale)
	{
		LobbyVFXGObjInfo result = PopVFXGObj(vfxId);
		if (result.gObj != null)
		{
			result.gObj.SetActive(value: true);
			result.parent = parent;
			result.gObj.transform.SetParent(parent);
			result.gObj.transform.localPosition = pos;
			result.gObj.transform.localEulerAngles = rot;
			result.gObj.transform.localScale = scale;
			result.startWorldPos = result.gObj.transform.position;
			result.startWorldRot = result.gObj.transform.rotation;
		}
		result.Play();
		return result;
	}

	public LobbyVFXGObjInfo PopVFXGObj(int vfxId)
	{
		LobbyVFXGObjInfo result = new LobbyVFXGObjInfo
		{
			vfxId = vfxId,
			gObj = GetVFXGObj(vfxId)
		};
		if (result.gObj != null)
		{
			result.gObj.transform.SetParent(null);
			result.vfxBase = result.gObj.GetComponent<VFXBase>();
			result.vfxBase.enabled = false;
		}
		result.Play();
		return result;
	}

	public LobbyRoleAnimationEffect PopRoleAnimEffect(string vfxName)
	{
		LobbyRoleAnimationEffect lobbyRoleAnimationEffect = new LobbyRoleAnimationEffect();
		lobbyRoleAnimationEffect.vfxName = vfxName;
		lobbyRoleAnimationEffect.gObj = GetVfxGObjByName(vfxName);
		if (lobbyRoleAnimationEffect.gObj != null)
		{
			lobbyRoleAnimationEffect.gObj.transform.SetParent(null);
			lobbyRoleAnimationEffect.particle = lobbyRoleAnimationEffect.gObj.transform.GetChild(0).GetComponent<ParticleSystem>();
			lobbyRoleAnimationEffect.particle.Play();
		}
		return lobbyRoleAnimationEffect;
	}

	public LobbyWeaponSkinStageEffectInfo PopWeaponSkinStageEffect(int weaponSkinId, int type, Vector3 pos)
	{
		LobbyWeaponSkinStageEffectInfo result = default;
		weaponSkinId = GetWeaponId(weaponSkinId);
		result.gObj = GetWeaponSkinStageEffect(weaponSkinId, type);
		result.weaponSkinId = weaponSkinId;
		result.type = type;
		if (result.gObj != null)
		{
			result.gObj.transform.SetParent(null);
			result.gObj.transform.localPosition = pos;
		}
		return result;
	}

	public void PopRoleAD(LobbyMemberGObjInfo info, Dictionary<int, int> adDic)
	{
		RecycleRoleAD(info);
		if (!info.IsRoleLoaded())
		{
			return;
		}
		TransformSocketMap component = info.role.gObj.GetComponent<TransformSocketMap>();
		if (component == null)
		{
			return;
		}
		foreach (int key in adDic.Keys)
		{
			int id = adDic.get_Item(key);
			SerializableDictionary<string, Transform> socketMap = component.m_SocketMap;
			DecorationSocket decorationSocket = (DecorationSocket)key;
			socketMap.TryGetValue(decorationSocket.ToString(), out var value);
			switch (key)
			{
			case 1:
				info.headAD = PopRoleAvatarDecorationInfo(id, key, value);
				break;
			case 2:
				info.shoulderAD = PopRoleAvatarDecorationInfo(id, key, value);
				break;
			case 3:
				info.backAD = PopRoleAvatarDecorationInfo(id, key, value);
				break;
			}
		}
		info.BindFollower();
	}

	public void PopAllRoleAD(LobbyMemberGObjInfo info)
	{
		RecycleRoleAD(info);
		if (!(info.role.gObj != null))
		{
			return;
		}
		TransformSocketMap component = info.role.gObj.GetComponent<TransformSocketMap>();
		if (!(component != null))
		{
			return;
		}
		ModelRole model = ModelFacade4All.GetModel<ModelRole>();
		if (model == null)
		{
			return;
		}
		if (model.TryGetRole(info.role.roleBaseId, out var role))
		{
			foreach (KeyValuePair<int, RoleWearADData> dicRoleWearADDatum in role.dicRoleWearADData)
			{
				component.m_SocketMap.TryGetValue(((DecorationSocket)dicRoleWearADDatum.Key/*cast due to constrained. prefix*/).ToString(), out var value);
				if (value != null && dicRoleWearADDatum.Value.id != 0)
				{
					switch (dicRoleWearADDatum.Key)
					{
					case 1:
						info.headAD = PopRoleAvatarDecorationInfo(dicRoleWearADDatum.Value.id, dicRoleWearADDatum.Key, value);
						break;
					case 2:
						info.shoulderAD = PopRoleAvatarDecorationInfo(dicRoleWearADDatum.Value.id, dicRoleWearADDatum.Key, value);
						break;
					case 3:
						info.backAD = PopRoleAvatarDecorationInfo(dicRoleWearADDatum.Value.id, dicRoleWearADDatum.Key, value);
						break;
					}
				}
			}
		}
		info.BindFollower();
	}

	public LobbyRoleAvatarDecorationInfo PopRoleAvatarDecorationInfo(int id, int partId, Transform parent, bool triggerDownload = false)
	{
		LobbyRoleAvatarDecorationInfo info = default;
		PopRoleAvatarDecorationInfo(id, triggerDownload, ref info);
		info.partId = partId;
		AvatarDecorationLocation avatarDecorationLocation = PbConfigManager.GetTables().TbAvatarDecorationLocation.Get(id * 10 + partId);
		Vector3 pos;
		Vector3 rot;
		Vector3 scale;
		if (avatarDecorationLocation != null)
		{
			pos = ((avatarDecorationLocation.Position != null && avatarDecorationLocation.Position.Length >= 3) ? new Vector3(avatarDecorationLocation.Position[0], avatarDecorationLocation.Position[1], avatarDecorationLocation.Position[2]) : Vector3.zero);
			rot = ((avatarDecorationLocation.Rotation != null && avatarDecorationLocation.Rotation.Length >= 3) ? new Vector3(avatarDecorationLocation.Rotation[0], avatarDecorationLocation.Rotation[1], avatarDecorationLocation.Rotation[2]) : Vector3.zero);
			scale = ((avatarDecorationLocation.Scale != null && avatarDecorationLocation.Scale.Length >= 3) ? new Vector3(avatarDecorationLocation.Scale[0], avatarDecorationLocation.Scale[1], avatarDecorationLocation.Scale[2]) : Vector3.zero);
		}
		else
		{
			pos = Vector3.zero;
			rot = Vector3.zero;
			scale = Vector3.one;
		}
		info.parent = parent;
		info.pos = pos;
		info.rot = rot;
		info.scale = scale;
		if (info.gObj != null)
		{
			info.gObj.SetActive(value: true);
			BindGameObject(info.gObj, parent, pos, rot, scale);
		}
		info.PlayVFX();
		return info;
	}

	public LobbyRoleAvatarDecorationInfo PopRoleAvatarDecorationInfo(int id, Transform parent, Vector3 pos, Vector3 rot, Vector3 scale)
	{
		LobbyRoleAvatarDecorationInfo info = default;
		PopRoleAvatarDecorationInfo(id, triggerDownload: true, ref info);
		info.parent = parent;
		info.pos = pos;
		info.rot = rot;
		info.scale = scale;
		if (info.gObj != null)
		{
			info.gObj.SetActive(value: true);
			BindGameObject(info.gObj, parent, pos, rot, scale);
		}
		info.PlayVFX();
		return info;
	}

	private LobbyRoleAvatarDecorationInfo PopRoleAvatarDecorationInfo(int id, bool triggerDownload, ref LobbyRoleAvatarDecorationInfo info)
	{
		info.id = id;
		AvatarDecoration avatarDecoration = PbConfigManager.GetTables().TbAvatarDecoration.Get(id);
		if (avatarDecoration == null)
		{
			return info;
		}
		info.subTag = AssetBundleManager.GetSubpackageTag(avatarDecoration.LobbyResourceName);
		info.isSelfVFX = avatarDecoration.LobbyResourceName.StartsWith("FX_");
		bool flag = AssetManagerSetting.LoadSetting().IsUseSubpackage();
		bool flag2 = !flag || AssetCtrl.CanLoadTemp(avatarDecoration.LobbyResourceName);
		if (flag & triggerDownload)
		{
			SubpackageProgressViewManager.Instance.DownLoadTag(info.subTag);
		}
		if (flag2)
		{
			info.gObj = GetRoleAvatarDecorationGObj(id);
			if (avatarDecoration.SocketList.Count == avatarDecoration.EffectSocket.Count && info.SocketMap != null)
			{
				info.listVFXInfo = new List<LobbyVFXGObjInfo>();
				int i = 0;
				for (int num = avatarDecoration.EffectSocket.Count; i < num; i++)
				{
					string key = avatarDecoration.EffectSocket.get_Item(i);
					if (info.SocketMap.m_SocketMap.TryGetValue(key, out var value))
					{
						LobbyVFXGObjInfo item = PopVFXGObj(avatarDecoration.EffectId.get_Item(i), value, Vector3.zero, Vector3.zero, Vector3.one);
						info.listVFXInfo.Add(item);
					}
				}
			}
		}
		return info;
	}

	public LobbyRoleTrailingEffectInfo PopTrailingEffectInfo(int id, TransformSocketMap roleSocketMap)
	{
		LobbyRoleTrailingEffectInfo result = new LobbyRoleTrailingEffectInfo
		{
			listVFXInfo = new List<LobbyVFXGObjInfo>(),
			id = id
		};
		if (id != 0)
		{
			Tables tables = PbConfigManager.GetTables();
			AvatarTrailingEffect avatarTrailingEffect = tables.TbAvatarTrailingEffect.Get(id);
			if (avatarTrailingEffect != null)
			{
				int i = 0;
				for (int num = avatarTrailingEffect.EffectId.Count; i < num; i++)
				{
					int num2 = avatarTrailingEffect.EffectId.get_Item(i);
					TBVFXBean tBVFXBean = tables.TBVFXConfig.Get(num2);
					string subpackageTag = AssetBundleManager.GetSubpackageTag(tBVFXBean.AssetName);
					if (tBVFXBean == null)
					{
						continue;
					}
					if (AssetManagerSetting.LoadSetting().IsUseSubpackage() && !AssetCtrl.CanLoadTemp(tBVFXBean.AssetName))
					{
						SubpackageProgressViewManager.Instance.DownLoadTag(subpackageTag);
						LobbyVFXGObjInfo item = new LobbyVFXGObjInfo
						{
							vfxId = num2,
							subTag = subpackageTag
						};
						result.listVFXInfo.Add(item);
					}
					else
					{
						if (i >= avatarTrailingEffect.EffectSocket.Count || !(roleSocketMap != null) || !roleSocketMap.m_SocketMap.TryGetValue(avatarTrailingEffect.EffectSocket.get_Item(i), out var value))
						{
							continue;
						}
						LobbyVFXGObjInfo item2 = PopVFXGObj(num2, value, Vector3.zero, Vector3.zero, Vector3.one);
						if (item2.vfxBase != null && item2.vfxBase.RootParticleSystem != null)
						{
							item2.vfxBase.RootParticleSystem.simulationSpace = ParticleSystemSimulationSpace.Custom;
							ParticleSystem[] componentsInChildren = item2.gObj.GetComponentsInChildren<ParticleSystem>();
							int j = 0;
							for (int num3 = componentsInChildren.Length; j < num3; j++)
							{
								componentsInChildren[j].simulationSpace = ParticleSystemSimulationSpace.Custom;
							}
						}
						item2.subTag = subpackageTag;
						result.listVFXInfo.Add(item2);
					}
				}
				if (roleSocketMap != null && roleSocketMap.m_SocketMap.TryGetValue(avatarTrailingEffect.SpeedyEffectSocket, out var value2))
				{
					result.speedyVFXInfo = PopVFXGObj(avatarTrailingEffect.SpeedyEffectId, value2, Vector3.zero, Vector3.zero, Vector3.one);
					if (result.speedyVFXInfo.gObj != null)
					{
						result.speedyVFXInfo.gObj.SetActive(value: false);
					}
				}
			}
		}
		return result;
	}

	public void PopAllRoleTE(ref LobbyMemberGObjInfo info)
	{
		if (info.role.gObj != null)
		{
			ModelRole model = ModelFacade4All.GetModel<ModelRole>();
			if (model != null && model.TryGetRole(info.role.roleBaseId, out var role))
			{
				info.trailingInfo = PopTrailingEffectInfo(role.trailingEffectId, info.role.socketMap);
			}
		}
	}

	public void BindGameObject(GameObject child, Transform parent, Vector3 pos, Vector3 rot, Vector3 scale)
	{
		child.transform.SetParent(parent);
		child.transform.localPosition = pos;
		child.transform.localEulerAngles = rot;
		child.transform.localScale = scale;
	}

	public LobbyUserDecorationInfo PopUserDecoration(int id, Transform parent, Vector3 pos, Vector3 rot, Vector3 scale)
	{
		if (id == 0)
		{
			id = 40001;
		}
		LobbyUserDecorationInfo result = new LobbyUserDecorationInfo
		{
			id = id,
			gObj = GetUserDecorationGObj(id, parent)
		};
		if (result.gObj != null)
		{
			result.gObj.SetActive(value: true);
			result.gObj.transform.SetParent(parent);
			result.gObj.transform.localPosition = pos;
			result.gObj.transform.localEulerAngles = rot;
			result.gObj.transform.localScale = scale;
			result.RefreshData();
		}
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(id);
		if (decorationConfig != null && result.Item != null)
		{
			result.Item.SetTitleText(decorationConfig.Title);
		}
		result.Play();
		return result;
	}

	public LobbyUserCardInfo PopUserCardBG(int id, Transform parent, Vector3 pos, Vector3 rot, Vector3 scale)
	{
		LobbyUserCardInfo result = new LobbyUserCardInfo
		{
			id = id,
			gObj = GetUserCardGobj(id, parent)
		};
		if (result.gObj != null)
		{
			result.gObj.SetActive(value: true);
			result.gObj.transform.SetParent(parent);
			result.gObj.transform.localPosition = pos;
			result.gObj.transform.localEulerAngles = rot;
			result.gObj.transform.localScale = scale;
		}
		return result;
	}

	public LobbyUserCardInfo PopUserCardBG(int id)
	{
		FormationCamera userCardBGData = CSnap.Client.TbFormationCamera.Instance.GetUserCardBGData();
		Vector3 pos = userCardBGData.ToPosition();
		Vector3 rot = userCardBGData.ToLocalEuler();
		Vector3 scale = userCardBGData.ToLocalScale();
		return PopUserCardBG(id, null, pos, rot, scale);
	}

	public bool CheckIsCharacterShader(Material mat, Shader targetShader)
	{
		return mat.shader == targetShader;
	}

	public void SetCharacterShader(Material[] mats)
	{
		if (!(m_CharacterShader == null))
		{
			return;
		}
		foreach (Material material in mats)
		{
			if (material.shader.name.Contains("character/uber"))
			{
				m_CharacterShader = material.shader;
				break;
			}
		}
	}

	public void SetClothBrokenValue(Material material, float lerpValue)
	{
		if (m_BrokenOriginShaderState == null)
		{
			m_BrokenOriginShaderState = new Dictionary<Material, bool>(256);
		}
		if (m_CharacterShader == null)
		{
			m_CharacterShader = AssetFacade4Lobby.LoadAsset<Shader>("Assets/GameRes/Shader/GF2URP/character/gf_character_uber.shader");
		}
		if (m_CharacterTransShader == null)
		{
			m_CharacterTransShader = AssetFacade4Lobby.LoadAsset<Shader>("Assets/GameRes/Shader/GF2URP/character/gf_character_ubertrans.shader");
		}
		if (!m_BrokenOriginShaderState.ContainsKey(material))
		{
			m_BrokenOriginShaderState.Add(material, material.shader == m_CharacterShader);
		}
		if (lerpValue > 0.99f)
		{
			material.shader = m_NoDCShader;
			return;
		}
		material.shader = (m_BrokenOriginShaderState.get_Item(material) ? m_CharacterShader : m_CharacterTransShader);
		if (lerpValue < 0.01f)
		{
			SetKeywordState(material, ShaderEffectUtils.ClothBrokenName, enable: false);
		}
		else
		{
			SetKeywordState(material, ShaderEffectUtils.ClothBrokenName, enable: true);
		}
		material.SetFloat(ShaderEffectUtils.ClothBrokenValueID, lerpValue);
	}

	private void CheckTexture(Material mat, Material brokenMat, int textureID, Dictionary<Texture, Texture> dic)
	{
		Texture texture = mat.GetTexture(textureID);
		if (dic.TryGetValue(texture, out var value))
		{
			mat.SetTexture(textureID, value);
			return;
		}
		Texture texture2 = brokenMat.GetTexture(textureID);
		if (texture2 != texture)
		{
			dic.Add(texture, texture2);
			mat.SetTexture(textureID, texture2);
		}
	}

	public void SwitchBrokenMaterial(Material mat, Material brokenMat, float lerpValue)
	{
		if (m_ChangedTextures == null)
		{
			m_ChangedTextures = new Dictionary<Texture, Texture>();
		}
		if (m_CharacterShader == null)
		{
			m_CharacterShader = AssetFacade4Lobby.LoadAsset<Shader>("Assets/GameRes/Shader/GF2URP/character/gf_character_uber.shader");
		}
		if (m_CharacterTransShader == null)
		{
			m_CharacterTransShader = AssetFacade4Lobby.LoadAsset<Shader>("Assets/GameRes/Shader/GF2URP/character/gf_character_ubertrans.shader");
		}
		if (m_BrokenOriginShaderState == null)
		{
			m_BrokenOriginShaderState = new Dictionary<Material, bool>(256);
		}
		if (!m_BrokenOriginShaderState.ContainsKey(mat))
		{
			m_BrokenOriginShaderState.Add(mat, mat.shader == m_CharacterShader);
		}
		if (lerpValue > 0.45f)
		{
			CSnap.Core.MonoSingleton<LobbyFactory>.Instance.CheckTexture(mat, brokenMat, m_BaseMapID, m_ChangedTextures);
			CSnap.Core.MonoSingleton<LobbyFactory>.Instance.CheckTexture(mat, brokenMat, m_NormalMapID, m_ChangedTextures);
			CSnap.Core.MonoSingleton<LobbyFactory>.Instance.CheckTexture(mat, brokenMat, m_RMOMapID, m_ChangedTextures);
			mat.shader = m_CharacterTransShader;
			mat.EnableKeyword(ShaderEffectUtils.CharacterAlphaClip);
			mat.renderQueue = 1980;
			return;
		}
		Texture texture = mat.GetTexture(m_BaseMapID);
		Texture texture2 = mat.GetTexture(m_NormalMapID);
		Texture texture3 = mat.GetTexture(m_RMOMapID);
		foreach (KeyValuePair<Texture, Texture> changedTexture in m_ChangedTextures)
		{
			if (changedTexture.Value == texture)
			{
				mat.SetTexture(m_BaseMapID, changedTexture.Key);
			}
			else if (changedTexture.Value == texture2)
			{
				mat.SetTexture(m_NormalMapID, changedTexture.Key);
			}
			else if (changedTexture.Value == texture3)
			{
				mat.SetTexture(m_RMOMapID, changedTexture.Key);
			}
		}
		mat.shader = (m_BrokenOriginShaderState.get_Item(mat) ? m_CharacterShader : m_CharacterTransShader);
		mat.renderQueue = -1;
		mat.DisableKeyword(ShaderEffectUtils.CharacterAlphaClip);
	}

	private void SetKeywordState(Material mat, string keyWord, bool enable)
	{
		if (enable)
		{
			mat.EnableKeyword(keyWord);
		}
		else
		{
			mat.DisableKeyword(keyWord);
		}
	}

	public void CreateTimelineScene()
	{
		if (_lobbyRoot == null)
		{
			if (_lobbyMaterial == null)
			{
				_lobbyMaterial = new List<Material>();
			}
			_lobbyMaterial.Clear();
			if (_lobbyDecoMaterial == null)
			{
				_lobbyDecoMaterial = new List<Material>();
			}
			_lobbyDecoMaterial.Clear();
			if (_lobbyDecoMaterialAlpha == null)
			{
				_lobbyDecoMaterialAlpha = new List<float>();
			}
			_lobbyDecoMaterialAlpha.Clear();
			_lobbyRoot = GameObject.Find(_sceneHierarchyPath);
			MeshRenderer[] componentsInChildren = _lobbyRoot.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
			LobbySceneTextDecoComponent scenePrefabDecoTextShow = ModelFacade4Lobby.GetModel<ModelLobby>().GetScenePrefabDecoTextShow(E_LobbyScene_Type.Lobby);
			MeshRenderer[] array = componentsInChildren;
			foreach (MeshRenderer meshRenderer in array)
			{
				bool flag = scenePrefabDecoTextShow != null && (meshRenderer.transform.parent == scenePrefabDecoTextShow.roleDeco.transform || meshRenderer.transform.parent == scenePrefabDecoTextShow.roleSkinDeco.transform || meshRenderer.transform.parent == scenePrefabDecoTextShow.weaponSkinDeco.transform);
				Material[] sharedMaterials = meshRenderer.sharedMaterials;
				foreach (Material material in sharedMaterials)
				{
					if (flag)
					{
						_lobbyDecoMaterial.Add(material);
						_lobbyDecoMaterialAlpha.Add(material.color.a);
					}
					else
					{
						_lobbyMaterial.Add(material);
					}
				}
			}
		}
		if (_sceneObj == null)
		{
			_sceneObj = AssetFacade4Lobby.InstantiateGameObject("UIsky");
		}
		if (!(_sceneObj == null))
		{
			_sceneObj.gameObject.SetActive(value: true);
			Transform child = _sceneObj.transform.GetChild(0);
			child.transform.localPosition = new Vector3(0f, 0f, 0f);
			child.transform.localScale = new Vector3(1f, 1f, 1f);
			MeshRenderer component = child.GetComponent<MeshRenderer>();
			MeshRenderer component2 = child.GetChild(0).GetComponent<MeshRenderer>();
			using (MaterialModify materialModify = new MaterialModify(component, reset: false, 0))
			{
				Color materialColor = GetMaterialColor(component.sharedMaterial);
				materialColor.a = 1f;
				materialModify.SetColor(ShaderEffectPropertyID.BaseColor, materialColor);
			}
			using (MaterialModify materialModify2 = new MaterialModify(component2, reset: false, 0))
			{
				Color materialColor2 = GetMaterialColor(component.sharedMaterial);
				materialColor2.a = 1f;
				materialModify2.SetColor(ShaderEffectPropertyID.BaseColor, materialColor2);
			}
			ModelFacade4Lobby.GetModel<ModelLobby>().SetAllScenePrefabRenderVisible(enable: false);
		}
	}

	public void RemoveTimelineScene(bool instant = true)
	{
		ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabRendererVisible(E_LobbyScene_Type.Lobby, enable: true);
		if (instant || _sceneObj == null)
		{
			if (_sceneObj != null)
			{
				_sceneObj.gameObject.SetActive(value: false);
			}
			DestroyTimelineOutTimer(isPlayingTimeline: true);
			return;
		}
		Transform child = _sceneObj.transform.GetChild(0);
		child.transform.localScale = new Vector3(1f, 1f, 0.2f);
		_curRemoveTime = 0f;
		MeshRenderer renderer = child.GetComponent<MeshRenderer>();
		MeshRenderer renderer2 = child.GetChild(0).GetComponent<MeshRenderer>();
		if (_timelinAnimOutTimer != 0)
		{
			CSnap.Core.MonoSingleton<TimerManager>.Instance.RemoveTimer(_timelinAnimOutTimer);
		}
		SetTransparentMatColor(isShow: false);
		SetLobbyRenderQueue(isShow: false);
		_timelinAnimOutTimer = CSnap.Core.MonoSingleton<TimerManager>.Instance.AddTimer(() =>
		{
			_curRemoveTime += Time.deltaTime;
			if (_curRemoveTime <= _hideBgTime)
			{
				float a = Mathf.Lerp(0f, 1f, Mathf.Max(0f, 1f - 1.5f * (_curRemoveTime / _hideBgTime)));
				using (MaterialModify materialModify = new MaterialModify(renderer, reset: false, 0))
				{
					Color materialColor = GetMaterialColor(renderer.sharedMaterial);
					materialColor.a = a;
					materialModify.SetColor(ShaderEffectPropertyID.BaseColor, materialColor);
				}
				using (MaterialModify materialModify2 = new MaterialModify(renderer2, reset: false, 0))
				{
					Color materialColor2 = GetMaterialColor(renderer.sharedMaterial);
					materialColor2.a = a;
					materialModify2.SetColor(ShaderEffectPropertyID.BaseColor, materialColor2);
				}
				{
					foreach (Material item in _lobbyMaterial)
					{
						if (!(item == null))
						{
							item.renderQueue = 3001;
							item.SetInt("_SrcBlend", 5);
							item.SetInt("_DstBlend", 10);
							Color materialColor3 = GetMaterialColor(item);
							materialColor3.a = Mathf.Max(0f, _curRemoveTime / _hideBgTime * 1.5f - 0.5f);
							SetMaterialColor(item, materialColor3);
						}
					}
					return;
				}
			}
			DestroyTimelineOutTimer(isPlayingTimeline: true);
		}, 0f, -1);
	}

	private void SetTransparentMatColor(bool isShow)
	{
		if (_lobbyDecoMaterial == null)
		{
			return;
		}
		for (int i = 0; i < _lobbyDecoMaterial.Count; i++)
		{
			Material material = _lobbyDecoMaterial.get_Item(i);
			if (material != null && material.renderQueue > 2500 && material.renderQueue < 3000)
			{
				Color materialColor = GetMaterialColor(material);
				materialColor.a = ((isShow && _lobbyDecoMaterialAlpha.Count - 1 > i) ? _lobbyDecoMaterialAlpha.get_Item(i) : 0f);
				SetMaterialColor(material, materialColor);
			}
		}
	}

	private void SetMaterialColor(Material mat, Color color)
	{
		if (mat.HasProperty(ShaderEffectPropertyID.BaseColor))
		{
			mat.SetColor(ShaderEffectPropertyID.BaseColor, color);
		}
		else if (mat.HasProperty(ShaderEffectPropertyID.MainColor))
		{
			mat.SetColor(ShaderEffectPropertyID.MainColor, color);
		}
	}

	private Color GetMaterialColor(Material material)
	{
		if (material.HasProperty(ShaderEffectPropertyID.BaseColor))
		{
			return material.GetColor(ShaderEffectPropertyID.BaseColor);
		}
		if (material.HasProperty(ShaderEffectPropertyID.MainColor))
		{
			return material.GetColor(ShaderEffectPropertyID.MainColor);
		}
		return Color.white;
	}

	public void DestroyTimelineOutTimer(bool isPlayingTimeline)
	{
		_curRemoveTime = 0f;
		if (_timelinAnimOutTimer != 0)
		{
			CSnap.Core.MonoSingleton<TimerManager>.Instance.RemoveTimer(_timelinAnimOutTimer);
			SetSceneObjActive(active: false);
			_timelinAnimOutTimer = 0u;
		}
		if (isPlayingTimeline)
		{
			SetTransparentMatColor(isShow: true);
			SetLobbyRenderQueue(isShow: true);
			Signals.Get<SceneLightReset>().Dispatch();
			if (MainCamera.inst != null)
			{
				MainCamera.inst.SetLobbyNearClip();
			}
			if (CreateSingleton<MagicaPhysicsManager>.Instance != null)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.IsActive = true;
			}
		}
	}

	public bool IsRemovingTimelineScene()
	{
		return _timelinAnimOutTimer != 0;
	}

	private void SetLobbyRenderQueue(bool isShow)
	{
		if (_lobbyMaterial == null)
		{
			return;
		}
		if (isShow)
		{
			foreach (Material item in _lobbyMaterial)
			{
				if (item != null && item.renderQueue == 3001)
				{
					item.renderQueue = 2000;
					item.SetInt("_SrcBlend", 5);
					item.SetInt("_DstBlend", 10);
				}
			}
			return;
		}
		foreach (Material item2 in _lobbyMaterial)
		{
			if (!(item2 == null))
			{
				item2.renderQueue = 3001;
				item2.SetInt("_SrcBlend", 5);
				item2.SetInt("_DstBlend", 10);
				Color materialColor = GetMaterialColor(item2);
				materialColor.a = 0f;
				SetMaterialColor(item2, materialColor);
			}
		}
	}

	public void SetSceneObjActive(bool active)
	{
		if (_sceneObj != null)
		{
			_sceneObj.gameObject.SetActive(active);
		}
	}

	public Material GetDownloadingMat()
	{
		if (downloadingMat == null)
		{
			downloadingMat = AssetFacade4Lobby.LoadAsset<Material>(downloadingMatPath);
		}
		return downloadingMat;
	}

	public Sprite GetQualityStar(int quality, bool isBig = false)
	{
		if (isBig)
		{
			if (!m_qualityStarBig.ContainsKey((EItemQuality)quality))
			{
				return null;
			}
			return m_qualityStarBig.get_Item((EItemQuality)quality);
		}
		if (!m_qualityStarSmall.ContainsKey((EItemQuality)quality))
		{
			return null;
		}
		return m_qualityStarSmall.get_Item((EItemQuality)quality);
	}

	public RuntimeAnimatorController GetRoleOriginalAnim(int skinId)
	{
		if (s_dicRoleAnimOriginal.ContainsKey(skinId))
		{
			return s_dicRoleAnimOriginal.get_Item(skinId);
		}
		return null;
	}

	public void SetRoleOriginalAnim(int skinId, RuntimeAnimatorController anim)
	{
		if (!s_dicRoleAnimOriginal.ContainsKey(skinId))
		{
			s_dicRoleAnimOriginal.set_Item(skinId, anim);
		}
	}

	public RuntimeAnimatorController GetRoleAdditionalAnim(string key)
	{
		if (s_dicWeaponAnimOverride.ContainsKey(key))
		{
			return s_dicWeaponAnimOverride.get_Item(key);
		}
		return null;
	}

	public void SetRoleAdditionalAnim(string key, RuntimeAnimatorController anim)
	{
		if (!s_dicWeaponAnimOverride.ContainsKey(key))
		{
			s_dicWeaponAnimOverride.set_Item(key, anim);
		}
	}
}
