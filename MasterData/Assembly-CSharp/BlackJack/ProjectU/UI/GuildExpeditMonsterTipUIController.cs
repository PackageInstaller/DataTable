using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildExpeditMonsterTipUIController : MonoBehaviour
{
	public Image m_monsterHeadIcon;

	public Text m_leveText;

	public Text m_battleText;

	public Text m_battleNum;

	public CommonUIStateController m_battleStateCtrl;

	private void Awake()
	{
		m_battleStateCtrl = transform.Find("Detail/Item4").GetComponent<CommonUIStateController>();
		m_monsterHeadIcon = transform.Find("BG/HeroImage").GetComponent<Image>();
		m_leveText = transform.Find("Detail/Item1/TextNum").GetComponent<Text>();
		m_battleText = transform.Find("Detail/Item2/TextNum").GetComponent<Text>();
		m_battleNum = transform.Find("Detail/Item3/TextNum").GetComponent<Text>();
	}

	public void UpdateInfo(IGuild _1)
	{
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = _1?._0024rAC();
		ConfigDataGuildBossGroupInfo configDataGuildBossGroupInfo = ((iLBGuildExpeditionActivityBase == null) ? null : ConfigDataLoader.Instance.GetConfigDataGuildBossGroupInfo(iLBGuildExpeditionActivityBase._0024BAC()));
		ConfigDataGuildExpeditionInfo configDataGuildExpeditionInfo = iLBGuildExpeditionActivityBase?._0024DAC();
		if (configDataGuildBossGroupInfo == null || configDataGuildExpeditionInfo == null)
		{
			gameObject.SetActive(value: false);
			return;
		}
		RepeatedField<int> bossList = configDataGuildBossGroupInfo.BossList;
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < bossList.Count; i++)
		{
			num2 = GetState(bossList.get_Item(i));
			if (num2 >= 0)
			{
				num = bossList.get_Item(i);
				break;
			}
		}
		gameObject.SetActive(num > 0);
		if (num > 0)
		{
			List<GuildExpeditionFightInfo> list = ((_1?._0024rAC())?._0024bAC())?._0024yaC();
			m_battleNum.text = ((list != null) ? list.Count.ToString() : "0");
			ConfigDataGuildExpeditionBossInfo configDataGuildExpeditionBossInfo = ConfigDataLoader.Instance.GetConfigDataGuildExpeditionBossInfo(num);
			m_battleStateCtrl.SetToUIStateExtra(num2 switch
			{
				1 => "Crusading", 
				0 => "Challenge", 
				_ => "Crusaded", 
			});
			m_monsterHeadIcon.sprite = AssetUtility.GetSprite(configDataGuildExpeditionBossInfo.ItemIcon);
			m_leveText.text = configDataGuildExpeditionBossInfo.LevelDesc;
			m_battleText.text = configDataGuildExpeditionBossInfo.Fight.ToString();
		}
	}

	public int GetState(int _1)
	{
		return GuildUIUtilExpedit.GetExpeditBossState(_1) switch
		{
			GuildExpeditBossState.waitFight => 0, 
			GuildExpeditBossState.fighting => 1, 
			GuildExpeditBossState.rewarding => 2, 
			_ => -1, 
		};
	}
}
