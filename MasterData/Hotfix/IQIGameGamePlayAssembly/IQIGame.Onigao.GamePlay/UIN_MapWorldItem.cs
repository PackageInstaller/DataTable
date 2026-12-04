using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MapWorldItem : UIBaseNode
{
	protected class UIB_UIN_MapWorldItem
	{
		public ExImage icon { get; protected set; }

		public ExText textName { get; protected set; }

		public ExButton button { get; protected set; }

		public GameObject location { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExText>("textName", out var value2);
			textName = value2;
			__binding.TryGetVariableValue<ExButton>("button", out var value3);
			button = value3;
			__binding.TryGetVariableValue<GameObject>("location", out var value4);
			location = value4;
		}
	}

	private int _worldGroupId;

	private Action<int> onClickWorld;

	protected UIB_UIN_MapWorldItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MapWorldItem();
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
		ui.button.onClick.AddListener(OnClickButton);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(int worldGroupId, CfgRegionCategory sampleCfgRegionCategory, bool isPlayerIn, Action<int> onClickWorld)
	{
		_worldGroupId = worldGroupId;
		this.onClickWorld = onClickWorld;
		SetImageSprite(ui.icon, sampleCfgRegionCategory.WorldIcon_fullPath);
		ui.textName.text = sampleCfgRegionCategory.World;
		ui.location.SetActive(isPlayerIn);
	}

	private void OnClickButton()
	{
		onClickWorld?.Invoke(_worldGroupId);
	}
}
