using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class WishJewelryPoolTabUIController : UIControllerBase
{
	private int m_activityId;

	private int m_poolId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./NewText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_newTag;

	[AutoBind("./Finish", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_finishTag;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	public event Action<int> EventOnItemClick;

	public void Init(int p1, int p2)
	{
		m_activityId = p1;
		m_poolId = p2;
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
		EventOnItemClick = null;
	}

	public void UpdateItem(int p1)
	{
		bool p2 = WishJewelryUIUtil.IsPoolNew(m_activityId, m_poolId);
		bool flag = !GameStaticVar.gamePlayer._0024jee(m_activityId, m_poolId);
		CommonUIStateController selectStateCtrl = m_selectStateCtrl;
		string p3;
		if (flag)
		{
			p3 = "Lock";
		}
		else
		{
			p3 = ((p1 == m_poolId) ? "Select" : "Unselect");
		}
		selectStateCtrl.SetToUIStateExtra(p3);
		m_newTag.SetActiveSafely(p2);
		m_finishTag.SetActive(WishJewelryUIUtil.IsPoolClose(m_poolId));
	}

	private void OnButtonClick()
	{
		if (m_poolId != 0 && EventOnItemClick != null)
		{
			EventOnItemClick(m_poolId);
		}
	}
}
