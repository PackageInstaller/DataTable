using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidRewardPreviewUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/PlayerListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_pool;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	public Action actionOnCloseEnd;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
		m_pool.Init(OnItemInit);
	}

	public void UpdateView(CaveRaidInfo _1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
		m_pool.ReleaseAll();
		for (int i = 0; i < _1.chapterList.Count; i++)
		{
			CaveRaidChapterInfo caveRaidChapterInfo = _1.chapterList.get_Item(i);
			if (caveRaidChapterInfo.config != null)
			{
				m_pool.FetchComponent<CaveRaidRewardPreviewItemUIController>().UpdateView(i, caveRaidChapterInfo);
				continue;
			}
			break;
		}
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		CaveRaidRewardPreviewItemUIController caveRaidRewardPreviewItemUIController = GameObjectUtility.AddControllerToGameObject<CaveRaidRewardPreviewItemUIController>(_1.obj);
		_1.AddComponent(caveRaidRewardPreviewItemUIController);
	}

	private void OnCloseBtnClicked()
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (actionOnCloseEnd != null)
			{
				actionOnCloseEnd();
			}
		});
	}
}
