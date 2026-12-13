using System;
using System.Text.RegularExpressions;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HotSpringLevelUIItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[AutoBind("./Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelNameText;

	[AutoBind("./TargetScoreGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./LockGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lockGroup;

	[AutoBind("./LockGroup/RemindTextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockLevelText1;

	[AutoBind("./LockGroup/RemindTextGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockLevelText2;

	[AutoBind("./LockGroup/RemindTextGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockLevelNameText;

	[AutoBind("./TongGuan", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_passIcon;

	public void UpdateView(ConfigDataHotSpringLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		m_levelNameText.text = ConfigDataUtils._0024MGb(_1.NameStrKey);
		m_passIcon.SetActiveSafely(_1: false);
		m_mainUIStateController.SetToUIStateExtra("Grey");
		_ = _1.ID;
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		int passSocre = _1.PassSocre;
		if (passSocre != 0)
		{
			m_scoreText.text = passSocre.ToString();
			if (gamePlayer._0024DXd(_1.ID) >= passSocre)
			{
				m_mainUIStateController.SetToUIStateExtra("Normal");
				m_passIcon.SetActiveSafely(_1: true);
				return;
			}
			ILBSpringFestivalOperationalBase festivalInfo = FestivalUtility.GetFestivalInfo();
			if (festivalInfo != null && festivalInfo._0024sje() < _1.SpringFestivalLevel)
			{
				_ = _1.SpringFestivalLevel;
				string text = ConfigDataUtils._0024MGb(_1.UnlockConditionDescStrKey);
				Match match = Regex.Match(text, "\\d+");
				string[] separator = new string[1] { match.Value };
				string[] array = text.Split(separator, StringSplitOptions.None);
				m_unlockLevelText1.text = array[0];
				m_unlockLevelText2.text = array[1];
				m_unlockLevelNameText.text = match.Value;
			}
			else
			{
				m_mainUIStateController.SetToUIStateExtra("Normal");
				m_scoreText.text = passSocre.ToString();
			}
		}
		else
		{
			ILBSpringFestivalOperationalBase festivalInfo2 = FestivalUtility.GetFestivalInfo();
			if (festivalInfo2 != null && festivalInfo2._0024sje() < _1.SpringFestivalLevel)
			{
				_ = _1.SpringFestivalLevel;
				string text2 = ConfigDataUtils._0024MGb(_1.UnlockConditionDescStrKey);
				Match match2 = Regex.Match(text2, "\\d+");
				string[] separator2 = new string[1] { match2.Value };
				string[] array2 = text2.Split(separator2, StringSplitOptions.None);
				m_unlockLevelText1.text = array2[0];
				m_unlockLevelText2.text = array2[1];
				m_unlockLevelNameText.text = match2.Value;
			}
			else
			{
				m_mainUIStateController.SetToUIStateExtra("Normal");
				m_scoreText.text = gamePlayer._0024DXd(_1.ID).ToString();
			}
		}
	}
}
