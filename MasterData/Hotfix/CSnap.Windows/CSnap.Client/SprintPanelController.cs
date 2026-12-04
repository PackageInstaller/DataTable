using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class SprintPanelController : InputBattleBasePanelController
{
	private RectTransform sprintButton;

	private bool bCheckBroadCast;

	private float m_maxPublicCDTime;

	private int m_lastCDType;

	private int m_RefreshCDDataFrame = 60;

	private FUICDData m_curUICDData;

	private int m_lastSprintCount;

	private StaticLayoutGroup _staticLayoutGroup;

	private uint cacheLocalRoleId;

	private const string enterCDName = "Anim_SprintPanelController_CD_Enter";

	private const string exitCDName = "Anim_SprintPanelController_CD_Enter";

	private HudState _hudState = HudState.Count | HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.TimelineHideUI;

	private MonoSprintPanelController monoData;

	protected override EPropertyEnum Property => EPropertyEnum.BlockDashPropertyLabel;

	protected override void OnBattleDelayOpen()
	{
		base.OnBattleDelayOpen();
		bCheckBroadCast = false;
		sprintButton = monoData.recttransImage as RectTransform;
		RegisterAbilityMessage();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		base.OnClose();
		UnRegisterAbilityMessage();
		cacheLocalRoleId = 0u;
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
	}

	private void RegisterAbilityMessage()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		cacheLocalRoleId = world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
		if (cacheLocalRoleId != 0)
		{
			IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
			if (service != null)
			{
				service.AddListenerCB<FAbilityEnterCdEventParam>(9102u, cacheLocalRoleId, OnAbilityEnterCd);
				service.AddListenerCB<FAbilityEnterCdEventParam>(9108u, cacheLocalRoleId, OnAbilityEnterCd);
				service.AddListenerCB<FAbilityExitCdEventParam>(9103u, cacheLocalRoleId, OnAbilityExitCd);
				service.AddListenerCB<EAbilitySlotType>(9104u, cacheLocalRoleId, OnBDRefreshUIAbilityBase);
				service.AddListenerCB<EAbilitySlotType>(9105u, cacheLocalRoleId, OnBDRefreshUIAbilityBase);
				service.AddListenerCB<AbilityBase>(9107u, cacheLocalRoleId, OnAbilityRefreshUI);
			}
		}
	}

	private void UnRegisterAbilityMessage()
	{
		if (cacheLocalRoleId != 0)
		{
			IMessageSystem service = MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IMessageSystem>("MessageService");
			if (service != null)
			{
				service.RemoveListenerCB<FAbilityEnterCdEventParam>(9102u, cacheLocalRoleId, OnAbilityEnterCd);
				service.RemoveListenerCB<FAbilityEnterCdEventParam>(9108u, cacheLocalRoleId, OnAbilityEnterCd);
				service.RemoveListenerCB<FAbilityExitCdEventParam>(9103u, cacheLocalRoleId, OnAbilityExitCd);
				service.RemoveListenerCB<EAbilitySlotType>(9104u, cacheLocalRoleId, OnBDRefreshUIAbilityBase);
				service.RemoveListenerCB<EAbilitySlotType>(9105u, cacheLocalRoleId, OnBDRefreshUIAbilityBase);
				service.RemoveListenerCB<AbilityBase>(9107u, cacheLocalRoleId, OnAbilityRefreshUI);
			}
			else
			{
				Debug.LogError("MessageService Null, Listener Remove Fail");
			}
			cacheLocalRoleId = 0u;
		}
	}

	public override void SetUpInputServiceArea(bool setEnable)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
		{
			if (inputService_Mobile.GetInputConfigSO().IsOpenMoveAreaRoll)
			{
				gameObject.SetActive(value: false);
				inputService_Mobile.InitBtn(PlayerInputType.SprintButton, Vector2.zero, Vector2.zero, setEnable);
			}
			else
			{
				inputService_Mobile.InitBtn(PlayerInputType.SprintButton, GetSprintBtnPos(), GetSprintBtnSize(), setEnable);
			}
		}
	}

	public override void SetUpInputServiceArea()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null && world.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
		{
			if (inputService_Mobile.GetInputConfigSO().IsOpenMoveAreaRoll)
			{
				gameObject.SetActive(value: false);
				inputService_Mobile.InitBtn(PlayerInputType.SprintButton, Vector2.zero, Vector2.zero);
			}
			else
			{
				inputService_Mobile.InitBtn(PlayerInputType.SprintButton, GetSprintBtnPos(), GetSprintBtnSize());
			}
		}
	}

	private void OnAbilityEnterCd(FAbilityEnterCdEventParam param)
	{
		if (param.EnterCdReason == EAbilityEnterCdReason.PublicCd)
		{
			m_maxPublicCDTime = param.CdTime;
			RefreshCDData();
		}
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			Entity entity = PawnUtil.LocalRoleEntity(world);
			if (entity != null && entity.ID == param.EntityId && param.SlotType == EAbilitySlotType.Dash)
			{
				PlayAnimationEnterCd();
			}
		}
	}

	private void PlayAnimationEnterCd()
	{
		if (monoData.animationCD.get_Item("Anim_SprintPanelController_CD_Enter") != null)
		{
			monoData.animationCD.get_Item("Anim_SprintPanelController_CD_Enter").time = 0f;
		}
		monoData.animationCD.Play("Anim_SprintPanelController_CD_Enter");
	}

	private void PlayAnimationExitCd()
	{
		if (monoData.animationCD.get_Item("Anim_SprintPanelController_CD_Enter") != null)
		{
			monoData.animationCD.get_Item("Anim_SprintPanelController_CD_Enter").time = 0f;
		}
		monoData.animationCD.Play("Anim_SprintPanelController_CD_Enter");
	}

	private void OnAbilityExitCd(FAbilityExitCdEventParam param)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			Entity entity = PawnUtil.LocalRoleEntity(world);
			if (entity != null && entity.ID == param.EntityId && param.SlotType == EAbilitySlotType.Dash)
			{
				PlayAnimationExitCd();
			}
		}
	}

	private void OnBDRefreshUIAbilityBase(EAbilitySlotType slotType)
	{
		if (slotType == EAbilitySlotType.Dash)
		{
			RefreshCDData();
		}
	}

	protected override void ChangeCharacterNotify(uint oldEntityID, uint newEntityID)
	{
		base.ChangeCharacterNotify(oldEntityID, newEntityID);
		UnRegisterAbilityMessage();
		RegisterAbilityMessage();
		RefreshCDData();
	}

	protected override void OnForbiddenChange(bool bForbidden)
	{
		SetSkillIconForbidden(bForbidden);
	}

	private void SetSkillIconForbidden(bool bValue)
	{
		if (monoData != null)
		{
			monoData.imgForbiden.enabled = bValue;
			UIUtils.SetImageAlpha(monoData.imgIcon, bValue ? 0.15f : 1f);
		}
	}

	protected override void OnBattleUpdate()
	{
		base.OnBattleUpdate();
		float deltaTime = Time.deltaTime;
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (m_RefreshCDDataFrame > 0)
		{
			Entity entity = PawnUtil.LocalRoleEntity(world);
			if (entity != null)
			{
				m_curUICDData = UIUtils.GetUICDData(entity.ID, EAbilitySlotType.Dash);
			}
		}
		if (m_curUICDData.cdType != 0 || m_RefreshCDDataFrame > 0)
		{
			m_curUICDData.DoUpdate(deltaTime);
			float cdFill = m_curUICDData.cdFill;
			if (m_lastCDType == 2 && m_curUICDData.curCDTime <= 0.03f && cdFill <= 0.01f)
			{
				UIUtils.SetImageAlpha(monoData.imgIcon, IsForbidden ? 0.15f : 1f);
			}
			if (m_curUICDData.cdType == 1)
			{
				monoData.sliderTime.value = m_curUICDData.GetPublicCDFill(m_maxPublicCDTime);
				UIUtils.SetImageAlpha(monoData.imgIcon, (m_curUICDData.curPublicCDTime > 0f) ? 0.15f : 1f);
			}
			else if (m_curUICDData.cdType == 2)
			{
				monoData.sliderTime.value = m_curUICDData.cdFill;
				UIUtils.SetImageAlpha(monoData.imgIcon, 0.15f);
			}
			else
			{
				monoData.sliderTime.value = 0f;
				UIUtils.SetImageAlpha(monoData.imgIcon, IsForbidden ? 0.15f : 1f);
			}
			m_lastCDType = m_curUICDData.cdType;
		}
		if (m_lastSprintCount != m_curUICDData.maxCount)
		{
			m_lastSprintCount = m_curUICDData.maxCount;
			monoData.listNum.IdleAll();
			int i = 0;
			for (int lastSprintCount = m_lastSprintCount; i < lastSprintCount; i++)
			{
				monoData.listNum.AddListItem();
			}
			_staticLayoutGroup.RefreshLayout();
		}
		int j = 0;
		for (int itemCount = monoData.listNum.GetItemCount(); j < itemCount; j++)
		{
			SprintNumItemView sprintNumItemView = monoData.listNum.GetItemByIndex(j)?.GetComponent<SprintNumItemView>();
			if (sprintNumItemView != null)
			{
				sprintNumItemView.img_num.gameObject.SetActive(j + 1 <= m_curUICDData.curCount);
			}
		}
		m_RefreshCDDataFrame--;
	}

	public Vector2 GetSprintBtnSize()
	{
		return GetScreenSize(transform as RectTransform);
	}

	public Vector2 GetSprintBtnPos()
	{
		return GetScreenPos(transform as RectTransform);
	}

	private void RefreshCDData()
	{
		m_RefreshCDDataFrame = 1;
	}

	protected override void OnMobileDownInputSignal(int iBtnIdx)
	{
		if (iBtnIdx == 5)
		{
			if (bCheckBroadCast && m_curUICDData.curCount == 0 && m_curUICDData.curCDTime > 0f)
			{
				MonoSingleton<UIViewManager>.Instance.ShowBroadCast(500);
				bCheckBroadCast = false;
			}
			else
			{
				monoData.selectableContent.SetState(UISelectable.UIState.Pressed);
			}
		}
	}

	protected override void OnMobileUpInputSignal(int iBtnIdx)
	{
		if (iBtnIdx == 5)
		{
			bCheckBroadCast = true;
			monoData.selectableContent.SetState(UISelectable.UIState.Normal);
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

	protected override void Refresh()
	{
		base.Refresh();
		RefreshCDData();
	}

	private void OnAbilityRefreshUI(AbilityBase _abilityBase)
	{
		if (_abilityBase != null && _abilityBase.GetAbilityCfg().SlotType == EAbilitySlotType.Dash)
		{
			Refresh();
		}
	}

	protected override void OnReconnectSuccess(bool bValue)
	{
		Refresh();
		m_RefreshCDDataFrame = 60;
	}

	private void OnApplicationFocus(bool focus)
	{
		if (focus)
		{
			RefreshCDData();
		}
	}

	protected override void AddMonoData()
	{
		monoData = GetComponent<MonoSprintPanelController>();
		if (monoData != null)
		{
			_staticLayoutGroup = monoData.listNum.GetComponent<StaticLayoutGroup>();
		}
	}
}
