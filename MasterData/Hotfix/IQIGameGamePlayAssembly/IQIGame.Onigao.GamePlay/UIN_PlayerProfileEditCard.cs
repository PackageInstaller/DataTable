using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PlayerProfileEditCard : UIBaseNode
{
	protected class UIB_UIN_PlayerProfileEditCard
	{
		public ExImage icon { get; protected set; }

		public GameObject tag_Using { get; protected set; }

		public GameObject tag_Lock { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<GameObject>("tag_Using", out var value2);
			tag_Using = value2;
			__binding.TryGetVariableValue<GameObject>("tag_Lock", out var value3);
			tag_Lock = value3;
		}
	}

	protected UIB_UIN_PlayerProfileEditCard ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PlayerProfileEditCard();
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

	public void Show(int carId)
	{
		CfgPlayerProfileCard cfgPlayerProfileCard = TableCenter.playerProfileCard.Get(carId);
		SetImageSprite(ui.icon, cfgPlayerProfileCard.Image_fullPath);
		bool flag = Singleton<PlayerProfileModule>.Instance.CheckProfileCardThemeIsUnlock(carId);
		ui.tag_Lock.SetActive(!flag);
		ui.tag_Using.SetActive(carId == Singleton<PlayerProfileModule>.Instance.GetCurrentProfileCardTheme());
	}
}
