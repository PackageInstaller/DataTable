using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ChooseGiftHeroCell : UIBaseNode
{
	protected class UIB_UIN_ChooseGiftHeroCell
	{
		public ExImage icon { get; protected set; }

		public ExText textName { get; protected set; }

		public GameObject select { get; protected set; }

		public GameObject tagGetted { get; protected set; }

		public GameObject cancelSelect { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExText>("textName", out var value2);
			textName = value2;
			__binding.TryGetVariableValue<GameObject>("select", out var value3);
			select = value3;
			__binding.TryGetVariableValue<GameObject>("tagGetted", out var value4);
			tagGetted = value4;
			__binding.TryGetVariableValue<GameObject>("cancelSelect", out var value5);
			cancelSelect = value5;
		}
	}

	private HeroData heroData;

	private int heroNum;

	protected UIB_UIN_ChooseGiftHeroCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ChooseGiftHeroCell();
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
		ClearData();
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

	public void Show(int heroCid, int itemNum)
	{
		heroNum = itemNum;
		heroData = Singleton<HeroModule>.Instance.GetHero(heroCid);
		if (heroData == null)
		{
			LogGame.LogError($"[{heroCid}] hero is null");
			Hide();
			return;
		}
		Show();
		ShowName();
		ShowIcon();
		ShowGettedState();
	}

	private void ClearData()
	{
		heroData = null;
		heroNum = 0;
	}

	private void ShowName()
	{
		ui.textName.text = heroData.cfgData.Name;
	}

	private void ShowIcon()
	{
		SetImageSprite(ui.icon, heroData.cfgSkin.PortraitIcon_fullPath);
	}

	private void ShowGettedState()
	{
		ui.tagGetted.SetActive(heroData.isGeted);
	}

	public void SetSelected(bool isSelected, bool isSingle)
	{
		ShowSelected(isSelected);
		bool isSelected2 = isSelected && !isSingle;
		ShowCancelSelectedBtn(isSelected2);
	}

	private void ShowSelected(bool isSelected)
	{
		ui.select.SetActive(isSelected);
	}

	private void ShowCancelSelectedBtn(bool isSelected)
	{
		ui.cancelSelect.SetActive(isSelected);
	}
}
