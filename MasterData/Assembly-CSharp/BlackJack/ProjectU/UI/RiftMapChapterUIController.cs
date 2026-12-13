using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RiftMapChapterUIController : UIControllerBase
{
	private int m_testIndex;

	public RiftMapSectionDesc m_sectionDesc;

	private List<RiftMapSectionDesc> m_sectionLst = new List<RiftMapSectionDesc>();

	private ConfigDataRiftChapterInfo m_chapterConf;

	private RiftChapterBehavieInfo m_behavieInfo;

	private ConfigDataRiftSectionInfo m_curRiftSectionInfo;

	private string m_lastPosTransformName;

	public GameObject m_aimObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapRoot;

	public ConfigDataRiftChapterInfo RiftChapterInfo => m_chapterConf;

	public event Action EventOnChangePos;

	public void Initialize(ConfigDataRiftChapterInfo _1, RiftChapterBehavieInfo _1, GameObject _1)
	{
		m_chapterConf = _1;
		m_behavieInfo = _1;
		m_lastPosTransformName = string.Empty;
		m_aimObj = _1;
		CollectSectionInfo();
	}

	public void SetCurSection(ConfigDataRiftSectionInfo _1)
	{
		m_curRiftSectionInfo = _1;
		UpdatePos();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void CollectSectionInfo()
	{
		m_sectionLst.Clear();
		foreach (ConfigDataRiftSectionInfo riftSectionInfo2 in m_chapterConf.RiftSectionInfos)
		{
			if (riftSectionInfo2 == null || string.IsNullOrEmpty(riftSectionInfo2.SectionMapName))
			{
				continue;
			}
			Transform transform = m_mapRoot.transform.Find(riftSectionInfo2.SectionMapName);
			if ((bool)transform)
			{
				RiftMapSectionDesc orAddComponent = transform.gameObject.GetOrAddComponent<RiftMapSectionDesc>();
				orAddComponent.AddId(riftSectionInfo2.ID);
				m_sectionLst.Add(orAddComponent);
				RiftSectionBehavieInfo riftSectionInfo = RiftUtils.GetRiftSectionInfo(riftSectionInfo2.ID, m_behavieInfo);
				if (riftSectionInfo != null && riftSectionInfo.m_isUnlock)
				{
					transform.gameObject.SetActiveSafely(_1: true);
				}
			}
		}
	}

	private void NextPos()
	{
		if (m_testIndex >= m_sectionLst.Count)
		{
			m_testIndex = 0;
		}
		m_sectionDesc = m_sectionLst.get_Item(m_testIndex);
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		RectTransform rectTransform = m_mapRoot.transform.parent as RectTransform;
		Vector2 vector = UIUtility.WorldToLocalPosition(m_sectionDesc.transform.position, uiSceneGroup1Camera, rectTransform, uiSceneGroup1Camera);
		Vector2 vector2 = (UIUtility.WorldToLocalPosition(m_aimObj.transform.position, uiSceneGroup1Camera, rectTransform, uiSceneGroup1Camera) - vector) / 100f;
		Vector3 endValue = m_mapRoot.transform.position + new Vector3(vector2.x, vector2.y, 0f);
		DOTween.To(() => m_mapRoot.transform.position, (Vector3 position) =>
		{
			m_mapRoot.transform.position = position;
		}, endValue, 1f);
		m_testIndex++;
	}

	private void UpdatePos()
	{
		RiftMapSectionDesc riftMapSectionDesc = null;
		foreach (RiftMapSectionDesc item in m_sectionLst)
		{
			if (item.HasId(m_curRiftSectionInfo.ID))
			{
				riftMapSectionDesc = item;
				break;
			}
		}
		if (!(riftMapSectionDesc == null))
		{
			Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
			RectTransform rectTransform = m_mapRoot.transform.parent as RectTransform;
			Vector2 vector = UIUtility.WorldToLocalPosition(riftMapSectionDesc.transform.position, uiSceneGroup1Camera, rectTransform, uiSceneGroup1Camera);
			Vector2 vector2 = (UIUtility.WorldToLocalPosition(m_aimObj.transform.position, uiSceneGroup1Camera, rectTransform, uiSceneGroup1Camera) - vector) / 100f;
			Vector2 vector3 = UIUtility.WorldToLocalPosition(m_mapRoot.transform.position + new Vector3(vector2.x, vector2.y, 0f), uiSceneGroup1Camera, rectTransform, uiSceneGroup1Camera);
			Vector2 vector4 = ClampCameraPosition(vector3);
			Vector3 endValue = new Vector3(vector4.x, vector4.y, m_mapRoot.transform.localPosition.z);
			bool flag = m_lastPosTransformName != riftMapSectionDesc.transform.name;
			m_lastPosTransformName = riftMapSectionDesc.transform.name;
			if (flag && EventOnChangePos != null)
			{
				EventOnChangePos();
			}
			DOTween.To(() => m_mapRoot.transform.localPosition, (Vector3 localPosition) =>
			{
				m_mapRoot.transform.localPosition = localPosition;
			}, endValue, 1f).OnComplete(() =>
			{
				Debug.Log("=====RiftChapterInfo========");
			});
		}
	}

	private Vector2 ClampCameraPosition(Vector2 _1)
	{
		Vector2 zero = Vector2.zero;
		RectTransform obj = m_mapRoot.transform as RectTransform;
		float num = (obj.rect.width - (float)Screen.width) / 2f;
		float num2 = (obj.rect.height - (float)Screen.height) / 2f;
		zero.x = Mathf.Clamp(_1.x, 0f - num, num);
		zero.y = Mathf.Clamp(_1.y, 0f - num2, num2);
		return zero;
	}
}
