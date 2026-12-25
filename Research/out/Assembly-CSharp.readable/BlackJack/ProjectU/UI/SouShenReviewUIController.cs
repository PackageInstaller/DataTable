using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SouShenReviewUIController : UIControllerBase
{
	private GameObjectPool<SouShenReviewLevelItemUIController> m_levelItemPool = new GameObjectPool<SouShenReviewLevelItemUIController>();

	private List<SouShenReviewLevelItemUIController> m_levelItemList = new List<SouShenReviewLevelItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/Mask/RightPartGroup/LeftGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelItemRoot;

	[AutoBind("./Root/Mask/RightPartGroup/LeftGroup/ScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelItemObj;

	[AutoBind("./Root/Mask/RightPartGroup/LeftGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelContent;

	[AutoBind("./Root/Mask/RightPartGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	public event Action<int> EventOnReviewButtonClick;

	public event Action<int> EventOnAreaButtonClick;

	public event Action<int> EventOnPVButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<YunShanReviewLevelItemUIController>(m_levelItemObj);
		m_levelItemPool.Setup(m_levelItemObj, m_levelItemRoot);
		m_levelItemObj.SetActiveSafely(p2: false);
	}

	public void CleanComponent()
	{
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(List<int> p1, List<int> p2)
	{
		m_levelContent.GetComponent<RectTransform>().anchoredPosition = Vector3.zero;
		m_levelItemPool.Deactive();
		m_levelItemList.Clear();
		foreach (int item in p1)
		{
			SouShenReviewLevelItemUIController souShenReviewLevelItemUIController = m_levelItemPool.Allocate(out var p3);
			if (p3)
			{
				souShenReviewLevelItemUIController.Init();
				souShenReviewLevelItemUIController.EventOnReviewButtonClick += OnReviewButtonClick;
			}
			souShenReviewLevelItemUIController.UpdateItem(0, item, p2);
		}
	}

	private void OnReviewButtonClick(int p1)
	{
		if (EventOnReviewButtonClick != null)
		{
			EventOnReviewButtonClick(p1);
		}
	}

	private void OnAreaButtonClick(int p1)
	{
		if (EventOnAreaButtonClick != null)
		{
			EventOnAreaButtonClick(p1);
		}
	}

	private void OnPVButtonClick(int p1)
	{
		if (EventOnPVButtonClick != null)
		{
			EventOnPVButtonClick(p1);
		}
	}
}
