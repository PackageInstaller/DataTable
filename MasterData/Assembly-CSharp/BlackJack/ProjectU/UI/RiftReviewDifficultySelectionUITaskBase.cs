using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class RiftReviewDifficultySelectionUITaskBase : UITask
{
	private RiftReviewDifficultySelectionUIController m_mainUICtrl;

	private RiftChapterDifficult m_currDifficulty;

	private RiftChapterDifficult m_selectedDifficulty;

	private Action<RiftChapterDifficult> m_onDifficultyChange;

	public const string ParamKey4EventOnDifficultyChange = "EventOnDifficultyChange";

	public const string ParamKey4CurrentDifficulty = "CurrentDifficulty";

	public const string ParamKey4SelectDifficulty = "SelectedDifficulty";

	public RiftReviewDifficultySelectionUITaskBase(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnPause()
	{
		UnRegisterEvent();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		RegisterEvent();
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegisterEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainUICtrl = m_uiCtrlArray[0] as RiftReviewDifficultySelectionUIController;
			RegisterEvent();
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainUICtrl.CreateUIProcess());
		}
		m_mainUICtrl.UpdateView(m_currDifficulty, m_selectedDifficulty);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_onDifficultyChange = uIIntentCustom.GetClassParam<Action<RiftChapterDifficult>>("EventOnDifficultyChange");
			m_currDifficulty = uIIntentCustom.GetStructParam<RiftChapterDifficult>("CurrentDifficulty");
			m_selectedDifficulty = uIIntentCustom.GetStructParam<RiftChapterDifficult>("SelectedDifficulty");
		}
	}

	private void RegisterEvent()
	{
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.SetButtonClickListener("m_cancelBtn", OnCancelButtonClick);
			m_mainUICtrl.SetButtonClickListener("m_blackBGButton", OnCancelButtonClick);
			m_mainUICtrl.EventOnConfirmButtonClick += OnConfirmButtonClick;
		}
	}

	private void UnRegisterEvent()
	{
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.SetButtonClickListener("m_cancelBtn", null);
			m_mainUICtrl.SetButtonClickListener("m_blackBGButton", null);
			m_mainUICtrl.EventOnConfirmButtonClick -= OnConfirmButtonClick;
		}
	}

	private void OnCancelButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainUICtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnConfirmButtonClick(RiftChapterDifficult p1)
	{
		Action<RiftChapterDifficult> onDifficultyChange = m_onDifficultyChange;
		if (onDifficultyChange != null)
		{
			onDifficultyChange(p1);
			m_onDifficultyChange = null;
		}
		PlayUIProcess(m_mainUICtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}
}
