using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellMusicGameNote : UIModule
{
	private const string SELF_RECT = "selfRect";

	private const string NOTE_RECT = "noteRect";

	private const string NOTE_RECT_R = "noteRectR";

	private const string NOTE_LINE = "noteLine";

	private const string GLOW_LINE = "glowLine";

	private const string ANIM = "anim";

	private RectTransform m_selfRect;

	private RectTransform m_noteRect;

	private RectTransform m_noteRectR;

	private LineRenderer m_noteLine;

	private LineRenderer m_glowLine;

	private Animation m_anim;

	private const string ANIM_LONG_CLICK = "anim_musicgame_celllongnote_click";

	private const string ANIM_LONG_INIT = "anim_musicgame_celllongnote_init";

	private const string ANIM_LONG_WRONG_MISS = "anim_musicgame_celllongnote_wrong";

	private const string ANIM_SINGLE_WRONG = "anim_musicgame_cell_wrong";

	private const string ANIM_SINGLE_INIT = "anim_musicgame_cell_init";

	private const int WRONG_ANIM_TIME_MS = 300;

	private bool m_IsLongNote;

	private float m_BarHalfHeight;

	private EMusicGameNoteUIType m_NoteType = EMusicGameNoteUIType.Max;

	private float m_NoteTime;

	private float m_NoteDuration;

	private float m_NoteEndTime;

	private float m_LastPosX;

	private float m_LastLength;

	private Vector3[] m_LinePositionsCache;

	private int m_MaxSampledPointCount;

	private uint m_RecycleDelayHandler;

	private float C_SAMPLE_POS_TOO_CLOSE_CULLING_DISTANCE = 5f;

	public bool IsLongNote => m_IsLongNote;

	public EMusicGameNoteUIType NoteUIType => m_NoteType;

	public float LastPosX => m_LastPosX;

	public float LastLength => m_LastLength;

	public float NoteTime => m_NoteTime;

	public float NoteDuration => m_NoteDuration;

	public float NoteEndTime => m_NoteEndTime;

	public bool IsRecycling => m_RecycleDelayHandler != 0;

	public Vector2 FirstNoteAnchoredPosition
	{
		get
		{
			if (!m_IsLongNote)
			{
				return m_selfRect.anchoredPosition;
			}
			return new Vector2(m_selfRect.anchoredPosition.x + m_BarHalfHeight, m_selfRect.anchoredPosition.y + m_noteRect.anchoredPosition.y);
		}
	}

	public Vector2 LastAnchoredPosition
	{
		get
		{
			if (!m_IsLongNote)
			{
				return m_selfRect.anchoredPosition;
			}
			return new Vector2(m_selfRect.anchoredPosition.x + m_LastLength + m_BarHalfHeight, m_selfRect.anchoredPosition.y + m_noteRectR.anchoredPosition.y);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_selfRect = bind.GetComponent<RectTransform>("selfRect");
		m_noteRect = bind.GetComponent<RectTransform>("noteRect");
		m_noteRectR = bind.GetComponent<RectTransform>("noteRectR");
		m_noteLine = bind.GetComponent<LineRenderer>("noteLine");
		m_glowLine = bind.GetComponent<LineRenderer>("glowLine");
		m_anim = bind.GetComponent<Animation>("anim");
	}

	public override void Created()
	{
		m_IsLongNote = m_selfRect != m_noteRect;
		m_BarHalfHeight = m_selfRect.rect.height * 0.5f;
		if (m_noteLine != null)
		{
			m_noteLine.positionCount = 100;
			m_LinePositionsCache = new Vector3[100];
			m_MaxSampledPointCount = 98;
		}
		if (m_glowLine != null)
		{
			m_glowLine.positionCount = 100;
		}
	}

	public void SetName(string name)
	{
		m_selfRect.gameObject.name = name;
	}

	public void SetActive(bool active)
	{
		m_selfRect.gameObject.SetActive(active);
	}

	public void SetAlphaValue(int value)
	{
		m_selfRect.GetComponent<CanvasGroup>().alpha = value;
	}

	public void SetParent(RectTransform parent, bool lastSibling = false)
	{
		m_selfRect.SetParent(parent);
		if (lastSibling)
		{
			m_selfRect.SetAsLastSibling();
		}
	}

	public void SetNoteType(EMusicGameNoteUIType noteType)
	{
		m_NoteType = noteType;
	}

	public void SetNoteTimeAndDuration(float time, float duration)
	{
		m_NoteTime = time;
		m_NoteDuration = duration;
		m_NoteEndTime = time + duration;
	}

	public void SetPositionX(float x)
	{
		float num = x;
		if (m_IsLongNote)
		{
			num -= m_BarHalfHeight;
		}
		m_selfRect.localPosition = new Vector3(num, m_selfRect.localPosition.y, m_selfRect.localPosition.z);
	}

	public void SetSingleNoteTransform(float x, float y)
	{
		m_LastPosX = x;
		m_selfRect.localPosition = new Vector3(x, y, m_selfRect.localPosition.z);
	}

	public void SetLongNoteTransform(float x, float y0, float y1, float length, in Vector3[] sampledPoints, int startIndex, int endIndex)
	{
		m_LastPosX = x;
		m_LastLength = length;
		float x2 = x - m_BarHalfHeight;
		m_selfRect.localPosition = new Vector3(x2, 0f, 0f);
		float x3 = length + 2f * m_BarHalfHeight;
		m_selfRect.sizeDelta = new Vector2(x3, m_selfRect.sizeDelta.y);
		m_noteRect.anchoredPosition = new Vector3(m_noteRect.anchoredPosition.x, y0);
		m_noteRectR.anchoredPosition = new Vector3(m_noteRectR.anchoredPosition.x, y1);
		Vector3 vector = new Vector3(m_BarHalfHeight, y0, 0f);
		Vector3 vector2 = new Vector3(length + m_BarHalfHeight, y1, 0f);
		int num = Mathf.Clamp(endIndex - startIndex, 0, m_MaxSampledPointCount);
		int num2 = num + 2;
		m_LinePositionsCache[0] = vector;
		for (int i = 0; i < num; i++)
		{
			int num3 = i + 1;
			int num4 = startIndex + i;
			Vector3 vector3 = sampledPoints[num4] - new Vector3(m_selfRect.localPosition.x, 0f, 0f);
			m_LinePositionsCache[num3] = vector3;
		}
		if (vector2.x - m_LinePositionsCache[num].x < C_SAMPLE_POS_TOO_CLOSE_CULLING_DISTANCE)
		{
			m_LinePositionsCache[num] = vector2;
			num2--;
		}
		else
		{
			m_LinePositionsCache[num + 1] = vector2;
		}
		if (m_noteLine.positionCount != num2)
		{
			m_noteLine.positionCount = num2;
		}
		m_noteLine.SetPositions(m_LinePositionsCache);
		if (m_glowLine.positionCount != num2)
		{
			m_glowLine.positionCount = num2;
		}
		m_glowLine.SetPositions(m_LinePositionsCache);
	}

	public void SetLength(float length)
	{
		if (m_IsLongNote)
		{
			float x = length + m_BarHalfHeight * 2f;
			m_selfRect.sizeDelta = new Vector2(x, m_selfRect.sizeDelta.y);
		}
	}

	public void PlayInitAnim()
	{
		m_anim.Play(m_IsLongNote ? "anim_musicgame_celllongnote_init" : "anim_musicgame_cell_init");
	}

	public void PlayWrongMissAnim(Action<CellMusicGameNoteDelayRecycleData> callback)
	{
		m_anim.Stop();
		m_anim.Play(m_IsLongNote ? "anim_musicgame_celllongnote_wrong" : "anim_musicgame_cell_wrong");
		m_RecycleDelayHandler = InvokeManager.Call(callback, new CellMusicGameNoteDelayRecycleData(this), 300);
	}

	public void PlayLongPressAnim()
	{
		if (m_IsLongNote)
		{
			m_anim.Play("anim_musicgame_celllongnote_click");
		}
	}

	public void OnRecycle(bool needCancelHandler = false)
	{
		if (needCancelHandler && m_RecycleDelayHandler != 0)
		{
			InvokeManager.Cancel(m_RecycleDelayHandler);
		}
		m_RecycleDelayHandler = 0u;
		m_LastPosX = 0f;
		m_LastLength = 0f;
	}
}
