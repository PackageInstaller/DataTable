using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardGroupCostPreviewController : UIControllerBase
{
	public Transform m_cardBarParent;

	public Transform m_costBarParent;

	private List<int> m_tmpLst = new List<int>(10);

	public void Init(Transform _1, Transform _1)
	{
		m_cardBarParent = _1;
		m_costBarParent = _1;
		for (int i = 0; i < m_cardBarParent.childCount; i++)
		{
			m_cardBarParent.GetChild(i).Find("Slider").GetComponent<Slider>()
				.interactable = false;
		}
		for (int j = 0; j < m_costBarParent.childCount; j++)
		{
			m_costBarParent.GetChild(j).Find("Slider").GetComponent<Slider>()
				.interactable = false;
		}
	}

	public void UpdateView(SouShenCardGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		m_tmpLst.Clear();
		m_tmpLst.Add(_1.CharacterCards.Count);
		int num = 0;
		foreach (KeyValuePair<int, int> monsterCardId in _1.MonsterCardIds)
		{
			num += monsterCardId.Value;
		}
		m_tmpLst.Add(num);
		num = 0;
		foreach (KeyValuePair<int, int> spellCardId in _1.SpellCardIds)
		{
			num += spellCardId.Value;
		}
		m_tmpLst.Add(num);
		float num2 = m_tmpLst.Max();
		for (int i = 0; i < m_cardBarParent.childCount; i++)
		{
			m_cardBarParent.GetChild(i).Find("ValueText").GetComponent<Text>()
				.text = m_tmpLst.get_Item(i).ToString();
			m_cardBarParent.GetChild(i).Find("Slider").GetComponent<Slider>()
				.value = ((num2 < float.Epsilon) ? 0f : ((float)m_tmpLst.get_Item(i) / num2));
		}
		m_tmpLst.Clear();
		int childCount = m_costBarParent.childCount;
		int num3 = 0;
		for (int j = 0; j <= childCount; j++)
		{
			m_tmpLst.Add(0);
		}
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in _1.CharacterCards)
		{
			num3 = SouShenCardGroupEditUtil.GetCardCost(characterCard.Key, ENSouShenCardGroupCardType.Character, _1);
			num3 = Mathf.Clamp(num3, 1, childCount);
			m_tmpLst.get_Item(num3)++;
		}
		foreach (KeyValuePair<int, int> monsterCardId2 in _1.MonsterCardIds)
		{
			num3 = SouShenCardGroupEditUtil.GetCardCost(monsterCardId2.Key, ENSouShenCardGroupCardType.Monster, _1);
			num3 = Mathf.Clamp(num3, 1, childCount);
			m_tmpLst.get_Item(num3) += monsterCardId2.Value;
		}
		foreach (KeyValuePair<int, int> spellCardId2 in _1.SpellCardIds)
		{
			num3 = SouShenCardGroupEditUtil.GetCardCost(spellCardId2.Key, ENSouShenCardGroupCardType.Spell, _1);
			num3 = Mathf.Clamp(num3, 1, childCount);
			m_tmpLst.get_Item(num3) += spellCardId2.Value;
		}
		num2 = m_tmpLst.Max();
		for (int k = 0; k < m_costBarParent.childCount; k++)
		{
			m_costBarParent.GetChild(k).Find("ValueText").GetComponent<Text>()
				.text = m_tmpLst.get_Item(k + 1).ToString();
			m_costBarParent.GetChild(k).Find("Slider").GetComponent<Slider>()
				.value = ((num2 < float.Epsilon) ? 0f : ((float)m_tmpLst.get_Item(k + 1) / num2));
		}
	}

	public void UpdateView(Dictionary<int, int> _1, Dictionary<int, int> _1)
	{
		m_tmpLst.Clear();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (KeyValuePair<int, int> item in _1)
		{
			if (ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(item.Key) != null)
			{
				num += item.Value;
			}
			else if (ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(item.Key) != null)
			{
				num2 += item.Value;
			}
			else if (ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(item.Key) != null)
			{
				num3 += item.Value;
			}
		}
		m_tmpLst.Add(num);
		m_tmpLst.Add(num2);
		m_tmpLst.Add(num3);
		float num4 = m_tmpLst.Max();
		for (int i = 0; i < m_cardBarParent.childCount; i++)
		{
			m_cardBarParent.GetChild(i).Find("ValueText").GetComponent<Text>()
				.text = m_tmpLst.get_Item(i).ToString();
			m_cardBarParent.GetChild(i).Find("Slider").GetComponent<Slider>()
				.value = ((num4 < float.Epsilon) ? 0f : ((float)m_tmpLst.get_Item(i) / num4));
		}
		m_tmpLst.Clear();
		for (int j = 0; j <= ConfigDataSouShenCardGameRuleInfo.Instance.MaxCost; j++)
		{
			m_tmpLst.Add(0);
		}
		int childCount = m_costBarParent.childCount;
		foreach (KeyValuePair<int, int> item2 in _1)
		{
			int index = Mathf.Clamp(_1.get_Item(item2.Key), 1, childCount);
			m_tmpLst.get_Item(index) += _1.get_Item(item2.Key);
		}
		num4 = m_tmpLst.Max();
		for (int k = 0; k < m_costBarParent.childCount; k++)
		{
			m_costBarParent.GetChild(k).Find("ValueText").GetComponent<Text>()
				.text = m_tmpLst.get_Item(k + 1).ToString();
			m_costBarParent.GetChild(k).Find("Slider").GetComponent<Slider>()
				.value = ((num4 < float.Epsilon) ? 0f : ((float)m_tmpLst.get_Item(k + 1) / num4));
		}
	}
}
