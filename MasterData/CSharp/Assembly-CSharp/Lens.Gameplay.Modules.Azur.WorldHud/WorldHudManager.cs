using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using Unity.Mathematics;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class WorldHudManager : BasePlay<EWorldHudEvent>
{
	public delegate int BuildHUDTemplate(int configId, AttachInfo attachedTarget, WorldHudDefine.IUserTokenData token, LoadPriority loadPriority);

	private int m_uuidPoint;

	private const int CANVAS_SCALER_PER_UNIT = 100;

	private GameObject m_defaultRoot;

	private WorldHudResLoader m_ResLoader = new WorldHudResLoader();

	private Dictionary<int, HudEntityBase> m_HudDict = new Dictionary<int, HudEntityBase>();

	private HashSet<int> m_activeHuds = new HashSet<int>();

	private List<int> m_ErroHudListTemple = new List<int>();

	public float zoomInDis;

	public float zoomOutDis;

	public float zoomInScale;

	public float zoomOutScale;

	public float platformScale;

	public float fovComposention = 1f;

	public float zoomInFixedEffecient;

	public float zoomOutFixedEffecient;

	public int _updateInterval = 1;

	public bool _isUpdate = true;

	private AzurPlayCommonDegradeItem m_degradeItem;

	private Dictionary<WorldHudDefine.EWorldHudType, BuildHUDTemplate> m_TemplateBuidler;

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
		zoomInDis = TDGameTable.GetData("GAME_ZOOM_DISTANCE").floatListVal().get_Item(0);
		zoomOutDis = TDGameTable.GetData("GAME_ZOOM_DISTANCE").floatListVal().get_Item(1);
		zoomInScale = TDGameTable.GetData("GAME_ZOOM_COEFFICIENT").floatListVal().get_Item(0);
		zoomOutScale = TDGameTable.GetData("GAME_ZOOM_COEFFICIENT").floatListVal().get_Item(1);
		fovComposention = TDGameTable.GetData("HUD_FOV_COMPOSENTION").floatVal;
		zoomInDis *= zoomInDis;
		zoomOutDis *= zoomOutDis;
		platformScale = 0.8f;
		if (m_defaultRoot == null)
		{
			HudBlock hudBlock = UIManager.GetBlock<HudBlock>() as HudBlock;
			m_defaultRoot = new GameObject("[Node-HudNode]");
			m_defaultRoot.transform.localScale = 0.02f * Vector3.one;
			m_defaultRoot.layer = 16;
			m_defaultRoot.transform.Reset(hudBlock.transform);
		}
		InitBuilders();
		m_ResLoader.Init(m_defaultRoot);
		UpdateSource.RemoveLateUpdateEventHandler(OnMonoLateUpdate);
		UpdateSource.AddLateUpdateEventHandler(OnMonoLateUpdate, "WorldHud");
	}

	private void OnMonoLateUpdate()
	{
		HudBlock obj = UIManager.GetBlock<HudBlock>() as HudBlock;
		obj.UpdateAllHudComponent();
		if (!obj.IsVisible())
		{
			return;
		}
		m_ErroHudListTemple.Clear();
		foreach (int activeHud in m_activeHuds)
		{
			if (m_HudDict.TryGetValue(activeHud, out var value))
			{
				try
				{
					value.Update(Time.deltaTime);
				}
				catch (Exception ex)
				{
					MJLog.LogError(ex.ToString());
					if (value != null)
					{
						m_ErroHudListTemple.Add(value.Uuid);
					}
				}
			}
			else
			{
				m_ErroHudListTemple.Add(activeHud);
			}
		}
		foreach (int item in m_ErroHudListTemple)
		{
			try
			{
				UnregisterHud(item);
			}
			catch (Exception ex2)
			{
				MJLog.LogError(ex2.ToString());
			}
		}
		m_ErroHudListTemple.Clear();
		foreach (HudEntityBase value2 in m_HudDict.Values)
		{
			if (value2?.ViewHandler is HudSysView { IsCulled: not false } hudSysView)
			{
				hudSysView.UpdateOffscreenState();
			}
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_degradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime))
		{
			m_ResLoader.Update(deltaTime);
		}
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		m_activeHuds.Clear();
		foreach (int item in m_HudDict.Keys.ToList())
		{
			UnregisterHud(item);
		}
		ClearBuilders();
		m_ResLoader.Dispose();
		UnityEngine.Object.Destroy(m_defaultRoot);
		m_defaultRoot = null;
		UpdateSource.RemoveLateUpdateEventHandler(OnMonoLateUpdate);
	}

	public int RegisterHud(WorldHudDefine.EWorldHudType type, Vector3 PosOffset, Quaternion RotOffset, WorldHudDefine.IUserTokenData userToken = null, Transform attachedTarget = null, int configId = -1, bool lookAtCamera = true)
	{
		string value = string.Empty;
		TDWorldHud data = TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetData(configId);
		if (data != null && !string.IsNullOrEmpty(data.resource))
		{
			value = data.resource;
		}
		else
		{
			WorldHudDefine.ResourcePath.TryGetValue(type, out value);
		}
		if (!string.IsNullOrEmpty(value))
		{
			HudEntityBase hudEntityBase = (HudEntityBase)ClassManager.Get(typeof(HudEntityBase));
			hudEntityBase.Init(m_uuidPoint, type, userToken);
			m_uuidPoint++;
			m_HudDict.set_Item(hudEntityBase.Uuid, hudEntityBase);
			AttachInfo attacheInfo = new AttachInfo
			{
				PosOffset = PosOffset,
				RotOffset = RotOffset,
				Target = attachedTarget,
				AutoDestroy = false
			};
			hudEntityBase.DataHandler.SetAttacheInfo(attacheInfo);
			hudEntityBase.DataHandler.SetLookAtCamera(lookAtCamera);
			if (configId != -1)
			{
				hudEntityBase.DataHandler.SetConfigId(configId);
			}
			m_ResLoader.Instantiate(hudEntityBase.Uuid, value, OnHudGameObjectLoadDone);
			return hudEntityBase.Uuid;
		}
		return -1;
	}

	public int RegisterHud(WorldHudDefine.EWorldHudType type, AttachInfo attachInfo, WorldHudDefine.IUserTokenData userToken = null, int configId = -1, LoadPriority loadPriority = LoadPriority.High)
	{
		string value = string.Empty;
		TDWorldHud data = TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetData(configId);
		if (data != null && !string.IsNullOrEmpty(data.resource))
		{
			value = data.resource;
		}
		else
		{
			WorldHudDefine.ResourcePath.TryGetValue(type, out value);
		}
		if (!string.IsNullOrEmpty(value))
		{
			HudEntityBase hudEntityBase = (HudEntityBase)ClassManager.Get(typeof(HudEntityBase));
			hudEntityBase.Init(m_uuidPoint, type, userToken);
			m_uuidPoint++;
			m_HudDict.set_Item(hudEntityBase.Uuid, hudEntityBase);
			hudEntityBase.DataHandler.SetAttacheInfo(attachInfo);
			hudEntityBase.DataHandler.SetLookAtCamera(loolAt: true);
			if (configId != -1)
			{
				hudEntityBase.DataHandler.SetConfigId(configId);
			}
			m_ResLoader.Instantiate(hudEntityBase.Uuid, value, OnHudGameObjectLoadDone, sync: false, loadPriority);
			return hudEntityBase.Uuid;
		}
		return -1;
	}

	public bool UnregisterHud(int uuid, bool usePool = true)
	{
		if (m_HudDict.Remove(uuid, out var value))
		{
			m_activeHuds.Remove(uuid);
			WorldHudDefine.ResourcePath.TryGetValue(value.HudType, out var value2);
			m_ResLoader.Recycle(uuid, value2, value.ViewHandler.Gameobject, usePool);
			try
			{
				ClassManager.Free(value);
			}
			catch (Exception ex)
			{
				MJLog.LogError(ex.ToString());
			}
			return true;
		}
		return false;
	}

	public void RefreshHUD(int uuid)
	{
		if (m_HudDict.TryGetValue(uuid, out var value))
		{
			value.Fresh();
		}
	}

	public void SetTokenAndRefresh(int uuid, WorldHudDefine.IUserTokenData userToken)
	{
		if (m_HudDict.TryGetValue(uuid, out var value))
		{
			value.DataHandler.SetUserToken(userToken);
			value.Fresh();
		}
	}

	public void SetVisible(int uuid, bool isShow, WorldHudDefine.EHudHideReason reason = WorldHudDefine.EHudHideReason.Common)
	{
		if (m_HudDict.TryGetValue(uuid, out var value))
		{
			value.DataHandler.SetVisible(isShow, reason);
		}
	}

	public bool IsVisible(int uuid, bool exceptAoi = false)
	{
		if (m_HudDict.TryGetValue(uuid, out var value))
		{
			if (exceptAoi)
			{
				return value.DataHandler.IsActiveExceptAoi;
			}
			return !value.DataHandler.NeedHide;
		}
		return false;
	}

	public void SetAllVisible(bool visible, string key = "Common")
	{
		HudBlock hudBlock = UIManager.GetBlock<HudBlock>() as HudBlock;
		if (hudBlock != null)
		{
			hudBlock.SetHudLock(key, !visible);
		}
	}

	public TDWorldHud GetHudConfig(int uuid)
	{
		if (m_HudDict.TryGetValue(uuid, out var value))
		{
			return value.DataHandler.HudConfig;
		}
		return default;
	}

	public float GetFovCompensation()
	{
		if (!AzurWorld.NestCoopKiboDuelMgr.IsInKiboDuel())
		{
			return 1f;
		}
		float num = math.tan(CameraManager.mainCamera.fieldOfView / 2f * MathF.PI / 180f);
		float num2 = math.tan(MathF.PI / 6f);
		return num / num2 * AzurWorld.HUDMgr.fovComposention;
	}

	public void RegisterHudVisibleChangedCallback(int uuid, Action<bool, int> callback)
	{
		if (uuid != -1 && callback != null && m_HudDict.TryGetValue(uuid, out var value) && value?.DataHandler != null)
		{
			HudDataHandler dataHandler = value.DataHandler;
			dataHandler.onActiveChange = (Action<bool, int>)Delegate.Remove(dataHandler.onActiveChange, callback);
			HudDataHandler dataHandler2 = value.DataHandler;
			dataHandler2.onActiveChange = (Action<bool, int>)Delegate.Combine(dataHandler2.onActiveChange, callback);
		}
	}

	public void UnregisterHudVisibleChangedCallback(int uuid, Action<bool, int> callback)
	{
		if (uuid != -1 && callback != null && m_HudDict.TryGetValue(uuid, out var value) && value?.DataHandler != null)
		{
			HudDataHandler dataHandler = value.DataHandler;
			dataHandler.onActiveChange = (Action<bool, int>)Delegate.Remove(dataHandler.onActiveChange, callback);
		}
	}

	public void AttachToHudComponent(int uuid, HudComponent root, int index = int.MaxValue)
	{
		if (!m_HudDict.TryGetValue(uuid, out var value))
		{
			return;
		}
		if (index < 0)
		{
			index = 0;
		}
		root.m_Layout.Insert(value, index);
		if (value.ViewHandler is HudSysView hudSysView)
		{
			hudSysView.SetParent(root);
			if (hudSysView.Gameobject != null)
			{
				hudSysView.OnAttachToParent(root.gameObject);
			}
		}
		else if (value.ViewHandler is HomeDormView)
		{
			root.OnAddRemoveStaticSubHud(uuid);
		}
	}

	public void DetachFromHudComponent(int uuid, HudComponent root)
	{
		if (m_HudDict.TryGetValue(uuid, out var value))
		{
			root.m_Layout.Remove(value);
			if (value.ViewHandler is HudSysView hudSysView)
			{
				hudSysView.SetParent(null);
				hudSysView.OnAttachToParent(null);
			}
			else if (value.ViewHandler is HomeDormView)
			{
				root.OnAddRemoveStaticSubHud(uuid, add: false);
			}
		}
	}

	public int GetSiblingIndex(int uuid, HudComponent root)
	{
		if (m_HudDict.TryGetValue(uuid, out var value))
		{
			return root.m_Layout.GetSiblingIndex(value);
		}
		return -1;
	}

	public void SetStaticHUDAlpha(int uuid, float alphaValue)
	{
		if (m_HudDict.TryGetValue(uuid, out var value) && value.ViewHandler is HomeDormView homeDormView)
		{
			homeDormView.UpdateAlpha(alphaValue);
		}
	}

	public void SetNameBarAlpha(int uuid, float alpha)
	{
		if (m_HudDict.TryGetValue(uuid, out var value) && value.ViewHandler is HudSysView { Gameobject: var gameobject })
		{
			(gameobject?.GetComponentInChildren<HudNameComponent>())?.SetAlpha(alpha);
		}
	}

	private void OnHudGameObjectLoadDone(int uuid, GameObject gameObject)
	{
		if (m_HudDict.TryGetValue(uuid, out var value))
		{
			value.ViewHandler.OnGameObjectLoadDone(gameObject);
			TryRenameHudGameObject(value, gameObject);
			value.ViewHandler.CaculateTransform();
			value.ViewHandler.AfterGameObjectLoadDone();
			HudDataHandler dataHandler = value.DataHandler;
			dataHandler.onActiveChange = (Action<bool, int>)Delegate.Combine(dataHandler.onActiveChange, new Action<bool, int>(OnHudActiveChange));
			OnHudActiveChange(!value.DataHandler.NeedHide, uuid);
			value.Fresh();
		}
	}

	private void TryRenameHudGameObject(HudEntityBase hud, GameObject gameObject)
	{
		if (hud != null && !(gameObject == null) && TryGetHudOwnerInfo(hud, out var spawnerId, out var entityId))
		{
			gameObject.name = $"{gameObject.name} [hud:{hud.HudType} spawner:{spawnerId} entity:{entityId}]";
		}
	}

	private static bool TryGetHudOwnerInfo(HudEntityBase hud, out int spawnerId, out int entityId)
	{
		spawnerId = 0;
		entityId = 0;
		if (!(hud?.DataHandler?.UserToken is IHudSysViewToken { owner: var owner }))
		{
			return false;
		}
		WorldEntity worldEntity = owner?.entity as WorldEntity;
		if (worldEntity?.worldData == null || worldEntity.data == null)
		{
			return false;
		}
		spawnerId = worldEntity.worldData.spawnerId;
		entityId = worldEntity.data.entityId;
		return spawnerId > 0;
	}

	private void OnHudActiveChange(bool active, int uuid)
	{
		if (uuid != -1)
		{
			if (active)
			{
				m_activeHuds.Add(uuid);
			}
			else
			{
				m_activeHuds.Remove(uuid);
			}
		}
	}

	public GameObject GetDefaultRoot()
	{
		return m_defaultRoot;
	}

	public void DoGc()
	{
		m_ResLoader.DoGc();
		HudBlock hudBlock = UIManager.GetBlock<HudBlock>() as HudBlock;
		if (hudBlock != null)
		{
			hudBlock.DoGc();
		}
	}

	private int GetCompareLv(int calcType)
	{
		int currentControlHeroLv = AzurWorld.formationMgr.GetCurrentControlHeroLv();
		if (calcType == 2)
		{
			int formationMaxLv = AzurWorld.formationMgr.GetFormationMaxLv();
			if (formationMaxLv <= 0)
			{
				return currentControlHeroLv;
			}
			return formationMaxLv;
		}
		return currentControlHeroLv;
	}

	private bool isPassLvCondt(List<int> lvInfo, int monsterLv, int compLv)
	{
		if (lvInfo != null && lvInfo.Count > 0)
		{
			int num = lvInfo.get_Item(0);
			int num2 = ((lvInfo.Count > 1) ? lvInfo.get_Item(1) : 0);
			int num3 = monsterLv - compLv;
			if (num3 >= num)
			{
				if (num2 > 0)
				{
					return num3 <= num2;
				}
				return true;
			}
		}
		return false;
	}

	public bool GetMonsterHubCol(int monsterLv, out string nameCol, out string lvCol, out bool isRedLv)
	{
		nameCol = null;
		lvCol = null;
		isRedLv = false;
		TDEnemyMark data = TDBaseTable<TDEnemyMarkTable, TDEnemyMark, int>.GetData(1);
		if (data != null)
		{
			int compareLv = GetCompareLv(data.displaymode);
			if (compareLv <= 0)
			{
				return false;
			}
			List<int> hardmarkParameter = data.hardmarkParameter;
			if (isPassLvCondt(hardmarkParameter, monsterLv, compareLv))
			{
				nameCol = data.hardnamemarkcolor;
				lvCol = data.hardlvmarkcolor;
				isRedLv = true;
				return true;
			}
			List<int> normalmarkParameter = data.normalmarkParameter;
			if (isPassLvCondt(normalmarkParameter, monsterLv, compareLv))
			{
				nameCol = data.normalnamemarkcolor;
				lvCol = data.normallvmarkcolor;
				return true;
			}
		}
		return false;
	}

	public void GetUsedHud(List<HudEntityBase> list)
	{
		foreach (HudEntityBase value in m_HudDict.Values)
		{
			list.Add(value);
		}
	}

	public void ChangeUpdateInterval(int updateInterval)
	{
		_updateInterval = updateInterval;
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("WorldHudManager.OnUpdate", Macro.EWorldDegradeSlot.WorldHudManager);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}

	private void InitBuilders()
	{
		m_TemplateBuidler = new Dictionary<WorldHudDefine.EWorldHudType, BuildHUDTemplate>
		{
			{
				WorldHudDefine.EWorldHudType.CommonImage,
				CommonImageBuilder
			},
			{
				WorldHudDefine.EWorldHudType.SingleImage,
				CommonImageBuilder
			},
			{
				WorldHudDefine.EWorldHudType.MsgBubble,
				BubbleMsgBuilder
			},
			{
				WorldHudDefine.EWorldHudType.BubbleIcon,
				BubbleIconBuilder
			},
			{
				WorldHudDefine.EWorldHudType.BubbleIconRestoration,
				BubbleIconRestoration
			},
			{
				WorldHudDefine.EWorldHudType.ArealLevelConter,
				ArealLevelConterBuilder
			}
		};
	}

	private void ClearBuilders()
	{
		m_TemplateBuidler.Clear();
		m_TemplateBuidler = null;
	}

	public int RegisterHudTemplate(int configId, AttachInfo attachedInfo, WorldHudDefine.IUserTokenData token = null, LoadPriority loadPriority = LoadPriority.High)
	{
		TDWorldHud data = TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetData(configId);
		int result = -1;
		if (data != null)
		{
			WorldHudDefine.EWorldHudType hudType = (WorldHudDefine.EWorldHudType)data.hudType;
			result = ((!m_TemplateBuidler.TryGetValue(hudType, out var value)) ? RegisterHud(hudType, attachedInfo, token, configId, loadPriority) : value(configId, attachedInfo, token, loadPriority));
		}
		return result;
	}

	private int CommonImageBuilder(int configId, AttachInfo attachedInfo, WorldHudDefine.IUserTokenData token, LoadPriority loadPriority)
	{
		TDWorldHud data = TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetData(configId);
		CommonImgUserToken commonImgUserToken = ClassManager.Get<CommonImgUserToken>();
		attachedInfo.PosOffset = data.PosOffset;
		attachedInfo.RotOffset = data.RotOffset;
		commonImgUserToken.ImageSourcePath = data.imagePath;
		commonImgUserToken.AnimIn = string.Empty;
		commonImgUserToken.AnimOut = string.Empty;
		commonImgUserToken.Scale = data.Scale;
		return RegisterHud(WorldHudDefine.EWorldHudType.CommonImage, attachedInfo, commonImgUserToken, configId, loadPriority);
	}

	private int BubbleMsgBuilder(int configId, AttachInfo attachedInfo, WorldHudDefine.IUserTokenData token, LoadPriority loadPriority)
	{
		TDWorldHud data = TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetData(configId);
		if (data != null)
		{
			string[] array = data.imagePath.Split("|");
			BubbleMsgToken bubbleMsgToken = (BubbleMsgToken)token;
			if (!string.IsNullOrEmpty(array.ElementAtOrDefault(0)))
			{
				bubbleMsgToken.backgroundPath = array[0];
			}
			if (!string.IsNullOrEmpty(array.ElementAtOrDefault(1)))
			{
				bubbleMsgToken.iconPath = array[1];
			}
			token = bubbleMsgToken;
		}
		return RegisterHud(WorldHudDefine.EWorldHudType.MsgBubble, attachedInfo, token, configId, loadPriority);
	}

	private int BubbleIconBuilder(int configId, AttachInfo attachedInfo, WorldHudDefine.IUserTokenData token, LoadPriority loadPriority)
	{
		TDWorldHud data = TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetData(configId);
		if (data != null)
		{
			string[] array = data.imagePath.Split("|");
			if (token == null)
			{
				token = new BubbleIconToken();
			}
			BubbleIconToken bubbleIconToken = (BubbleIconToken)token;
			if (!string.IsNullOrEmpty(array.ElementAtOrDefault(0)))
			{
				bubbleIconToken.backgroundPath = array[0];
			}
			if (!string.IsNullOrEmpty(array.ElementAtOrDefault(1)))
			{
				bubbleIconToken.iconPath = array[1];
			}
			token = bubbleIconToken;
		}
		return RegisterHud(WorldHudDefine.EWorldHudType.BubbleIcon, attachedInfo, token, configId, loadPriority);
	}

	private int BubbleIconRestoration(int configId, AttachInfo attachedInfo, WorldHudDefine.IUserTokenData token, LoadPriority loadPriority)
	{
		TDWorldHud data = TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetData(configId);
		if (data != null)
		{
			string[] array = data.imagePath.Split("|");
			if (token == null)
			{
				token = new BubbleIconToken();
			}
			BubbleIconToken bubbleIconToken = (BubbleIconToken)token;
			if (!string.IsNullOrEmpty(array.ElementAtOrDefault(0)))
			{
				bubbleIconToken.backgroundPath = array[0];
			}
			if (!string.IsNullOrEmpty(array.ElementAtOrDefault(1)))
			{
				bubbleIconToken.iconPath = array[1];
			}
			if (!string.IsNullOrEmpty(array.ElementAtOrDefault(2)))
			{
				bubbleIconToken.iconRestorationPath = array[2];
			}
			token = bubbleIconToken;
		}
		return RegisterHud(WorldHudDefine.EWorldHudType.BubbleIconRestoration, attachedInfo, token, configId, loadPriority);
	}

	private int ArealLevelConterBuilder(int configId, AttachInfo attachedInfo, WorldHudDefine.IUserTokenData token, LoadPriority loadPriority)
	{
		TDWorldHud data = TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetData(configId);
		if (data != null)
		{
			string[] array = data.imagePath.Split("|");
			if (token == null)
			{
				token = new BubbleIconToken();
			}
			BubbleIconToken bubbleIconToken = (BubbleIconToken)token;
			if (!string.IsNullOrEmpty(array.ElementAtOrDefault(0)))
			{
				bubbleIconToken.backgroundPath = array[0];
			}
			if (!string.IsNullOrEmpty(array.ElementAtOrDefault(1)))
			{
				bubbleIconToken.iconPath = array[1];
			}
			token = bubbleIconToken;
		}
		return RegisterHud(WorldHudDefine.EWorldHudType.ArealLevelConter, attachedInfo, token, configId, loadPriority);
	}
}
