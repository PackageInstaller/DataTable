using System;
using System.Reflection;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaResultTest : MonoBehaviour
{
	private BattleResultPeakArenaRewardUIController m_mainCtrl;

	private string[] m_paramNames = new string[12]
	{
		"preGrade", "preStar", "preScore", "preExp", "curGrade", "curStar", "curScore", "curExp", "winGrade", "winStar",
		"deltaExp", "levelUp"
	};

	private string[] m_valueStrs = new string[12]
	{
		"1", "0", "0", "0", "1", "0", "0", "0", "0", "1",
		"0", "false"
	};

	private void Awake()
	{
		ClassLoader classLoader = ClassLoader.CreateClassLoader();
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			classLoader.AddAssembly(assembly);
		}
		m_mainCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultPeakArenaRewardUIController>(gameObject);
	}

	private void OnGUI()
	{
		for (int i = 0; i < m_valueStrs.Length; i++)
		{
			GUI.Label(new Rect(50f, 50f + (float)(50 * i), 100f, 50f), m_paramNames[i]);
			m_valueStrs[i] = GUI.TextArea(new Rect(150f, 50f + (float)(50 * i), 100f, 50f), m_valueStrs[i]);
		}
		if (GUI.Button(new Rect(50f, 50f + (float)(50 * m_valueStrs.Length), 100f, 50f), "Play"))
		{
			BattleResultDataCollection battleResultDataCollection = new BattleResultDataCollection();
			int num = 0;
			battleResultDataCollection.peakArenaResultFeatureData.prePeakArenaGrade = int.Parse(m_valueStrs[num++]);
			battleResultDataCollection.peakArenaResultFeatureData.prePeakArenaStar = int.Parse(m_valueStrs[num++]);
			battleResultDataCollection.peakArenaResultFeatureData.prePeakArenaScore = int.Parse(m_valueStrs[num++]);
			battleResultDataCollection.peakArenaResultFeatureData.prePeakArenaHotExp = int.Parse(m_valueStrs[num++]);
			battleResultDataCollection.peakArenaResultFeatureData.curPeakArenaGrade = int.Parse(m_valueStrs[num++]);
			battleResultDataCollection.peakArenaResultFeatureData.curPeakArenaStar = int.Parse(m_valueStrs[num++]);
			battleResultDataCollection.peakArenaResultFeatureData.curPeakArenaScore = int.Parse(m_valueStrs[num++]);
			battleResultDataCollection.peakArenaResultFeatureData.curPeakArenaHotExp = int.Parse(m_valueStrs[num++]);
			battleResultDataCollection.peakArenaResultFeatureData.peakArenaWinGrade = int.Parse(m_valueStrs[num++]);
			battleResultDataCollection.peakArenaResultFeatureData.peakArenaWinStar = int.Parse(m_valueStrs[num++]);
			battleResultDataCollection.peakArenaResultFeatureData.deltaPeakArenaHotExp = int.Parse(m_valueStrs[num++]);
			battleResultDataCollection.peakArenaResultFeatureData.peakArenaHotExpLevelUp = bool.Parse(m_valueStrs[num++]);
			m_mainCtrl.UpdateView(battleResultDataCollection);
			m_mainCtrl.StartProcess();
		}
	}
}
