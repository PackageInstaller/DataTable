using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EntrustSelectUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./Margin/ListPanel/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_pool;

	public Action<EntrustInfo> actionOnItemClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
		m_pool.Init(OnItemInit);
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder p1)
	{
		EntrustSelectItemUIController entrustSelectItemUIController = GameObjectUtility.AddControllerToGameObject<EntrustSelectItemUIController>(p1.obj);
		entrustSelectItemUIController.actionOnClicked = OnItemClicked;
		p1.AddComponent(entrustSelectItemUIController);
	}

	public void UpdateView()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
		m_pool.ReleaseAll();
		Singleton<UnchartedManager>.Instance.UpdateOpenedEntrustList();
		foreach (EntrustInfo item in Singleton<UnchartedManager>.Instance.GetOpenedEntrustListEnumerator())
		{
			m_pool.FetchComponent<EntrustSelectItemUIController>().UpdateView(item);
		}
	}

	private void OnItemClicked(EntrustInfo p1)
	{
		if (actionOnItemClicked != null)
		{
			actionOnItemClicked(p1);
		}
	}

	private void OnReturnBtnClicked()
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			this.SetActiveSafely(p2: false);
		});
	}
}
