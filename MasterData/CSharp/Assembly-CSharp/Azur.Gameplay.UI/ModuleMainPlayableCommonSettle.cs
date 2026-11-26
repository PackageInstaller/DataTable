using Azur.Gameplay.CommonSettle;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class ModuleMainPlayableCommonSettle : UIModule, IUpdateSystem
{
	protected const string RECT_SUCCESS = "rect_success";

	protected const string RECT_FAIL = "rect_fail";

	protected RectTransform m_rectSuccess;

	protected RectTransform m_rectFail;

	private const float InactiveAnimationTimer = -1f;

	private const float SettleDuration = 1.5f;

	private const string SuccessModuleName = "modulePlayableCommonSettleSuccess";

	private const string FailModuleName = "modulePlayableCommonSettleFail";

	private float m_animationRemainTime = -1f;

	private bool m_pendingSettle;

	private bool m_isSuccess;

	private EPlayableSettleStyle m_style;

	private bool m_playSettleAudio;

	private UnityAction m_failAction;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectSuccess = bind.GetComponent<RectTransform>("rect_success");
		m_rectFail = bind.GetComponent<RectTransform>("rect_fail");
	}

	public override void SetOptions(UIModuleOptions newOptions)
	{
		if (newOptions is PlayableCommonSettleUIOptions playableCommonSettleUIOptions)
		{
			base.SetOptions(newOptions);
			m_isSuccess = playableCommonSettleUIOptions.IsSuccess;
			m_style = playableCommonSettleUIOptions.Style;
			m_playSettleAudio = playableCommonSettleUIOptions.PlaySettleAudio;
			m_failAction = playableCommonSettleUIOptions.FailAction;
			m_pendingSettle = true;
			if (status == EUIStatus.Showed)
			{
				ShowSettle();
			}
		}
	}

	public override void Created()
	{
		InitSubModules();
		moduleCtrl.Init();
		moduleCtrl.isDestroyImm = true;
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_pendingSettle)
		{
			ShowSettle();
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		StopSettle();
	}

	public override void Destroy()
	{
		StopSettle();
		base.Destroy();
	}

	void IUpdateSystem.OnUpdate(float time)
	{
		if (!(m_animationRemainTime < 0f))
		{
			m_animationRemainTime = Mathf.Max(0f, m_animationRemainTime - time);
			if (!(m_animationRemainTime > 0f))
			{
				StopSettle();
			}
		}
	}

	private void ShowSettle()
	{
		StopSettle(notifyClosed: false);
		m_pendingSettle = false;
		if (m_isSuccess)
		{
			PlayableCommonSettleSuccessUIOptions playableCommonSettleSuccessUIOptions = ClassManager.Get<PlayableCommonSettleSuccessUIOptions>();
			playableCommonSettleSuccessUIOptions.Style = m_style;
			playableCommonSettleSuccessUIOptions.Data = new PlayableCommonSettleSuccessData(0, showStar: false, null, null, null, null, m_playSettleAudio);
			moduleCtrl.OpenSubModule("modulePlayableCommonSettleSuccess", typeof(ModulePlayableCommonSettleSuccess), m_rectSuccess, playableCommonSettleSuccessUIOptions, null, isForceSync: true);
		}
		else
		{
			ModulePlayableCommonSettleFailOptions modulePlayableCommonSettleFailOptions = ClassManager.Get<ModulePlayableCommonSettleFailOptions>();
			modulePlayableCommonSettleFailOptions.Style = m_style;
			modulePlayableCommonSettleFailOptions.PlaySettleAudio = m_playSettleAudio;
			moduleCtrl.OpenSubModule("modulePlayableCommonSettleFail", typeof(ModulePlayableCommonSettleFail), m_rectFail, modulePlayableCommonSettleFailOptions, null, isForceSync: true);
		}
		m_animationRemainTime = 1.5f;
	}

	private void StopSettle(bool notifyClosed = true)
	{
		UnityAction obj = ((notifyClosed && m_animationRemainTime >= 0f && !m_isSuccess) ? m_failAction : null);
		if (notifyClosed)
		{
			m_failAction = null;
		}
		m_pendingSettle = false;
		m_animationRemainTime = -1f;
		moduleCtrl.CloseSubModule("modulePlayableCommonSettleSuccess", isDestroyImm: true);
		moduleCtrl.CloseSubModule("modulePlayableCommonSettleFail", isDestroyImm: true);
		obj?.Invoke();
	}
}
