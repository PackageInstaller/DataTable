using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonBgItem : UIBaseNode
{
	protected class UIB_UIN_CommonBgItem
	{
		public ExImage icon { get; protected set; }

		public ExText textName { get; protected set; }

		public GameObject useView { get; protected set; }

		public GameObject lockView { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExText>("textName", out var value2);
			textName = value2;
			__binding.TryGetVariableValue<GameObject>("useView", out var value3);
			useView = value3;
			__binding.TryGetVariableValue<GameObject>("lockView", out var value4);
			lockView = value4;
		}
	}

	protected UIB_UIN_CommonBgItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonBgItem();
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
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(CfgCustomUIBG cfgCustomUIBG)
	{
		SetImageSprite(ui.icon, cfgCustomUIBG.Icon_fullPath);
		ui.textName.text = cfgCustomUIBG.Name;
		ui.lockView.SetActive(!Singleton<CustomBackgroundModule>.Instance.IsUnlocked(cfgCustomUIBG));
		ui.useView.SetActive(cfgCustomUIBG.Id == GameDataCenter.PlayerData.phoneBackground);
	}

	public void Show(CfgCustomUIBG cfgCustomUIBG, bool used)
	{
		SetImageSprite(ui.icon, cfgCustomUIBG.Icon_fullPath);
		ui.textName.text = cfgCustomUIBG.Name;
		ui.lockView.SetActive(!Singleton<CustomBackgroundModule>.Instance.IsUnlocked(cfgCustomUIBG));
		ui.useView.SetActive(used);
	}
}
