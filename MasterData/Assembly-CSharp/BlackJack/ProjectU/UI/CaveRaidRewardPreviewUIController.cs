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

	public void UpdateView(CaveRaidInfo p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
		m_pool.ReleaseAll();
		for (int i = 0; i < p1.chapterList.Count; i++)
		{
			CaveRaidChapterInfo caveRaidChapterInfo = p1.chapterList.get_Item(i);
			if (caveRaidChapterInfo.config != null)
			{
				m_pool.FetchComponent<CaveRaidRewardPreviewItemUIController>().UpdateView(i, caveRaidChapterInfo);
				continue;
			}
			break;
		}
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder p1)
	{
		CaveRaidRewardPreviewItemUIController p2 = GameObjectUtility.AddControllerToGameObject<CaveRaidRewardPreviewItemUIController>(p1.obj);
		p1.AddComponent(p2);
	}

	private void OnCloseBtnClicked()
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			if (actionOnCloseEnd != null)
			{
				actionOnCloseEnd();
			}
		});
	}
}
