using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class YunShanReviewUIController : UIControllerBase
{
	private GameObjectPool<YunShanReviewLevelItemUIController> m_levelItemPool = new GameObjectPool<YunShanReviewLevelItemUIController>();

	private List<YunShanReviewLevelItemUIController> m_levelItemList = new List<YunShanReviewLevelItemUIController>();

	private List<YunShanReviewMapItemUIController> m_mapItemList = new List<YunShanReviewMapItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/Mask/RightPartGroup/LeftGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelItemRoot;

	[AutoBind("./Root/Mask/RightPartGroup/LeftGroup/ScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelItemObj;

	[AutoBind("./Root/Mask/RightPartGroup/MapGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapItemRoot;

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
		m_mapItemList.Clear();
		List<int> curActivityAreaList = YunShanBigMapUIUtil.GetCurActivityAreaList(p1: true);
		int num = 0;
		foreach (GameObject child in m_mapItemRoot.GetChildren())
		{
			if (child.transform.name.Contains("Location"))
			{
				if (curActivityAreaList.Count <= num)
				{
					break;
				}
				YunShanReviewMapItemUIController yunShanReviewMapItemUIController = GameObjectUtility.AddControllerToGameObject<YunShanReviewMapItemUIController>(child);
				yunShanReviewMapItemUIController.Init(curActivityAreaList.get_Item(num));
				yunShanReviewMapItemUIController.EventOnAreaButtonClick += OnAreaButtonClick;
				yunShanReviewMapItemUIController.EventOnPVButtonClick += OnPVButtonClick;
				m_mapItemList.Add(yunShanReviewMapItemUIController);
				num++;
			}
		}
	}

	public void CleanComponent()
	{
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(int p1, int p2, List<int> p3)
	{
		m_levelContent.GetComponent<RectTransform>().anchoredPosition = Vector3.zero;
		m_levelItemPool.Deactive();
		m_levelItemList.Clear();
		foreach (int item in p3)
		{
			YunShanReviewLevelItemUIController yunShanReviewLevelItemUIController = m_levelItemPool.Allocate(out var p4);
			if (p4)
			{
				yunShanReviewLevelItemUIController.Init();
				yunShanReviewLevelItemUIController.EventOnReviewButtonClick += OnReviewButtonClick;
			}
			yunShanReviewLevelItemUIController.UpdateItem(p2, item, p3);
		}
		foreach (YunShanReviewMapItemUIController mapItem in m_mapItemList)
		{
			mapItem.UpdateItem(p1);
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
