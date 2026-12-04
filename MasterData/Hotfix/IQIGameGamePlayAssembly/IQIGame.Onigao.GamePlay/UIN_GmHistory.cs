using System.Collections.Generic;
using System.Linq;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_GmHistory : UIBaseNode
{
	protected class UIB_UIGmHistory
	{
		public ExLoopVerticalScrollRect scroll { get; protected set; }

		public ExButton btnClose { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("scroll", out var value);
			scroll = value;
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value2);
			btnClose = value2;
		}
	}

	private LoopScrollAdapter<UIN_UIGmHistoryCell> gmHistoryCells;

	private List<string> GMList { get; set; } = new List<string>();

	protected UIB_UIGmHistory ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIGmHistory();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		gmHistoryCells = InitLoopScroll<UIN_UIGmHistoryCell>(ui.scroll, OnHistoryChanged);
	}

	protected override void OnShow()
	{
		PlayerPreferenceString playerPreferenceString = new PlayerPreferenceString("Game_GMHistory", string.Empty);
		GMList = (from s in playerPreferenceString.Value.Split('\n')
			where !string.IsNullOrEmpty(s)
			select s).ToList();
		gmHistoryCells.RefillCells(GMList.Count);
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.AddClickEvent(OnClickClose);
	}

	private void OnClickClose()
	{
		Hide();
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		GMList.Clear();
	}

	private void OnHistoryChanged(UIN_UIGmHistoryCell cell, int arg2)
	{
		string log = GMList.get_Item(arg2);
		cell.Show(log);
	}
}
