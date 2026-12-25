using System;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameAssistLogItemUICtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./NameGroup/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./NameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_infoText;

	[AutoBind("./BubbleButton", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bubbleGo;

	public void Init()
	{
		m_scrollItemCtrl.Init(this, p2: false);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, p1);
	}

	public int GetItemIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}

	public void UpdateInfo(BotGameAidLogInfo p1)
	{
		m_levelText.SetTextSafely(p1.AidUserLevel);
		m_nameText.SetTextSafely(p1.AidUserName);
		LocalUserConfigData data = LocalUserConfig.Instance.Data;
		m_bubbleGo.SetActiveSafely(p1.Id >= data.BotGameAssistLogRecord.lastId);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1.BattleSceneId);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (int item in p1.AidCharId)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item);
			stringBuilder.Append(configDataCharacterInfo.Name).Append("、");
		}
		stringBuilder.Remove(stringBuilder.Length - 1, 1);
		string p2 = string.Format(StringTableId.StringTableId_BotGameAssistLogInfo.GetString(), stringBuilder, configDataBattleSceneInfo.SceneName, configDataBattleSceneInfo.DefaultNpcLevel);
		m_infoText.SetTextSafely(p2);
	}
}
