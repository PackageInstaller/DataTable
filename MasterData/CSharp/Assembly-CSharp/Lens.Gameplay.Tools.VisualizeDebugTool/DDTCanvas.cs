using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class DDTCanvas : MonoBehaviour
{
	public Transform m_LogTextesParent;

	public GameObject m_LogTextePrefab;

	public List<Text> m_LogTextesList;

	public Transform m_FloatGraphParent;

	public GameObject m_FloatGraphPrefab;

	public List<DDTFloatGraph> m_FloatGraphsList;

	public GameObject m_DebugCameraInfosPrefab;

	private DDTDebugCameraInfos m_DebugCameraInfos;

	public DDTDebugCameraInfos DebugCameraInfos
	{
		get
		{
			return m_DebugCameraInfos;
		}
		set
		{
			m_DebugCameraInfos = value;
		}
	}

	private void Start()
	{
		m_LogTextesList = new List<Text>();
		m_FloatGraphsList = new List<DDTFloatGraph>();
		GetComponent<Canvas>().sortingOrder = 1000;
	}

	public void UpdateLogTextes(List<DebugLogMessage> LogMessagesList)
	{
		int num = Mathf.Abs(m_LogTextesList.Count - LogMessagesList.Count);
		if (num != 0)
		{
			if (m_LogTextesList.Count > LogMessagesList.Count)
			{
				for (int num2 = m_LogTextesList.Count - 1; num2 >= m_LogTextesList.Count - num; num2--)
				{
					if (num2 < m_LogTextesList.Count)
					{
						Object.Destroy(m_LogTextesList.get_Item(num2).gameObject);
					}
				}
				m_LogTextesList.RemoveRange(m_LogTextesList.Count - num, num);
			}
			else
			{
				for (int i = 0; i < num; i++)
				{
					m_LogTextesList.Add(InstantiateLogText());
				}
			}
		}
		for (int j = 0; j < LogMessagesList.Count; j++)
		{
			m_LogTextesList.get_Item(j).text = LogMessagesList.get_Item(j).m_LogMessageText;
			m_LogTextesList.get_Item(j).color = LogMessagesList.get_Item(j).m_Color;
		}
	}

	public void UpdateGraphFloats(List<DebugFloatGraph> FloatGraphsList)
	{
		int num = Mathf.Abs(m_FloatGraphsList.Count - FloatGraphsList.Count);
		if (num != 0)
		{
			if (m_FloatGraphsList.Count > FloatGraphsList.Count)
			{
				for (int num2 = m_FloatGraphsList.Count - 1; num2 >= m_FloatGraphsList.Count - num; num2--)
				{
					if (num2 < m_FloatGraphsList.Count)
					{
						Object.Destroy(m_FloatGraphsList.get_Item(num2).gameObject);
					}
				}
				m_FloatGraphsList.RemoveRange(m_FloatGraphsList.Count - num, num);
			}
			else
			{
				for (int i = 0; i < num; i++)
				{
					m_FloatGraphsList.Add(InstantiateFloatGrpah());
				}
			}
		}
		for (int j = 0; j < FloatGraphsList.Count && FloatGraphsList.get_Item(j).m_FloatValuesList.Count != 0; j++)
		{
			m_FloatGraphsList.get_Item(j).m_GraphName.text = FloatGraphsList.get_Item(j).m_UniqueFloatName;
			m_FloatGraphsList.get_Item(j).m_Value.text = FloatGraphsList.get_Item(j).m_FloatValuesList.get_Item(FloatGraphsList.get_Item(j).m_FloatValuesList.Count - 1).ToString();
			m_FloatGraphsList.get_Item(j).m_MinValue.text = FloatGraphsList.get_Item(j).m_MinValue.ToString();
			m_FloatGraphsList.get_Item(j).m_MaxValue.text = FloatGraphsList.get_Item(j).m_MaxValue.ToString();
			m_FloatGraphsList.get_Item(j).UpdateGraphPoints(FloatGraphsList.get_Item(j).m_FloatValuesList, FloatGraphsList.get_Item(j).m_GraphValueLengh);
		}
	}

	public void UpdateDebugCamera(RaycastHit HitInfos)
	{
		if (m_DebugCameraInfos == null)
		{
			m_DebugCameraInfos = Object.Instantiate(m_DebugCameraInfosPrefab, transform).GetComponent<DDTDebugCameraInfos>();
		}
		else if (!m_DebugCameraInfos.gameObject.activeInHierarchy)
		{
			m_DebugCameraInfos.gameObject.SetActive(value: true);
		}
		m_DebugCameraInfos.UpdateInfos(HitInfos);
	}

	private Text InstantiateLogText()
	{
		GameObject gameObject = Object.Instantiate(m_LogTextePrefab);
		gameObject.transform.SetParent(m_LogTextesParent);
		gameObject.transform.SetAsFirstSibling();
		gameObject.name = "LogText-" + gameObject.GetInstanceID();
		return gameObject.GetComponent<Text>();
	}

	private DDTFloatGraph InstantiateFloatGrpah()
	{
		GameObject gameObject = Object.Instantiate(m_FloatGraphPrefab);
		gameObject.transform.SetParent(m_FloatGraphParent);
		gameObject.name = "FloatGraph-" + gameObject.GetInstanceID();
		return gameObject.GetComponent<DDTFloatGraph>();
	}
}
