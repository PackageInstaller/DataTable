using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HatchingEggCell : UIBaseNode
{
	protected class UIB_UIN_HatchingEggCell
	{
		public ExImage imageIcon { get; protected set; }

		public ExText textLv { get; protected set; }

		public ExText textName { get; protected set; }

		public GameObject tagWearedState { get; protected set; }

		public GameObject tagWearHero { get; protected set; }

		public GameObject select { get; protected set; }

		public GameObject tagLock { get; protected set; }

		public ExButton btnTip { get; protected set; }

		public GameObject redDot { get; protected set; }

		public GameObject tagRelease { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("imageIcon", out var value);
			imageIcon = value;
			__binding.TryGetVariableValue<ExText>("textLv", out var value2);
			textLv = value2;
			__binding.TryGetVariableValue<ExText>("textName", out var value3);
			textName = value3;
			__binding.TryGetVariableValue<GameObject>("tagWearedState", out var value4);
			tagWearedState = value4;
			__binding.TryGetVariableValue<GameObject>("tagWearHero", out var value5);
			tagWearHero = value5;
			__binding.TryGetVariableValue<GameObject>("select", out var value6);
			select = value6;
			__binding.TryGetVariableValue<GameObject>("tagLock", out var value7);
			tagLock = value7;
			__binding.TryGetVariableValue<ExButton>("btnTip", out var value8);
			btnTip = value8;
			__binding.TryGetVariableValue<GameObject>("redDot", out var value9);
			redDot = value9;
			__binding.TryGetVariableValue<GameObject>("tagRelease", out var value10);
			tagRelease = value10;
		}
	}

	protected UIB_UIN_HatchingEggCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HatchingEggCell();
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

	public void Show(ItemData item)
	{
		SetImageSprite(ui.imageIcon, item.cfgData.Icon_fullPath);
		ui.textName.text = item.cfgData.Name;
		ui.textLv.text = Singleton<ItemModule>.Instance.GetNum(item.cid).ToString();
		ui.tagWearedState.SetActive(value: false);
		ui.tagWearHero.SetActive(value: false);
		ui.tagLock.SetActive(value: false);
		ui.tagRelease.SetActive(value: false);
		ui.redDot.SetActive(value: false);
		ui.btnTip.SetActive(isActive: false);
	}

	public void SetSelected(bool isSelected)
	{
		ui.select.SetActive(isSelected);
	}
}
