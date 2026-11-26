using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[DisallowMultipleComponent]
public class LTextTypeWriter : BaseMeshEffect, ITextWriter, ITextEffect
{
	public const int Cmd_Stop = 2;

	public const int Cmd_ClearText = 3;

	public const int Cmd_ShowText = 4;

	[SerializeField]
	[Tooltip("每个字的出现间隔")]
	public float timeInterval = 0.05f;

	[SerializeField]
	[Tooltip("每个字渐显速度")]
	public float alphaSpeed = 0.5f;

	[SerializeField]
	private Text m_textComponent;

	private LRichText m_richText;

	private List<int> m_rubyStartList = new List<int>();

	private int m_loopTimes;

	private int m_textIndex;

	private UIVertex m_vertex;

	private float m_timeCount;

	private float m_charTime;

	private float m_startTime;

	private int m_state;

	private int m_alphaIndex;

	private List<float> m_vertList = new List<float>();

	private bool m_aniComplete;

	private int m_charLen;

	private int m_vertexCountPerChar;

	private bool m_hasInit;

	private bool m_inPaused;

	private float m_pauseTime;

	[SerializeField]
	private TextAnimationEvent m_onPlayComplete = new TextAnimationEvent();

	public MonoBehaviour ThisMono => this;

	public bool Paused { get; private set; }

	public Text TextComponent
	{
		get
		{
			if (m_textComponent == null)
			{
				m_textComponent = gameObject.GetComponent<Text>();
				m_textIndex = 0;
				m_textComponent.text = "";
			}
			return m_textComponent;
		}
	}

	public TextAnimationEvent onPlayComplete
	{
		get
		{
			return m_onPlayComplete;
		}
		set
		{
			m_onPlayComplete = value;
		}
	}

	public void SetPause(bool ifPause)
	{
		if (Paused != ifPause)
		{
			Paused = ifPause;
			if (ifPause)
			{
				m_pauseTime = Time.time;
				return;
			}
			float num = Time.time - m_pauseTime;
			m_pauseTime = 0f;
			m_startTime += num;
		}
	}

	public override void ModifyMesh(VertexHelper vh)
	{
		if (!IsActive() || m_state == 0)
		{
			return;
		}
		if (m_state == 1)
		{
			m_charLen = TextComponent.cachedTextGenerator.vertexCount / 4;
			if (m_charLen > 0)
			{
				m_vertexCountPerChar = vh.currentVertCount / m_charLen;
				for (int i = 0; i < vh.currentVertCount; i++)
				{
					vh.PopulateUIVertex(ref m_vertex, i);
					Color color = m_vertex.color;
					color.a = 0f;
					m_vertex.color = color;
					vh.SetUIVertex(m_vertex, i);
				}
			}
			m_state = 2;
			return;
		}
		int num = 0;
		int charLen = m_charLen;
		for (int j = 0; j < charLen && j < m_vertList.Count; j++)
		{
			float a = m_vertList.get_Item(j);
			for (int k = 0; k < m_vertexCountPerChar; k++)
			{
				vh.PopulateUIVertex(ref m_vertex, num);
				Color color2 = m_vertex.color;
				color2.a = a;
				m_vertex.color = color2;
				vh.SetUIVertex(m_vertex, num);
				num++;
			}
		}
		if (m_alphaIndex >= charLen && m_state > 0)
		{
			m_state = 0;
			m_aniComplete = true;
		}
	}

	protected override void Awake()
	{
		m_textComponent = gameObject.GetComponent<Text>();
		m_textIndex = 0;
		m_textComponent.text = "";
	}

	protected virtual void Update()
	{
		if (Paused)
		{
			return;
		}
		if (m_state == 2)
		{
			if (!m_hasInit)
			{
				m_hasInit = true;
				if (m_vertList.Count > m_charLen)
				{
					m_vertList.RemoveRange(m_charLen, m_vertList.Count - m_charLen);
				}
				for (int i = 0; i < m_charLen; i++)
				{
					if (i < m_vertList.Count)
					{
						m_vertList.set_Item(i, 0f);
					}
					else
					{
						m_vertList.Add(0f);
					}
				}
			}
			DoText();
			DoAlphaText();
		}
		if (m_aniComplete)
		{
			m_aniComplete = false;
			m_onPlayComplete.Invoke();
		}
	}

	public void Play()
	{
		ShowText();
	}

	public void Stop()
	{
		m_state = 0;
	}

	public void PlayText(string contents = null)
	{
		if (!TextComponent)
		{
			return;
		}
		if (m_state > 0)
		{
			Stop();
		}
		if (contents == null)
		{
			return;
		}
		m_richText = TextComponent as LRichText;
		if ((bool)m_richText)
		{
			m_richText.richText = contents;
			m_rubyStartList.Clear();
			List<LRichText.RubyTagInfo> rubyTagInfos = m_richText.GetRubyTagInfos();
			if (rubyTagInfos != null)
			{
				for (int i = 0; i < rubyTagInfos.Count; i++)
				{
					LRichText.RubyTagInfo rubyTagInfo = rubyTagInfos.get_Item(i);
					m_rubyStartList.Add(rubyTagInfo.startIndexWithoutRichTag);
					m_richText.ClearRubyTextByIndex(i);
				}
			}
		}
		else
		{
			TextComponent.text = contents;
		}
		m_hasInit = false;
		m_alphaIndex = 0;
		m_state = 1;
		m_textIndex = 0;
		m_startTime = Time.time;
		graphic.SetVerticesDirty();
	}

	public void SetText(string t)
	{
		if ((bool)TextComponent)
		{
			TextComponent.text = t;
		}
	}

	public void ClearText()
	{
		if ((bool)TextComponent)
		{
			TextComponent.text = "";
			Stop();
		}
	}

	public void ShowText()
	{
		if ((bool)TextComponent && m_hasInit)
		{
			m_alphaIndex = m_charLen;
			m_textIndex = m_charLen;
			for (int i = 0; i < m_vertList.Count; i++)
			{
				m_vertList.set_Item(i, 1f);
			}
			graphic.SetVerticesDirty();
		}
	}

	private void DoText()
	{
		int charLen = m_charLen;
		if (m_textIndex >= charLen)
		{
			return;
		}
		m_loopTimes = 0;
		int num = Mathf.CeilToInt((Time.time - m_startTime - 0.001f) / timeInterval);
		int num2 = num - m_textIndex;
		if (num2 > 0)
		{
			if ((bool)m_richText)
			{
				for (int i = 0; i < m_rubyStartList.Count && m_rubyStartList.get_Item(i) <= num; i++)
				{
					if (m_richText.PlayRubyTextByIndex(i))
					{
						m_rubyStartList.RemoveAt(i--);
					}
				}
			}
			m_textIndex = num;
			m_loopTimes += num2;
		}
		if (m_inPaused && !Paused)
		{
			m_inPaused = false;
			m_loopTimes = 1;
		}
	}

	private void DoAlphaText()
	{
		if (m_charLen <= 0)
		{
			graphic.SetVerticesDirty();
			return;
		}
		m_timeCount = Time.time;
		bool flag = false;
		for (int i = m_alphaIndex; i < m_textIndex && i < m_charLen; i++)
		{
			float num = m_vertList.get_Item(i);
			num += alphaSpeed;
			flag = true;
			if (num >= 1f)
			{
				m_alphaIndex++;
				num = 1f;
			}
			m_vertList.set_Item(i, num);
		}
		if (flag)
		{
			graphic.SetVerticesDirty();
		}
	}

	protected override void OnDestroy()
	{
		m_onPlayComplete?.RemoveAllListeners();
		base.OnDestroy();
	}
}
