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

	public void Init(int _1, int _1)
	{
		m_activityId = _1;
		m_poolId = _1;
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
		EventOnItemClick = null;
	}

	public void UpdateItem(int _1)
	{
		bool flag = WishJewelryUIUtil.IsPoolNew(m_activityId, m_poolId);
		bool flag2 = !GameStaticVar.gamePlayer._0024Ade(m_activityId, m_poolId);
		CommonUIStateController selectStateCtrl = m_selectStateCtrl;
		string text;
		if (flag2)
		{
			text = "Lock";
		}
		else
		{
			text = ((_1 == m_poolId) ? "Select" : "Unselect");
		}
		selectStateCtrl.SetToUIStateExtra(text);
		m_newTag.SetActiveSafely(flag);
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
