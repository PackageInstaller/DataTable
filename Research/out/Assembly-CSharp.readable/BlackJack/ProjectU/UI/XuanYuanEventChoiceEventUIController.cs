using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.Comp.Base.ClimbTower;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanEventChoiceEventUIController : UIControllerBase
{
	private List<ButtonEx> m_btns = new List<ButtonEx>();

	private ConfigDataClimbTowerChooseEventInfo m_chooseConfig;

	private int m_lastActorId;

	private int m_towerId;

	private string m_closeState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./SpineChar0", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./EnergyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_energyCtrl;

	[AutoBind("./EnergyGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currency15Value;

	[AutoBind("./EnergyGroup/EnergyText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currency15Consume;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./Detail/ButtonGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button1;

	[AutoBind("./Detail/ButtonGroup/Button1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button2;

	[AutoBind("./Detail/ButtonGroup/Button2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button3;

	[AutoBind("./Detail/ScrollView/Viewport/Content/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_iconGroup;

	[AutoBind("./Detail/ScrollView/Viewport/Content/IconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconDummy;

	[AutoBind("./Detail/ScrollView/Viewport/Content/DetailText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descTxt;

	[AutoBind("./Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_descScroll;

	public event Action<int> EventOnSelectBranch;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroWrap.Init(null);
		m_btns.Add(m_button1);
		m_btns.Add(m_button2);
		m_btns.Add(m_button3);
		m_button1.OnClick.AddListener(OnBtn1Click);
		m_button2.OnClick.AddListener(OnBtn2Click);
		m_button3.OnClick.AddListener(OnBtn3Click);
	}

	public void UpdateEvent(int p1, int p2)
	{
		m_towerId = p1;
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024GpD(p1) : null);
		m_chooseConfig = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(p2)?.ChooseConfig;
		string p3 = ((m_chooseConfig != null && m_chooseConfig.ChooseSpine > 0) ? "ShowWithSpine" : "Show");
		m_closeState = ((m_chooseConfig != null && m_chooseConfig.ChooseSpine > 0) ? "CloseWithSpine" : "Close");
		m_stateCtrl.SetToUIStateExtra(p3);
		if (m_chooseConfig == null || climbTowerGame == null)
		{
			return;
		}
		m_descScroll.verticalNormalizedPosition = 1f;
		if (m_chooseConfig.ChooseSpine > 0)
		{
			m_heroWrap.SetActor(m_chooseConfig.ChooseSpine, EFlatActorRootType.XuanYuanSword, EFlatActorResourceType.Picture);
			m_heroWrap.SetNormalColor();
		}
		m_iconGroup.SetActiveSafely(!string.IsNullOrEmpty(m_chooseConfig.Icon));
		string text = ConfigDataUtils._0024Shb(m_chooseConfig.DescriptionStrKey);
		if (!string.IsNullOrEmpty(text) && text.Contains("\\n"))
		{
			text = text.Replace("\\n", "\n");
		}
		m_descTxt.text = text;
		m_titleTxt.text = ConfigDataUtils._0024Shb(m_chooseConfig.TitleStrKey);
		if (!string.IsNullOrEmpty(m_chooseConfig.Icon))
		{
			m_iconDummy.sprite = AssetUtility.GetSprite(m_chooseConfig.Icon);
		}
		bool flag = false;
		int count = m_chooseConfig.ChooseEffectList.Count;
		string pattern = "（(.+)）";
		for (int i = 0; i < m_btns.Count; i++)
		{
			m_btns.get_Item(i).SetActiveSafely(i < count);
			if (i >= count)
			{
				continue;
			}
			int p4 = m_chooseConfig.ChooseEffectList.get_Item(i);
			ConfigDataClimbTowerChooseEffectInfo configDataClimbTowerChooseEffectInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerChooseEffectInfo(p4);
			string input = p4.ToString();
			flag = (byte)((flag ? 1u : 0u) | (uint)((configDataClimbTowerChooseEffectInfo != null && configDataClimbTowerChooseEffectInfo.Type == ClimbTowerChooseEffectType.ClimbTowerChooseEffectType_DelCurrency && configDataClimbTowerChooseEffectInfo.P1 == 15) ? 1 : 0)) != 0;
			switch (i)
			{
			case 0:
				input = ConfigDataUtils._0024Shb(m_chooseConfig.ChooseString1StrKey);
				break;
			case 1:
				input = ConfigDataUtils._0024Shb(m_chooseConfig.ChooseString2StrKey);
				break;
			case 2:
				input = ConfigDataUtils._0024Shb(m_chooseConfig.ChooseString3StrKey);
				break;
			}
			string text2 = Regex.Replace(input, pattern, "（<color=#BD2B2CFF>$1</color>）");
			m_btns.get_Item(i).transform.Find("Text").GetComponent<Text>().text = text2;
			m_btns.get_Item(i).transform.Find("TextGray").GetComponent<Text>().text = text2;
			bool flag2 = true;
			if (configDataClimbTowerChooseEffectInfo != null)
			{
				if (configDataClimbTowerChooseEffectInfo.PreEventId != 0)
				{
					flag2 = climbTowerGame.IsEventCompleted(configDataClimbTowerChooseEffectInfo.PreEventId);
				}
				switch (configDataClimbTowerChooseEffectInfo.Type)
				{
				case ClimbTowerChooseEffectType.ClimbTowerChooseEffectType_DelCurrency:
					flag2 = climbTowerGame.GetGameCurrencyCount((CurrencyType)configDataClimbTowerChooseEffectInfo.P1) >= configDataClimbTowerChooseEffectInfo.P2;
					break;
				case ClimbTowerChooseEffectType.ClimbTowerChooseEffectType_ReviveCharacter:
					flag2 = XuanYuanSwordTowerEvents.CanReviveChar(p1);
					break;
				}
			}
			m_btns.get_Item(i).enabled = flag2;
			m_btns.get_Item(i).interactable = flag2;
			m_btns.get_Item(i).GetComponent<CommonUIStateController>().SetToUIStateExtra(flag2 ? "Normal" : "Gray");
		}
		m_energyCtrl.SetActiveSafely(flag);
		m_currency15Value.text = climbTowerGame.GetGameCurrencyCount(CurrencyType.CurrencyType_ClimbTowerCoin2).ToString();
	}

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, m_closeState, p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	private void OnBtn1Click()
	{
		if (m_chooseConfig != null && m_chooseConfig.ChooseEffectList.Count >= 1)
		{
			OnBranchBtnClick(0, m_chooseConfig.ChooseEffectList.get_Item(0));
		}
	}

	private void OnBtn2Click()
	{
		if (m_chooseConfig != null && m_chooseConfig.ChooseEffectList.Count >= 2)
		{
			OnBranchBtnClick(1, m_chooseConfig.ChooseEffectList.get_Item(1));
		}
	}

	private void OnBtn3Click()
	{
		if (m_chooseConfig != null && m_chooseConfig.ChooseEffectList.Count >= 3)
		{
			OnBranchBtnClick(2, m_chooseConfig.ChooseEffectList.get_Item(2));
		}
	}

	private void OnBranchBtnClick(int p1, int p2)
	{
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024GpD(m_towerId) : null);
		ConfigDataClimbTowerChooseEffectInfo configDataClimbTowerChooseEffectInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerChooseEffectInfo(p2);
		bool flag = ((configDataClimbTowerChooseEffectInfo != null && configDataClimbTowerChooseEffectInfo.Type == ClimbTowerChooseEffectType.ClimbTowerChooseEffectType_DelCurrency && configDataClimbTowerChooseEffectInfo.P1 == 15) ? true : false);
		m_currency15Consume.text = (flag ? ("-" + configDataClimbTowerChooseEffectInfo.P2) : string.Empty);
		bool flag2 = flag && climbTowerGame.GetGameCurrencyCount(CurrencyType.CurrencyType_ClimbTowerCoin2) >= configDataClimbTowerChooseEffectInfo.P2;
		if (flag & flag2)
		{
			m_currency15Value.text = (climbTowerGame.GetGameCurrencyCount(CurrencyType.CurrencyType_ClimbTowerCoin2) - configDataClimbTowerChooseEffectInfo.P2).ToString();
			m_energyCtrl.SetToUIStateExtra("MinusOne");
		}
		if (EventOnSelectBranch != null)
		{
			EventOnSelectBranch(p1);
		}
	}
}
