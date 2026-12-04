using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIChooseGift : UIBaseWindow
{
	protected class UIB_UIChooseGift
	{
		public GameObject heroPanel { get; protected set; }

		public GameObject equipPanel { get; protected set; }

		public GameObject itemPanel { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("heroPanel", out var value);
			heroPanel = value;
			__binding.TryGetVariableValue<GameObject>("equipPanel", out var value2);
			equipPanel = value2;
			__binding.TryGetVariableValue<GameObject>("itemPanel", out var value3);
			itemPanel = value3;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIChooseGift",
		layer = EUILayer.Normal
	};

	private UIN_ChooseGiftItemPanel itemPanel;

	private UIN_ChooseGiftEquipPanel equipPanel;

	private UIN_ChooseGiftHeroPanel heroPanel;

	private ItemData itemData;

	private CfgSystemEffect cfgItemEffect;

	public override IUICreateConfig createConfig => _createConfig;

	private UD_ChooseGift uD_ChooseGift => _data as UD_ChooseGift;

	protected UIB_UIChooseGift ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIChooseGift();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		itemPanel = InitChildNode<UIN_ChooseGiftItemPanel>(ui.itemPanel);
		equipPanel = InitChildNode<UIN_ChooseGiftEquipPanel>(ui.equipPanel);
		heroPanel = InitChildNode<UIN_ChooseGiftHeroPanel>(ui.heroPanel);
	}

	protected override void OnShow(UIBaseData data)
	{
		SetData(data);
		ShowView();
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

	private void SetData(object data)
	{
		itemData = uD_ChooseGift.itemData;
		cfgItemEffect = TableCenter.systemEffect.Get(itemData.cfgData.ItemEffectID);
	}

	private void ShowView()
	{
		switch ((EffectType)cfgItemEffect.Type)
		{
		case EffectType.GitChooseItem:
			ShowChooseItem();
			break;
		case EffectType.GitChooseEquip:
			ShowChooseEquip();
			break;
		case EffectType.GitChooseHero:
			ShowChooseHero();
			break;
		}
	}

	private void ShowChooseItem()
	{
		itemPanel.Show(itemData);
	}

	private void ShowChooseEquip()
	{
		equipPanel.Show(itemData);
	}

	private void ShowChooseHero()
	{
		heroPanel.Show(itemData);
	}
}
