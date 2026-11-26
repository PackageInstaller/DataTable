using System.Collections.Generic;
using Lens.Framework.UI.Events;
using Lens.Framework.UI.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[ExecuteInEditMode]
[RequireComponent(typeof(LTextMeshProUGUI))]
public class LTextMeshProWriter : MonoBehaviour
{
	public const int Cmd_Stop = 2;

	public const int Cmd_ClearText = 3;

	public const int Cmd_ShowText = 4;

	[Header("打字机设置")]
	[Tooltip("单个字符占用时间间隔")]
	public float timeInterval = 0.05f;

	[Tooltip("单个字符从透明到完全显示的渐隐时间（秒）")]
	public float charFadeDuration = 0.5f;

	[HideInInspector]
	public UnityEvent2 onPlayComplete = new UnityEvent2();

	private LTextMeshProUGUI m_TextComponent;

	private bool m_IsPlaying;

	private float m_CurrentTime;

	private float m_TotalAnimationTime;

	private int m_CharacterCount;

	private bool m_ListenedTMPEvent;

	public float CurrentTime => m_CurrentTime;

	public bool IsPlaying => m_IsPlaying;

	private void Awake()
	{
		m_TextComponent = GetComponent<LTextMeshProUGUI>();
	}

	protected virtual void OnEnable()
	{
		if (!m_ListenedTMPEvent)
		{
			TMPro_EventManager.TEXT_CHANGED_EVENT.Add(OnTMPTextChanged);
			m_ListenedTMPEvent = true;
		}
	}

	protected virtual void OnDisable()
	{
		if (m_ListenedTMPEvent)
		{
			TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(OnTMPTextChanged);
			m_ListenedTMPEvent = false;
		}
	}

	private void OnTMPTextChanged(Object obj)
	{
		if (obj != m_TextComponent || !m_IsPlaying)
		{
			return;
		}
		TMP_TextInfo textInfo = m_TextComponent.textInfo;
		if (textInfo == null)
		{
			return;
		}
		int num = Mathf.Min(m_CharacterCount, textInfo.characterCount);
		if (num != 0)
		{
			for (int i = 0; i < num; i++)
			{
				SetCharacterAlpha(textInfo, i, m_CurrentTime, timeInterval);
			}
			m_TextComponent.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
		}
	}

	public void PlayText(string text)
	{
		if (m_TextComponent == null)
		{
			onPlayComplete?.Invoke();
			return;
		}
		m_TextComponent.text = text;
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_TextComponent.rectTransform);
		m_TextComponent.ForceMeshUpdate();
		m_CharacterCount = m_TextComponent.textInfo.characterCount;
		if (m_CharacterCount == 0)
		{
			onPlayComplete?.Invoke();
			return;
		}
		m_TotalAnimationTime = (float)m_CharacterCount * timeInterval + charFadeDuration;
		OnStartPlay();
	}

	public void Replay()
	{
		if (!(m_TextComponent == null))
		{
			PlayText(m_TextComponent.text);
		}
	}

	public void SetPause(bool pause)
	{
		m_IsPlaying = !pause;
	}

	public void SetWriteTo(int index)
	{
		m_CurrentTime = (float)index * timeInterval;
	}

	public void StopText()
	{
		m_IsPlaying = false;
	}

	public void ShowText()
	{
		StopText();
		OnStopPlay();
	}

	public void SetText(string text)
	{
		StopText();
		if (m_TextComponent != null)
		{
			m_TextComponent.text = text;
		}
	}

	public void ClearText()
	{
		StopText();
		m_IsPlaying = false;
		if (m_TextComponent != null)
		{
			m_TextComponent.text = string.Empty;
		}
	}

	private void Update()
	{
		if (!m_IsPlaying)
		{
			return;
		}
		m_CurrentTime += Time.deltaTime;
		if (m_CurrentTime >= m_TotalAnimationTime)
		{
			OnStopPlay();
			return;
		}
		TMP_TextInfo textInfo = m_TextComponent.textInfo;
		for (int i = 0; i < m_CharacterCount; i++)
		{
			SetCharacterAlpha(textInfo, i, m_CurrentTime, timeInterval);
		}
		List<ITextMeshProWriterPlay> list = ListPool2<ITextMeshProWriterPlay>.Get();
		GetComponents(list);
		foreach (ITextMeshProWriterPlay item in list)
		{
			item.OnPlay(this);
		}
		ListPool2<ITextMeshProWriterPlay>.Release(list);
		m_TextComponent.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
	}

	private void OnDestroy()
	{
		onPlayComplete?.RemoveAllListeners();
	}

	public void SetCharacterAlpha(TMP_TextInfo textInfo, int index, float deltaTime, float speedPerChar)
	{
		float alpha = Mathf.Clamp01((deltaTime - (float)index * speedPerChar) / charFadeDuration);
		LTextMeshProUtilty.SetCharacterAlpha(textInfo, index, alpha);
	}

	public void SetAllCharactersAlpha(LTextMeshProUGUI tmp, byte alpha, bool submit = true)
	{
		if (tmp == null)
		{
			return;
		}
		TMP_TextInfo textInfo = tmp.textInfo;
		int characterCount = textInfo.characterCount;
		for (int i = 0; i < characterCount; i++)
		{
			TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[i];
			if (tMP_CharacterInfo.isVisible)
			{
				int materialReferenceIndex = tMP_CharacterInfo.materialReferenceIndex;
				Color32[] colors = textInfo.meshInfo[materialReferenceIndex].colors32;
				for (int j = 0; j < colors.Length; j++)
				{
					Color color = colors[j];
					color.a = (int)alpha;
					colors[j] = color;
				}
			}
		}
		if (submit)
		{
			tmp.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
		}
	}

	private void OnStartPlay()
	{
		m_CurrentTime = 0f;
		m_IsPlaying = true;
		m_TextComponent.SetAllCharactersAlpha(0, submit: false);
		List<ITextMeshProWriterPlay> list = ListPool2<ITextMeshProWriterPlay>.Get();
		GetComponents(list);
		foreach (ITextMeshProWriterPlay item in list)
		{
			item.OnStartPlay(this);
		}
		ListPool2<ITextMeshProWriterPlay>.Release(list);
		m_TextComponent.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
	}

	private void OnStopPlay()
	{
		m_CurrentTime = m_TotalAnimationTime;
		m_IsPlaying = false;
		m_TextComponent.SetAllCharactersAlpha(1, submit: false);
		onPlayComplete?.Invoke();
		List<ITextMeshProWriterPlay> list = ListPool2<ITextMeshProWriterPlay>.Get();
		GetComponents(list);
		foreach (ITextMeshProWriterPlay item in list)
		{
			item.OnStopPlay(this);
		}
		ListPool2<ITextMeshProWriterPlay>.Release(list);
		m_TextComponent.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
	}
}
