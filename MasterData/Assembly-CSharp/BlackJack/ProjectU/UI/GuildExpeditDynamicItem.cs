using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildExpeditDynamicItem : MonoBehaviour
{
	private Image[] m_headImgs;

	private Text m_nameTxt;

	private Image m_headImg1;

	private Image m_headImg2;

	private Image m_headImg3;

	private Text m_fightTxt;

	public int ItemIndex { get; private set; }

	public event Action<GuildExpeditDynamicItem> EventOnScrollCellIndex;

	private void Awake()
	{
		transform.GetComponent<PoolObject>().EventOnScrollCellIndex += OnScrollCellIndex;
		m_fightTxt = transform.Find("Item/Text (2)").GetComponent<Text>();
		m_nameTxt = transform.Find("Item/Text").GetComponent<Text>();
		m_headImg1 = transform.Find("Item/HeadGroup/Image").GetComponent<Image>();
		m_headImg2 = transform.Find("Item/HeadGroup/Image (1)").GetComponent<Image>();
		m_headImg3 = transform.Find("Item/HeadGroup/Image (2)").GetComponent<Image>();
		m_headImgs = new Image[3];
		m_headImgs[0] = m_headImg1;
		m_headImgs[1] = m_headImg2;
		m_headImgs[2] = m_headImg3;
	}

	private void OnScrollCellIndex(int p1)
	{
		ItemIndex = p1;
		if (EventOnScrollCellIndex != null)
		{
			EventOnScrollCellIndex(this);
		}
	}

	public void ShowDynamicInfo(GuildExpeditionFightInfo p1)
	{
		if (p1 != null)
		{
			m_fightTxt.text = p1.Fight.ToString();
			for (int i = 0; i < m_headImgs.Length; i++)
			{
				m_headImgs[i].SetActiveSafely(p1.Characters.Count > i);
				m_headImgs[i].sprite = AssetUtility.GetSprite(GuildUIUtil.GetCircleHeadPath(p1.Characters.get_Item(i)));
			}
			GuildMemberInfo guildMemeberInfoByUserId = GuildUIUtil.GetGuildMemeberInfoByUserId(p1.UserId);
			string arg = ((guildMemeberInfoByUserId != null && guildMemeberInfoByUserId.Summary != null) ? guildMemeberInfoByUserId.Summary.Name : ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildExpeditNotMember));
			m_nameTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildExpeditFightCharacter), arg);
		}
	}
}
