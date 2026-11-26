using System.Collections.Generic;
using Cinemachine;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.World;

public class CameraDoTweenParameters : MonoBehaviour
{
	private float duration;

	private float m_startPov;

	private float m_endPov;

	private float m_deltaPov;

	private Vector2 m_startVerticalAxis;

	private Vector2 m_endVerticalAxis;

	private Vector2 m_deltaVerticalAxis;

	private CinemachinePOV pov;

	private CinemachineVirtualCamera cineMachineCamera;

	private bool m_isStartTween;

	private float m_tweenTime;

	private AnimationCurve curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[SerializeField]
	private List<CameraTweenData> CurveData;

	private Dictionary<CameraTweenType, CameraTweenData> m_CurveDic;

	public Dictionary<CameraTweenType, CameraTweenData> curveDic => m_CurveDic;

	private void Awake()
	{
		cineMachineCamera = gameObject.GetComponent<CinemachineVirtualCamera>();
		pov = cineMachineCamera.GetCinemachineComponent<CinemachinePOV>();
		m_isStartTween = false;
		InitCurveData();
	}

	private void InitCurveData()
	{
		if (m_CurveDic == null)
		{
			m_CurveDic = new Dictionary<CameraTweenType, CameraTweenData>();
		}
		m_CurveDic.Clear();
		if (CurveData != null)
		{
			for (int i = 0; i < CurveData.Count; i++)
			{
				m_CurveDic.set_Item(CurveData.get_Item(i).TweenType, CurveData.get_Item(i));
			}
		}
	}

	private void Update()
	{
		if (m_isStartTween)
		{
			m_tweenTime += TimeManager.fixedDeltaTime;
			float num = m_tweenTime / duration;
			if (num >= 1f)
			{
				m_isStartTween = false;
				cineMachineCamera.m_Lens.FieldOfView = Mathf.Lerp(m_startPov, m_endPov, 1f);
				pov.m_VerticalAxis.m_MinValue = Mathf.Lerp(m_startVerticalAxis.x, m_endVerticalAxis.x, 1f);
				pov.m_VerticalAxis.m_MaxValue = Mathf.Lerp(m_startVerticalAxis.y, m_endVerticalAxis.y, 1f);
			}
			else
			{
				cineMachineCamera.m_Lens.FieldOfView = Mathf.Lerp(m_startPov, m_endPov, curve.Evaluate(num));
				pov.m_VerticalAxis.m_MinValue = Mathf.Lerp(m_startVerticalAxis.x, m_endVerticalAxis.x, num);
				pov.m_VerticalAxis.m_MaxValue = Mathf.Lerp(m_startVerticalAxis.y, m_endVerticalAxis.y, num);
			}
		}
	}

	public void DoTween(float startPov, float endPov, Vector2 startVerticalAxis, Vector2 endVerticalAxis, CameraTweenType _type = CameraTweenType.EnterBattle)
	{
		if (m_CurveDic.TryGetValue(_type, out var value))
		{
			curve = value.Curve;
			duration = value.Duration;
			m_tweenTime = 0f;
			m_isStartTween = true;
			m_startPov = startPov;
			cineMachineCamera.m_Lens.FieldOfView = m_startPov;
			m_endPov = endPov;
			m_deltaPov = (endPov - m_startPov) / duration;
			m_startVerticalAxis = startVerticalAxis;
			pov.m_VerticalAxis.m_MinValue = m_startVerticalAxis.x;
			pov.m_VerticalAxis.m_MaxValue = m_startVerticalAxis.y;
			m_endVerticalAxis = endVerticalAxis;
			m_deltaVerticalAxis = (endVerticalAxis - m_startVerticalAxis) / duration;
		}
	}
}
