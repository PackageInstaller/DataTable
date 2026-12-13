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

	public void UpdatePickedHeroes(List<PeakArenaHeroData> _1, List<PeakArenaHeroData> _1, bool _1)
	{
		for (int i = 0; i < m_pickedHeroCtrls.Count; i++)
		{
			PeakArenaHeroData peakArenaHeroData = null;
			bool flag = false;
			if (i < _1.Count)
			{
				peakArenaHeroData = _1.get_Item(i);
			}
			else if (_1 && _1.Count > 0 && i - _1.Count < _1.Count)
			{
				peakArenaHeroData = _1.get_Item(i - _1.Count);
				flag = true;
			}
			m_pickedHeroCtrls.get_Item(i).UpdateHeroInfo(peakArenaHeroData, flag);
		}
	}
}
