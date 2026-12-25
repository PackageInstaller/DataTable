using System;

namespace BlackJack.BJFramework.Runtime.UI;

public abstract class UserGuideUITaskBase : UITaskBase
{
	protected UserGuideStepInfo m_currStepInfo;

	protected bool m_isNeedLoadDynamicRes;

	protected int m_currPageIndex;

	public UserGuideUITaskBase(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		if (!InitDataFromUIIntent(p1))
		{
			return false;
		}
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		if (!InitDataFromUIIntent(p1))
		{
			return false;
		}
		InitLayerStateOnLoadAllResCompleted();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		if (!InitDataFromUIIntent(p1))
		{
			return false;
		}
		if (MainLayer == null)
		{
			return false;
		}
		return base.OnNewIntent(p1, p2);
	}

	protected abstract bool InitDataFromUIIntent(UIIntent p1);

	protected abstract void OnStepStart();

	protected abstract void OnStepEnd(bool p1);

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_currPipeLineCtx.m_isInitPipeLine)
		{
			UserGuideUIControllerBase uIController = GetUIController();
			uIController.EventOnNextPageClicked += OnNextPageClicked;
			uIController.EventOnOperationAreaClicked += OnOperationAreaClicked;
		}
	}

	protected override void UpdateView()
	{
		GetUIController().UpdateView(m_currStepInfo, m_currPageIndex, IsEnableOperationArea(), m_dynamicResCacheDict);
		UIManager.Instance.GlobalUIInputBlockForTicks(10);
	}

	protected bool IsEnableOperationArea()
	{
		return m_currPageIndex + 1 >= m_currStepInfo.m_pageList.Count;
	}

	protected void OnNextPageClicked()
	{
		if (IsUIInputEnable)
		{
			m_currPageIndex = ((m_currPageIndex + 1 >= m_currStepInfo.m_pageList.Count) ? m_currPageIndex : (m_currPageIndex + 1));
			StartUpdatePipeLine();
		}
	}

	protected virtual void OnOperationAreaClicked(bool p1)
	{
		if (GetUIController() != null)
		{
			GetUIController().Reset();
		}
		OnStepEnd(p1);
	}

	protected abstract UserGuideUIControllerBase GetUIController();
}
