using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class ULRCollectBoxItemController : UIControllerBase
{
	private MyCinemachineDollyCart m_cart;

	private CinemachinePathBase m_path;

	private Transform m_transform;

	private ULRCollectBoxUnitySceneUIController m_owner;

	private int m_boxID = -1;

	private GameObject m_box;

	private GameObject m_boxSelectedFX;

	private float m_interval;

	private float m_timer;

	private const float TimeInterval = 0.1f;

	private bool m_isOutOfRange;

	private bool m_isScaleUp;

	private Quaternion m_quaternionA;

	private Quaternion m_quaternionB;

	private Quaternion m_quaternionO;

	private Vector3 m_posA;

	private Vector3 m_posB;

	private Vector3 m_posO;

	[AutoBind("./Fx_DianCangshu_03", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_boxOpenFXGO;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		EventTrigger eventTrigger = gameObject.AddComponent<EventTrigger>();
		EventTrigger.Entry entry = new EventTrigger.Entry
		{
			eventID = EventTriggerType.PointerClick
		};
		entry.callback.AddListener((BaseEventData p1) =>
		{
			m_owner.SelectULRBox(m_boxID);
		});
		eventTrigger.triggers.Add(entry);
	}

	public void Init(ULRCollectBoxUnitySceneUIController p1, ULRBoxInfo p2, GameObject p3, float p4, Quaternion p5, Quaternion p6, Quaternion p7, Vector3 p8, Vector3 p9, Vector3 p10)
	{
		m_owner = p1;
		m_interval = p4;
		m_quaternionA = p5;
		m_quaternionB = p6;
		m_quaternionO = p7;
		m_posA = p8;
		m_posB = p9;
		m_posO = p10;
		m_cart = GetComponentInParent<MyCinemachineDollyCart>();
		m_path = m_cart.m_Path;
		m_transform = transform;
		m_boxSelectedFX = p3;
		InitBox(p2);
	}

	public void Tick()
	{
		TickRotationAndPosition();
	}

	public float GetPosition()
	{
		return m_cart.m_Position;
	}

	public int GetID()
	{
		return m_boxID;
	}

	public GameObject GetBox()
	{
		return m_box;
	}

	public void ShowActiveFX(bool p1 = true)
	{
		m_boxSelectedFX.SetActiveSafely(p1);
	}

	public IEnumerator ShowBoxOpenFX(Action p1)
	{
		m_boxOpenFXGO.SetActiveSafely(p2: true);
		float duration = m_boxOpenFXGO.transform.GetChild(0).GetComponent<ParticleSystem>().main.duration;
		yield return new WaitForSeconds(duration * m_owner.m_setting.m_boxOpenIntervalProp);
		p1?.Invoke();
	}

	public void ScaleUp()
	{
		if (!m_isScaleUp)
		{
			m_isScaleUp = true;
			m_box.transform.DOScale(Vector3.one * m_owner.m_setting.m_boxScaleUpProp, m_owner.m_setting.m_boxScaleUpTimeInterval).OnComplete(() =>
			{
				m_isScaleUp = false;
			});
		}
	}

	public void ScaleDown()
	{
		m_box.transform.DOScale(Vector3.one, m_owner.m_setting.m_boxScaleUpTimeInterval);
	}

	private void InitBox(ULRBoxInfo p1)
	{
		string p2 = "Assets/GameProject/RuntimeAssets/Scenes/DianCang01Series/Props_ABS/Prefabs/DianCang01_Box_03_Stc.prefab";
		if (p1 != null)
		{
			string boxAsset = p1._0024aNb().BoxAsset;
			if (!string.IsNullOrEmpty(boxAsset))
			{
				p2 = boxAsset;
			}
			m_boxID = p1.BoxId;
		}
		m_box = UnityEngine.Object.Instantiate(AssetUtility.GetAsset<GameObject>(p2), m_transform);
		ULRBoxChangeMaterial component = m_box.GetComponent<ULRBoxChangeMaterial>();
		if ((bool)component)
		{
			component.m_ulrBox.GetComponent<MeshRenderer>().material = component.m_changeMaterial;
		}
		m_box.transform.localRotation = Quaternion.Euler(new Vector3(0f, 90f, 0f));
		m_boxSelectedFX = GameObjectUtility.CreateObject(m_boxSelectedFX, m_box.transform);
		m_boxSelectedFX.SetActiveSafely(p2: false);
		m_boxSelectedFX.transform.DOLocalRotate(new Vector3(0f, -90f, 0f), 0f);
	}

	private void TickRotationAndPosition()
	{
		float num = Mathf.Clamp01(m_cart.m_Position);
		float prop = GetProp(num);
		if (num <= m_interval && num >= 0f)
		{
			m_isOutOfRange = false;
			m_transform.rotation = Quaternion.Lerp(m_quaternionB, m_quaternionO, prop);
			m_transform.position = Vector3.Lerp(m_posB, m_posO, prop);
			return;
		}
		if (num <= 1f && num >= 1f - m_interval)
		{
			m_isOutOfRange = false;
			m_transform.rotation = Quaternion.Lerp(m_quaternionA, m_quaternionO, prop);
			m_transform.position = Vector3.Lerp(m_posA, m_posO, prop);
			return;
		}
		m_isOutOfRange = true;
		m_timer = 0f;
		if (m_isOutOfRange)
		{
			m_transform.localRotation = Quaternion.identity;
			m_transform.localPosition = Vector3.zero;
		}
	}

	private float GetProp(float p1)
	{
		if (p1 <= m_interval && p1 >= 0f)
		{
			return (0f - p1) / m_interval + 1f;
		}
		if (p1 <= 1f && p1 >= 1f - m_interval)
		{
			return p1 / m_interval - 1f / m_interval + 1f;
		}
		return 0f;
	}
}
