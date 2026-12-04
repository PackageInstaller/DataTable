#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Clent;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class BattleDamageSourceItem : AUIItemView
{
	[SerializeField]
	private StaticLayoutGroup _layoutDefeat;

	[SerializeField]
	private StaticLayoutGroup _layoutAssist;

	[SerializeField]
	private CanvasGroup _canvasGroup;

	private MonoBattleDamageSourceItem monoData;

	private AttackerDetailInfo _attackerDInfo;

	private List<BattleDamageSourceSkillItemView> _listDamageSkill = new List<BattleDamageSourceSkillItemView>();

	private bool _bShowDetail;

	protected override void OnInit()
	{
		base.OnInit();
		monoData = GetComponent<MonoBattleDamageSourceItem>();
		GameObject[] allPreloadedItems = monoData.listSkillData.GetAllPreloadedItems();
		for (int i = 0; i < allPreloadedItems.Length; i++)
		{
			BattleDamageSourceSkillItemView component = allPreloadedItems[i].GetComponent<BattleDamageSourceSkillItemView>();
			if (component != null)
			{
				_listDamageSkill.Add(component);
			}
		}
	}

	protected override void OnOpen()
	{
		Signals.Get<BattleDamageSourceItemDetailSignal>().AddListener(OnBattleDamageSourceItemDetailSignal);
		OnBattleDamageSourceItemDetailSignal(bValue: false);
	}

	protected override void OnClose()
	{
		Signals.Get<BattleDamageSourceItemDetailSignal>().RemoveListener(OnBattleDamageSourceItemDetailSignal);
	}

	public void SetPlayerInfo(AttackerDetailInfo attackerInfo, bool isKiller)
	{
		if (attackerInfo == null)
		{
			return;
		}
		_attackerDInfo = attackerInfo;
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			Log.Error("[UIViewManager] GetWorld is null");
			return;
		}
		Tables tables = PbConfigManager.GetTables();
		if (tables == null)
		{
			Log.Error("[PbConfigManager] GetTables is null");
			return;
		}
		if (attackerInfo.entityType == EDamageEntityType.Role)
		{
			monoData.goKDA.SetActive(value: true);
			Entity entity = world.GetEntity(attackerInfo.roleEntityId);
			if (entity != null)
			{
				RoleAvatarInfoComponent component = entity.GetComponent<RoleAvatarInfoComponent, Game>();
				if (component != null)
				{
					PlayerPropertyAvartarComponent playerPropertyAvartarComponent = world.GetEntity(component.PlayerEntityId)?.GetComponent<PlayerPropertyAvartarComponent, Game>();
					monoData.txtSourceName.SetText(playerPropertyAvartarComponent?.PlayerName);
					RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get((int)component.m_PlayerRoleId);
					if (roleBaseConfig != null)
					{
						RoleAvatarConfig roleAvatarConfig = tables.TbRoleAvatar.Get(roleBaseConfig.AvatarId);
						if (roleAvatarConfig != null)
						{
							UIUtils.SetImageAsync(roleAvatarConfig.SIcon, monoData.imgIcon);
						}
					}
				}
				GameStatisticDataComponent component2 = entity.GetComponent<GameStatisticDataComponent, Game>();
				if (component2 != null)
				{
					int num = component2.StatisList.get_Item(0);
					int value = component2.StatisList.get_Item(1);
					int num2 = component2.StatisList.get_Item(2);
					if (isKiller)
					{
						num++;
					}
					else
					{
						num2++;
					}
					monoData.txtKill.SetText(IntToStringCache.ToStringCached(num));
					monoData.txtDeath.SetText(IntToStringCache.ToStringCached(value));
					monoData.txtAssist.SetText(IntToStringCache.ToStringCached(num2));
				}
			}
		}
		else if (attackerInfo.entityType == EDamageEntityType.Turret)
		{
			UIUtils.SetImageAsync(6800, monoData.imgIcon, small: true);
			monoData.goKDA.SetActive(value: false);
			MonsterInstance monsterInstance = tables.TbMonsterInstance.Get((int)attackerInfo.AttackRoleMonsterID);
			if (monsterInstance != null)
			{
				monoData.txtSourceName.SetTBText(monsterInstance.MonsterName);
			}
		}
		else if (attackerInfo.entityType == EDamageEntityType.Dragon)
		{
			UIUtils.SetImageAsync(6805, monoData.imgIcon, small: true);
			monoData.goKDA.SetActive(value: false);
			MonsterInstance monsterInstance2 = tables.TbMonsterInstance.Get((int)attackerInfo.AttackRoleMonsterID);
			if (monsterInstance2 != null)
			{
				monoData.txtSourceName.SetTBText(monsterInstance2.MonsterName);
			}
		}
		else if (attackerInfo.entityType == EDamageEntityType.SmallDragon)
		{
			UIUtils.SetImageAsync(6806, monoData.imgIcon, small: true);
			monoData.goKDA.SetActive(value: false);
			MonsterInstance monsterInstance3 = tables.TbMonsterInstance.Get((int)attackerInfo.AttackRoleMonsterID);
			if (monsterInstance3 != null)
			{
				monoData.txtSourceName.SetTBText(monsterInstance3.MonsterName);
			}
		}
		else
		{
			UIUtils.SetImageAsync(6801, monoData.imgIcon, small: true);
			monoData.goKDA.SetActive(value: false);
			MonsterInstance monsterInstance4 = tables.TbMonsterInstance.Get((int)attackerInfo.AttackRoleMonsterID);
			if (monsterInstance4 != null)
			{
				monoData.txtSourceName.SetTBText(monsterInstance4.MonsterName);
			}
		}
		if (attackerInfo.entityType == EDamageEntityType.Role)
		{
			ShowRoleDetailDamageList(attackerInfo, tables, world);
		}
		else
		{
			ShowMonsterTotalDamageList(attackerInfo, tables, world);
		}
	}

	public void ShowRoleDetailDamageList(AttackerDetailInfo attackerInfo, Tables tables, World world)
	{
		int num = 0;
		List<DamegeInfo> list = attackerInfo.damageMap.Values.ToList();
		List<DamegeInfo> list2 = new List<DamegeInfo>();
		List<DamegeInfo> list3 = new List<DamegeInfo>();
		foreach (DamegeInfo item in list)
		{
			if (item.IsLast)
			{
				list2.Add(item);
			}
			else
			{
				list3.Add(item);
			}
		}
		list3.Sort((DamegeInfo x, DamegeInfo y) => y.Damage.CompareTo(x.Damage));
		List<DamegeInfo> list4 = new List<DamegeInfo>(list2);
		list4.AddRange(list3);
		foreach (DamegeInfo item2 in list4)
		{
			int cfgId = 6802;
			bool small = true;
			int num2 = 0;
			if (item2.DamageWay == EBDSourceType.PassiveGroup)
			{
				PassiveSkillGroup passiveSkillGroup = tables.TbPassiveSkillGroup.Get(item2.DamageSkilId);
				if (passiveSkillGroup != null && passiveSkillGroup.SkillGroupIconID != 0)
				{
					cfgId = passiveSkillGroup.SkillGroupIconID;
					num2 = passiveSkillGroup.GradeLevel;
					small = false;
				}
			}
			else if (item2.DamageWay == EBDSourceType.Ability)
			{
				AbilityPhaseConfig showAbilityPhaseCfg = UIUtils.GetShowAbilityPhaseCfg(world, attackerInfo.roleEntityId, EAbilitySlotType.Dash);
				if (showAbilityPhaseCfg != null && showAbilityPhaseCfg.Id == item2.DamageSkilId)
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
					AbilityPhaseConfig showAbilityPhaseCfg2 = UIUtils.GetShowAbilityPhaseCfg(world, attackerInfo.roleEntityId, EAbilitySlotType.BigSkill);
					if (showAbilityPhaseCfg2 != null && showAbilityPhaseCfg2.SkillIcon != 0)
					{
						cfgId = showAbilityPhaseCfg2.SkillIcon;
						small = false;
					}
				}
			}
			else
			{
				if (attackerInfo.entityType != EDamageEntityType.Role)
				{
					cfgId = 6804;
					small = true;
				}
				if (attackerInfo.entityType == EDamageEntityType.Turret)
				{
					cfgId = 6803;
					small = true;
				}
				else if (attackerInfo.entityType == EDamageEntityType.Dragon)
				{
					cfgId = 6807;
					small = true;
				}
				else if (attackerInfo.entityType == EDamageEntityType.SmallDragon)
				{
					cfgId = 6808;
					small = true;
				}
			}
			BattleDamageSourceSkillItemView battleDamageSourceSkillItemView = null;
			if (num < _listDamageSkill.Count)
			{
				battleDamageSourceSkillItemView = _listDamageSkill.get_Item(num);
			}
			else
			{
				battleDamageSourceSkillItemView = monoData.listSkillData.AddListItem().GetComponent<BattleDamageSourceSkillItemView>();
				_listDamageSkill.Add(battleDamageSourceSkillItemView);
			}
			battleDamageSourceSkillItemView.txtSkillNum.SetText(UIUtils.Num2Wan((long)item2.Damage));
			battleDamageSourceSkillItemView.gameObject.SetActive(value: true);
			UIUtils.SetImageAsync(cfgId, battleDamageSourceSkillItemView.imgIcon, small);
			if (num2 > 0)
			{
				battleDamageSourceSkillItemView.imgBDQuality.gameObject.SetActive(value: true);
				UIUtils.SetImageQuality(battleDamageSourceSkillItemView.imgBDQuality, num2);
			}
			else
			{
				battleDamageSourceSkillItemView.imgBDQuality.gameObject.SetActive(value: false);
			}
			battleDamageSourceSkillItemView.goLastAttack.SetActive(item2.IsLast);
			UIUtils.SetTextColor(battleDamageSourceSkillItemView.txtSkillNum, item2.IsLast ? "C8FF26" : "E0E0E0");
			num++;
		}
		if (num < _listDamageSkill.Count)
		{
			for (int num3 = num; num3 < _listDamageSkill.Count; num3++)
			{
				_listDamageSkill.get_Item(num3).gameObject.SetActive(value: false);
			}
		}
		monoData.listSkillData.layoutGrp.RefreshLayout();
		monoData.imgSkillDataBg.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, monoData.listSkillData.RectTrans.sizeDelta.x);
		monoData.txtTotalDamage.SetText(UIUtils.Num2Wan((int)attackerInfo.totalDamage));
		monoData.listSkillData.gameObject.SetActive(_bShowDetail && _attackerDInfo != null && _attackerDInfo.damageMap.Count > 0);
		monoData.imgSkillDataBg.gameObject.SetActive(_bShowDetail && _attackerDInfo != null && _attackerDInfo.damageMap.Count > 0);
		if (_layoutAssist != null)
		{
			_layoutAssist.RefreshLayout();
		}
		if (_layoutDefeat != null)
		{
			_layoutDefeat.RefreshLayout();
		}
	}

	public void ShowMonsterTotalDamageList(AttackerDetailInfo attackerInfo, Tables tables, World world)
	{
		int num = 0;
		int cfgId = 6804;
		BattleDamageSourceSkillItemView battleDamageSourceSkillItemView = null;
		if (num < _listDamageSkill.Count)
		{
			battleDamageSourceSkillItemView = _listDamageSkill.get_Item(num);
		}
		else
		{
			battleDamageSourceSkillItemView = monoData.listSkillData.AddListItem().GetComponent<BattleDamageSourceSkillItemView>();
			_listDamageSkill.Add(battleDamageSourceSkillItemView);
		}
		if (attackerInfo.entityType == EDamageEntityType.Turret)
		{
			cfgId = 6803;
		}
		else if (attackerInfo.entityType == EDamageEntityType.Dragon)
		{
			cfgId = 6807;
		}
		else if (attackerInfo.entityType == EDamageEntityType.SmallDragon)
		{
			cfgId = 6808;
		}
		battleDamageSourceSkillItemView.txtSkillNum.SetText(UIUtils.Num2Wan((long)attackerInfo.totalDamage));
		battleDamageSourceSkillItemView.gameObject.SetActive(value: true);
		UIUtils.SetImageAsync(cfgId, battleDamageSourceSkillItemView.imgIcon, small: true);
		battleDamageSourceSkillItemView.imgBDQuality.gameObject.SetActive(value: false);
		bool flag = false;
		foreach (KeyValuePair<int, DamegeInfo> item in attackerInfo.damageMap)
		{
			if (item.Value.IsLast)
			{
				flag = true;
				break;
			}
		}
		battleDamageSourceSkillItemView.goLastAttack.SetActive(flag);
		UIUtils.SetTextColor(battleDamageSourceSkillItemView.txtSkillNum, flag ? "C8FF26" : "E0E0E0");
		if (0 < _listDamageSkill.Count)
		{
			for (int i = 1; i < _listDamageSkill.Count; i++)
			{
				_listDamageSkill.get_Item(i).gameObject.SetActive(value: false);
			}
		}
		monoData.listSkillData.layoutGrp.RefreshLayout();
		monoData.imgSkillDataBg.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, monoData.listSkillData.RectTrans.sizeDelta.x);
		monoData.txtTotalDamage.SetText(UIUtils.Num2Wan((int)attackerInfo.totalDamage));
		monoData.listSkillData.gameObject.SetActive(_bShowDetail && _attackerDInfo != null && _attackerDInfo.damageMap.Count > 0);
		monoData.imgSkillDataBg.gameObject.SetActive(_bShowDetail && _attackerDInfo != null && _attackerDInfo.damageMap.Count > 0);
		if (_layoutAssist != null)
		{
			_layoutAssist.RefreshLayout();
		}
		if (_layoutDefeat != null)
		{
			_layoutDefeat.RefreshLayout();
		}
	}

	public void SetAlpha(float alpha)
	{
		if (_canvasGroup != null)
		{
			_canvasGroup.alpha = alpha;
		}
	}

	private void OnBattleDamageSourceItemDetailSignal(bool bValue)
	{
		_bShowDetail = bValue;
		monoData.listSkillData.gameObject.SetActive(bValue && _attackerDInfo != null && _attackerDInfo.damageMap.Count > 0);
		monoData.imgSkillDataBg.gameObject.SetActive(bValue && _attackerDInfo != null && _attackerDInfo.damageMap.Count > 0);
	}
}
