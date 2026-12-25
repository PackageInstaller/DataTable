using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardGetPathItemUIController : UIControllerBase
{
	private GetPathData m_getPathData;

	public Action<GetPathData> EventOnGetPathButtonGoClick;

	[AutoBind("./GoButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_checkButton;

	[AutoBind("./GoButton", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./HeadDummy", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_iconImageStateCtrl;

	[AutoBind("./HeadDummy/HeadImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_iconImage;

	[AutoBind("./HeadDummy/HeadDarkImage", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_iconImageDark;

	public void Init()
	{
		EventOnGetPathButtonGoClick = null;
		if (m_checkButton != null)
		{
			m_checkButton.OnClick.RemoveListener(OnGoButtonClick);
			m_checkButton.OnClick.AddListener(OnGoButtonClick);
		}
	}

	public void UpdateItem(GetPathData p1)
	{
		m_getPathData = p1;
		m_descText.text = ItemApproachExtension.GetApproachName(p1);
		if (p1.PathType == GetPathType.GetPathType_SouShenBattle && m_iconImage != null && m_iconImageStateCtrl != null && m_iconImageDark != null)
		{
			SouShenFengYaoLuInfo souShenFengYaoLuInfo = GameStaticVar.gamePlayer._0024oFe(p1.ID);
			ConfigDataSouShenMonsterRefinerNPCInfo configDataSouShenMonsterRefinerNPCInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerNPCInfo(souShenFengYaoLuInfo.FengYaoLuConf.GuildHallMonsterRefinerId);
			ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(configDataSouShenMonsterRefinerNPCInfo.MonsterRefiner);
			int p2 = ((configDataSouShenMonsterRefinerInfo.CharacterId > 0) ? configDataSouShenMonsterRefinerInfo.CharacterId : configDataSouShenMonsterRefinerInfo.NPCCharId);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
			if (souShenFengYaoLuInfo.UnlockName)
			{
				m_descText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SouShenCardBattleGetTip), configDataCharacterInfo.Name);
			}
			else
			{
				m_descText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SouShenCardBattleGetTip), "???");
			}
			string characterHeadIconPath = configDataCharacterInfo.GetCharacterHeadIconPath();
			m_iconImage.sprite = AssetUtility.GetSprite(characterHeadIconPath);
			m_iconImageDark.sprite = AssetUtility.GetSprite(characterHeadIconPath);
			m_iconImageStateCtrl.SetToUIStateExtra(souShenFengYaoLuInfo.UnlockHeadImg ? "Normal" : "Grey");
		}
		bool flag = true;
		string p3 = "Go";
		switch (p1.PathType)
		{
		case GetPathType.GetPathType_CardByHero:
			flag = SelectCardUITask.GetCardPoolIdByCharacterId(p1.ID) > 0;
			break;
		case GetPathType.GetPathType_SouShenBattle:
		{
			SouShenFengYaoLuInfo souShenFengYaoLuInfo2 = GameStaticVar.gamePlayer._0024oFe(p1.ID);
			if (souShenFengYaoLuInfo2 == null || !souShenFengYaoLuInfo2.UnlockAll)
			{
				p3 = "NotTurned";
			}
			break;
		}
		case GetPathType.GetPathType_SouShenMission:
			if ((ConfigDataLoader.Instance.GetConfigDataMissionInfo(p1.P1) != null && GameStaticVar.gamePlayer._0024tyD(p1.P1)) || GameStaticVar.gamePlayer._0024RFe((SouShenAchieveType)p1.ID))
			{
				p3 = "Acquired";
			}
			break;
		case GetPathType.GetPathType_TextOnly:
			flag = false;
			break;
		}
		if (flag && m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra(p3);
		}
		m_checkButton.SetActiveSafely(flag);
	}

	public void UpdateItem(int p1)
	{
		if (m_iconImage != null && m_iconImageStateCtrl != null && m_iconImageDark != null)
		{
			SouShenFengYaoLuInfo souShenFengYaoLuInfo = GameStaticVar.gamePlayer._0024oFe(p1);
			ConfigDataSouShenMonsterRefinerNPCInfo configDataSouShenMonsterRefinerNPCInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerNPCInfo(souShenFengYaoLuInfo.FengYaoLuConf.GuildHallMonsterRefinerId);
			ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(configDataSouShenMonsterRefinerNPCInfo.MonsterRefiner);
			int p2 = ((configDataSouShenMonsterRefinerInfo.CharacterId > 0) ? configDataSouShenMonsterRefinerInfo.CharacterId : configDataSouShenMonsterRefinerInfo.NPCCharId);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
			if (souShenFengYaoLuInfo.UnlockName)
			{
				m_descText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SouShenCardBattleGetTip), configDataCharacterInfo.Name);
			}
			else
			{
				m_descText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SouShenCardBattleGetTip), "???");
			}
			string characterHeadIconPath = configDataCharacterInfo.GetCharacterHeadIconPath();
			m_iconImage.sprite = AssetUtility.GetSprite(characterHeadIconPath);
			m_iconImageDark.sprite = AssetUtility.GetSprite(characterHeadIconPath);
			m_iconImageStateCtrl.SetToUIStateExtra(souShenFengYaoLuInfo.UnlockHeadImg ? "Normal" : "Grey");
		}
		m_checkButton.SetActiveSafely(p2: false);
	}

	private void OnGoButtonClick()
	{
		if (EventOnGetPathButtonGoClick != null)
		{
			EventOnGetPathButtonGoClick(m_getPathData);
		}
	}
}
