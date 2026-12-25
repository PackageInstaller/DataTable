using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerRoundFightSubLevelGroupUIController : UIControllerBase
{
	private List<JiuRuTowerMoonUIController> m_moonList = new List<JiuRuTowerMoonUIController>();

	private List<JiuRuTowerSubLevelViewUIController> m_subLevelViewList = new List<JiuRuTowerSubLevelViewUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummyRoot;

	public event Action<int> EventOnDescButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init(GameObject p1, List<JiuRuTowerMoonUIController> p2)
	{
		m_subLevelViewList.Clear();
		foreach (GameObject child in m_dummyRoot.GetChildren())
		{
			JiuRuTowerSubLevelViewUIController jiuRuTowerSubLevelViewUIController = child.GetComponentInChildren<JiuRuTowerSubLevelViewUIController>();
			if (jiuRuTowerSubLevelViewUIController == null)
			{
				jiuRuTowerSubLevelViewUIController = UnityEngine.Object.Instantiate(p1, child.transform).GetComponent<JiuRuTowerSubLevelViewUIController>();
			}
			m_subLevelViewList.Add(jiuRuTowerSubLevelViewUIController);
			jiuRuTowerSubLevelViewUIController.Init(OnDescButtonClick);
		}
		m_moonList = p2;
		if (m_moonList.Count != m_subLevelViewList.Count)
		{
			Debug.LogError("JiuRuTowerRoundFightUITask moon count do not match dummy count");
		}
		EventOnDescButtonClick = null;
	}

	private void OnDescButtonClick(int p1)
	{
		if (EventOnDescButtonClick != null)
		{
			EventOnDescButtonClick(p1);
		}
	}

	public void UpdatePanel(List<int> p1, Dictionary<int, bool> p2, bool p3 = false, int p4 = 0, bool p5 = false)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			if (i < m_moonList.Count && i < m_subLevelViewList.Count)
			{
				m_moonList.get_Item(i).UpdateItem(p2.get_Item(p1.get_Item(i)), p2: true, p3 && p1.get_Item(i) == p4);
				m_subLevelViewList.get_Item(i).UpdateItem(p2.get_Item(p1.get_Item(i)), p1.get_Item(i), p3: true, p3, p4, p5);
			}
		}
	}

	public void PlayUnlockAni(int p1, bool p2)
	{
		for (int i = 0; i < m_subLevelViewList.Count; i++)
		{
			if (i < m_moonList.Count && m_subLevelViewList.get_Item(i).SubLevelId == p1)
			{
				m_moonList.get_Item(i).UpdateItem(p1: true, p2: false);
				m_subLevelViewList.get_Item(i).UpdateItem(p1: true, p1, p3: false, p4: false, 0, p2);
			}
		}
	}
}
