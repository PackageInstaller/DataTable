using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ActiveText : Text
{
	public enum EPlayMode
	{
		Speed,
		Time,
		Curve
	}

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

	private readonly UIVertex[] m_previousCharacterVerts = new UIVertex[4];

	private float m_curveMaxTime;

	private List<float> m_curveTimeList = new List<float>(100);

	private List<bool> m_curveStartList = new List<bool>(100);

	public Action m_actionOnFinish;

	private const string s_lineHeadPunctuation = "，。、；：！？…’”）〕〉》」』】〗〙〛,.;:!?%)]}>";

	private const int s_maxHangingPunctuationCount = 3;

	public bool EnableLineHeadPunctuationHanging { get; set; }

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
		text = PreparePunctuationWrapping(_1);
		if (_1)
		{
			Finish();
		}
	}

	public void SetSpeed(float _1)
	{
		m_playMode = EPlayMode.Speed;
		m_speed = _1;
	}

	public void PlayTime(string _1, float _1)
	{
		ResetInternal();
		text = PreparePunctuationWrapping(_1);
		m_playMode = EPlayMode.Time;
		m_totalTime = _1;
		if (m_totalTime > 0f)
		{
			m_playCurve = m_linearCurve;
			m_playCurve.keys[1].time = m_totalTime;
			PlayInternal(text);
		}
	}

	public void PlaySpeed(string _1, float _1)
	{
		ResetInternal();
		text = PreparePunctuationWrapping(_1);
		m_playMode = EPlayMode.Speed;
		m_speed = _1;
		if (m_speed > 0f)
		{
			PlayInternal(text);
		}
	}

	public void PlayCurve(string _1, AnimationCurve _1)
	{
		ResetInternal();
		text = PreparePunctuationWrapping(_1);
		m_playMode = EPlayMode.Curve;
		SetCurveMaxTime(_1, ref m_totalTime);
		if (m_totalTime > 0f)
		{
			m_playCurve = _1;
			PlayInternal(text);
		}
	}

	private string PreparePunctuationWrapping(string _1)
	{
		if (!EnableLineHeadPunctuationHanging || string.IsNullOrEmpty(_1))
		{
			return _1;
		}
		Vector2 size = rectTransform.rect.size;
		TextGenerationSettings generationSettings = GetGenerationSettings(size);
		StringBuilder stringBuilder = new StringBuilder(_1);
		TextGenerator textGenerator = new TextGenerator(_1.Length);
		for (int i = 0; i < _1.Length; i++)
		{
			string text = stringBuilder.ToString();
			textGenerator.PopulateWithErrors(text, generationSettings, gameObject);
			int num = FindLongPunctuationWrappingCharacterIndex(text, textGenerator);
			if (num < 0)
			{
				break;
			}
			stringBuilder.Insert(num, '\n');
		}
		return stringBuilder.ToString();
	}

	private int FindLongPunctuationWrappingCharacterIndex(string _1, TextGenerator _1)
	{
		int num = FindNextContentCharacterIndex(_1, 0);
		while (num >= 0)
		{
			if ("，。、；：！？…’”）〕〉》」』】〗〙〛,.;:!?%)]}>".IndexOf(_1.get_Chars(num)) < 0)
			{
				num = FindNextContentCharacterIndex(_1, num + 1);
				continue;
			}
			int punctuationSequenceCount = GetPunctuationSequenceCount(_1, num, out var _2);
			int num2 = num;
			int num3 = FindNextContentCharacterIndex(_1, num + 1);
			while (num3 >= 0 && "，。、；：！？…’”）〕〉》」』】〗〙〛,.;:!?%)]}>".IndexOf(_1.get_Chars(num3)) >= 0)
			{
				num2 = num3;
				num3 = FindNextContentCharacterIndex(_1, num3 + 1);
			}
			if (punctuationSequenceCount > 3 && _2 >= 0 && !HasManualLineBreakBefore(_1, _2))
			{
				int generatedCharacterIndex = GetGeneratedCharacterIndex(_1, _2, _1.characters.Count);
				int generatedCharacterIndex2 = GetGeneratedCharacterIndex(_1, num2, _1.characters.Count);
				int generatedLineIndex = GetGeneratedLineIndex(_1.lines, generatedCharacterIndex);
				int generatedLineIndex2 = GetGeneratedLineIndex(_1.lines, generatedCharacterIndex2);
				if (generatedLineIndex >= 0 && generatedLineIndex2 > generatedLineIndex)
				{
					return _2;
				}
			}
			num = num3;
		}
		return -1;
	}

	private int GetGeneratedCharacterIndex(string _1, int _1, int _1)
	{
		if (_1 < 0 || _1 >= _1.Length)
		{
			return -1;
		}
		if (_1 >= _1.Length)
		{
			return _1;
		}
		int num = 0;
		bool flag = false;
		for (int i = 0; i < _1; i++)
		{
			char c = _1.get_Chars(i);
			if (c == '<')
			{
				flag = true;
			}
			else if (flag)
			{
				if (c == '>')
				{
					flag = false;
				}
			}
			else
			{
				num++;
			}
		}
		return num;
	}

	private int GetSourceCharacterIndex(string _1, int _1, int _1)
	{
		if (_1 < 0)
		{
			return -1;
		}
		if (_1 >= _1.Length)
		{
			if (_1 > _1.Length)
			{
				return -1;
			}
			return _1;
		}
		int num = 0;
		bool flag = false;
		for (int i = 0; i < _1.Length; i++)
		{
			char c = _1.get_Chars(i);
			if (c == '<')
			{
				flag = true;
				continue;
			}
			if (flag)
			{
				if (c == '>')
				{
					flag = false;
				}
				continue;
			}
			if (num == _1)
			{
				return i;
			}
			num++;
		}
		if (num != _1)
		{
			return -1;
		}
		return _1.Length;
	}

	private int GetGeneratedLineIndex(IList<UILineInfo> _1, int _1)
	{
		if (_1 < 0)
		{
			return -1;
		}
		for (int num = _1.Count - 1; num >= 0; num--)
		{
			if (_1 >= _1.get_Item(num).startCharIdx)
			{
				return num;
			}
		}
		return -1;
	}

	public void Finish(bool _1 = false)
	{
		if (!_1)
		{
			m_actionOnFinish = null;
		}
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
		m_isPlaying = false;
		m_curShowLength = -1;
		if (_1)
		{
			UpdateGeometry();
		}
		Action actionOnFinish = m_actionOnFinish;
		m_actionOnFinish = null;
		if (actionOnFinish != null && actionOnFinish.Target != null)
		{
			actionOnFinish();
		}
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
		if (font == null)
		{
			return;
		}
		m_DisableFontTextureRebuiltCallback = true;
		Vector2 size = rectTransform.rect.size;
		TextGenerationSettings generationSettings = GetGenerationSettings(size);
		cachedTextGenerator.PopulateWithErrors(text, generationSettings, gameObject);
		IList<UIVertex> verts = cachedTextGenerator.verts;
		float num = 1f / pixelsPerUnit;
		int count = verts.Count;
		float x = ((verts.Count > 0) ? verts.get_Item(0).position.x : 0f);
		float y = ((verts.Count > 0) ? verts.get_Item(0).position.y : 0f);
		Vector2 vector = new Vector2(x, y) * num;
		vector = PixelAdjustPoint(vector) - vector;
		_1.Clear();
		int num2 = 0;
		bool flag = vector != Vector2.zero;
		bool flag2 = false;
		int num3 = -1;
		float num4 = 0f;
		for (int i = 0; i < count; i++)
		{
			int num5 = i & 3;
			m_tempVerts[num5] = verts.get_Item(i);
			m_tempVerts[num5].position *= num;
			if (!flag)
			{
				m_tempVerts[num5].position.x += vector.x;
				m_tempVerts[num5].position.y += vector.y;
			}
			if (num5 != 3)
			{
				continue;
			}
			if (!m_watingFirstPopulate || !m_isPlaying)
			{
				if (m_useAnim && m_isPlaying)
				{
					float time = m_curveTimeList.get_Item(num2);
					Vector3 vector2 = new Vector3(m_offsetXCurve.Evaluate(time), m_offsetYCurve.Evaluate(time), 0f);
					Vector2 vector3 = new Vector2(m_scaleXCurve.Evaluate(time), m_scaleYCurve.Evaluate(time));
					m_tempVerts[0].position += vector2;
					m_tempVerts[1].position += vector2;
					m_tempVerts[2].position += vector2;
					m_tempVerts[3].position += vector2;
					Vector3 zero = Vector3.zero;
					for (int j = 0; j < m_tempVerts.Length; j++)
					{
						m_tempVerts[j].position += vector2;
						zero += m_tempVerts[j].position;
					}
					Vector3 vector4 = zero / m_tempVerts.Length;
					for (int k = 0; k < m_tempVerts.Length; k++)
					{
						Vector3 vector5 = m_tempVerts[k].position - vector4;
						m_tempVerts[k].position = new Vector3(vector5.x * vector3.x, vector5.y * vector3.y, vector5.z) + vector4;
					}
				}
				if (EnableLineHeadPunctuationHanging)
				{
					if (GetGeneratedLineIndex(num2) == num3)
					{
						for (int l = 0; l < m_tempVerts.Length; l++)
						{
							m_tempVerts[l].position.x += num4;
						}
					}
					if (TryApplyLineHeadPunctuationHanging(num2, flag2, num, out var _2, out var _3))
					{
						if (num3 == _2)
						{
							num4 += _3;
						}
						else
						{
							num3 = _2;
							num4 = _3;
						}
					}
				}
				_1.AddUIVertexQuad(m_tempVerts);
			}
			if (!(Math.Abs(m_tempVerts[0].position.x - m_tempVerts[1].position.x) > float.Epsilon))
			{
				continue;
			}
			if (EnableLineHeadPunctuationHanging)
			{
				for (int m = 0; m < m_tempVerts.Length; m++)
				{
					m_previousCharacterVerts[m] = m_tempVerts[m];
				}
				flag2 = true;
			}
			num2++;
			if (m_curShowLength >= 0 && !m_watingFirstPopulate && m_isPlaying && num2 >= m_curShowLength)
			{
				break;
			}
		}
		if (m_watingFirstPopulate)
		{
			m_textShowLength = num2;
			m_watingFirstPopulate = false;
		}
		m_DisableFontTextureRebuiltCallback = false;
	}

	private bool TryApplyLineHeadPunctuationHanging(int _1, bool _1, float _1, out int _1, out float _1)
	{
		_1 = -1;
		_1 = 0f;
		if (!EnableLineHeadPunctuationHanging || !_1 || !TryGetLineHeadPunctuationLineIndex(_1, out var _2))
		{
			return false;
		}
		float num = float.MinValue;
		float num2 = float.MaxValue;
		for (int i = 0; i < m_tempVerts.Length; i++)
		{
			num = Mathf.Max(num, m_previousCharacterVerts[i].position.x);
			num2 = Mathf.Min(num2, m_tempVerts[i].position.x);
		}
		UILineInfo uILineInfo = cachedTextGenerator.lines.get_Item(_2 - 1);
		UILineInfo uILineInfo2 = cachedTextGenerator.lines.get_Item(_2);
		float y = (uILineInfo.topY - uILineInfo2.topY) * _1;
		Vector3 vector = new Vector3(num - num2, y, 0f);
		for (int j = 0; j < m_tempVerts.Length; j++)
		{
			m_tempVerts[j].position += vector;
		}
		IList<UICharInfo> characters = cachedTextGenerator.characters;
		int sourceCharacterIndex = GetSourceCharacterIndex(_1);
		int generatedCharacterIndex = GetGeneratedCharacterIndex(text, sourceCharacterIndex, characters.Count);
		if (generatedCharacterIndex >= 0 && generatedCharacterIndex < characters.Count)
		{
			_1 = (0f - characters.get_Item(generatedCharacterIndex).charWidth) * _1;
		}
		_1 = _2;
		return true;
	}

	private int GetGeneratedLineIndex(int _1)
	{
		int sourceCharacterIndex = GetSourceCharacterIndex(_1);
		if (sourceCharacterIndex < 0)
		{
			return -1;
		}
		int generatedCharacterIndex = GetGeneratedCharacterIndex(text, sourceCharacterIndex, cachedTextGenerator.characters.Count);
		return GetGeneratedLineIndex(cachedTextGenerator.lines, generatedCharacterIndex);
	}

	private bool TryGetLineHeadPunctuationLineIndex(int _1, out int _1)
	{
		_1 = -1;
		int sourceCharacterIndex = GetSourceCharacterIndex(_1);
		if (sourceCharacterIndex <= 0)
		{
			return false;
		}
		if ("，。、；：！？…’”）〕〉》」』】〗〙〛,.;:!?%)]}>".IndexOf(text.get_Chars(sourceCharacterIndex)) < 0)
		{
			return false;
		}
		if (GetPunctuationSequenceCount(text, sourceCharacterIndex, out var _) > 3)
		{
			return false;
		}
		IList<UILineInfo> lines = cachedTextGenerator.lines;
		int count = cachedTextGenerator.characters.Count;
		int generatedCharacterIndex = GetGeneratedCharacterIndex(text, sourceCharacterIndex, count);
		if (generatedCharacterIndex < 0)
		{
			return false;
		}
		for (int i = 1; i < lines.Count; i++)
		{
			int startCharIdx = lines.get_Item(i).startCharIdx;
			int num = ((i + 1 < lines.Count) ? lines.get_Item(i + 1).startCharIdx : count);
			if (generatedCharacterIndex < startCharIdx || generatedCharacterIndex >= num)
			{
				continue;
			}
			int sourceCharacterIndex2 = GetSourceCharacterIndex(text, startCharIdx, count);
			if (sourceCharacterIndex2 >= 0)
			{
				int num2 = GetSourceCharacterIndex(text, num, count);
				if (num2 < 0)
				{
					num2 = text.Length;
				}
				int num3 = FindNextContentCharacterIndex(text, sourceCharacterIndex2);
				if (num3 >= 0 && num3 < num2 && !HasManualLineBreakBefore(text, num3) && IsLineLeadingPunctuationSequence(sourceCharacterIndex2, sourceCharacterIndex))
				{
					_1 = i;
					return true;
				}
			}
		}
		return false;
	}

	private bool HasManualLineBreakBefore(string _1, int _1)
	{
		for (int num = _1 - 1; num >= 0; num--)
		{
			char c = _1.get_Chars(num);
			switch (c)
			{
			case '>':
				while (num >= 0 && _1.get_Chars(num) != '<')
				{
					num--;
				}
				break;
			default:
				return c == '\n';
			case '\r':
				break;
			}
		}
		return false;
	}

	private int FindNextContentCharacterIndex(string _1, int _1)
	{
		bool flag = false;
		for (int i = _1; i < _1.Length; i++)
		{
			char c = _1.get_Chars(i);
			if (c == '<')
			{
				flag = true;
			}
			else if (flag)
			{
				if (c == '>')
				{
					flag = false;
				}
			}
			else if (c != '\r')
			{
				return i;
			}
		}
		return -1;
	}

	private int FindPreviousContentCharacterIndex(string _1, int _1)
	{
		for (int num = _1 - 1; num >= 0; num--)
		{
			switch (_1.get_Chars(num))
			{
			case '>':
				while (num >= 0 && _1.get_Chars(num) != '<')
				{
					num--;
				}
				break;
			default:
				return num;
			case '\r':
				break;
			}
		}
		return -1;
	}

	private int GetPunctuationSequenceCount(string _1, int _1, out int _1)
	{
		_1 = -1;
		if (_1 < 0 || _1 >= _1.Length || "，。、；：！？…’”）〕〉》」』】〗〙〛,.;:!?%)]}>".IndexOf(_1.get_Chars(_1)) < 0)
		{
			return 0;
		}
		int num = 1;
		int num2 = FindPreviousContentCharacterIndex(_1, _1);
		while (num2 >= 0 && "，。、；：！？…’”）〕〉》」』】〗〙〛,.;:!?%)]}>".IndexOf(_1.get_Chars(num2)) >= 0)
		{
			num++;
			num2 = FindPreviousContentCharacterIndex(_1, num2);
		}
		if (num2 >= 0 && _1.get_Chars(num2) != '\n')
		{
			_1 = num2;
		}
		int num3 = FindNextContentCharacterIndex(_1, _1 + 1);
		while (num3 >= 0 && "，。、；：！？…’”）〕〉》」』】〗〙〛,.;:!?%)]}>".IndexOf(_1.get_Chars(num3)) >= 0)
		{
			num++;
			num3 = FindNextContentCharacterIndex(_1, num3 + 1);
		}
		return num;
	}

	private bool IsLineLeadingPunctuationSequence(int _1, int _1)
	{
		bool flag = false;
		for (int i = _1; i <= _1; i++)
		{
			char c = text.get_Chars(i);
			if (c == '<')
			{
				flag = true;
			}
			else if (flag)
			{
				if (c == '>')
				{
					flag = false;
				}
			}
			else if (c != '\r' && "，。、；：！？…’”）〕〉》」』】〗〙〛,.;:!?%)]}>".IndexOf(c) < 0)
			{
				return false;
			}
		}
		return true;
	}

	private int GetSourceCharacterIndex(int _1)
	{
		int num = 0;
		bool flag = false;
		for (int i = 0; i < text.Length; i++)
		{
			char c = text.get_Chars(i);
			if (c == '<')
			{
				flag = true;
			}
			else if (flag)
			{
				if (c == '>')
				{
					flag = false;
				}
			}
			else if (c != '\r' && c != '\n' && !char.IsWhiteSpace(c))
			{
				if (num == _1)
				{
					return i;
				}
				num++;
			}
		}
		return -1;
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
		if (m_useAnim || num != m_curShowLength)
		{
			if (num != m_textShowLength)
			{
				if (m_useAnim)
				{
					SetCurveStateStart(m_curShowLength, num - 1);
				}
				m_curShowLength = Mathf.Min(num, m_textShowLength);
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
