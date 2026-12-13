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
		m_scrollItemCtrl.Init(this, _1: false);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, _1);
	}

	public int GetItemIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}

	public void UpdateInfo(BotGameAidLogInfo _1)
	{
		m_levelText.SetTextSafely(_1.AidUserLevel);
		m_nameText.SetTextSafely(_1.AidUserName);
		LocalUserConfigData data = LocalUserConfig.Instance.Data;
		m_bubbleGo.SetActiveSafely(_1.Id >= data.BotGameAssistLogRecord.lastId);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.BattleSceneId);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (int item in _1.AidCharId)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item);
			stringBuilder.Append(configDataCharacterInfo.Name).Append("、");
		}
		stringBuilder.Remove(stringBuilder.Length - 1, 1);
		string text = string.Format(StringTableId.StringTableId_BotGameAssistLogInfo.GetString(), stringBuilder, configDataBattleSceneInfo.SceneName, configDataBattleSceneInfo.DefaultNpcLevel);
		m_infoText.SetTextSafely(text);
	}
}
