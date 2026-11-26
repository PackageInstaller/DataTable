using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class HudSystem : ISystem, IClass, ITransmit, IUpdate, IDead
{
	private Dictionary<WorldHudDefine.EWorldHudType, List<int>> m_hudDict = new Dictionary<WorldHudDefine.EWorldHudType, List<int>>();

	private Dictionary<WorldHudDefine.EWorldHudType, HudComponent> m_hudComponentDict = new Dictionary<WorldHudDefine.EWorldHudType, HudComponent>();

	private List<WorldHudDefine.EWorldHudType> m_hudSpecialTypeList = new List<WorldHudDefine.EWorldHudType> { WorldHudDefine.EWorldHudType.HomeDorm };

	private bool _hideHudExceptBuff;

	private EntityHandle m_EntityHandle;

	private bool m_HaveRegisteredDefault;

	private bool m_HaveAnyDefaultHUD;

	private HudComponent m_hudComponent;

	private HashSet<WorldHudDefine.EHudHideReason> m_HideReason = new HashSet<WorldHudDefine.EHudHideReason>();

	private bool m_isShow;

	private bool m_isShowFloatingBar;

	private bool m_isShowSheldBar;

	private bool m_IsDisableAOIHide;

	private bool m_FollowPetModelVisibility;

	private float m_curHp;

	private float m_maxHp;

	private string m_emojiName;

	private List<int> m_TaskIdList = new List<int>();

	private List<int> m_SlotTempList = new List<int>();

	private Dictionary<int, List<int>> m_hudSlots = new Dictionary<int, List<int>>();

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "HudSystem";

	public bool isUpdateFrameAble { get; } = true;

	private int RegisterHud(WorldHudDefine.EWorldHudType type, WorldHudDefine.IUserTokenData userToken = null, bool repeat = false)
	{
		if (WorldHudDefine.GetHudTypeDefaultConfig(type, out var configId))
		{
			RegisterHudTemplate(configId, userToken);
		}
		if (!m_hudDict.TryGetValue(type, out var value))
		{
			m_hudDict.set_Item(type, new List<int>());
		}
		else if (value.Count > 0 && !repeat)
		{
			_ = 20011;
			return -1;
		}
		if (m_hudComponent == null)
		{
			HudBlock hudBlock = UIManager.GetBlock<HudBlock>() as HudBlock;
			if (!hudBlock)
			{
				return -1;
			}
			m_hudComponent = hudBlock.RegisterHudComponent(m_EntityHandle);
			if ((bool)m_hudComponent)
			{
				m_hudComponent.IsDisableAlphaHide = m_IsDisableAOIHide;
			}
			bool visble = m_HideReason.Count == 0;
			m_hudComponent.SetVisible(visble, WorldHudDefine.EHudHideReason.HudSysHideAll, immediately: true);
		}
		AttachInfo attachInfo = new AttachInfo
		{
			Target = m_EntityHandle.entity.transform.GetRawTransform()
		};
		int num = -1;
		num = ((!TryGetLoadPriority(out var loadPriority)) ? AzurWorld.HUDMgr.RegisterHud(type, attachInfo, userToken) : AzurWorld.HUDMgr.RegisterHud(type, attachInfo, userToken, -1, loadPriority));
		if (num != -1)
		{
			AddHUD2Dict(type, num);
			m_hudComponent.OnAddRemoveSubHud(num);
		}
		return num;
	}

	public int RegisterHudTemplate(int configId, WorldHudDefine.IUserTokenData userToken = null, bool repeat = false)
	{
		TDWorldHud data = TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetData(configId);
		if (data == null)
		{
			return -1;
		}
		WorldHudDefine.EWorldHudType hudType = (WorldHudDefine.EWorldHudType)data.hudType;
		if (!m_hudDict.TryGetValue(hudType, out var value))
		{
			m_hudDict.set_Item(hudType, new List<int>());
		}
		else if (value.Count > 0 && !repeat)
		{
			_ = 20011;
			return -1;
		}
		if (m_hudComponent == null)
		{
			HudBlock hudBlock = UIManager.GetBlock<HudBlock>() as HudBlock;
			if (!hudBlock)
			{
				return -1;
			}
			m_hudComponent = hudBlock.RegisterHudComponent(m_EntityHandle);
			if ((bool)m_hudComponent)
			{
				m_hudComponent.IsDisableAlphaHide = m_IsDisableAOIHide;
			}
			bool visble = m_HideReason.Count == 0;
			m_hudComponent.SetVisible(visble, WorldHudDefine.EHudHideReason.HudSysHideAll, immediately: true);
		}
		AttachInfo attachedInfo = new AttachInfo
		{
			Target = m_EntityHandle.entity.transform.GetRawTransform()
		};
		int num = -1;
		num = ((!TryGetLoadPriority(out var loadPriority)) ? AzurWorld.HUDMgr.RegisterHudTemplate(configId, attachedInfo, userToken) : AzurWorld.HUDMgr.RegisterHudTemplate(configId, attachedInfo, userToken, loadPriority));
		if (num != -1)
		{
			AddHUD2Dict(hudType, num);
			AddToSlots(data.slots, num);
			m_hudComponent.OnAddRemoveSubHud(num, add: true, GetHudTypeIndex(data.slots, m_hudComponent));
		}
		return num;
	}

	public bool TryGetRegisteredHud(WorldHudDefine.EWorldHudType hudType, ref List<int> hudUuids)
	{
		if (hudUuids == null)
		{
			return false;
		}
		hudUuids.Clear();
		if (!m_hudDict.TryGetValue(hudType, out var value))
		{
			return false;
		}
		hudUuids.AddRange(value);
		return hudUuids.Count > 0;
	}

	private void SetNameBarAlpha(float alpha)
	{
		if (!m_hudDict.TryGetValue(WorldHudDefine.EWorldHudType.NameBar, out var value))
		{
			return;
		}
		foreach (int item in value)
		{
			AzurWorld.HUDMgr.SetNameBarAlpha(item, alpha);
		}
	}

	private int RegisterCustomHud(WorldHudDefine.EWorldHudType type, AttachInfo attachInfo, WorldHudDefine.IUserTokenData userToken = null, bool repeat = false)
	{
		if (WorldHudDefine.GetHudTypeDefaultConfig(type, out var configId))
		{
			return RegisterCustomHud(configId, attachInfo, userToken, repeat);
		}
		return -1;
	}

	private int RegisterCustomHud(int configId, AttachInfo attachInfo, WorldHudDefine.IUserTokenData userToken = null, bool repeat = false)
	{
		TDWorldHud data = TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetData(configId);
		if (data == null)
		{
			return -1;
		}
		WorldHudDefine.EWorldHudType hudType = (WorldHudDefine.EWorldHudType)data.hudType;
		if (!m_hudDict.TryGetValue(hudType, out var value))
		{
			m_hudDict.set_Item(hudType, new List<int>());
		}
		else if (value.Count > 0 && !repeat)
		{
			_ = 20011;
			return -1;
		}
		int num = -1;
		num = ((!TryGetLoadPriority(out var loadPriority)) ? AzurWorld.HUDMgr.RegisterHudTemplate(configId, attachInfo, userToken) : AzurWorld.HUDMgr.RegisterHudTemplate(configId, attachInfo, userToken, loadPriority));
		if (num != -1)
		{
			if (!m_hudComponentDict.TryGetValue(hudType, out var value2))
			{
				HudBlock hudBlock = UIManager.GetBlock<HudBlock>() as HudBlock;
				if (!hudBlock)
				{
					return -1;
				}
				value2 = hudBlock.RegisterHudComponent(m_EntityHandle);
				m_hudComponentDict.set_Item(hudType, value2);
				value2.IsDisableAlphaHide = m_IsDisableAOIHide;
				bool visble = m_HideReason.Count == 0;
				value2.SetVisible(visble, WorldHudDefine.EHudHideReason.HudSysHideAll, immediately: true);
				if (attachInfo.Target != null)
				{
					value2.SetAttachInfo(attachInfo.Target, attachInfo.PosOffset);
				}
			}
			AddHUD2Dict(hudType, num);
			AddToSlots(data.slots, num);
			value2.OnAddRemoveSubHud(num, add: true, GetHudTypeIndex(data.slots, value2));
		}
		return num;
	}

	private void AddHUD2Dict(WorldHudDefine.EWorldHudType type, int uuid)
	{
		m_hudDict.get_Item(type).Add(uuid);
		if (_hideHudExceptBuff && type != WorldHudDefine.EWorldHudType.EntityBuff)
		{
			SetHudVisible(type, isShow: false);
		}
		m_EntityHandle.GetEntity<AliveEntity>()?.handler?.hudRegisterHandler?.Invoke(uuid);
	}

	private void UnRegisterHud(WorldHudDefine.EWorldHudType type)
	{
		if (!m_hudDict.TryGetValue(type, out var value))
		{
			return;
		}
		foreach (int item in value)
		{
			RemoveFromSlots(item);
			m_hudComponent?.OnAddRemoveSubHud(item, add: false);
			if (m_hudComponentDict.TryGetValue(type, out var value2))
			{
				value2.OnAddRemoveSubHud(item, add: false);
			}
			AzurWorld.HUDMgr.UnregisterHud(item);
			m_EntityHandle.GetEntity<AliveEntity>()?.handler?.hudUnregisterHandler?.Invoke(item);
		}
		value.Clear();
	}

	public void UnRegisterHud(int uuid)
	{
		foreach (KeyValuePair<WorldHudDefine.EWorldHudType, List<int>> item in m_hudDict)
		{
			WorldHudDefine.EWorldHudType key = item.Key;
			List<int> value = item.Value;
			for (int num = value.Count - 1; num >= 0; num--)
			{
				if (value.get_Item(num) == uuid)
				{
					value.RemoveAt(num);
					RemoveFromSlots(uuid);
					m_hudComponent?.OnAddRemoveSubHud(uuid, add: false);
					if (m_hudComponentDict.TryGetValue(key, out var value2))
					{
						value2.OnAddRemoveSubHud(uuid, add: false);
					}
					AzurWorld.HUDMgr.UnregisterHud(uuid);
					m_EntityHandle.GetEntity<AliveEntity>()?.handler?.hudUnregisterHandler?.Invoke(uuid);
					return;
				}
			}
		}
	}

	private void SetHudVisible(WorldHudDefine.EWorldHudType type, bool isShow, WorldHudDefine.EHudHideReason reason = WorldHudDefine.EHudHideReason.Common)
	{
		if (m_hudDict.TryGetValue(type, out var value))
		{
			for (int num = value.Count - 1; num >= 0; num--)
			{
				SetHudVisible(value.get_Item(num), isShow, reason);
			}
		}
	}

	private void SetHudVisible(int uuid, bool isShow, WorldHudDefine.EHudHideReason reason = WorldHudDefine.EHudHideReason.Common)
	{
		AzurWorld.HUDMgr.SetVisible(uuid, isShow, reason);
		if (reason == WorldHudDefine.EHudHideReason.SlotHide)
		{
			return;
		}
		foreach (KeyValuePair<int, List<int>> hudSlot in m_hudSlots)
		{
			int key = hudSlot.Key;
			List<int> value = hudSlot.Value;
			for (int num = value.Count - 1; num >= 0; num--)
			{
				if (value.get_Item(num) == uuid)
				{
					RefreshSlots(key);
					return;
				}
			}
		}
	}

	public void SetVisible(bool isShow, WorldHudDefine.EHudHideReason reason = WorldHudDefine.EHudHideReason.HudSysHideAll)
	{
		if (isShow)
		{
			m_HideReason.Remove(reason);
		}
		else
		{
			m_HideReason.Add(reason);
		}
		SyncHUD2Visibility(isShow, reason);
		bool flag = m_HideReason.Count == 0;
		bool flag2 = flag;
		if (!flag2 && m_HideReason.Count == 1 && m_HideReason.Contains(WorldHudDefine.EHudHideReason.MainScreenSpecialKibo))
		{
			flag2 = true;
		}
		m_hudComponent?.SetVisible(flag, WorldHudDefine.EHudHideReason.HudSysHideAll, immediately: true);
		foreach (HudComponent value2 in m_hudComponentDict.Values)
		{
			value2.SetVisible(flag, WorldHudDefine.EHudHideReason.HudSysHideAll, immediately: true);
		}
		foreach (WorldHudDefine.EWorldHudType hudSpecialType in m_hudSpecialTypeList)
		{
			if (!m_hudDict.TryGetValue(hudSpecialType, out var value))
			{
				continue;
			}
			foreach (int item in value)
			{
				AzurWorld.HUDMgr.SetVisible(item, flag, WorldHudDefine.EHudHideReason.HudSysHideAll);
			}
		}
		if (m_EntityHandle != null && m_EntityHandle.IsValid())
		{
			Entity entity = m_EntityHandle.entity;
			if (entity != null && entity.data != null)
			{
				FloatingBarManager.SetFloatingBarVisible(entity.data.entityId, flag2);
			}
		}
	}

	private void SyncHUD2Visibility(bool isShow, WorldHudDefine.EHudHideReason reason)
	{
		if (reason == WorldHudDefine.EHudHideReason.EntityInvalid || m_EntityHandle == null || !m_EntityHandle.IsValid())
		{
			return;
		}
		WorldEntity worldEntity = m_EntityHandle?.GetEntity<WorldEntity>();
		if (worldEntity?.worldData != null && worldEntity.worldData.worldUnitId != 0L)
		{
			if (!TryGetWorldUnit(out var _, out var worldUnit))
			{
				MJLog.LogError("[HudSystem] SyncHUD2Visibility failed, WorldUnit not found. EntityId:{0}, WorldUnitId:{1}, IsShow:{2}, Reason:{3}", (worldEntity?.data?.entityId).GetValueOrDefault(), (worldEntity?.worldData?.worldUnitId).GetValueOrDefault(), isShow, reason, ELogModule.UIMgr);
			}
			else
			{
				worldUnit.HUDComponent.SetVisible(isShow, reason);
			}
		}
	}

	private bool TryGetWorldUnit(out WorldEntity worldEntity, out WorldUnit worldUnit)
	{
		worldEntity = m_EntityHandle?.GetEntity<WorldEntity>();
		worldUnit = null;
		if (worldEntity?.worldData == null || worldEntity.worldData.worldUnitId == 0L)
		{
			return false;
		}
		worldUnit = AzurWorld.worldUnitMgr?.GetWorldUnit(worldEntity.worldData.worldUnitId);
		return worldUnit != null;
	}

	public void SetHudVisibleExceptBuff(bool isShow)
	{
		_hideHudExceptBuff = !isShow;
		foreach (KeyValuePair<WorldHudDefine.EWorldHudType, List<int>> item in m_hudDict)
		{
			if (item.Key != WorldHudDefine.EWorldHudType.EntityBuff)
			{
				SetHudVisible(item.Key, isShow);
			}
		}
	}

	private void RefreshHud(WorldHudDefine.EWorldHudType type, bool register = false)
	{
		if (register && GetHudCount(type) == 0)
		{
			RegisterHud(type);
		}
		bool flag = !_hideHudExceptBuff || type == WorldHudDefine.EWorldHudType.EntityBuff;
		if (!m_hudDict.TryGetValue(type, out var value))
		{
			return;
		}
		foreach (int item in value)
		{
			AzurWorld.HUDMgr.SetVisible(item, flag, WorldHudDefine.EHudHideReason.StopRefresh);
			if (flag)
			{
				AzurWorld.HUDMgr.RefreshHUD(item);
			}
		}
	}

	private void RefreshHud(WorldHudDefine.EWorldHudType type, WorldHudDefine.IUserTokenData userToken, bool register = false, int cfgId = -1)
	{
		_ = 22001;
		if (register && GetHudCount(type) == 0)
		{
			if (cfgId > 0)
			{
				RegisterHudTemplate(cfgId, userToken);
			}
			else
			{
				RegisterHud(type, userToken);
			}
		}
		if (m_hudDict.TryGetValue(type, out var value))
		{
			_ = 22001;
			{
				foreach (int item in value)
				{
					_ = 22001;
					AzurWorld.HUDMgr.SetTokenAndRefresh(item, userToken);
				}
				return;
			}
		}
		_ = 22001;
	}

	private int GetHudCount(WorldHudDefine.EWorldHudType type)
	{
		if (m_hudDict.TryGetValue(type, out var value))
		{
			return value.Count;
		}
		return 0;
	}

	async UniTask ISystem.Initialize(EntityHandle handle)
	{
		UnregisterAllHud();
		ResetData();
		m_EntityHandle = handle;
		ApplyMainScreenSpecialKiboHudState();
		m_HaveAnyDefaultHUD = HaveAnyDefaultHUD();
	}

	private void ApplyMainScreenSpecialKiboHudState()
	{
		MonsterEntity monsterEntity = m_EntityHandle?.GetEntity<MonsterEntity>();
		if (monsterEntity != null && monsterEntity.data.SpecialTypeParam != EMonsterSpecialType.Normal && AzurWorld.SpecialMonsterHudManager != null && AzurWorld.SpecialMonsterHudManager.TryGetMainScreenHudVisible(monsterEntity.data.worldMapId, out var visible))
		{
			SetVisible(visible, WorldHudDefine.EHudHideReason.MainScreenSpecialKibo);
		}
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		AliveEntity aliveEntity = m_EntityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return;
		}
		if (type == ETransmitType.Dead && aliveEntity is MonsterEntity)
		{
			SetHudVisibleExceptBuff(isShow: false);
			return;
		}
		switch (type)
		{
		case ETransmitType.RegisterHud:
		{
			CommonArgs commonArgs = args as CommonArgs;
			WorldHudDefine.IUserTokenData valueOrDefault2 = commonArgs.GetValueOrDefault<WorldHudDefine.IUserTokenData>("userToken", null);
			bool valueOrDefault3 = commonArgs.GetValueOrDefault("repeat", defaultT: false);
			int valueOrDefault4 = commonArgs.GetValueOrDefault("configId", -1);
			if (valueOrDefault4 != -1)
			{
				RegisterHudTemplate(valueOrDefault4, valueOrDefault2, valueOrDefault3);
				return;
			}
			WorldHudDefine.EWorldHudType value2 = commonArgs.GetValue<WorldHudDefine.EWorldHudType>("hudType");
			RegisterHud(value2, valueOrDefault2, valueOrDefault3);
			return;
		}
		case ETransmitType.UnRegisterHud:
		{
			CommonArgs obj = args as CommonArgs;
			WorldHudDefine.EWorldHudType value = obj.GetValue<WorldHudDefine.EWorldHudType>("hudType");
			int valueOrDefault = obj.GetValueOrDefault("uuid", -1);
			if (valueOrDefault != -1)
			{
				UnRegisterHud(valueOrDefault);
			}
			else
			{
				UnRegisterHud(value);
			}
			break;
		}
		}
		switch (type)
		{
		case ETransmitType.RegisterCustomHud:
		{
			CommonArgs obj2 = args as CommonArgs;
			WorldHudDefine.IUserTokenData valueOrDefault8 = obj2.GetValueOrDefault<WorldHudDefine.IUserTokenData>("userToken", null);
			bool valueOrDefault9 = obj2.GetValueOrDefault("repeat", defaultT: false);
			int valueOrDefault10 = obj2.GetValueOrDefault("configId", -1);
			WorldHudDefine.EWorldHudType valueOrDefault11 = obj2.GetValueOrDefault("hudType", WorldHudDefine.EWorldHudType.None);
			AttachInfo valueOrDefault12 = obj2.GetValueOrDefault<AttachInfo>("attachInfo", default);
			if (valueOrDefault10 != -1)
			{
				RegisterCustomHud(valueOrDefault10, valueOrDefault12, valueOrDefault8, valueOrDefault9);
			}
			else
			{
				RegisterCustomHud(valueOrDefault11, valueOrDefault12, valueOrDefault8, valueOrDefault9);
			}
			return;
		}
		case ETransmitType.HudSysInitDone:
			return;
		case ETransmitType.HideAllHud:
		{
			WorldHudDefine.EHudHideReason reason = WorldHudDefine.EHudHideReason.Common;
			if (args is CommonArgs commonArgs3)
			{
				reason = commonArgs3.GetValueOrDefault("reason", WorldHudDefine.EHudHideReason.Common);
			}
			SetVisible(isShow: false, reason);
			return;
		}
		case ETransmitType.ShowAllHud:
		{
			WorldHudDefine.EHudHideReason reason2 = WorldHudDefine.EHudHideReason.Common;
			if (args is CommonArgs commonArgs4)
			{
				reason2 = commonArgs4.GetValueOrDefault("reason", WorldHudDefine.EHudHideReason.Common);
			}
			SetVisible(isShow: true, reason2);
			return;
		}
		case ETransmitType.ShowHud:
		{
			CommonArgs commonArgs2 = args as CommonArgs;
			int valueOrDefault5 = commonArgs2.GetValueOrDefault("hudId", -1);
			bool valueOrDefault6 = commonArgs2.GetValueOrDefault("show", defaultT: true);
			WorldHudDefine.EHudHideReason valueOrDefault7 = commonArgs2.GetValueOrDefault("reason", WorldHudDefine.EHudHideReason.Common);
			if (valueOrDefault5 != -1)
			{
				SetHudVisible(valueOrDefault5, valueOrDefault6, valueOrDefault7);
				break;
			}
			WorldHudDefine.EWorldHudType value3 = commonArgs2.GetValue<WorldHudDefine.EWorldHudType>("hudType");
			SetHudVisible(value3, valueOrDefault6, valueOrDefault7);
			break;
		}
		}
		if (type == ETransmitType.HandleHUDAOIHide)
		{
			bool valueOrDefault13 = (args as CommonArgs).GetValueOrDefault("disable", defaultT: false);
			if (valueOrDefault13 != m_IsDisableAOIHide)
			{
				m_IsDisableAOIHide = valueOrDefault13;
				if ((bool)m_hudComponent)
				{
					m_hudComponent.IsDisableAlphaHide = m_IsDisableAOIHide;
				}
				foreach (HudComponent value5 in m_hudComponentDict.Values)
				{
					if ((bool)value5)
					{
						value5.IsDisableAlphaHide = m_IsDisableAOIHide;
					}
				}
				if (m_IsDisableAOIHide && !m_HaveRegisteredDefault)
				{
					RegisterDefaultHud();
				}
			}
		}
		if (type == ETransmitType.RefreshHUD && args is RefreshHudTransmitArgs refreshHudTransmitArgs)
		{
			RefreshHud(refreshHudTransmitArgs.HudType);
		}
		else if (type == ETransmitType.RefreshHUD)
		{
			CommonArgs obj3 = args as CommonArgs;
			WorldHudDefine.IUserTokenData valueOrDefault14 = obj3.GetValueOrDefault<WorldHudDefine.IUserTokenData>("userToken", null);
			WorldHudDefine.EWorldHudType value4 = obj3.GetValue<WorldHudDefine.EWorldHudType>("hudType");
			_ = 22001;
			bool valueOrDefault15 = obj3.GetValueOrDefault("register", defaultT: false);
			int valueOrDefault16 = obj3.GetValueOrDefault("configId", -1);
			RefreshHud(value4, valueOrDefault14, valueOrDefault15, valueOrDefault16);
		}
		if (aliveEntity is MonsterEntity)
		{
			switch (type)
			{
			case ETransmitType.RefreshMonsterHUDNameAndLv:
				RefreshMonsterNameAndLvHub(aliveEntity as MonsterEntity);
				break;
			case ETransmitType.ShieldHPChange:
			{
				ShieldHPBarChangeArgs shieldHPBarChangeArgs = (ShieldHPBarChangeArgs)args;
				m_isShowSheldBar = shieldHPBarChangeArgs.remainTime > 0f;
				m_curHp = shieldHPBarChangeArgs.current;
				m_maxHp = shieldHPBarChangeArgs.max;
				FloatBarToken floatBarToken = ClassManager.Get<FloatBarToken>();
				floatBarToken.owner = m_EntityHandle;
				floatBarToken.current = m_curHp;
				floatBarToken.max = m_maxHp;
				RefreshHud(WorldHudDefine.EWorldHudType.SheldBar, floatBarToken, register: true);
				SetHudVisible(WorldHudDefine.EWorldHudType.SheldBar, m_isShowSheldBar);
				break;
			}
			}
		}
		if (aliveEntity is WorldItemEntity)
		{
			switch (type)
			{
			case ETransmitType.WorldItemBreakAttackEvent:
			{
				WorldItemBreakAttackArgs worldItemBreakAttackArgs = (WorldItemBreakAttackArgs)args;
				m_isShowFloatingBar = worldItemBreakAttackArgs.nowHp <= worldItemBreakAttackArgs.maxHp && worldItemBreakAttackArgs.isShow;
				m_curHp = worldItemBreakAttackArgs.nowHp;
				m_maxHp = worldItemBreakAttackArgs.maxHp;
				FloatBarToken floatBarToken2 = ClassManager.Get<FloatBarToken>();
				floatBarToken2.owner = m_EntityHandle;
				floatBarToken2.current = m_curHp;
				floatBarToken2.reduceHp = worldItemBreakAttackArgs.reduceHp;
				floatBarToken2.max = m_maxHp;
				RefreshHud(WorldHudDefine.EWorldHudType.FloatingBar, floatBarToken2, register: true);
				SetHudVisible(WorldHudDefine.EWorldHudType.FloatingBar, m_isShowFloatingBar);
				break;
			}
			case ETransmitType.StaminaBoxCountdown:
			{
				CountdownArgs countdownArgs = (CountdownArgs)args;
				if ((double)countdownArgs.endTime - TimeUtility.NowServer > 0.0)
				{
					RefreshHud(WorldHudDefine.EWorldHudType.StaminaChest, new StaminaChestToken
					{
						owner = m_EntityHandle,
						endTime = countdownArgs.endTime
					}, register: true);
				}
				break;
			}
			case ETransmitType.RogueTransferHud:
			{
				uint valueOrDefault17 = (args as CommonArgs).GetValueOrDefault("roomGuid", 0u);
				WorldHudDefine.EWorldHudType type2 = WorldHudDefine.EWorldHudType.RogueTransfer;
				RogueTransferToken userToken = new RogueTransferToken
				{
					owner = m_EntityHandle,
					roomGuid = valueOrDefault17
				};
				RefreshHud(type2, userToken, register: true);
				break;
			}
			}
		}
		switch (type)
		{
		case ETransmitType.Emoji:
		{
			EmojiTransmitArgs emojiTransmitArgs = (EmojiTransmitArgs)args;
			m_emojiName = emojiTransmitArgs.emojiName;
			RefreshEmoji();
			break;
		}
		case ETransmitType.PetPuzzleHUD:
		{
			ChangePetPuzzleActiveArgs changePetPuzzleActiveArgs = (ChangePetPuzzleActiveArgs)args;
			RefreshHud(WorldHudDefine.EWorldHudType.Puzzle, register: true);
			SetHudVisible(WorldHudDefine.EWorldHudType.Puzzle, changePetPuzzleActiveArgs.show);
			break;
		}
		case ETransmitType.TaskTipHUD:
		{
			TaskTipHUDArgs taskTipHUDArgs = (TaskTipHUDArgs)args;
			SetTaskTipShow(taskTipHUDArgs.IsShow, taskTipHUDArgs.TaskId);
			break;
		}
		}
		if (type == ETransmitType.ChangeModelActiveState)
		{
			SetVisible(IsEntityVisibleForHud(aliveEntity), WorldHudDefine.EHudHideReason.EntityInvalid);
		}
		if (type == ETransmitType.OtherPlayerHud && (aliveEntity is HeroEntity || aliveEntity is PetEntity))
		{
			if (!(args is CommonArgs commonArgs5))
			{
				return;
			}
			if (aliveEntity is PetEntity)
			{
				if (commonArgs5.GetValueOrDefault("hidePetHud", defaultT: false))
				{
					UnRegisterHud(WorldHudDefine.EWorldHudType.NameBar);
					if (m_FollowPetModelVisibility)
					{
						m_FollowPetModelVisibility = false;
						SetVisible(aliveEntity.data.controlProperty.show, WorldHudDefine.EHudHideReason.EntityInvalid);
					}
					return;
				}
				if (!commonArgs5.GetValueOrDefault("allowPetOtherPlayerHud", defaultT: false) || !AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
				{
					return;
				}
				m_FollowPetModelVisibility = true;
				SetVisible(IsEntityVisibleForHud(aliveEntity), WorldHudDefine.EHudHideReason.EntityInvalid);
				MJLog.LogError("[HudSystem][Hotfix2795155] Pet HUD sync executed. EntityId:{0}", aliveEntity.data.entityId, ELogModule.UIMgr, noStacktrace: true);
			}
			string valueOrDefault18 = commonArgs5.GetValueOrDefault<string>("playerName", null);
			WorldHudDefine.EWorldHudType type3 = WorldHudDefine.EWorldHudType.NameBar;
			NameBarToken userToken2 = new NameBarToken
			{
				owner = m_EntityHandle,
				text = valueOrDefault18
			};
			bool valueOrDefault19 = commonArgs5.GetValueOrDefault("enableActivityHud", defaultT: false);
			bool valueOrDefault20 = commonArgs5.GetValueOrDefault("isSelfHud", defaultT: false);
			HudNameComponent.SetNameHudMode(m_EntityHandle, valueOrDefault19, valueOrDefault19 & valueOrDefault20);
			RefreshHud(type3, userToken2, register: true);
		}
		_ = 221;
		if (type == ETransmitType.SetNameBarAlpha && args is GenericFloatTransmitArgs genericFloatTransmitArgs)
		{
			SetNameBarAlpha(genericFloatTransmitArgs.value);
		}
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		Tick();
	}

	private void Tick()
	{
		if (m_hudDict.Count == 0 && !m_HaveAnyDefaultHUD)
		{
			return;
		}
		if (m_FollowPetModelVisibility)
		{
			m_FollowPetModelVisibility = AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity();
			AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
			bool flag = IsEntityVisibleForHud(entity);
			bool flag2 = !m_HideReason.Contains(WorldHudDefine.EHudHideReason.EntityInvalid);
			if (flag != flag2)
			{
				SetVisible(flag, WorldHudDefine.EHudHideReason.EntityInvalid);
			}
		}
		if (!m_HaveRegisteredDefault)
		{
			Vector3 position = CameraManager.mainCamera.transform.position;
			Vector3 position2 = m_EntityHandle.entity.transform.position;
			if (Vector3.SqrMagnitude(position - position2) < 484f)
			{
				RegisterDefaultHud();
			}
		}
		RefreshHud(WorldHudDefine.EWorldHudType.Alert);
		RefreshHud(WorldHudDefine.EWorldHudType.ItemAlert);
		RefreshHud(WorldHudDefine.EWorldHudType.HomeBuildProduct);
		RefreshHud(WorldHudDefine.EWorldHudType.HomeBuildName);
		RefreshHud(WorldHudDefine.EWorldHudType.HomeRoleDailyTopic);
		RefreshHud(WorldHudDefine.EWorldHudType.StaminaChest);
		RefreshHud(WorldHudDefine.EWorldHudType.EntityBuff);
		RefreshHud(WorldHudDefine.EWorldHudType.Level);
		RefreshHud(WorldHudDefine.EWorldHudType.CatchSpecial);
		RefreshHud(WorldHudDefine.EWorldHudType.CatchReject);
		foreach (int key in m_hudSlots.Keys)
		{
			RefreshSlots(key);
		}
	}

	void IUpdate.OnLateUpdate()
	{
	}

	void IClass.OnReset()
	{
		_hideHudExceptBuff = false;
		UnregisterAllHud();
		ResetData();
	}

	void IDead.OnDead()
	{
		_hideHudExceptBuff = false;
		AliveEntity aliveEntity = m_EntityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity == null || aliveEntity.data == null || aliveEntity.data.entityType != EEntityType.Hero)
		{
			UnregisterAllHud();
		}
	}

	private void ResetData()
	{
		m_EntityHandle = null;
		m_hudComponent = null;
		m_isShowFloatingBar = false;
		m_isShowSheldBar = false;
		m_curHp = 100f;
		m_maxHp = 100f;
		m_TaskIdList.Clear();
		m_HaveAnyDefaultHUD = false;
		m_IsDisableAOIHide = false;
		m_FollowPetModelVisibility = false;
		m_HideReason.Clear();
		m_hudDict.Clear();
	}

	private void RegisterDefaultHud()
	{
		if (!m_HaveRegisteredDefault)
		{
			m_HaveRegisteredDefault = true;
			InitializeHudShow();
		}
	}

	private void UnregisterAllHud()
	{
		m_HaveRegisteredDefault = false;
		foreach (WorldHudDefine.EWorldHudType item in m_hudDict.Keys.ToList())
		{
			UnRegisterHud(item);
		}
		TryClearHUD2TaskTip();
		m_TaskIdList.Clear();
		HudBlock hudBlock = UIManager.GetBlock<HudBlock>() as HudBlock;
		if (hudBlock == null)
		{
			return;
		}
		hudBlock.UnregisterHudComponent(m_hudComponent);
		m_hudComponent = null;
		foreach (HudComponent value in m_hudComponentDict.Values)
		{
			hudBlock.UnregisterHudComponent(value);
		}
		m_hudComponentDict.Clear();
	}

	private NameBarTokenLangString GetNameBarArgs(MonsterEntity monsterEntity)
	{
		NameBarTokenLangString nameBarTokenLangString = ClassManager.Get<NameBarTokenLangString>();
		nameBarTokenLangString.owner = m_EntityHandle;
		nameBarTokenLangString.text = PoolManager.Instance.FastGet<FormatLangString>();
		nameBarTokenLangString.text.SetLangString(monsterEntity.data.GetMonsterNameLangString());
		return nameBarTokenLangString;
	}

	private void RegisterMonsterNameAndLvHub(MonsterEntity monsterEntity)
	{
		NameBarTokenLangString nameBarArgs = GetNameBarArgs(monsterEntity);
		bool monsterHubCol = AzurWorld.HUDMgr.GetMonsterHubCol(monsterEntity.data.level, out var nameCol, out var lvCol, out var isRedLv);
		nameBarArgs.col = (monsterHubCol ? nameCol : null);
		RegisterHud(WorldHudDefine.EWorldHudType.NameBar, nameBarArgs);
		EntityAndStrToken entityAndStrToken = ClassManager.Get<EntityAndStrToken>();
		entityAndStrToken.owner = m_EntityHandle;
		entityAndStrToken.col = (monsterHubCol ? lvCol : null);
		entityAndStrToken.needLvRedImg = isRedLv;
		RegisterHud(WorldHudDefine.EWorldHudType.Level, entityAndStrToken);
		EntityToken entityToken = new EntityToken();
		entityToken.owner = m_EntityHandle;
		RegisterHud(WorldHudDefine.EWorldHudType.CatchSpecial, entityToken);
		if (monsterEntity.data.SpecialTypeParam != EMonsterSpecialType.Normal && AzurWorld.SpecialMonsterHudManager != null && AzurWorld.SpecialMonsterHudManager.TryGetMainScreenHudVisible(monsterEntity.data.worldMapId, out var visible))
		{
			SetVisible(visible, WorldHudDefine.EHudHideReason.MainScreenSpecialKibo);
		}
		EntityToken entityToken2 = new EntityToken();
		entityToken2.owner = m_EntityHandle;
		RegisterHud(WorldHudDefine.EWorldHudType.CatchReject, entityToken2);
	}

	private void RefreshMonsterNameAndLvHub(MonsterEntity monsterEntity)
	{
		if (m_hudDict.ContainsKey(WorldHudDefine.EWorldHudType.NameBar) || m_hudDict.ContainsKey(WorldHudDefine.EWorldHudType.Level))
		{
			NameBarTokenLangString nameBarArgs = GetNameBarArgs(monsterEntity);
			bool monsterHubCol = AzurWorld.HUDMgr.GetMonsterHubCol(monsterEntity.data.level, out var nameCol, out var lvCol, out var isRedLv);
			nameBarArgs.col = (monsterHubCol ? nameCol : null);
			RefreshHud(WorldHudDefine.EWorldHudType.NameBar, nameBarArgs);
			EntityAndStrToken entityAndStrToken = ClassManager.Get<EntityAndStrToken>();
			entityAndStrToken.owner = m_EntityHandle;
			entityAndStrToken.col = (monsterHubCol ? lvCol : null);
			entityAndStrToken.needLvRedImg = isRedLv;
			RefreshHud(WorldHudDefine.EWorldHudType.Level, entityAndStrToken);
		}
	}

	private void InitializeHudShow()
	{
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		if (entity is HeroEntity heroEntity)
		{
			AliveEntity aliveEntity = heroEntity.GetPlayer()?.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				_ = aliveEntity.data.UUID;
				_ = AzurWorld.playerMgr.myPlayerId;
			}
			RegisterBuffHud();
		}
		if (entity is MonsterEntity monsterEntity)
		{
			RegisterMonsterNameAndLvHub(monsterEntity);
			RegisterHud(WorldHudDefine.EWorldHudType.Alert, new AlertToken
			{
				owner = m_EntityHandle,
				data = monsterEntity.data.alertData
			});
			RegisterBuffHud();
		}
		else if (entity is NpcEntity npcEntity)
		{
			RegisterHud(WorldHudDefine.EWorldHudType.Alert, new AlertToken
			{
				owner = m_EntityHandle,
				data = npcEntity.data.alertData
			});
		}
		else if (entity is KiBoNpcEntity kiBoNpcEntity)
		{
			TDWorldSpawner spwanerData = kiBoNpcEntity.data.spwanerData;
			NameBarTokenLangString nameBarTokenLangString = ClassManager.Get<NameBarTokenLangString>();
			nameBarTokenLangString.owner = m_EntityHandle;
			nameBarTokenLangString.text = PoolManager.Instance.FastGet<FormatLangString>();
			nameBarTokenLangString.text.SetLangString(spwanerData.name);
			RegisterHud(WorldHudDefine.EWorldHudType.NameBar, nameBarTokenLangString);
		}
		if (entity is PetEntity petEntity)
		{
			EDamageElementalType elementalType = EDamageElementalType.None;
			if (!string.IsNullOrEmpty(m_emojiName) && petEntity.data.config.element.Count > 0)
			{
				elementalType = (EDamageElementalType)petEntity.data.config.element.get_Item(0);
			}
			RegisterHud(WorldHudDefine.EWorldHudType.Emoji, new PetEmojToken
			{
				owner = m_EntityHandle,
				emojiName = m_emojiName,
				elementalType = elementalType
			});
			RegisterBuffHud();
			List<float> bloodBarPos = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(petEntity.data.unitConfig.id).bloodBarPos;
			Vector3 vector = new Vector3(bloodBarPos.get_Item(0), bloodBarPos.get_Item(1), bloodBarPos.get_Item(2));
			GameObject gameObject = new GameObject("kiboCaressAttachGo");
			Transform transform = null;
			foreach (ModelControl.DefaultBoneData defaultTran in petEntity.transform.GetRawTransform().GetComponentInChildren<ModelControl>().defaultTrans)
			{
				if (defaultTran.key == "Head")
				{
					transform = defaultTran.defaultBone;
					break;
				}
			}
			if (!(transform == null))
			{
				gameObject.transform.position = transform.position + vector;
				gameObject.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
				gameObject.transform.parent = petEntity.transform.GetRawTransform().FindInChildren("Global", includeHidden: false);
				RegisterCustomHud(WorldHudDefine.EWorldHudType.KiboCaressFavorUp, new AttachInfo
				{
					Target = gameObject.transform,
					PosOffset = Vector3.zero
				}, new PetCaressFavorUpToken
				{
					owner = m_EntityHandle
				});
			}
		}
		if (entity is HomeObjectEntity homeObjectEntity)
		{
			uint buildGuid = homeObjectEntity.homeObjectData.buildGuid;
			HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(buildGuid);
			if (buildData != null)
			{
				WorldMapBuildType buildType = buildData.GetBuildType();
				if (!buildData.IsFieldBuild() && buildType != WorldMapBuildType.WmbtDecorate)
				{
					RegisterHud(WorldHudDefine.EWorldHudType.HomeBuildProduct, new EntityToken
					{
						owner = m_EntityHandle
					});
					RegisterHud(WorldHudDefine.EWorldHudType.HomeBuildName, new EntityToken
					{
						owner = m_EntityHandle
					});
				}
				if (buildType == WorldMapBuildType.WmbtDorm)
				{
					Vector3 euler = new Vector3(0f, 180f, 0f);
					RegisterCustomHud(WorldHudDefine.EWorldHudType.HomeDorm, new AttachInfo
					{
						Target = homeObjectEntity.transform.GetRawTransform(),
						PosOffset = Vector3.zero,
						RotOffset = Quaternion.Euler(euler)
					}, new EntityToken
					{
						owner = m_EntityHandle
					});
				}
			}
		}
		if (entity is WorldEntity worldEntity)
		{
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldEntity.worldData.worldUnitId);
			if (worldUnit != null && worldUnit.GetComponent<HomeRoleDailyTopicComponent>() != null)
			{
				RegisterHud(WorldHudDefine.EWorldHudType.HomeRoleDailyTopic, new EntityToken
				{
					owner = m_EntityHandle
				});
			}
		}
		RefreshTaskTip();
		SetVisible(IsEntityVisibleForHud(entity), WorldHudDefine.EHudHideReason.EntityInvalid);
	}

	private bool IsEntityVisibleForHud(AliveEntity entity)
	{
		if (!m_FollowPetModelVisibility || !AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
		{
			return entity.data.controlProperty.show;
		}
		AvatarBehaviour avatarBehaviour = entity.avatarBehaviour;
		if (!avatarBehaviour || !avatarBehaviour.gameObject.activeInHierarchy)
		{
			return false;
		}
		RenderBevAgent renderBev = avatarBehaviour.renderBev;
		if (renderBev.GetEnable())
		{
			return renderBev.GetDissolveVal() < 1f;
		}
		return false;
	}

	private void RegisterBuffHud()
	{
		RegisterHud(WorldHudDefine.EWorldHudType.EntityBuff, new EntityToken
		{
			owner = m_EntityHandle
		});
	}

	private bool HaveAnyDefaultHUD()
	{
		Entity entity = m_EntityHandle.entity;
		if (!(entity is HeroEntity) && !(entity is MonsterEntity) && !(entity is NpcEntity) && !(entity is KiBoNpcEntity) && !(entity is PetEntity))
		{
			return entity is HomeObjectEntity;
		}
		return true;
	}

	private int GetHudTypeIndex(int mySlot, HudComponent hudComponent)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, List<int>> hudSlot in m_hudSlots)
		{
			int key = hudSlot.Key;
			if (hudSlot.Value.Count > 0)
			{
				list.Add(key);
			}
		}
		list.Sort();
		foreach (int item in list)
		{
			if (mySlot < item)
			{
				int uuid = m_hudSlots.get_Item(item).get_Item(0);
				return AzurWorld.HUDMgr.GetSiblingIndex(uuid, hudComponent);
			}
		}
		return int.MaxValue;
	}

	private void RefreshEmoji()
	{
		if (!m_hudComponent)
		{
			return;
		}
		PetEmojToken petEmojToken = new PetEmojToken
		{
			owner = m_EntityHandle,
			emojiName = m_emojiName,
			elementalType = EDamageElementalType.None
		};
		if (m_EntityHandle.entity is PetEntity petEntity && !string.IsNullOrEmpty(m_emojiName) && petEntity.data.config.element.Count > 0)
		{
			petEmojToken.elementalType = (EDamageElementalType)petEntity.data.config.element.get_Item(0);
		}
		if (m_hudDict.TryGetValue(WorldHudDefine.EWorldHudType.Emoji, out var value) && value.Count > 0)
		{
			RefreshHud(WorldHudDefine.EWorldHudType.Emoji, petEmojToken, register: true);
			return;
		}
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		WorldHudDefine.GetHudTypeDefaultConfig(WorldHudDefine.EWorldHudType.Emoji, out var configId);
		string name = TDGameExtend.stringVal(TDGameTable.GetData("PUZZLE_HUD_ROOT"));
		Transform transform = entity.model.GetTransform(name);
		if (transform == null)
		{
			transform = entity.model.GetTransform("TopHud");
		}
		if (transform == null)
		{
			transform = entity.transform.GetRawTransform();
		}
		AttachInfo attachInfo = new AttachInfo
		{
			Target = transform,
			PosOffset = Vector3.zero
		};
		RegisterCustomHud(configId, attachInfo, petEmojToken);
	}

	private void SetTaskTipShow(bool isShow, int taskId)
	{
		bool flag = false;
		if (isShow)
		{
			_ = !m_TaskIdList.Contains(taskId);
		}
		else
			_ = 0;
		if (isShow)
		{
			if (!m_TaskIdList.Contains(taskId))
			{
				flag = m_TaskIdList.Count == 0;
				m_TaskIdList.Add(taskId);
				if (!flag)
				{
					m_TaskIdList.Sort((int a, int b) =>
					{
						TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(a);
						TDTask data2 = TDBaseTable<TDTaskTable, TDTask, int>.GetData(b);
						if (data == null)
						{
							MJLog.LogError("[{0}任务查不到配置]", a, ELogModule.Task);
							return -1;
						}
						if (data2 == null)
						{
							MJLog.LogError("[{0}任务查不到配置]", b, ELogModule.Task);
							return -1;
						}
						return data.type.CompareTo(data2.type);
					});
					flag = taskId == m_TaskIdList.get_Item(0);
				}
			}
		}
		else if (m_TaskIdList.Contains(taskId))
		{
			flag = m_TaskIdList.get_Item(0) == taskId;
			m_TaskIdList.Remove(taskId);
		}
		if (flag)
		{
			RefreshTaskTip();
		}
	}

	private void RefreshTaskTip()
	{
		int num = (m_hudDict.TryGetValue(WorldHudDefine.EWorldHudType.TaskTip, out var value) ? value.Count : 0);
		if (m_TaskIdList.Count > 0 && TrySetHUD2TaskTip(m_TaskIdList.get_Item(0)))
		{
			if (num > 0)
			{
				UnRegisterHud(WorldHudDefine.EWorldHudType.TaskTip);
			}
		}
		else if (m_TaskIdList.Count == 0 && TryClearHUD2TaskTip())
		{
			if (num > 0)
			{
				UnRegisterHud(WorldHudDefine.EWorldHudType.TaskTip);
			}
		}
		else if ((bool)m_hudComponent)
		{
			if (m_TaskIdList.Count > 0)
			{
				RegisterHud(WorldHudDefine.EWorldHudType.TaskTip, new TaskTipToken
				{
					owner = m_EntityHandle,
					taskId = m_TaskIdList.get_Item(0)
				});
			}
			else
			{
				UnRegisterHud(WorldHudDefine.EWorldHudType.TaskTip);
			}
		}
		else if (m_TaskIdList.Count == 0 && num > 0)
		{
			UnRegisterHud(WorldHudDefine.EWorldHudType.TaskTip);
		}
	}

	private bool TrySetHUD2TaskTip(int taskId)
	{
		if (!TryGetWorldUnit(out var _, out var worldUnit) || !(worldUnit is WorldNpc))
		{
			return false;
		}
		return worldUnit.GetComponent<AzurUnitHUDComponent>()?.SetTaskTip(taskId) ?? false;
	}

	private bool TryClearHUD2TaskTip()
	{
		if (!TryGetWorldUnit(out var _, out var worldUnit) || !(worldUnit is WorldNpc))
		{
			return false;
		}
		AzurUnitHUDComponent component = worldUnit.GetComponent<AzurUnitHUDComponent>();
		if (component == null)
		{
			return false;
		}
		component.ClearTaskTip();
		return true;
	}

	private bool TryGetLoadPriority(out LoadPriority loadPriority)
	{
		loadPriority = LoadPriority.Low;
		EEntityType? eEntityType = m_EntityHandle.GetData<WorldEntityData>()?.entityType;
		if (eEntityType.HasValue)
		{
			if (eEntityType.Value == EEntityType.Monster)
			{
				loadPriority = AssetLoadPriority.GetPriority("World_Monster_Hud");
				return true;
			}
			if (eEntityType.Value == EEntityType.NPC)
			{
				loadPriority = AssetLoadPriority.GetPriority("World_Npc_Hud");
				return true;
			}
		}
		return false;
	}

	private void AddToSlots(int slot, int uuid)
	{
		if (slot != 0)
		{
			if (!m_hudSlots.TryGetValue(slot, out var _))
			{
				m_hudSlots.set_Item(slot, new List<int>());
			}
			m_hudSlots.get_Item(slot).Add(uuid);
			RefreshSlots(slot);
		}
	}

	private void RemoveFromSlots(int uuid)
	{
		foreach (KeyValuePair<int, List<int>> hudSlot in m_hudSlots)
		{
			int key = hudSlot.Key;
			List<int> value = hudSlot.Value;
			for (int num = value.Count - 1; num >= 0; num--)
			{
				if (value.get_Item(num) == uuid)
				{
					value.RemoveAt(num);
					RefreshSlots(key);
					return;
				}
			}
		}
	}

	private void RefreshSlots(int slot)
	{
		if (!m_hudSlots.TryGetValue(slot, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			AzurWorld.HUDMgr.SetVisible(value.get_Item(i), isShow: true, WorldHudDefine.EHudHideReason.SlotHide);
		}
		for (int j = 0; j < value.Count; j++)
		{
			int num = value.get_Item(j);
			if (AzurWorld.HUDMgr.IsVisible(num))
			{
				m_SlotTempList.Add(num);
			}
		}
		if (m_SlotTempList.Count > 1)
		{
			int num2 = int.MinValue;
			int num3 = -1;
			foreach (int slotTemp in m_SlotTempList)
			{
				TDWorldHud hudConfig = AzurWorld.HUDMgr.GetHudConfig(slotTemp);
				if (hudConfig != null && hudConfig.priority >= num2)
				{
					num2 = hudConfig.priority;
					num3 = slotTemp;
				}
			}
			foreach (int item in value)
			{
				if (item == num3)
				{
					AzurWorld.HUDMgr.SetVisible(item, isShow: true, WorldHudDefine.EHudHideReason.SlotHide);
				}
				else
				{
					AzurWorld.HUDMgr.SetVisible(item, isShow: false, WorldHudDefine.EHudHideReason.SlotHide);
				}
			}
		}
		m_SlotTempList.Clear();
	}
}
