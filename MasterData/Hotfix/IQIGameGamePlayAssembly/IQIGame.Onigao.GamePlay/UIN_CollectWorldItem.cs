using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CollectWorldItem : UIBaseNode
{
	protected class UIB_UIN_CollectWorldItem
	{
		public ExImage icon { get; protected set; }

		public ExText name { get; protected set; }

		public Text progress { get; protected set; }

		public GameObject selected { get; protected set; }

		public ExButton button { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExText>("name", out var value2);
			name = value2;
			__binding.TryGetVariableValue<Text>("progress", out var value3);
			progress = value3;
			__binding.TryGetVariableValue<GameObject>("selected", out var value4);
			selected = value4;
			__binding.TryGetVariableValue<ExButton>("button", out var value5);
			button = value5;
		}
	}

	private int _worldId;

	private Action<int> _onClick;

	protected UIB_UIN_CollectWorldItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CollectWorldItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.button.onClick.AddListener(OnClick);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_onClick = null;
	}

	public void Refresh(CfgWorld world, int currentProgress, int maxProgress, bool selected, Action<int> onClick)
	{
		_worldId = world.Id;
		_onClick = onClick;
		ui.name.text = world.Name;
		ui.name.color = (selected ? Color.black : Color.white);
		ui.progress.text = $"{currentProgress} / {maxProgress}";
		ui.selected.SetActive(selected);
		if (!string.IsNullOrEmpty(world.Icon_fullPath))
		{
			SetImageSprite(ui.icon, world.Icon_fullPath);
		}
	}

	private void OnClick()
	{
		_onClick?.Invoke(_worldId);
	}
}
