using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameCollectionTabUIController : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_tabBtn;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tabTxt;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPointObj;

	public int tabId { get; private set; }

	public bool isSelect { get; private set; }

	public event Action<int> EventOnTabClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_tabBtn", OnTabClick);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnTabClick = null;
	}

	public void Refresh(int p1, string p2, bool p3, bool p4)
	{
		tabId = p1;
		isSelect = p4;
		m_tabTxt.text = p2;
		m_redPointObj.SetActiveSafely(p3);
		m_rootStateCtrl.SetToUIStateExtra(p4 ? "Activate" : "Inactivate", p2: false, p3: false);
	}

	private void OnTabClick(UIControllerBase p1)
	{
		if (EventOnTabClick != null)
		{
			EventOnTabClick(tabId);
		}
	}
}
