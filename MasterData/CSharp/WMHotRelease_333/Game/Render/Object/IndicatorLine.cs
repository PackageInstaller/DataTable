using System.Collections.Generic;
using UnityEngine;

namespace Game.Render.Object;

public class IndicatorLine : HotBehaviour
{
	public IndicatorType type;

	public bool isDirect;

	[Range(0f, 1f)]
	public float smooth = 0.5f;

	[Range(0f, 1f)]
	public float steepness = 0.5f;

	[Range(0f, 1f)]
	public float width = 0.1f;

	public float lineOffsetY = 0.5f;

	public Transform startPoint;

	public Transform endPoint;

	public bool dynamicUpdate;

	private LineRenderer _lineRenderer;

	private IndicatorTypeConfig _indicatorTypeConfig;

	private TypeConfig _typeConfig;

	private bool _targetIsGrid;

	private static Vector3 END_GRID_OFFSET = new Vector3(0f, 0.8f, 0f);

	public void OnValidate()
	{
		SetConfig(type);
	}

	private void Awake()
	{
		InitLineRenderer();
		_typeConfig.type = type;
	}

	private void Start()
	{
		SetConfig(_typeConfig.type);
		GenerateLineRenderer();
	}

	public override void Update()
	{
		if (dynamicUpdate)
		{
			SetConfig(_typeConfig.type);
			GenerateLineRenderer();
		}
	}

	public void SetParameters(IndicatorType indicatorType, bool direct, Transform start, Transform end, bool targetIsGrid)
	{
		_targetIsGrid = targetIsGrid;
		isDirect = direct;
		SetConfig(indicatorType);
		SetPos(start, end);
	}

	private void SetPos(Transform start, Transform end)
	{
		startPoint = start;
		endPoint = end;
		GenerateLineRenderer();
	}

	private void InitLineRenderer()
	{
		if (GetComponent<LineRenderer>() == null)
		{
			_lineRenderer = gameObject.AddComponent<LineRenderer>();
		}
		else
		{
			_lineRenderer = gameObject.GetComponent<LineRenderer>();
		}
		_lineRenderer.useWorldSpace = true;
		_indicatorTypeConfig = gameObject.GetComponent<IndicatorTypeConfig>();
	}

	private void SetConfig(IndicatorType indicatorType)
	{
		if (_indicatorTypeConfig == null)
		{
			return;
		}
		foreach (TypeConfig config in _indicatorTypeConfig.configs)
		{
			if (config.type == indicatorType)
			{
				_typeConfig = config;
				break;
			}
		}
	}

	private void GenerateLineRenderer()
	{
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		_lineRenderer.GetPropertyBlock(materialPropertyBlock);
		materialPropertyBlock.SetColor("_MainColor", _typeConfig.color * _typeConfig.intensity);
		_lineRenderer.SetPropertyBlock(materialPropertyBlock);
		_lineRenderer.endWidth = width;
		_lineRenderer.startWidth = width;
		int num = (int)(smooth * 40f) + 2;
		_lineRenderer.positionCount = num;
		List<Vector3> list = new List<Vector3>();
		int num2 = num - 1;
		Vector3 position = startPoint.position;
		Vector3 position2 = endPoint.position;
		if (_targetIsGrid)
		{
			position2 += END_GRID_OFFSET;
		}
		Vector2 vector = new Vector2(position2.x, position2.z) - new Vector2(position.x, position.z);
		float magnitude = vector.magnitude;
		float sqrMagnitude = vector.sqrMagnitude;
		float num3 = position2.y - position.y;
		float num4 = 0f - steepness * 10f;
		num4 = ((!isDirect) ? (num4 / (magnitude * magnitude * 0.4f)) : 0f);
		float num5 = (num3 - num4 * sqrMagnitude) / magnitude;
		Vector2 normalized = vector.normalized;
		float num6 = magnitude / (float)num2;
		for (int i = 0; i < num; i++)
		{
			float num7 = num6 * (float)i;
			float num8 = num4 * num7 * num7 + num5 * num7;
			Vector2 vector2 = num7 * normalized;
			Vector3 vector3 = new Vector3(vector2.x, num8 + lineOffsetY, vector2.y);
			list.Add(position + vector3);
		}
		_lineRenderer.SetPositions(list.ToArray());
	}
}
