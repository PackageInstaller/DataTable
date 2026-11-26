using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

namespace Gameplay.Tools.RailEditor;

[ExecuteAlways]
public class RailEditorControlPoints : MonoBehaviour, ISerializationCallbackReceiver
{
	[SerializeField]
	[HideInInspector]
	private float m_Radius;

	[SerializeField]
	[HideInInspector]
	private float m_Speed;

	[SerializeField]
	[HideInInspector]
	private float m_ID;

	[SerializeField]
	[HideInInspector]
	private int m_MainControlPointId = -1;

	[SerializeReference]
	public List<RailConfigBase> Configs = new List<RailConfigBase>();

	private Vector3 m_LastLocalPos;

	private Quaternion m_LastLocalRot;

	public float radius
	{
		get
		{
			return m_Radius;
		}
		set
		{
			m_Radius = value;
		}
	}

	public float speed
	{
		get
		{
			return m_Speed;
		}
		set
		{
			m_Speed = value;
		}
	}

	public int mainControlPointId
	{
		get
		{
			return m_MainControlPointId;
		}
		set
		{
			m_MainControlPointId = value;
		}
	}

	public bool isModified
	{
		get
		{
			if (m_Radius == 0f && m_Speed == 0f)
			{
				List<RailConfigBase> configs = Configs;
				if (configs == null)
				{
					return false;
				}
				return configs.Count > 0;
			}
			return true;
		}
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}

	public void ParseData(ControlPoint config)
	{
		transform.SetLocalPositionAndRotation(config.relatedPosition, config.relatedRotation);
		if (Configs == null)
		{
			Configs = new List<RailConfigBase>();
		}
		Configs.Clear();
		m_Radius = config.radius;
		m_ID = config.ID;
		m_Speed = config.speed;
		m_MainControlPointId = config.mainControlPointId;
		if (config?.bindData == null)
		{
			return;
		}
		foreach (RailBindData bindDatum in config.bindData)
		{
			if (bindDatum?.config != null)
			{
				Configs.Add(CloneConfig(bindDatum.config));
			}
		}
	}

	private static RailConfigBase CloneConfig(RailConfigBase src)
	{
		if (src == null)
		{
			return null;
		}
		RailConfigBase railConfigBase = (RailConfigBase)Activator.CreateInstance(src.GetType());
		JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(src), railConfigBase);
		return railConfigBase;
	}

	private void OnEnable()
	{
		m_LastLocalPos = transform.localPosition;
		m_LastLocalRot = transform.localRotation;
		transform.hasChanged = false;
	}

	private void Update()
	{
		if (!transform.hasChanged)
		{
			return;
		}
		RailEditorLine componentInParent = GetComponentInParent<RailEditorLine>();
		RailSplineContainer railSplineContainer = ((componentInParent != null) ? componentInParent.GetComponent<RailSplineContainer>() : null);
		Spline spline = ((railSplineContainer != null) ? railSplineContainer.Spline : null);
		if (railSplineContainer == null || spline == null || railSplineContainer.IsSyncingFromSpline)
		{
			m_LastLocalPos = transform.localPosition;
			m_LastLocalRot = transform.localRotation;
			transform.hasChanged = false;
			return;
		}
		if (!int.TryParse(gameObject.name, out var result) || result < 0 || result >= spline.Count)
		{
			m_LastLocalPos = transform.localPosition;
			m_LastLocalRot = transform.localRotation;
			transform.hasChanged = false;
			return;
		}
		if (transform.localPosition == m_LastLocalPos && transform.localRotation == m_LastLocalRot)
		{
			transform.hasChanged = false;
			return;
		}
		railSplineContainer.BeginSyncFromControlPoint();
		try
		{
			BezierKnot value = spline.get_Item(result);
			value.Position = transform.localPosition;
			value.Rotation = transform.localRotation;
			spline.SetKnot(result, value);
		}
		finally
		{
			railSplineContainer.EndSyncFromControlPoint();
		}
		m_LastLocalPos = transform.localPosition;
		m_LastLocalRot = transform.localRotation;
		transform.hasChanged = false;
	}
}
