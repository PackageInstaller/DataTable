using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleFaBaoItemUIController : UIControllerBase
{
	private Action<IFaBaoActor> EventOnClickCallBack;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_button;

	[AutoBind("./TopGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_levelText;

	[AutoBind("./ItemNameGroup/ItemText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_nameText;

	[AutoBind("./ItemNameGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_signImage;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_iconImage;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_skillIconImage;

	[AutoBind("./BottomGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_powerPointValueText;

	[AutoBind("./EquipedGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_equipUIState;

	public IFaBaoActor FaBaoActor { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		SetButtonClickListener("m_button", OnClick);
	}

	public override void Clear()
	{
		base.Clear();
		FaBaoActor = null;
		EventOnClickCallBack = null;
	}

	public void UpdateInfo(IFaBaoActor p1, Action<IFaBaoActor> p2)
	{
		gameObject.SetActiveSafely(p2: true);
		FaBaoActor = p1;
		EventOnClickCallBack = p2;
		ConfigDataFaBaoInfo configDataFaBaoInfo = FaBaoActor._0024Fqd();
		if (configDataFaBaoInfo != null)
		{
			int p3 = FaBaoActor._0024QOC();
			ConfigDataNumberInfo configDataNumberInfo = ConfigDataLoader.Instance.GetConfigDataNumberInfo(p3);
			m_levelText.text = ((configDataNumberInfo != null) ? configDataNumberInfo.Complex : p3.ToString());
			m_nameText.text = ConfigDataUtils._0024Shb(configDataFaBaoInfo.NameStrKey);
			if (configDataFaBaoInfo.ActorSign == ActorSign.ActorSign_None || configDataFaBaoInfo.ActorSign == ActorSign.ActorSign_Unknow)
			{
				m_signImage.enabled = false;
			}
			else
			{
				ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataFaBaoInfo.ActorSign);
				if (configDataActorSignInfo != null)
				{
					m_signImage.enabled = true;
					m_signImage.sprite = AssetUtility.GetSprite(configDataActorSignInfo.SmallRectIconPath);
				}
				else
				{
					m_signImage.enabled = false;
				}
			}
			m_iconImage.sprite = AssetUtility.GetSprite(configDataFaBaoInfo.BattleIcon);
			p1._0024SOC(out var p4, out var p5);
			if (p4 != null)
			{
				m_skillIconImage.sprite = AssetUtility.GetSprite(p4.Icon);
			}
			if (p5 != null)
			{
				m_powerPointValueText.text = p5.SkillEnergyCost.ToString();
			}
		}
		UpdateSelectState(p1: false);
		UpdateEquipState(BattleFaBaoHelper.GetFaBaoEquipSlotId(FaBaoActor));
	}

	public void Hide()
	{
		FaBaoActor = null;
		EventOnClickCallBack = null;
		gameObject.SetActiveSafely(p2: false);
	}

	public void UpdateSelectState(bool p1)
	{
		if (FaBaoActor != null)
		{
			m_mainUIState.SetToUIStateExtra(p1 ? "Selected" : "Unselected", p2: true, p3: false);
		}
	}

	private void UpdateEquipState(int p1)
	{
		switch (p1)
		{
		case 1:
			m_equipUIState.SetToUIStateExtra("First");
			break;
		case 2:
			m_equipUIState.SetToUIStateExtra("Second");
			break;
		case 3:
			m_equipUIState.SetToUIStateExtra("Third");
			break;
		default:
			m_equipUIState.SetActiveSafely(p2: false);
			break;
		}
	}

	private void OnClick(UIControllerBase p1)
	{
		if (EventOnClickCallBack != null)
		{
			EventOnClickCallBack(FaBaoActor);
			UpdateSelectState(p1: true);
		}
	}
}
