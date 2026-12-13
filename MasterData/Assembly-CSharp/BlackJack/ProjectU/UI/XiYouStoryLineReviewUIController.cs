using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XiYouStoryLineReviewUIController : UIControllerBase
{
	public Action ActionOnCloseBtnClick;

	public Action<ConfigDataUnrealSeaInfo, LineSectionInfo> ActionOnReviewBtnClick;

	private GameObjectPool<XiYouStoryLineReviewItemGroupController> m_itemGroupPool = new GameObjectPool<XiYouStoryLineReviewItemGroupController>();

	private GameObjectPool<XiYouStoryLineReviewItemController> m_itemPool = new GameObjectPool<XiYouStoryLineReviewItemController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Root/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Root/Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroupRoot;

	[AutoBind("./Root/Detail/ScrollView/Viewport/Content/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroupProto;

	[AutoBind("./Root/Detail/ScrollView/Viewport/Content/ItemGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemProto;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemGroupPool.Setup(m_itemGroupProto, m_itemGroupRoot);
		m_itemGroupProto.SetActive(value: false);
		m_itemPool.Setup(m_itemProto, m_itemGroupRoot);
		m_itemProto.SetActive(value: false);
		m_closeBtn.AddClickListener(OnCloseBtnClick);
	}

	public void ShowUI(IEnumerable<ConfigDataUnrealSeaLineExtInfo> _1, bool _1 = true)
	{
		m_itemGroupPool.Deactive();
		m_itemPool.Deactive();
		foreach (ConfigDataUnrealSeaLineExtInfo item in _1)
		{
			bool flag = item.LineSections.Any((LineSectionInfo lineSectionInfo) => GameStaticVar.gamePlayer._0024GuD(lineSectionInfo.SectionType, lineSectionInfo.SectionId));
			XiYouStoryLineReviewItemGroupController itemGroupCtrl = m_itemGroupPool.Allocate();
			itemGroupCtrl.FillInfo(item.ID, flag);
			itemGroupCtrl.transform.SetAsLastSibling();
			List<XiYouStoryLineReviewItemController> sectionCtrls = new List<XiYouStoryLineReviewItemController>();
			if (flag)
			{
				ConfigDataUnrealSeaInfo unrealSeaConf = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(item.ID);
				foreach (LineSectionInfo lineSection in item.LineSections)
				{
					XiYouStoryLineReviewItemController xiYouStoryLineReviewItemController = m_itemPool.Allocate();
					xiYouStoryLineReviewItemController.FillInfo(lineSection);
					xiYouStoryLineReviewItemController.ActionOnGotoBtnClick = (LineSectionInfo lineSectionInfo) =>
					{
						OnGotoBtnClick(unrealSeaConf, lineSectionInfo);
					};
					sectionCtrls.Add(xiYouStoryLineReviewItemController);
					xiYouStoryLineReviewItemController.transform.SetAsLastSibling();
				}
			}
			itemGroupCtrl.ActionOnUnfoldBtnClick = (bool flag2) =>
			{
				if (flag2)
				{
					OnChapterUnfold(sectionCtrls);
				}
				else
				{
					OnChapterFold(sectionCtrls);
				}
				itemGroupCtrl.SwitchUnfoldState(flag2);
			};
		}
		if (_1)
		{
			m_mainState.SetToUIStateExtra("Show");
		}
		else
		{
			gameObject.SetActive(value: true);
		}
	}

	public void CloseUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	public void OnCloseBtnClick()
	{
		if (ActionOnCloseBtnClick != null)
		{
			ActionOnCloseBtnClick();
		}
	}

	private void OnChapterUnfold(IEnumerable<XiYouStoryLineReviewItemController> _1)
	{
		foreach (XiYouStoryLineReviewItemController item in _1)
		{
			item.gameObject.SetActiveSafely(_1: true);
		}
	}

	private void OnChapterFold(IEnumerable<XiYouStoryLineReviewItemController> _1)
	{
		foreach (XiYouStoryLineReviewItemController item in _1)
		{
			item.gameObject.SetActiveSafely(_1: false);
		}
	}

	private void OnGotoBtnClick(ConfigDataUnrealSeaInfo _1, LineSectionInfo _1)
	{
		if (ActionOnReviewBtnClick != null)
		{
			ActionOnReviewBtnClick(_1, _1);
		}
	}
}
