using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PuzzleTalkOptionItem : UIBaseNode
{
	protected class UIB_UIN_PuzzleTalkOptionItem
	{
		public ExButton optionItem { get; protected set; }

		public ExText text { get; protected set; }

		public GameObject lockItem { get; protected set; }

		public ExText lockTxt { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("optionItem", out var value);
			optionItem = value;
			__binding.TryGetVariableValue<ExText>("text", out var value2);
			text = value2;
			__binding.TryGetVariableValue<GameObject>("lockItem", out var value3);
			lockItem = value3;
			__binding.TryGetVariableValue<ExText>("lockTxt", out var value4);
			lockTxt = value4;
		}
	}

	private int _index;

	private List<int> _needClue;

	private Action<int> _onClick;

	protected UIB_UIN_PuzzleTalkOptionItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PuzzleTalkOptionItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.optionItem.onClick.AddListener(OnClick);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Refresh(int index, string value, List<int> needClue, Action<int> onClick)
	{
		ui.text.text = value;
		_index = index;
		_onClick = onClick;
		ui.lockItem.SetActive(needClue != null && needClue.Count > 0);
		_needClue = needClue;
		ui.lockTxt.text = "";
	}

	private void OnClick()
	{
		List<int> needClue = _needClue;
		if (needClue == null || needClue.Count <= 0)
		{
			_onClick?.Invoke(_index);
		}
	}
}
