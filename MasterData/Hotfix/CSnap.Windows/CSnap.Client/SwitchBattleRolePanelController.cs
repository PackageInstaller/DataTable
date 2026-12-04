#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using Model;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class SwitchBattleRolePanelController : InputBattleBasePanelController
{
	private class TRACEDATA
	{
		public MonoSwitchBattleListTemplateItemView itemView;

		public uint roleCfgId;

		public uint entityId;

		public bool bSkillForbidden;

		public FUICDData cdData;

		public FUICDData switchRoleCDData;

		public void RegistPropertyLisenter(World world, EPropertyEnum ePropertyEnum, OnPropertyChange onPropertyChange)
		{
			if (entityId != 0 && world != null)
			{
				(world.GetEntity(entityId)?.GetComponent<PropertyComponent, Game>())?.RegisterOnValueChangeEvent(ePropertyEnum, onPropertyChange);
			}
		}

		public void UnRegistPropertyLisenter(World world, EPropertyEnum ePropertyEnum, OnPropertyChange onPropertyChange)
		{
			if (entityId != 0 && world != null)
			{
				(world.GetEntity(entityId)?.GetComponent<PropertyComponent, Game>())?.UnRegisterOnValueChangeEvent(ePropertyEnum, onPropertyChange);
			}
		}
	}

	private MonoSwitchBattleRolePanelController monoData;

	private List<uint> m_listRoleId;

	private List<bool> m_listInputUp;

	private List<TRACEDATA> m_listTraceData;

	private List<MonoSwitchBattleListTemplateItemView> m_listItemView;

	private bool m_canSwitchRole;

	private bool m_switchRoleCountDown;

	private float m_switchRoleTime;

	private uint m_curRoleId;

	private float m_maxPublicCDTime;

	private IInputService m_inputService;

	private uint m_RefreshCDDataFrame;

	protected override EPropertyEnum Property => EPropertyEnum.BlockSwapLabel;

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnBattleUpdate()
	{
	}

	protected override void Refresh()
	{
		base.Refresh();
		ModelSwitchBattleRole model = ModelFacade4Battle.GetModel<ModelSwitchBattleRole>();
		if (model != null)
		{
			World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			model.OnInit(world);
		}
	}

	private void RefreshRoleList()
	{
		monoData.listRole.IdleAll();
		if (m_listItemView == null || m_listRoleId == null)
		{
			Log.Error("[SwitchBattleRolePanelController]:RefreshRoleList but null,检查打开时序");
		}
		m_listItemView?.Clear();
		m_listRoleId?.Clear();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		ModelSwitchBattleRole model = ModelFacade4Battle.GetModel<ModelSwitchBattleRole>();
		if (model != null)
		{
			if (!model.bInit)
			{
				model.OnInit(world);
			}
			Entity entity = PawnUtil.LocalPlayerEntity(world);
			if (entity == null)
			{
				return;
			}
			PlayerRoleComponent component = entity.GetComponent<PlayerRoleComponent, Game>();
			PlayerPropertyAvartarComponent component2 = entity.GetComponent<PlayerPropertyAvartarComponent>();
			int num = 0;
			if (model.ListRoleId == null)
			{
				Log.Error("[SwitchRole] ModelSwitchBattleRole Not Init");
				return;
			}
			foreach (uint item in model.ListRoleId)
			{
				m_listRoleId.Add(item);
				MonoSwitchBattleListTemplateItemView component3 = monoData.listRole.AddListItem().GetComponent<MonoSwitchBattleListTemplateItemView>();
				if (component3 != null)
				{
					m_listItemView.Add(component3);
					component3.goSwitchCD.gameObject.SetActive(value: false);
					Tables tables = PbConfigManager.GetTables();
					RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get((int)item);
					UIUtils.SetImageAsync(tables.TbRoleAvatar.Get(roleBaseConfig.AvatarId).MatchIcon, component3.imgAvatar);
					if (num >= m_listTraceData.Count)
					{
						m_listTraceData.Add(GenericPool<TRACEDATA>.Get());
					}
					int num2 = component2.m_RoleIDs.IndexOf(item);
					uint entityId = ((num2 != -1 && num2 < component.RoleEntityIds.Count) ? component.RoleEntityIds.get_Item(num2) : 0u);
					TRACEDATA tRACEDATA = m_listTraceData.get_Item(num);
					tRACEDATA.entityId = entityId;
					tRACEDATA.roleCfgId = item;
					tRACEDATA.itemView = component3;
					component3.gameObject.name = $"SwitchBattleListTemplateItemView_{num}";
					AbilityPhaseConfig showAbilityPhaseCfg = UIUtils.GetShowAbilityPhaseCfg(world, entityId, EAbilitySlotType.BigSkill);
					if (showAbilityPhaseCfg != null)
					{
						UIUtils.SetImageAsync(showAbilityPhaseCfg.SkillIcon, component3.imgSkillDebutIcon);
					}
					tRACEDATA.UnRegistPropertyLisenter(world, EPropertyEnum.BlockBigAbilityPropertyLabel, OnPropertyBlockBigAbilityValueChange);
					tRACEDATA.RegistPropertyLisenter(world, EPropertyEnum.BlockBigAbilityPropertyLabel, OnPropertyBlockBigAbilityValueChange);
				}
				else
				{
					Debug.LogError("MonoSwitchBattleListTemplateItemView Null");
				}
				num++;
			}
		}
		if (!BUIHide)
		{
			SetUpInputServiceArea(setEnable: true);
		}
	}

	private void ChangeCharacter(uint roleId)
	{
		if (roleId == 0 || roleId == m_curRoleId)
		{
			return;
		}
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		foreach (TRACEDATA listTraceDatum in m_listTraceData)
		{
			if (listTraceDatum.roleCfgId == roleId)
			{
				if (AbilityUtils.GetAbilitySlotAbility(world, listTraceDatum.entityId, EAbilitySlotType.SwitchRole) is AbilityBase abilityBase && abilityBase.GetRemainingTimeInfo().CurrentCDTime > 0f)
				{
					MonoSingleton<UIViewManager>.Instance.ShowBroadCast(504);
				}
				break;
			}
		}
		world.GetService<IMessageSystem>("MessageService").DoBroadCast(5000u, roleId);
		m_canSwitchRole = false;
	}

	private new void ChangeCharacterNotify(uint oldEntityID, uint newEntityID)
	{
		(MonoSingleton<UIViewManager>.Instance.GetWorld().GetEntity(oldEntityID)?.GetComponent<PropertyComponent, Game>())?.UnRegisterOnValueChangeEvent(EPropertyEnum.BlockBigAbilityPropertyLabel, OnPropertyBlockBigAbilityValueChange);
		ModelSwitchBattleRole model = ModelFacade4Battle.GetModel<ModelSwitchBattleRole>();
		if (model != null)
		{
			model.OnCharacterChangeNotify(oldEntityID, newEntityID);
			RefreshRoleList();
			m_curRoleId = newEntityID;
		}
		m_RefreshCDDataFrame = 1u;
	}

	private void RefreshPublicCD(FAbilityEnterCdEventParam param)
	{
		if (param.EnterCdReason == EAbilityEnterCdReason.PublicCd && m_switchRoleTime <= 0f && !m_canSwitchRole)
		{
			m_maxPublicCDTime = param.CdTime;
			m_switchRoleTime = param.CdTime;
			m_switchRoleCountDown = true;
		}
	}

	private void OnPropertyBlockBigAbilityValueChange(PropertyChangeInfo propertyChangeInfo)
	{
		m_RefreshCDDataFrame = 1u;
	}

	private void UpdateAbilityCD(float deltaTime)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (m_listTraceData != null)
		{
			foreach (TRACEDATA listTraceDatum in m_listTraceData)
			{
				if (!(listTraceDatum.itemView != null))
				{
					continue;
				}
				MonoSwitchBattleListTemplateItemView itemView = listTraceDatum.itemView;
				if (m_RefreshCDDataFrame != 0)
				{
					listTraceDatum.bSkillForbidden = GamePlayStaticUtils.GetFinalPropertyValue(world, listTraceDatum.entityId, EPropertyEnum.BlockBigAbilityPropertyLabel) > 0f;
					listTraceDatum.cdData = UIUtils.GetUICDData(listTraceDatum.entityId, EAbilitySlotType.BigSkill);
					UIUtils.SetImageAlpha(itemView.imgSkillDebutIcon, listTraceDatum.bSkillForbidden ? 0.15f : 1f);
					itemView.goCanUseBg.SetActive(!listTraceDatum.bSkillForbidden);
				}
				if (listTraceDatum.cdData.cdType != 0)
				{
					listTraceDatum.cdData.DoUpdate(deltaTime);
					if (listTraceDatum.cdData.cdType == 2)
					{
						itemView.sliderTime.SetValueWithoutNotify(listTraceDatum.cdData.cdFill);
						UIUtils.SetImageAlpha(itemView.imgSkillDebutIcon, 0.15f);
						itemView.goCanUseBg.SetActive(value: false);
					}
					else if (listTraceDatum.cdData.cdType == 1)
					{
						itemView.sliderTime.SetValueWithoutNotify(listTraceDatum.cdData.GetPublicCDFill(m_maxPublicCDTime));
						UIUtils.SetImageAlpha(itemView.imgSkillDebutIcon, 0.15f);
						itemView.goCanUseBg.SetActive(value: false);
					}
					else if (listTraceDatum.cdData.cdType == 0)
					{
						itemView.sliderTime.SetValueWithoutNotify(0f);
						UIUtils.SetImageAlpha(itemView.imgSkillDebutIcon, listTraceDatum.bSkillForbidden ? 0.15f : 1f);
						itemView.goCanUseBg.SetActive(!listTraceDatum.bSkillForbidden);
					}
				}
				itemView.imgSkillDebutIconForbidden.gameObject.SetActive(listTraceDatum.bSkillForbidden);
				if (AbilityUtils.GetAbilitySlotAbility(world, listTraceDatum.entityId, EAbilitySlotType.SwitchRole) is AbilityBase abilityBase)
				{
					FAbilityRemainingTimeInfo remainingTimeInfo = abilityBase.GetRemainingTimeInfo();
					if (remainingTimeInfo.CurrentCDTime > 0f)
					{
						if (!itemView.goSwitchCD.activeSelf)
						{
							itemView.goSwitchCD.SetActive(value: true);
						}
						itemView.imgSwitchCD.fillAmount = ((remainingTimeInfo.MaxCDTime == 0f) ? 0f : (remainingTimeInfo.CurrentCDTime / remainingTimeInfo.MaxCDTime));
						if (remainingTimeInfo.CurrentCDTime > 1f)
						{
							itemView.txtSwitchCD.SetText(IntToStringCache.ToStringCached(Mathf.CeilToInt(remainingTimeInfo.CurrentCDTime)) + "s");
						}
						else
						{
							itemView.txtSwitchCD.SetText(remainingTimeInfo.CurrentCDTime.ToString("F1") + "s");
						}
					}
					else if (itemView.goSwitchCD.activeSelf)
					{
						itemView.goSwitchCD.SetActive(value: false);
					}
				}
				else
				{
					itemView.goSwitchCD.gameObject.SetActive(value: false);
				}
			}
		}
		if (m_switchRoleCountDown)
		{
			if (m_switchRoleTime <= 0f)
			{
				m_switchRoleCountDown = false;
				m_canSwitchRole = true;
			}
			m_switchRoleTime -= deltaTime;
		}
		m_RefreshCDDataFrame--;
	}

	protected override void OnReconnectSuccess(bool bValue)
	{
		Refresh();
		m_RefreshCDDataFrame = 60u;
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

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSwitchBattleRolePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
