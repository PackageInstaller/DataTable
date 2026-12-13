using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameTreasureHandbookTabUIController : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_tabBtn;

	[AutoBind("./SelectedText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tabTxt;

	[AutoBind("./UnselectedText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tabGrayTxt;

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

	public void Refresh(int _1, string _1, bool _1, bool _1)
	{
		tabId = _1;
		isSelect = _1;
		m_tabTxt.text = _1;
		m_tabGrayTxt.text = _1;
		m_redPointObj.SetActiveSafely(_1);
		m_rootStateCtrl.SetToUIStateExtra(_1 ? "Select" : "Unselect", false, false);
	}

	private void OnTabClick(UIControllerBase _1)
	{
		if (EventOnTabClick != null)
		{
			EventOnTabClick(tabId);
		}
	}
}
