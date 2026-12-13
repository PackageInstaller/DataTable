using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoChallengeItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./TextGray", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameGrayTxt;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueTxt;

	[AutoBind("./PerfectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_perfect;

	[AutoBind("./ClearImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_clear;

	[AutoBind("./NewImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_new;

	[AutoBind("./IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achieveParent;

	[AutoBind("./LockDays/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockTimeTxt;

	public int LevelId { get; private set; }

	public void UpdateItem(string _1, int _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		LevelId = _1;
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(_1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ((configDataFaBaoChallengeLevelInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataFaBaoChallengeLevelInfo.BattleSceneId));
		if (gamePlayer != null && configDataFaBaoChallengeLevelInfo != null && configDataBattleSceneInfo != null)
		{
			m_valueTxt.text = UIUtility.GetComplexChineseNumber(configDataFaBaoChallengeLevelInfo.LevelNumber);
			Text nameTxt = m_nameTxt;
			string text = (m_nameGrayTxt.text = ConfigDataUtils._0024kGb(configDataBattleSceneInfo.SceneNameStrKey));
			nameTxt.text = text;
			int num = gamePlayer._0024dND(configDataFaBaoChallengeLevelInfo.LevelDifficulty)?.HighestNumber ?? 0;
			bool flag = gamePlayer._0024ERd(configDataFaBaoChallengeLevelInfo.LevelDifficulty, configDataFaBaoChallengeLevelInfo.LevelNumber);
			bool flag2 = FaBaoChallengeUtil.IsPerfect(configDataFaBaoChallengeLevelInfo.BattleSceneId);
			int achieveNum = FaBaoChallengeUtil.GetAchieveNum(configDataFaBaoChallengeLevelInfo.BattleSceneId);
			if (!flag && configDataFaBaoChallengeLevelInfo.LevelNumber == num + 1)
			{
				DateTime dateTime = gamePlayer._0024eTD(FaBaoChallengeUtil.GetCurrActivityId())._0024FCe().AddDays(configDataFaBaoChallengeLevelInfo.UnlockDay);
				m_unlockTimeTxt.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ChasmTimeUnlock), UIUtility.TimeSpanToString3(dateTime - gamePlayer._0024Jpd(), "00:00:00"));
			}
			CommonUIStateController buttonCtrl = m_buttonCtrl;
			string text3;
			if (flag)
			{
				text3 = _1;
			}
			else
			{
				text3 = ((configDataFaBaoChallengeLevelInfo.LevelNumber > num + 1) ? "Gray" : "GrayLockDays");
			}
			buttonCtrl.SetToUIStateExtra(text3);
			m_new.SetActiveSafely(flag && num < configDataFaBaoChallengeLevelInfo.LevelNumber);
			m_perfect.SetActiveSafely((flag && num >= configDataFaBaoChallengeLevelInfo.LevelNumber) & flag2);
			m_clear.SetActiveSafely(flag && num >= configDataFaBaoChallengeLevelInfo.LevelNumber && !flag2);
			for (int i = 0; i < m_achieveParent.transform.childCount; i++)
			{
				m_achieveParent.transform.GetChild(i).GetComponent<CommonUIStateController>().SetToUIStateExtra((achieveNum > i) ? "Normal" : "Gray");
			}
		}
	}
}
