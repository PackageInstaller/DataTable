using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildExpeditUnderTeam : MonoBehaviour
{
	private CommonUIStateController m_stateCtrl;

	public Text m_myFightValue;

	public Button m_battleBtn;

	public GameObject m_heroGroupParent;

	public GuildExpeditFightCharacterItem[] m_heroItems = new GuildExpeditFightCharacterItem[3];

	public event Action EventOnBattleBtnClick;

	private void Awake()
	{
		m_stateCtrl = GetComponent<CommonUIStateController>();
		m_battleBtn = transform.Find("BattleButton").GetComponent<Button>();
		m_heroGroupParent = transform.Find("HeroGroup").gameObject;
		m_battleBtn.onClick.AddListener(OnBattleBtnClick);
		m_heroItems[0] = transform.Find("HeroGroup/TeamHeroItem1").gameObject.AddComponent<GuildExpeditFightCharacterItem>();
		m_heroItems[1] = transform.Find("HeroGroup/TeamHeroItem2").gameObject.AddComponent<GuildExpeditFightCharacterItem>();
		m_heroItems[2] = transform.Find("HeroGroup/TeamHeroItem3").gameObject.AddComponent<GuildExpeditFightCharacterItem>();
		m_myFightValue = transform.Find("TeamValuePowerText").GetComponent<Text>();
	}

	public void UpdateBossCrusadeInfo(ConfigDataGuildExpeditionBossInfo p1, ILBExpeditionBossBase p2, GuildExpeditBossState p3)
	{
		ProjectUPlayerContext ctx = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 != null && p2 != null && ctx != null && ctx.GamePlayer != null)
		{
			bool flag = p2?._0024SbC(ctx.GamePlayer._0024qkD()) ?? false;
			m_stateCtrl.SetToUIStateExtra(flag ? "GoToBattle" : "Empty");
			GuildExpeditionFightInfo guildExpeditionFightInfo = p2._0024tbC().Find((GuildExpeditionFightInfo guildExpeditionFightInfo2) => guildExpeditionFightInfo2.UserId == ctx.GamePlayer._0024qkD());
			m_myFightValue.text = ((guildExpeditionFightInfo != null) ? guildExpeditionFightInfo.Fight.ToString() : 0.ToString());
			for (int num = 0; num < m_heroItems.Length; num++)
			{
				m_heroItems[num].ShowCharacterHeadImage(ctx.GamePlayer._0024qkD(), (flag && guildExpeditionFightInfo != null && guildExpeditionFightInfo.Characters.Count > num) ? guildExpeditionFightInfo.Characters.get_Item(num) : 0);
			}
		}
	}

	private void OnBattleBtnClick()
	{
		if (EventOnBattleBtnClick != null)
		{
			EventOnBattleBtnClick();
		}
	}
}
