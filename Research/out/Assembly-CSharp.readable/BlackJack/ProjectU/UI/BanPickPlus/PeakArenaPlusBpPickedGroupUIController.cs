using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class PeakArenaPlusBpPickedGroupUIController : UIControllerBase
{
	private List<PeakArenaPlusBpPickedHeroUIController> m_pickedHeroCtrls = new List<PeakArenaPlusBpPickedHeroUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pickedHeroCtrls.Clear();
		for (int i = 0; i < m_heroRoot.transform.childCount; i++)
		{
			PeakArenaPlusBpPickedHeroUIController item = m_heroRoot.transform.GetChild(i).gameObject.AddPrefabController<PeakArenaPlusBpPickedHeroUIController>();
			m_pickedHeroCtrls.Add(item);
		}
	}

	public void UpdatePickedHeroes(List<PeakArenaHeroData> p1, List<PeakArenaHeroData> p2, bool p3)
	{
		for (int i = 0; i < m_pickedHeroCtrls.Count; i++)
		{
			PeakArenaHeroData p4 = null;
			bool p5 = false;
			if (i < p1.Count)
			{
				p4 = p1.get_Item(i);
			}
			else if (p3 && p2.Count > 0 && i - p1.Count < p2.Count)
			{
				p4 = p2.get_Item(i - p1.Count);
				p5 = true;
			}
			m_pickedHeroCtrls.get_Item(i).UpdateHeroInfo(p4, p5);
		}
	}
}
