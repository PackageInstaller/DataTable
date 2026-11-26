using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class DDTDebugCameraInfos : MonoBehaviour
{
	[Space(10f)]
	public DDTDebugValueText m_CamPosText;

	public DDTDebugValueText m_CamRotText;

	public DDTDebugValueText m_CamSpeedText;

	[Space(10f)]
	[Header("Raycast Infos")]
	public RectTransform m_ColliderRaycastPanel;

	public DDTDebugValueText m_RaycastInfos_ValText_1;

	public DDTDebugValueText m_RaycastInfos_ValText_2;

	public DDTDebugValueText m_RaycastInfos_ValText_3;

	public DDTDebugValueText m_RaycastInfos_ValText_4;

	public DDTDebugValueText m_RaycastInfos_ValText_5;

	public DDTDebugValueText m_RaycastInfos_ValText_6;

	public DDTDebugValueText m_RaycastInfos_ValText_7;

	public DDTDebugValueText m_RaycastInfos_ValText_8;

	[Header("Mesh Materials Infos")]
	public GameObject m_MaterialListEntryPrefab;

	public RectTransform m_RaycastMeshMatsDebugInfosParent;

	public List<DDTDebugValueText> m_MaterialsListTextesList;

	[Space(10f)]
	public Text m_DeltaTimeText;

	public Text m_TimeScaleText;

	private float m_TimeControlStep = 0.1f;

	private float m_MaxTimeControlScale = 100f;

	private void Start()
	{
		m_MaterialsListTextesList = new List<DDTDebugValueText>();
		m_ColliderRaycastPanel.gameObject.SetActive(value: false);
		m_RaycastMeshMatsDebugInfosParent.gameObject.SetActive(value: false);
		m_TimeControlStep = DrawDebugTools.Instance.m_DDTSettings.m_TimeControlStep;
	}

	public void UpdateInfos(RaycastHit HitInfos)
	{
		m_CamPosText.SetText("position: " + DrawDebugTools.Instance.DebugCamera.transform.position.ToString());
		m_CamRotText.SetText("rotation: " + DrawDebugTools.Instance.DebugCamera.transform.eulerAngles.ToString());
		m_CamSpeedText.SetText("cam speed (mouse wheel): " + DrawDebugTools.Instance.DebugCamera.GetDebugCameraMovSpeedMultiplier());
		if (HitInfos.collider != null)
		{
			if (!m_ColliderRaycastPanel.gameObject.activeInHierarchy)
			{
				m_ColliderRaycastPanel.gameObject.SetActive(value: true);
			}
			m_RaycastInfos_ValText_1.SetText("ray hit point: " + HitInfos.point.ToString());
			m_RaycastInfos_ValText_2.SetText("ray hit normal: " + HitInfos.normal.ToString());
			m_RaycastInfos_ValText_3.SetText("ray hit barycentricCoordinate: " + HitInfos.barycentricCoordinate.ToString());
			m_RaycastInfos_ValText_4.SetText("ray hit distance: " + HitInfos.distance);
			m_RaycastInfos_ValText_5.SetText("ray hit triangleIndex: " + HitInfos.triangleIndex);
			m_RaycastInfos_ValText_6.SetText("ray hit textureCoord: " + HitInfos.textureCoord.ToString());
			m_RaycastInfos_ValText_7.SetText("ray hit textureCoord2: " + HitInfos.textureCoord2.ToString());
			m_RaycastInfos_ValText_8.SetText("ray hit Object name: \"" + HitInfos.transform.name + "\"");
			if (HitInfos.transform.GetComponent<MeshRenderer>() != null || HitInfos.transform.GetComponent<SkinnedMeshRenderer>() != null)
			{
				if (!m_RaycastMeshMatsDebugInfosParent.gameObject.activeInHierarchy)
				{
					m_RaycastMeshMatsDebugInfosParent.gameObject.SetActive(value: true);
				}
				Material[] array = ((!(HitInfos.transform.GetComponent<MeshRenderer>() != null)) ? HitInfos.transform.GetComponent<SkinnedMeshRenderer>().materials : HitInfos.transform.GetComponent<MeshRenderer>().materials);
				int num = Mathf.Abs(m_MaterialsListTextesList.Count - array.Length);
				if (num != 0)
				{
					if (m_MaterialsListTextesList.Count > array.Length)
					{
						for (int num2 = m_MaterialsListTextesList.Count - 1; num2 >= m_MaterialsListTextesList.Count - num; num2--)
						{
							if (num2 < m_MaterialsListTextesList.Count)
							{
								Object.Destroy(m_MaterialsListTextesList.get_Item(num2).gameObject);
							}
						}
						m_MaterialsListTextesList.RemoveRange(m_MaterialsListTextesList.Count - num, num);
					}
					else
					{
						for (int i = 0; i < num; i++)
						{
							m_MaterialsListTextesList.Add(InstantiateMeshMatListEntry());
						}
					}
				}
				for (int j = 0; j < array.Length; j++)
				{
					m_MaterialsListTextesList.get_Item(j).SetText("Mat (" + j + "): " + array[j].name);
					m_MaterialsListTextesList.get_Item(j).GetComponent<RectTransform>().SetAsLastSibling();
				}
			}
			else if (m_RaycastMeshMatsDebugInfosParent.gameObject.activeInHierarchy)
			{
				m_RaycastMeshMatsDebugInfosParent.gameObject.SetActive(value: false);
			}
		}
		else
		{
			if (m_ColliderRaycastPanel.gameObject.activeInHierarchy)
			{
				m_ColliderRaycastPanel.gameObject.SetActive(value: false);
			}
			if (m_RaycastMeshMatsDebugInfosParent.gameObject.activeInHierarchy)
			{
				m_RaycastMeshMatsDebugInfosParent.gameObject.SetActive(value: false);
			}
		}
		m_DeltaTimeText.text = "delta time: " + Time.deltaTime;
		m_TimeScaleText.text = "time scale: " + Time.timeScale;
	}

	private DDTDebugValueText InstantiateMeshMatListEntry()
	{
		GameObject gameObject = Object.Instantiate(m_MaterialListEntryPrefab);
		gameObject.transform.SetParent(m_RaycastMeshMatsDebugInfosParent);
		gameObject.transform.SetAsFirstSibling();
		gameObject.name = "MeshMat_ValText_" + gameObject.GetInstanceID();
		return gameObject.GetComponent<DDTDebugValueText>();
	}

	public void PauseTime()
	{
		Time.timeScale = 0f;
	}

	public void ResumeTime()
	{
		Time.timeScale = 1f;
	}

	public void SpeedUpTime()
	{
		Time.timeScale = Mathf.Clamp(Time.timeScale + m_TimeControlStep, 0f, m_MaxTimeControlScale);
	}

	public void SlowDownTime()
	{
		Time.timeScale = Mathf.Clamp(Time.timeScale - m_TimeControlStep, 0f, m_MaxTimeControlScale);
	}
}
