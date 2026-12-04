using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_EquipStory : UIBaseNode
{
	protected class UIB_UIN_EquipStory
	{
		public ExImage icon { get; protected set; }

		public ExText textDes { get; protected set; }

		public GameObject star { get; protected set; }

		public GameObject lockItem { get; protected set; }

		public ExText text { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExText>("textDes", out var value2);
			textDes = value2;
			__binding.TryGetVariableValue<GameObject>("star", out var value3);
			star = value3;
			__binding.TryGetVariableValue<GameObject>("lockItem", out var value4);
			lockItem = value4;
			__binding.TryGetVariableValue<ExText>("text", out var value5);
			text = value5;
		}
	}

	private ListScrollAdapter<UIN_CommonDarkLight> _starList;

	protected UIB_UIN_EquipStory ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_EquipStory();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_starList = InitListScroll<UIN_CommonDarkLight>(ui.star, OnStarShow);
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

	public void Show(bool isLock, int index, string desc, int starNum)
	{
		ui.lockItem.SetActive(isLock);
		ui.textDes.text = desc;
		ui.text.text = index + 1 + ".";
		if (isLock)
		{
			_starList.RefillCells(starNum);
		}
	}

	private void OnStarShow(UIN_CommonDarkLight item, int index)
	{
		item.Show(isLight: true);
	}
}
