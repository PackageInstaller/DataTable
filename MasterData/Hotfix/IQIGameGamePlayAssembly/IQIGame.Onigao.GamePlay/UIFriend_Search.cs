using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIFriend_Search : UIBaseNode
{
	protected class UIB_UIFriend_Search
	{
		public GameObject search { get; protected set; }

		public GameObject showPanel { get; protected set; }

		public ExButton btnReturn { get; protected set; }

		public GameObject empty { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("search", out var value);
			search = value;
			__binding.TryGetVariableValue<GameObject>("showPanel", out var value2);
			showPanel = value2;
			__binding.TryGetVariableValue<ExButton>("btnReturn", out var value3);
			btnReturn = value3;
			__binding.TryGetVariableValue<GameObject>("empty", out var value4);
			empty = value4;
		}
	}

	public UISearchPanel uISearchPanel;

	public UIShowPanel uIShowPanel;

	protected UIB_UIFriend_Search ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIFriend_Search();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		uIShowPanel = InitChildNode<UIShowPanel>(ui.showPanel);
		uISearchPanel = InitChildNode<UISearchPanel>(ui.search);
	}

	protected override void OnShow()
	{
		uIShowPanel.Hide();
		uISearchPanel.Show();
		ui.empty.SetActive(value: true);
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnReturn.AddClickEvent(OnClickReturn);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.SearchChanged, OnSearchChanged);
	}

	protected override void OnDispose()
	{
	}

	private void OnClickReturn()
	{
		uIShowPanel.Hide();
		ui.empty.SetActive(value: true);
		uISearchPanel.Show();
	}

	private void OnSearchChanged()
	{
		uISearchPanel.Hide();
		ui.empty.SetActive(value: false);
		uIShowPanel.Show();
		uIShowPanel.RefillCells();
	}
}
