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

	public void SetText(string p1, bool p2 = false)
	{
		text = PreparePunctuationWrapping(p1);
		if (p2)
		{
			Finish();
		}
	}

	public void SetSpeed(float p1)
	{
		m_playMode = EPlayMode.Speed;
		m_speed = p1;
	}

	public void PlayTime(string p1, float p2)
	{
		ResetInternal();
		text = PreparePunctuationWrapping(p1);
		m_playMode = EPlayMode.Time;
		m_totalTime = p2;
		if (m_totalTime > 0f)
		{
			m_playCurve = m_linearCurve;
			m_playCurve.keys[1].time = m_totalTime;
			PlayInternal(text);
		}
	}

	public void PlaySpeed(string p1, float p2)
	{
		ResetInternal();
		text = PreparePunctuationWrapping(p1);
		m_playMode = EPlayMode.Speed;
		m_speed = p2;
		if (m_speed > 0f)
		{
			PlayInternal(text);
		}
	}

	public void PlayCurve(string p1, AnimationCurve p2)
	{
		ResetInternal();
		text = PreparePunctuationWrapping(p1);
		m_playMode = EPlayMode.Curve;
		SetCurveMaxTime(p2, ref m_totalTime);
		if (m_totalTime > 0f)
		{
			m_playCurve = p2;
			PlayInternal(text);
		}
	}

	private string PreparePunctuationWrapping(string p1)
	{
		if (!EnableLineHeadPunctuationHanging || string.IsNullOrEmpty(p1))
		{
			return p1;
		}
		Vector2 size = rectTransform.rect.size;
		TextGenerationSettings generationSettings = GetGenerationSettings(size);
		StringBuilder stringBuilder = new StringBuilder(p1);
		TextGenerator textGenerator = new TextGenerator(p1.Length);
		for (int i = 0; i < p1.Length; i++)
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

	private int FindLongPunctuationWrappingCharacterIndex(string p1, TextGenerator p2)
	{
		int num = FindNextContentCharacterIndex(p1, 0);
		while (num >= 0)
		{
			if ("，。、；：！？…’”）〕〉》」』】〗〙〛,.;:!?%)]}>".IndexOf(p1.get_Chars(num)) < 0)
			{
				num = FindNextContentCharacterIndex(p1, num + 1);
				continue;
			}
			int punctuationSequenceCount = GetPunctuationSequenceCount(p1, num, out var p3);
			int p4 = num;
			int num2 = FindNextContentCharacterIndex(p1, num + 1);
			while (num2 >= 0 && "，。、；：！？…’”）〕〉》」』】〗〙〛,.;:!?%)]}>".IndexOf(p1.get_Chars(num2)) >= 0)
			{
				p4 = num2;
				num2 = FindNextContentCharacterIndex(p1, num2 + 1);
			}
			if (punctuationSequenceCount > 3 && p3 >= 0 && !HasManualLineBreakBefore(p1, p3))
			{
				int generatedCharacterIndex = GetGeneratedCharacterIndex(p1, p3, p2.characters.Count);
				int generatedCharacterIndex2 = GetGeneratedCharacterIndex(p1, p4, p2.characters.Count);
				int generatedLineIndex = GetGeneratedLineIndex(p2.lines, generatedCharacterIndex);
				int generatedLineIndex2 = GetGeneratedLineIndex(p2.lines, generatedCharacterIndex2);
				if (generatedLineIndex >= 0 && generatedLineIndex2 > generatedLineIndex)
				{
					return p3;
				}
			}
			num = num2;
		}
		return -1;
	}

	private int GetGeneratedCharacterIndex(string p1, int p2, int p3)
	{
		if (p2 < 0 || p2 >= p1.Length)
		{
			return -1;
		}
		if (p3 >= p1.Length)
		{
			return p2;
		}
		int num = 0;
		bool flag = false;
		for (int i = 0; i < p2; i++)
		{
			char c = p1.get_Chars(i);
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

	private int GetSourceCharacterIndex(string p1, int p2, int p3)
	{
		if (p2 < 0)
		{
			return -1;
		}
		if (p3 >= p1.Length)
		{
			if (p2 > p1.Length)
			{
				return -1;
			}
			return p2;
		}
		int num = 0;
		bool flag = false;
		for (int i = 0; i < p1.Length; i++)
		{
			char c = p1.get_Chars(i);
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
			if (num == p2)
			{
				return i;
			}
			num++;
		}
		if (num != p2)
		{
			return -1;
		}
		return p1.Length;
	}

	private int GetGeneratedLineIndex(IList<UILineInfo> p1, int p2)
	{
		if (p2 < 0)
		{
			return -1;
		}
		for (int num = p1.Count - 1; num >= 0; num--)
		{
			if (p2 >= p1.get_Item(num).startCharIdx)
			{
				return num;
			}
		}
		return -1;
	}

	public void Finish(bool p1 = false)
	{
		if (!p1)
		{
			m_actionOnFinish = null;
		}
		FinishInternal(p1: true);
	}

	private void PlayInternal(string p1)
	{
		if (!string.IsNullOrEmpty(p1))
		{
			m_watingFirstPopulate = true;
			m_isPlaying = true;
			if (m_useAnim)
			{
				ExactCurveStateCount(p1.Length);
				ResetAllCurveState();
			}
			UpdateGeometry();
		}
	}

	private void FinishInternal(bool p1)
	{
		m_isPlaying = false;
		m_curShowLength = -1;
		if (p1)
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

	private void SetCurveMaxTime(AnimationCurve p1, ref float p2)
	{
		for (int i = 0; i < p1.length; i++)
		{
			float time = p1.keys[i].time;
			if (time > p2)
			{
				p2 = time;
			}
		}
	}

	private void ExactCurveStateCount(int p1)
	{
		if (p1 > m_curveTimeList.Capacity)
		{
			m_curveTimeList.Capacity = p1;
			m_curveStartList.Capacity = p1;
		}
		for (int i = m_curveTimeList.Count; i < p1; i++)
		{
			m_curveTimeList.Add(0f);
			m_curveStartList.Add(item: false);
		}
	}

	private void UpdateCurveState(float p1)
	{
		for (int i = 0; i < m_curveTimeList.Count; i++)
		{
			if (m_curveStartList.get_Item(i))
			{
				m_curveTimeList.get_Item(i) += p1;
				if (m_curveTimeList.get_Item(i) > m_curveMaxTime)
				{
					m_curveStartList.set_Item(i, false);
				}
			}
		}
	}

	private void SetCurveStateStart(int p1, int p2)
	{
		for (int i = p1; i <= p2; i++)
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

	protected override void OnPopulateMesh(VertexHelper p1)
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
		p1.Clear();
		int num2 = 0;
		bool flag = vector != Vector2.zero;
		bool p2 = false;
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
					if (TryApplyLineHeadPunctuationHanging(num2, p2, num, out var p3, out var p4))
					{
						if (num3 == p3)
						{
							num4 += p4;
						}
						else
						{
							num3 = p3;
							num4 = p4;
						}
					}
				}
				p1.AddUIVertexQuad(m_tempVerts);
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
				p2 = true;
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

	private bool TryApplyLineHeadPunctuationHanging(int p1, bool p2, float p3, out int p4, out float p5)
	{
		p4 = -1;
		p5 = 0f;
		if (!EnableLineHeadPunctuationHanging || !p2 || !TryGetLineHeadPunctuationLineIndex(p1, out var p6))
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
		UILineInfo uILineInfo = cachedTextGenerator.lines.get_Item(p6 - 1);
		UILineInfo uILineInfo2 = cachedTextGenerator.lines.get_Item(p6);
		float y = (uILineInfo.topY - uILineInfo2.topY) * p3;
		Vector3 vector = new Vector3(num - num2, y, 0f);
		for (int j = 0; j < m_tempVerts.Length; j++)
		{
			m_tempVerts[j].position += vector;
		}
		IList<UICharInfo> characters = cachedTextGenerator.characters;
		int sourceCharacterIndex = GetSourceCharacterIndex(p1);
		int generatedCharacterIndex = GetGeneratedCharacterIndex(text, sourceCharacterIndex, characters.Count);
		if (generatedCharacterIndex >= 0 && generatedCharacterIndex < characters.Count)
		{
			p5 = (0f - characters.get_Item(generatedCharacterIndex).charWidth) * p3;
		}
		p4 = p6;
		return true;
	}

	private int GetGeneratedLineIndex(int p1)
	{
		int sourceCharacterIndex = GetSourceCharacterIndex(p1);
		if (sourceCharacterIndex < 0)
		{
			return -1;
		}
		int generatedCharacterIndex = GetGeneratedCharacterIndex(text, sourceCharacterIndex, cachedTextGenerator.characters.Count);
		return GetGeneratedLineIndex(cachedTextGenerator.lines, generatedCharacterIndex);
	}

	private bool TryGetLineHeadPunctuationLineIndex(int p1, out int p2)
	{
		p2 = -1;
		int sourceCharacterIndex = GetSourceCharacterIndex(p1);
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
					p2 = i;
					return true;
				}
			}
		}
		return false;
	}

	private bool HasManualLineBreakBefore(string p1, int p2)
	{
		for (int num = p2 - 1; num >= 0; num--)
		{
			char c = p1.get_Chars(num);
			switch (c)
			{
			case '>':
				while (num >= 0 && p1.get_Chars(num) != '<')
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

	private int FindNextContentCharacterIndex(string p1, int p2)
	{
		bool flag = false;
		for (int i = p2; i < p1.Length; i++)
		{
			char c = p1.get_Chars(i);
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

	private int FindPreviousContentCharacterIndex(string p1, int p2)
	{
		for (int num = p2 - 1; num >= 0; num--)
		{
			switch (p1.get_Chars(num))
			{
			case '>':
				while (num >= 0 && p1.get_Chars(num) != '<')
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

	private int GetPunctuationSequenceCount(string p1, int p2, out int p3)
	{
		p3 = -1;
		if (p2 < 0 || p2 >= p1.Length || "，。、；：！？…’”）〕〉》」』】〗〙〛,.;:!?%)]}>".IndexOf(p1.get_Chars(p2)) < 0)
		{
			return 0;
		}
		int num = 1;
		int num2 = FindPreviousContentCharacterIndex(p1, p2);
		while (num2 >= 0 && "，。、；：！？…’”）〕〉》」』】〗〙〛,.;:!?%)]}>".IndexOf(p1.get_Chars(num2)) >= 0)
		{
			num++;
			num2 = FindPreviousContentCharacterIndex(p1, num2);
		}
		if (num2 >= 0 && p1.get_Chars(num2) != '\n')
		{
			p3 = num2;
		}
		int num3 = FindNextContentCharacterIndex(p1, p2 + 1);
		while (num3 >= 0 && "，。、；：！？…’”）〕〉》」』】〗〙〛,.;:!?%)]}>".IndexOf(p1.get_Chars(num3)) >= 0)
		{
			num++;
			num3 = FindNextContentCharacterIndex(p1, num3 + 1);
		}
		return num;
	}

	private bool IsLineLeadingPunctuationSequence(int p1, int p2)
	{
		bool flag = false;
		for (int i = p1; i <= p2; i++)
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

	private int GetSourceCharacterIndex(int p1)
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
				if (num == p1)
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
			FinishInternal(p1: false);
		}
	}
}
