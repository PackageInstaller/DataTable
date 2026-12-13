using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ActiveSpriteText : SpriteText
{
	public enum EPlayMode
	{
		Speed,
		Time,
		Curve
	}

	[SerializeField]
	private float m_defaultSpeed = 1f;

	[SerializeField]
	private float m_defaultPlayTime = 1f;

	[SerializeField]
	private bool m_useAnim;

	[SerializeField]
	private AnimationCurve m_offsetXCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	[SerializeField]
	private AnimationCurve m_offsetYCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	[SerializeField]
	private AnimationCurve m_scaleXCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	[SerializeField]
	private AnimationCurve m_scaleYCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	[SerializeField]
	private AnimationCurve m_eularZCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	private AnimationCurve m_playCurve;

	private AnimationCurve m_linearCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	private float m_curTime;

	private float m_totalTime;

	private float m_speed;

	private int m_textShowLength;

	private int m_curShowLength;

	private bool m_isPlaying;

	private bool m_watingFirstPopulate;

	private EPlayMode m_playMode;

	private readonly UIVertex[] m_tempVerts = new UIVertex[4];

	private float m_curveMaxTime;

	private List<float> m_curveTimeList = new List<float>(100);

	private List<bool> m_curveStartList = new List<bool>(100);

	public Action m_actionOnFinish;

	public void UpdateCurveMaxTime()
	{
		m_curveMaxTime = float.MinValue;
		SetCurveMaxTime(m_offsetXCurve, ref m_curveMaxTime);
		SetCurveMaxTime(m_offsetYCurve, ref m_curveMaxTime);
		SetCurveMaxTime(m_scaleXCurve, ref m_curveMaxTime);
		SetCurveMaxTime(m_scaleYCurve, ref m_curveMaxTime);
		SetCurveMaxTime(m_eularZCurve, ref m_curveMaxTime);
	}

	public void Pause()
	{
		m_isPlaying = false;
	}

	public void Resume()
	{
		m_isPlaying = true;
	}

	public void SetText(string _1, bool _1 = false)
	{
		text = _1;
		if (_1)
		{
			Finish();
		}
	}

	public void PlayTime(string _1, float _1)
	{
		ResetInternal();
		text = _1;
		m_playMode = EPlayMode.Time;
		m_totalTime = _1;
		if (m_totalTime > 0f)
		{
			m_playCurve = m_linearCurve;
			m_playCurve.keys[1].time = m_totalTime;
			PlayInternal(_1);
		}
	}

	public void PlayTimeDefault(string _1)
	{
		PlayTime(_1, m_defaultPlayTime);
	}

	public void PlaySpeed(string _1, float _1)
	{
		ResetInternal();
		text = _1;
		m_playMode = EPlayMode.Speed;
		m_speed = _1;
		if (m_speed > 0f)
		{
			PlayInternal(_1);
		}
	}

	public void PlaySpeedDefault(string _1)
	{
		PlaySpeed(_1, m_defaultSpeed);
	}

	public void PlayCurve(string _1, AnimationCurve _1)
	{
		ResetInternal();
		text = _1;
		m_playMode = EPlayMode.Curve;
		SetCurveMaxTime(_1, ref m_totalTime);
		if (m_totalTime > 0f)
		{
			m_playCurve = _1;
			PlayInternal(_1);
		}
	}

	public void Finish()
	{
		FinishInternal(_1: true);
	}

	private void PlayInternal(string _1)
	{
		if (!string.IsNullOrEmpty(_1))
		{
			m_watingFirstPopulate = true;
			m_isPlaying = true;
			if (m_useAnim)
			{
				ExactCurveStateCount(_1.Length);
				ResetAllCurveState();
			}
			UpdateGeometry();
		}
	}

	private void FinishInternal(bool _1)
	{
		m_curShowLength = -1;
		if (_1)
		{
			UpdateGeometry();
		}
		if (m_actionOnFinish != null && m_actionOnFinish.Target != null)
		{
			m_actionOnFinish();
		}
		m_isPlaying = false;
	}

	private void ResetInternal()
	{
		m_curTime = 0f;
		m_totalTime = 0f;
		m_curShowLength = 0;
		m_isPlaying = false;
	}

	private void SetCurveMaxTime(AnimationCurve _1, ref float _1)
	{
		for (int i = 0; i < _1.length; i++)
		{
			float time = _1.keys[i].time;
			if (time > _1)
			{
				_1 = time;
			}
		}
	}

	private void ExactCurveStateCount(int _1)
	{
		if (_1 > m_curveTimeList.Capacity)
		{
			m_curveTimeList.Capacity = _1;
			m_curveStartList.Capacity = _1;
		}
		for (int i = m_curveTimeList.Count; i < _1; i++)
		{
			m_curveTimeList.Add(0f);
			m_curveStartList.Add(item: false);
		}
	}

	private void UpdateCurveState(float _1)
	{
		for (int i = 0; i < m_curveTimeList.Count; i++)
		{
			if (m_curveStartList.get_Item(i))
			{
				m_curveTimeList.get_Item(i) += _1;
				if (m_curveTimeList.get_Item(i) > m_curveMaxTime)
				{
					m_curveStartList.set_Item(i, false);
				}
			}
		}
	}

	private void SetCurveStateStart(int _1, int _1)
	{
		for (int i = _1; i <= _1; i++)
		{
			m_curveStartList.set_Item(i, true);
		}
	}

	private bool IsCurveStateAllEnd()
	{
		for (int i = 0; i < m_curveTimeList.Count; i++)
		{
			if (m_curveStartList.get_Item(i))
			{
				return false;
			}
		}
		return true;
	}

	private void ResetAllCurveState()
	{
		for (int i = 0; i < m_curveTimeList.Count; i++)
		{
			m_curveTimeList.set_Item(i, 0f);
			m_curveStartList.set_Item(i, false);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		UpdateCurveMaxTime();
	}

	protected override void OnPopulateMesh(VertexHelper _1)
	{
		if (m_font == null || m_font.matertial == null)
		{
			return;
		}
		UpdatePreferedSize();
		_1.Clear();
		int num = 0;
		Vector3 offset = GetOffset();
		for (int i = 0; i < m_vList.Count; i++)
		{
			UIVertex uIVertex = m_vList.get_Item(i);
			uIVertex.position += offset;
			m_tempVerts[i % 4] = uIVertex;
			if (i % 4 != 3)
			{
				continue;
			}
			if (!m_watingFirstPopulate || !m_isPlaying)
			{
				if (m_useAnim && m_isPlaying)
				{
					float time = m_curveTimeList.get_Item(num);
					Vector3 vector = new Vector3(m_offsetXCurve.Evaluate(time), m_offsetYCurve.Evaluate(time), 0f);
					Vector2 vector2 = new Vector2(m_scaleXCurve.Evaluate(time), m_scaleYCurve.Evaluate(time));
					m_tempVerts[0].position += vector;
					m_tempVerts[1].position += vector;
					m_tempVerts[2].position += vector;
					m_tempVerts[3].position += vector;
					Vector3 zero = Vector3.zero;
					for (int j = 0; j < m_tempVerts.Length; j++)
					{
						m_tempVerts[j].position += vector;
						zero += m_tempVerts[j].position;
					}
					Vector3 vector3 = zero / m_tempVerts.Length;
					for (int k = 0; k < m_tempVerts.Length; k++)
					{
						Vector3 vector4 = m_tempVerts[k].position - vector3;
						m_tempVerts[k].position = new Vector3(vector4.x * vector2.x, vector4.y * vector2.y, vector4.z) + vector3;
					}
				}
				_1.AddUIVertexQuad(m_tempVerts);
			}
			if (m_curShowLength >= 0 && Math.Abs(m_tempVerts[0].position.x - m_tempVerts[1].position.x) > float.Epsilon)
			{
				num++;
				if (!m_watingFirstPopulate && m_isPlaying && (num >= m_curShowLength || num >= m_showCount))
				{
					break;
				}
			}
		}
		if (m_watingFirstPopulate)
		{
			m_textShowLength = num;
			m_watingFirstPopulate = false;
		}
	}

	protected virtual void Update()
	{
		if (!m_isPlaying || m_watingFirstPopulate)
		{
			return;
		}
		m_curTime += Time.deltaTime;
		int num = 0;
		switch (m_playMode)
		{
		case EPlayMode.Time:
			num = (int)Mathf.Lerp(0f, m_textShowLength, m_curTime / m_totalTime);
			break;
		case EPlayMode.Curve:
			num = (int)(m_playCurve.Evaluate(m_curTime) * (float)m_textShowLength);
			break;
		case EPlayMode.Speed:
			num = (int)(m_speed * m_curTime);
			break;
		}
		if (num > m_textShowLength)
		{
			num = m_textShowLength;
		}
		if (m_useAnim || num != m_curShowLength)
		{
			if (num <= m_textShowLength)
			{
				if (m_useAnim)
				{
					SetCurveStateStart(m_curShowLength, num - 1);
				}
				m_curShowLength = num;
			}
			UpdateGeometry();
		}
		if (m_useAnim)
		{
			UpdateCurveState(Time.deltaTime);
		}
		if (m_curShowLength == m_textShowLength && (!m_useAnim || IsCurveStateAllEnd()))
		{
			FinishInternal(_1: false);
		}
	}
}
