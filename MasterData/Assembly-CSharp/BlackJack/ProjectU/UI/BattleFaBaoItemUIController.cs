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

	public void UpdateInfo(IFaBaoActor _1, Action<IFaBaoActor> _1)
	{
		gameObject.SetActiveSafely(_1: true);
		FaBaoActor = _1;
		EventOnClickCallBack = _1;
		ConfigDataFaBaoInfo configDataFaBaoInfo = FaBaoActor._0024Dpd();
		if (configDataFaBaoInfo != null)
		{
			int num = FaBaoActor._0024sNC();
			ConfigDataNumberInfo configDataNumberInfo = ConfigDataLoader.Instance.GetConfigDataNumberInfo(num);
			m_levelText.text = ((configDataNumberInfo != null) ? configDataNumberInfo.Complex : num.ToString());
			m_nameText.text = ConfigDataUtils._0024MGb(configDataFaBaoInfo.NameStrKey);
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
			_1._0024uNC(out var _2, out var _3);
			if (_2 != null)
			{
				m_skillIconImage.sprite = AssetUtility.GetSprite(_2.Icon);
			}
			if (_3 != null)
			{
				m_powerPointValueText.text = _3.SkillEnergyCost.ToString();
			}
		}
		UpdateSelectState(_1: false);
		UpdateEquipState(BattleFaBaoHelper.GetFaBaoEquipSlotId(FaBaoActor));
	}

	public void Hide()
	{
		FaBaoActor = null;
		EventOnClickCallBack = null;
		gameObject.SetActiveSafely(_1: false);
	}

	public void UpdateSelectState(bool _1)
	{
		if (FaBaoActor != null)
		{
			m_mainUIState.SetToUIStateExtra(_1 ? "Selected" : "Unselected", true, false);
		}
	}

	private void UpdateEquipState(int _1)
	{
		switch (_1)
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
			m_equipUIState.SetActiveSafely(_1: false);
			break;
		}
	}

	private void OnClick(UIControllerBase _1)
	{
		if (EventOnClickCallBack != null)
		{
			EventOnClickCallBack(FaBaoActor);
			UpdateSelectState(_1: true);
		}
	}
}
