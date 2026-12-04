using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_AccessoryItem : UIBaseNode
{
	protected class UIB_UIN_AccessoryItem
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

	public bool isLock;

	public int wearHero;

	protected UIB_UIN_AccessoryItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_AccessoryItem();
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

	public void Refresh(int accessoryCid, bool isLock, HeroData curHero)
	{
		CfgSkinAccessory cfgSkinAccessory = TableCenter.skinAccessory.Get(accessoryCid);
		ui.textName.text = cfgSkinAccessory.JewelryName;
		SetImageSprite(ui.icon, cfgSkinAccessory.JewelryIcon_fullPath);
		this.isLock = isLock;
		ui.lockView.gameObject.SetActive(this.isLock);
		if (!this.isLock)
		{
			wearHero = Singleton<SkinModule>.Instance.GetAccessoryUsed(accessoryCid)?.cid ?? 0;
			ui.useView.gameObject.SetActive(wearHero > 0 && wearHero != curHero.cid);
		}
		else
		{
			ui.useView.gameObject.SetActive(value: false);
		}
	}
}
