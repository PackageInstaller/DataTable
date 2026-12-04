#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using cfg.common;

namespace CSnap.Client;

public class BattleDamageSourcePanelController : APanelController
{
	private MonoBattleDamageSourcePanelController monoData;

	private HudState _hudState = HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI;

	private AttackerDetailInfo _lastAttacker;

	private Dictionary<uint, AttackerDetailInfo> _attakerInfoMap = new Dictionary<uint, AttackerDetailInfo>();

	private List<AttackerDetailInfo> _listAttackerInfo = new List<AttackerDetailInfo>();

	private bool m_showDetail;

	private BattleDamageSourceItem _lastAttackerItem;

	private BattleDamageSourceItem _assistAttackerItem;

	private int _assistIndex;

	private World _world;

	private const string BattleDamageSourceItem = "BattleDamageSourceItem";

	private const string BattleDamageSkillDataItem = "BattleDamageSkillDataItem";

	protected override void OnOpen()
	{
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		_world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		m_showDetail = false;
		Signals.Get<BattleDamageSourceItemDetailSignal>().Dispatch(arg1: false);
		InitData();
		DrawBaseView();
		SwitchView();
		AddUpdate();
		EventDoClose += DoClearVolumeVignette;
	}

	protected override void OnClose()
	{
		EventDoClose -= DoClearVolumeVignette;
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		m_showDetail = false;
		ClearData();
		RemoveUpdate();
	}

	protected void DoClearVolumeVignette()
	{
		PostProcessUtils.RestoreVolumeColorSaturation();
		PostProcessUtils.RestoreVolumeVignette();
	}

	protected override void OnShow()
	{
		PostProcessUtils.SetVolumeColorSaturation(-60f);
		PostProcessUtils.SetVignette(Color.black, 0.45f, 0.3f);
	}

	protected override void OnHide()
	{
		DoClearVolumeVignette();
	}

	protected override void OnUpdate()
	{
		if (_attakerInfoMap.Count == 0)
		{
			InitData();
			if (_attakerInfoMap.Count != 0)
			{
				DrawBaseView();
				SwitchView();
			}
		}
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	private void InitData()
	{
		ClearData();
		if (_world == null)
		{
			return;
		}
		uint localRoleEntityId = PawnUtil.GetLocalRoleEntityId(_world);
		Entity entity = _world.GetEntity(localRoleEntityId);
		if (entity == null)
		{
			return;
		}
		VersionList<AliveCounter> deathInfo = entity.GetComponent<GameStatisticDataComponent, Game>().DeathInfo;
		if (deathInfo.Count <= 0)
		{
			return;
		}
		uint key = 0u;
		for (int i = 0; i < deathInfo.Count; i++)
		{
			AliveCounter dsData = deathInfo.get_Item(i);
			uint num = ParseDSData(dsData);
			if (deathInfo.get_Item(i).Param == 1)
			{
				key = num;
			}
		}
		_attakerInfoMap.TryGetValue(key, out _lastAttacker);
		_attakerInfoMap.Remove(key);
		_listAttackerInfo.AddRange(_attakerInfoMap.Values);
		_listAttackerInfo.Sort((AttackerDetailInfo l, AttackerDetailInfo r) => (int)(r.totalDamage - l.totalDamage));
		if (_listAttackerInfo.Count > 2)
		{
			_listAttackerInfo.RemoveRange(2, _listAttackerInfo.Count - 2);
		}
	}

	private void ClearData()
	{
		foreach (AttackerDetailInfo value in _attakerInfoMap.Values)
		{
			GenericPool<AttackerDetailInfo>.Release(value);
		}
		_attakerInfoMap.Clear();
		_listAttackerInfo.Clear();
		if (_lastAttacker != null)
		{
			GenericPool<AttackerDetailInfo>.Release(_lastAttacker);
			_lastAttacker = null;
		}
		_assistIndex = 0;
	}

	private uint ParseDSData(AliveCounter dsData)
	{
		uint num = 0u;
		switch (dsData.AttackEntityType)
		{
		case EDamageEntityType.Role:
			num = dsData.AttackEntityID;
			NormalAttackerInfoLogic(num, dsData, dsData.AttackEntityType);
			break;
		case EDamageEntityType.Turret:
		case EDamageEntityType.Dragon:
		case EDamageEntityType.SmallDragon:
			num = dsData.AttackRoleMonsterID;
			NormalAttackerInfoLogic(num, dsData, dsData.AttackEntityType);
			break;
		default:
			num = dsData.AttackRoleMonsterID;
			NormalAttackerInfoLogic(num, dsData, EDamageEntityType.Soldier);
			break;
		}
		return num;
	}

	private void NormalAttackerInfoLogic(uint key, AliveCounter dsData, EDamageEntityType entityType)
	{
		AttackerDetailInfo value = null;
		if (!_attakerInfoMap.TryGetValue(key, out value))
		{
			value = GenericPool<AttackerDetailInfo>.Get();
			value.roleEntityId = dsData.AttackEntityID;
			value.AttackRoleMonsterID = dsData.AttackRoleMonsterID;
			value.entityType = entityType;
			_attakerInfoMap.Add(key, value);
		}
		value.totalDamage += dsData.Counter;
		if (!value.damageMap.TryGetValue((int)dsData.BDSource.BDSourceId, out var value2))
		{
			value2 = new DamegeInfo
			{
				DamageWay = dsData.BDSource.SourceType,
				DamageSkilId = (int)dsData.BDSource.BDSourceId
			};
		}
		value2.IsLast |= dsData.Param == 1;
		value2.Damage += dsData.Counter;
		value.damageMap.set_Item((int)dsData.BDSource.BDSourceId, value2);
	}

	private void SwitchView()
	{
		monoData.goLastAttack.SetActive(!m_showDetail);
		bool flag = _listAttackerInfo.Count > 0 || (_lastAttacker != null && _lastAttacker.damageMap.Count > 0);
		monoData.goBattleDamageSourceItem1.SetActive(m_showDetail && _listAttackerInfo.Count > 0);
		monoData.btnFold.gameObject.SetActive(m_showDetail & flag);
		monoData.btnUnfold.gameObject.SetActive(!m_showDetail & flag);
		monoData.btnChange.gameObject.SetActive(m_showDetail && _listAttackerInfo.Count > 1);
	}

	private void DrawBaseView()
	{
		if (_lastAttacker != null)
		{
			_lastAttackerItem.SetPlayerInfo(_lastAttacker, isKiller: true);
			float num = 0f;
			DamegeInfo damegeInfo = default;
			foreach (KeyValuePair<int, DamegeInfo> item in _lastAttacker.damageMap)
			{
				if (item.Value.IsLast)
				{
					damegeInfo = item.Value;
				}
				num += item.Value.Damage;
			}
			int cfgId = 0;
			bool small = false;
			PassiveSkillGroup passiveSkillGroup = null;
			if (damegeInfo.DamageWay == EBDSourceType.PassiveGroup)
			{
				UIUtils.SetActive(monoData.imgBDQuality.gameObject, flag: true);
				passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(damegeInfo.DamageSkilId);
			}
			if (passiveSkillGroup != null && passiveSkillGroup.SkillGroupIconID != 0)
			{
				cfgId = passiveSkillGroup.SkillGroupIconID;
				small = false;
				if (passiveSkillGroup.GradeLevel != 0)
				{
					Color32 qualityColor = UIUtils.GetQualityColor(passiveSkillGroup.GradeLevel);
					monoData.imgBDQuality.color = qualityColor;
				}
				else
				{
					UIUtils.SetActive(monoData.imgBDQuality.gameObject, flag: false);
				}
			}
			else
			{
				UIUtils.SetActive(monoData.imgBDQuality.gameObject, flag: false);
				if (damegeInfo.DamageWay == EBDSourceType.PassiveGroup && _lastAttacker.entityType == EDamageEntityType.Role)
				{
					if (passiveSkillGroup == null)
					{
						Log.Error($"[死亡伤害来源显示]玩家被动在显示icon时，查询config存在异常。被动编号：{damegeInfo.DamageSkilId}");
					}
					else if (passiveSkillGroup.SkillGroupIconID == 0)
					{
						Log.Error($"[死亡伤害来源显示]玩家被动在显示icon时，SkillGroupIconID为0。被动编号：{damegeInfo.DamageSkilId}");
					}
				}
			}
			if (damegeInfo.DamageWay == EBDSourceType.Ability)
			{
				AbilityPhaseConfig showAbilityPhaseCfg = UIUtils.GetShowAbilityPhaseCfg(_world, _lastAttacker.roleEntityId, EAbilitySlotType.Dash);
				if (showAbilityPhaseCfg != null && showAbilityPhaseCfg.Id == damegeInfo.DamageSkilId)
				{
					if (showAbilityPhaseCfg.SkillIcon != 0)
					{
						cfgId = showAbilityPhaseCfg.SkillIcon;
						small = false;
					}
					else
					{
						cfgId = 1810;
						small = false;
					}
				}
				else
				{
					AbilityPhaseConfig showAbilityPhaseCfg2 = UIUtils.GetShowAbilityPhaseCfg(_world, _lastAttacker.roleEntityId, EAbilitySlotType.BigSkill);
					if (showAbilityPhaseCfg2 != null && showAbilityPhaseCfg2.SkillIcon != 0)
					{
						cfgId = showAbilityPhaseCfg2.SkillIcon;
						small = false;
					}
				}
			}
			int num2 = ((_lastAttacker.entityType == EDamageEntityType.Role) ? ((int)damegeInfo.Damage) : ((int)num));
			monoData.txtLastAttackNum.SetText(UIUtils.Num2Wan(num2));
			switch (_lastAttacker.entityType)
			{
			case EDamageEntityType.Role:
				if (damegeInfo.DamageWay == EBDSourceType.None)
				{
					cfgId = 6802;
					small = true;
				}
				break;
			case EDamageEntityType.Turret:
				cfgId = 6803;
				small = true;
				break;
			case EDamageEntityType.SmallDragon:
				cfgId = 6808;
				small = true;
				break;
			case EDamageEntityType.Dragon:
				cfgId = 6807;
				small = true;
				break;
			default:
				cfgId = 6804;
				small = true;
				break;
			}
			UIUtils.SetImageAsync(cfgId, monoData.imgSkillIcon, small);
		}
		if (_listAttackerInfo.Count > 0)
		{
			_assistAttackerItem.SetAlpha(1f);
			_assistAttackerItem.SetPlayerInfo(_listAttackerInfo.get_Item(_assistIndex), isKiller: false);
		}
		else
		{
			_assistAttackerItem.SetAlpha(0f);
		}
		monoData.btnChange.gameObject.SetActive(_listAttackerInfo.Count > 1);
	}

	private void OnButtonUnFoldClick()
	{
		m_showDetail = true;
		Signals.Get<BattleDamageSourceItemDetailSignal>().Dispatch(arg1: true);
		SwitchView();
	}

	private void OnButtonFoldClick()
	{
		m_showDetail = false;
		Signals.Get<BattleDamageSourceItemDetailSignal>().Dispatch(arg1: false);
		SwitchView();
	}

	private void OnButtonChangeClick()
	{
		if (++_assistIndex >= _listAttackerInfo.Count)
		{
			_assistIndex = 0;
		}
		_assistAttackerItem.SetPlayerInfo(_listAttackerInfo.get_Item(_assistIndex), isKiller: false);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleDamageSourcePanelController>();
			_lastAttackerItem = monoData.goBattleDamageSourceItem.GetComponent<BattleDamageSourceItem>();
			_assistAttackerItem = monoData.goBattleDamageSourceItem1.GetComponent<BattleDamageSourceItem>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnFold.onClick.AddListener(OnButtonFoldClick);
		monoData.btnUnfold.onClick.AddListener(OnButtonUnFoldClick);
		monoData.btnChange.onClick.AddListener(OnButtonChangeClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnFold.onClick.RemoveListener(OnButtonFoldClick);
		monoData.btnUnfold.onClick.RemoveListener(OnButtonUnFoldClick);
		monoData.btnChange.onClick.RemoveListener(OnButtonChangeClick);
	}
}
