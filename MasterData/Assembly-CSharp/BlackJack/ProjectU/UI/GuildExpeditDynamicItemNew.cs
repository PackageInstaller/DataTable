using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildExpeditDynamicItemNew : MonoBehaviour
{
	public Text m_nameTxt;

	public Text m_fightTxt;

	public GameObject m_heroParent;

	public GuildExpeditFightCharacterItem m_hero;

	public int ItemIndex { get; private set; }

	public event Action<GuildExpeditDynamicItemNew> EventOnScrollCellIndex;

	private void Awake()
	{
		transform.GetComponent<PoolObject>().EventOnScrollCellIndex += OnScrollCellIndex;
		m_fightTxt = transform.Find("PowerTitleText").GetComponent<Text>();
		m_nameTxt = transform.Find("NameText").GetComponent<Text>();
		m_heroParent = transform.Find("HeroGroup").gameObject;
		m_hero = m_heroParent.transform.GetChild(0).gameObject.AddComponent<GuildExpeditFightCharacterItem>();
	}

	private void OnScrollCellIndex(int _1)
	{
		ItemIndex = _1;
		if (EventOnScrollCellIndex != null)
		{
			EventOnScrollCellIndex(this);
		}
	}

	public void ShowDynamicInfo(GuildExpeditionFightInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		m_fightTxt.text = _1.Fight.ToString();
		UIUtility.SetGameObjectChildrenActive(m_heroParent, _1.Characters.Count);
		for (int i = 0; i < _1.Characters.Count; i++)
		{
			if (m_heroParent.transform.childCount > i)
			{
				m_heroParent.transform.GetChild(i).GetComponent<GuildExpeditFightCharacterItem>().ShowCharacterHeadImage(_1.UserId, _1.Characters.get_Item(i));
				continue;
			}
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_hero.gameObject);
			gameObject.transform.SetParent(m_heroParent.transform, worldPositionStays: false);
			gameObject.GetComponent<GuildExpeditFightCharacterItem>().ShowCharacterHeadImage(_1.UserId, _1.Characters.get_Item(i));
		}
		GuildMemberInfo guildMemeberInfoByUserId = GuildUIUtil.GetGuildMemeberInfoByUserId(_1.UserId);
		string text = ((guildMemeberInfoByUserId != null && guildMemeberInfoByUserId.Summary != null) ? guildMemeberInfoByUserId.Summary.Name : ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildExpeditNotMember));
		m_nameTxt.text = text;
	}
}
