using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

[ExecuteAlways]
public class CustomLodGroup : MonoBehaviour
{
	[SerializeField]
	[HideInInspector]
	private Bounds m_Bounds;

	[SerializeField]
	[HideInInspector]
	private CustomLod[] m_LODs;

	private int m_CurrentLOD = -1;

	[SerializeField]
	public float lodBias = 2f;

	private float m_caculateBoundsTime;

	public float size => Mathf.Max(m_Bounds.size.x);

	public Bounds Bounds
	{
		get
		{
			return m_Bounds;
		}
		set
		{
			m_Bounds = value;
		}
	}

	public Vector3 localReferencePoint
	{
		get
		{
			return m_Bounds.center;
		}
		set
		{
			m_Bounds.center = value;
		}
	}

	public int lodCount
	{
		get
		{
			if (m_LODs != null)
			{
				return m_LODs.Length;
			}
			return 0;
		}
	}

	private void Update()
	{
		if (m_LODs == null || m_LODs.Length == 0)
		{
			return;
		}
		int num = lodCount;
		Camera camera = null;
		camera = Camera.main;
		float rateInCamera = GetRateInCamera(camera);
		for (int i = 0; i < lodCount; i++)
		{
			if (m_LODs[i].screenRelativeTransitionHeight < rateInCamera)
			{
				num = i;
				break;
			}
		}
		for (int j = 0; j < m_LODs.Length; j++)
		{
			if (num == j)
			{
				m_LODs[j].SetState(state: true);
			}
			else
			{
				m_LODs[j].SetState(state: false);
			}
		}
		m_CurrentLOD = num;
	}

	private void Awake()
	{
		if (m_LODs != null)
		{
			CustomLod[] lODs = m_LODs;
			for (int i = 0; i < lODs.Length; i++)
			{
				lODs[i].SetState(state: false);
			}
		}
	}

	public void SetLODs(CustomLod[] lods)
	{
		if (lods != null && lods.Length != 0)
		{
			m_LODs = lods;
		}
	}

	public CustomLod[] GetLODs()
	{
		return m_LODs;
	}

	public void RecalculateBounds()
	{
		List<Light> list = new List<Light>();
		List<Renderer> list2 = new List<Renderer>();
		List<MonoBehaviour> list3 = new List<MonoBehaviour>();
		CustomLod[] lODs = m_LODs;
		foreach (CustomLod customLod in lODs)
		{
			if (customLod.lights != null)
			{
				list.AddRange(customLod.lights);
			}
			if (customLod.renderers != null)
			{
				list2.AddRange(customLod.renderers);
			}
			if (customLod.monos != null)
			{
				list3.AddRange(customLod.monos);
			}
		}
		Bounds bounds = new Bounds(Vector3.zero, Vector3.one);
		if (list.Count <= 0 && list2.Count <= 0 && list3.Count <= 0)
		{
			bounds = new Bounds(Vector3.zero, Vector3.one);
		}
		else
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (list.Count > 0)
			{
				bounds = new Bounds(list.get_Item(0).transform.position, Vector3.one * list.get_Item(0).range * 2f);
				num = 1;
			}
			else if (list2.Count > 0)
			{
				bounds = new Bounds(list2.get_Item(0).transform.position, list2.get_Item(0).bounds.size);
				num2 = 1;
			}
			else
			{
				if (list3.Count <= 0)
				{
					return;
				}
				MonoBehaviour monoBehaviour = list3.get_Item(0);
				if (monoBehaviour is ICustomLodMono)
				{
					ICustomLodMono customLodMono = monoBehaviour as ICustomLodMono;
					bounds = new Bounds(monoBehaviour.transform.position + customLodMono.center, Vector3.Scale(customLodMono.size, monoBehaviour.transform.lossyScale));
					num3 = 1;
				}
			}
			for (int j = num; j < list.Count; j++)
			{
				Bounds bounds2 = new Bounds(list.get_Item(j).transform.position, Vector3.one * list.get_Item(j).range * 2f);
				bounds.Encapsulate(bounds2);
			}
			for (int k = num2; k < list2.Count; k++)
			{
				Bounds bounds3 = new Bounds(list2.get_Item(k).transform.position, list2.get_Item(k).bounds.size);
				bounds.Encapsulate(bounds3);
			}
			for (int l = num3; l < list3.Count; l++)
			{
				MonoBehaviour monoBehaviour2 = list3.get_Item(l);
				if (monoBehaviour2 is ICustomLodMono)
				{
					ICustomLodMono customLodMono2 = monoBehaviour2 as ICustomLodMono;
					Bounds bounds4 = new Bounds(monoBehaviour2.transform.position + customLodMono2.center, Vector3.Scale(customLodMono2.size, monoBehaviour2.transform.lossyScale));
					bounds.Encapsulate(bounds4);
				}
			}
			bounds.center -= transform.position;
			float num4 = Mathf.Max(Mathf.Max(bounds.size.x, bounds.size.y), bounds.size.z);
			bounds.size = Vector3.one * num4;
		}
		m_Bounds.center = bounds.center;
		m_Bounds.size = bounds.size;
		m_caculateBoundsTime = 5f;
	}

	private float GetRateInCamera(Camera camera)
	{
		float num = lodBias;
		float num2 = Mathf.Tan(camera.fieldOfView * 0.5f * (MathF.PI / 180f));
		float num3 = Mathf.Max(Mathf.Max(Mathf.Abs(gameObject.transform.lossyScale.x), Mathf.Abs(gameObject.transform.lossyScale.y)), Mathf.Abs(gameObject.transform.lossyScale.z));
		localReferencePoint.Scale(gameObject.transform.lossyScale);
		float magnitude = (camera.transform.position - (gameObject.transform.position + localReferencePoint)).magnitude;
		return num * m_Bounds.size.x * num3 / (num2 * magnitude * 2f);
	}
}
