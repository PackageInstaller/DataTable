using System;

namespace BlackJack.BJFramework.Runtime.UI;

public abstract class UserGuideUITaskBase : UITaskBase
{
	protected UserGuideStepInfo m_currStepInfo;

	protected bool m_isNeedLoadDynamicRes;

	protected int m_currPageIndex;

	public UserGuideUITaskBase(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		if (!InitDataFromUIIntent(_1))
		{
			return false;
		}
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		if (!InitDataFromUIIntent(_1))
		{
			return false;
		}
		InitLayerStateOnLoadAllResCompleted();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		if (!InitDataFromUIIntent(_1))
		{
			return false;
		}
		if (MainLayer == null)
		{
			return false;
		}
		return base.OnNewIntent(_1, _1);
	}

	protected abstract bool InitDataFromUIIntent(UIIntent _1);

	protected abstract void OnStepStart();

	protected abstract void OnStepEnd(bool _1);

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

	protected virtual void OnOperationAreaClicked(bool _1)
	{
		if (GetUIController() != null)
		{
			GetUIController().Reset();
		}
		OnStepEnd(_1);
	}

	protected abstract UserGuideUIControllerBase GetUIController();
}
