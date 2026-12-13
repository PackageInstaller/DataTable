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

	public void Init(GameObject _1, List<JiuRuTowerMoonUIController> _1)
	{
		m_subLevelViewList.Clear();
		foreach (GameObject child in m_dummyRoot.GetChildren())
		{
			JiuRuTowerSubLevelViewUIController jiuRuTowerSubLevelViewUIController = child.GetComponentInChildren<JiuRuTowerSubLevelViewUIController>();
			if (jiuRuTowerSubLevelViewUIController == null)
			{
				jiuRuTowerSubLevelViewUIController = UnityEngine.Object.Instantiate(_1, child.transform).GetComponent<JiuRuTowerSubLevelViewUIController>();
			}
			m_subLevelViewList.Add(jiuRuTowerSubLevelViewUIController);
			jiuRuTowerSubLevelViewUIController.Init(OnDescButtonClick);
		}
		m_moonList = _1;
		if (m_moonList.Count != m_subLevelViewList.Count)
		{
			Debug.LogError("JiuRuTowerRoundFightUITask moon count do not match dummy count");
		}
		EventOnDescButtonClick = null;
	}

	private void OnDescButtonClick(int _1)
	{
		if (EventOnDescButtonClick != null)
		{
			EventOnDescButtonClick(_1);
		}
	}

	public void UpdatePanel(List<int> _1, Dictionary<int, bool> _1, bool _1 = false, int _1 = 0, bool _1 = false)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			if (i < m_moonList.Count && i < m_subLevelViewList.Count)
			{
				m_moonList.get_Item(i).UpdateItem(_1.get_Item(_1.get_Item(i)), _1: true, _1 && _1.get_Item(i) == _1);
				m_subLevelViewList.get_Item(i).UpdateItem(_1.get_Item(_1.get_Item(i)), _1.get_Item(i), _1: true, _1, _1, _1);
			}
		}
	}

	public void PlayUnlockAni(int _1, bool _1)
	{
		for (int i = 0; i < m_subLevelViewList.Count; i++)
		{
			if (i < m_moonList.Count && m_subLevelViewList.get_Item(i).SubLevelId == _1)
			{
				m_moonList.get_Item(i).UpdateItem(true, false);
				m_subLevelViewList.get_Item(i).UpdateItem(_1: true, _1, _1: false, _1: false, 0, _1);
			}
		}
	}
}
