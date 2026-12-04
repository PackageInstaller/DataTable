using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class SkillDebutPanelController : InputBattleBasePanelController
{
	private MonoSkillDebutPanelController monoData;

	private HudState _hudState = HudState.Count | HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.TimelineHideUI;

	private uint cacheLocalRoleId;

	private bool bCheckBroadCast;

	private static string RecommendAnimName = "Ani_Loop_HUDSkillLight";

	private float m_maxPublicCDTime;

	private float m_lastCDType;

	private int m_RefreshCDDataFrame = 60;

	private FUICDData m_curUICDData;

	private UIAbilityRemainTimeData _mUIAbilityRemainTimeData;

	protected override EPropertyEnum Property => EPropertyEnum.BlockBigAbilityPropertyLabel;

	protected override void OnBattleDelayOpen()
	{
		base.OnBattleDelayOpen();
		RegisterAbilityMessageService();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		UnRegisterAbilityMessageService();
		cacheLocalRoleId = 0u;
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		SetUpInputServiceArea(setEnable: false);
		_mUIAbilityRemainTimeData.Reset();
		base.OnClose();
	}

	private void RegisterAbilityMessageService()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		cacheLocalRoleId = world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
		if (cacheLocalRoleId != 0)
		{
			IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
			if (service != null)
			{
				service.AddListenerCB<FAbilityActiveEventParam>(9100u, cacheLocalRoleId, OnEntityAbilityActive);
				service.AddListenerCB<FAbilityEnterCdEventParam>(9102u, cacheLocalRoleId, OnAbilityEnterCd);
				service.AddListenerCB<FAbilityEnterCdEventParam>(9108u, cacheLocalRoleId, OnAbilityEnterCd);
				service.AddListenerCB<EAbilitySlotType>(9104u, cacheLocalRoleId, OnBDRefreshUIAbilityBase);
				service.AddListenerCB<EAbilitySlotType>(9105u, cacheLocalRoleId, OnBDRefreshUIAbilityBase);
				service.AddListenerCB<FAbilityPhaseChangeEventParam>(9106u, cacheLocalRoleId, OnAbilityPhaseChange);
				service.AddListenerCB<AbilityBase>(9107u, cacheLocalRoleId, OnAbilityRefreshUI);
				service.AddListenerCB<EAbilitySlotType>(14000u, cacheLocalRoleId, OnRecommendAbility);
			}
		}
	}

	private void UnRegisterAbilityMessageService()
	{
		if (cacheLocalRoleId != 0)
		{
			IMessageSystem service = MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IMessageSystem>("MessageService");
			if (service != null)
			{
				service.RemoveListenerCB<FAbilityActiveEventParam>(9100u, cacheLocalRoleId, OnEntityAbilityActive);
				service.RemoveListenerCB<FAbilityEnterCdEventParam>(9102u, cacheLocalRoleId, OnAbilityEnterCd);
				service.RemoveListenerCB<FAbilityEnterCdEventParam>(9108u, cacheLocalRoleId, OnAbilityEnterCd);
				service.RemoveListenerCB<EAbilitySlotType>(9104u, cacheLocalRoleId, OnBDRefreshUIAbilityBase);
				service.RemoveListenerCB<EAbilitySlotType>(9105u, cacheLocalRoleId, OnBDRefreshUIAbilityBase);
				service.RemoveListenerCB<FAbilityPhaseChangeEventParam>(9106u, cacheLocalRoleId, OnAbilityPhaseChange);
				service.RemoveListenerCB<AbilityBase>(9107u, cacheLocalRoleId, OnAbilityRefreshUI);
				service.RemoveListenerCB<EAbilitySlotType>(14000u, cacheLocalRoleId, OnRecommendAbility);
			}
			else
			{
				Debug.LogError("MessageService Null, Listener Remove Fail");
			}
			cacheLocalRoleId = 0u;
		}
	}

	protected override void OnShow()
	{
		base.OnShow();
		RefreshCDData();
	}

	private void ResetAnim()
	{
		AnimationState animationState = monoData.animationSkilllight.get_Item(RecommendAnimName);
		if (animationState != null)
		{
			animationState.enabled = true;
			animationState.time = 0f;
			monoData.animationSkilllight.Sample();
			animationState.enabled = false;
		}
	}

	protected override void OnHide()
	{
		base.OnHide();
		SetGoSkillLightActive(active: false);
	}

	private void SetGoSkillLightActive(bool active)
	{
		if (!active)
		{
			ResetAnim();
		}
		monoData.goSkillLight.SetActive(active);
	}

	protected override void Refresh()
	{
		base.Refresh();
		Entity entity = PawnUtil.LocalRoleEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (entity != null)
		{
			RefreshSkillIcon(entity.ID);
		}
		RefreshCDData();
	}

	protected override void OnBattleUpdate()
	{
		base.OnBattleUpdate();
		if (m_RefreshCDDataFrame > 0)
		{
			Entity entity = PawnUtil.LocalRoleEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
			if (entity != null)
			{
				m_curUICDData = UIUtils.GetUICDData(entity.ID, EAbilitySlotType.BigSkill);
				m_lastCDType = m_curUICDData.cdType;
				if (m_curUICDData.cdType == 0)
				{
					monoData.imgFillMax.gameObject.SetActive(value: true);
					monoData.txtTime.SetText(string.Empty);
					SetGoSkillLightActive(!BUIHide);
					monoData.imgTime.fillAmount = 0f;
				}
			}
		}
		float deltaTime = Time.deltaTime;
		if (m_curUICDData.cdType != 0 || m_RefreshCDDataFrame > 0)
		{
			m_curUICDData.DoUpdate(deltaTime);
			monoData.txtNum.SetText(IntToStringCache.ToStringCached(m_curUICDData.curCount));
			float num = m_curUICDData.cdFill;
			if (m_lastCDType == 2f && m_curUICDData.curCDTime <= 0.03f && num <= 0.01f)
			{
				if (!monoData.animationFxBtnLight.gameObject.activeSelf)
				{
					monoData.animationFxBtnLight.gameObject.SetActive(value: true);
				}
				monoData.animationFxBtnLight.Play();
				UIUtils.SetImageAlpha(monoData.imgIcon, IsForbidden ? 0.15f : 1f);
			}
			if (m_curUICDData.cdType == 0)
			{
				monoData.imgFillMax.gameObject.SetActive(value: true);
				num = 0f;
				monoData.txtTime.SetText(string.Empty);
				SetGoSkillLightActive(!BUIHide);
				UIUtils.SetImageAlpha(monoData.imgIcon, IsForbidden ? 0.15f : 1f);
			}
			else if (m_curUICDData.cdType == 2)
			{
				monoData.imgFillMax.gameObject.SetActive(value: false);
				SetGoSkillLightActive(active: false);
				if (_mUIAbilityRemainTimeData.RemainTime > 0f)
				{
					num = 0f;
					monoData.txtTime.SetText(string.Empty);
					UIUtils.SetImageAlpha(monoData.imgIcon, 1f);
				}
				else
				{
					num = m_curUICDData.cdFill;
					float curCDTime = m_curUICDData.curCDTime;
					if (curCDTime > 1f)
					{
						monoData.txtTime.SetText(IntToStringCache.ToStringCached(Mathf.CeilToInt(curCDTime)) + "s");
					}
					else
					{
						monoData.txtTime.SetText(curCDTime.ToString("F1") + "s");
					}
					UIUtils.SetImageAlpha(monoData.imgIcon, 0.15f);
				}
			}
			else if (m_curUICDData.cdType == 1)
			{
				monoData.imgFillMax.gameObject.SetActive(value: false);
				SetGoSkillLightActive(active: false);
				num = m_curUICDData.GetPublicCDFill(m_maxPublicCDTime);
				float curPublicCDTime = m_curUICDData.curPublicCDTime;
				if (curPublicCDTime > 1f)
				{
					monoData.txtTime.SetText(curPublicCDTime + "s");
				}
				else
				{
					monoData.txtTime.SetText(curPublicCDTime.ToString("F1") + "s");
				}
				UIUtils.SetImageAlpha(monoData.imgIcon, (curPublicCDTime > 0f) ? 0.15f : 1f);
			}
			monoData.imgNum.fillAmount = 1f - m_curUICDData.cdFill;
			monoData.imgTime.fillAmount = num;
			m_lastCDType = m_curUICDData.cdType;
		}
		UpdateRemainTime(deltaTime);
		if (m_RefreshCDDataFrame > 0)
		{
			m_RefreshCDDataFrame--;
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

	public override void SetUpInputServiceArea(bool setEnable)
	{
		if (MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
		{
			RectTransform trans = transform as RectTransform;
			inputService_Mobile.InitBtn(PlayerInputType.BigSkill, GetScreenPos(trans), GetScreenSize(trans), setEnable);
		}
	}

	public override void SetUpInputServiceArea()
	{
		if (MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
		{
			RectTransform trans = transform as RectTransform;
			inputService_Mobile.InitBtn(PlayerInputType.BigSkill, GetScreenPos(trans), GetScreenSize(trans));
		}
	}

	protected override void OnMobileDownInputSignal(int iBtnIdx)
	{
		if (iBtnIdx == 14)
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
		if (iBtnIdx == 14)
		{
			bCheckBroadCast = true;
			monoData.selectableContent.SetState(UISelectable.UIState.Normal);
		}
	}

	private void OnAbilityEnterCd(FAbilityEnterCdEventParam param)
	{
		if (param.SlotType != EAbilitySlotType.BigSkill)
		{
			return;
		}
		if (param.EnterCdReason == EAbilityEnterCdReason.PublicCd)
		{
			m_maxPublicCDTime = param.CdTime;
		}
		RefreshCDData();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			Entity entity = PawnUtil.LocalRoleEntity(world);
			if (entity != null && entity.ID == param.EntityId && param.SlotType == EAbilitySlotType.BigSkill)
			{
				PlayAnimationEnterCd();
			}
		}
	}

	private void PlayAnimationEnterCd()
	{
		if (!monoData.animationFxBtnCD.gameObject.activeSelf)
		{
			monoData.animationFxBtnCD.gameObject.SetActive(value: true);
		}
		monoData.animationFxBtnCD.Play();
	}

	private void OnEntityAbilityActive(FAbilityActiveEventParam param)
	{
		if (param.FAbilityActiveReasonParam.AbilitySlotType == EAbilitySlotType.BigSkill)
		{
			RefreshCDData();
		}
	}

	private void OnBDRefreshUIAbilityBase(EAbilitySlotType slotType)
	{
		if (slotType == EAbilitySlotType.BigSkill)
		{
			RefreshCDData();
		}
	}

	private void OnRecommendAbility(EAbilitySlotType slotType)
	{
		if (slotType == EAbilitySlotType.BigSkill)
		{
			monoData.animationSkilllight.Play();
		}
	}

	private void RefreshCDData()
	{
		m_RefreshCDDataFrame = 60;
	}

	protected override void ChangeCharacterNotify(uint oldEntityID, uint newEntityID)
	{
		base.ChangeCharacterNotify(oldEntityID, newEntityID);
		UnRegisterAbilityMessageService();
		RegisterAbilityMessageService();
		RefreshSkillIcon(newEntityID);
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

	private void RefreshSkillIcon(uint entityId)
	{
		AbilityPhaseConfig showAbilityPhaseCfg = UIUtils.GetShowAbilityPhaseCfg(MonoSingleton<UIViewManager>.Instance.GetWorld(), entityId, EAbilitySlotType.BigSkill);
		if (showAbilityPhaseCfg != null)
		{
			UIUtils.SetImageAsync(showAbilityPhaseCfg.SkillIcon, monoData.imgIcon);
		}
	}

	private void OnAbilityPhaseChange(FAbilityPhaseChangeEventParam param)
	{
		AbilityBase ability = param.Ability;
		if (ability == null)
		{
			return;
		}
		uint localRoleEntityId = MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
		if (localRoleEntityId != ability.OwnerEntityID || ability.GetAbilityCfg().SlotType != EAbilitySlotType.BigSkill)
		{
			return;
		}
		IAbilityPhase currentShowAbilityPhase = ability.GetCurrentShowAbilityPhase();
		if (currentShowAbilityPhase != null)
		{
			RefreshSkillIcon(localRoleEntityId);
			EAbilityPhaseInputType abilityInputType = ability.GetAbilityInputType();
			if ((uint)(abilityInputType - 3) <= 1u)
			{
				_mUIAbilityRemainTimeData.RemainTimeMax = currentShowAbilityPhase.GetPhaseCfg().MaxDurationTime;
				_mUIAbilityRemainTimeData.RemainTime = math.max(0f, _mUIAbilityRemainTimeData.RemainTimeMax - currentShowAbilityPhase.GetActiveTime());
			}
		}
	}

	private void OnAbilityRefreshUI(AbilityBase _abilityBase)
	{
		if (_abilityBase != null && _abilityBase.GetAbilityCfg().SlotType == EAbilitySlotType.BigSkill)
		{
			Refresh();
		}
	}

	private void UpdateRemainTime(float deltaTime)
	{
		if (_mUIAbilityRemainTimeData.RemainTime > 0f)
		{
			monoData.imgRemainTime.fillAmount = _mUIAbilityRemainTimeData.Fill;
			_mUIAbilityRemainTimeData.DoUpdate(deltaTime);
		}
		else
		{
			monoData.imgRemainTime.fillAmount = 0f;
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSkillDebutPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
