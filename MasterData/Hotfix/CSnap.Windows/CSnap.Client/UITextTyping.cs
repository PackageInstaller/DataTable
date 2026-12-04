#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using TMPro;
using UnityEngine;

namespace CSnap.Client;

[RequireComponent(typeof(UITextMeshPro))]
public class UITextTyping : MonoBehaviour
{
	[SerializeField]
	public UITextMeshPro uiTextMeshPro;

	public float typingSpeed = 0.3f;

	private string currentShowText;

	private int currentCharIndex;

	private bool isTyping;

	private float timer;

	private List<string> stopStrings = new List<string>();

	private int currentStartActionIndex;

	private Action<int> whenStartNextWordAction;

	private Action<string, int, bool> onTypeNewCharacter;

	public UITextMeshPro UITextMeshPro
	{
		get
		{
			if (uiTextMeshPro == null)
			{
				uiTextMeshPro = GetComponent<UITextMeshPro>();
			}
			return uiTextMeshPro;
		}
	}

	public bool IsTyping => isTyping;

	public void SetStopStrings(string stop)
	{
		if (!stopStrings.Contains(stop))
		{
			stopStrings.Add(stop);
		}
	}

	public void SetStopStrings(List<string> stops)
	{
		stopStrings = stops;
	}

	public void SetStopAction(Action<int> action)
	{
		whenStartNextWordAction = action;
	}

	public void SetOnTypeNewCharacterAction(Action<string, int, bool> action)
	{
		onTypeNewCharacter = action;
	}

	public void ShowTyping()
	{
		if (string.IsNullOrEmpty(UITextMeshPro.text))
		{
			CSnapLogInstance.Error("[UITextTyping] UITextMeshPro.text is null or empty. Stop Typing");
		}
		else
		{
			ShowTyping(UITextMeshPro.text);
		}
	}

	public void ShowTyping(string content)
	{
		if (currentShowText != content)
		{
			currentShowText = content;
			UITextMeshPro.text = currentShowText;
			UITextMeshPro.ForceMeshUpdate();
		}
		StartTyping();
	}

	public void StopTyping()
	{
		isTyping = false;
	}

	private void StartTyping()
	{
		currentStartActionIndex = 0;
		currentCharIndex = 0;
		timer = 0f;
		isTyping = true;
		ResetCharactersAlpha();
		whenStartNextWordAction?.Invoke(currentStartActionIndex);
	}

	public void QuickTyping()
	{
		timer = 0f;
		isTyping = false;
		int num = CalculateNextStopIndex();
		for (int i = currentCharIndex; i < num; i++)
		{
			SetSingleCharacterAlpha(i, byte.MaxValue);
		}
		currentStartActionIndex++;
		whenStartNextWordAction?.Invoke(currentStartActionIndex);
		currentCharIndex = num + 1;
		isTyping = true;
	}

	private void ResetCharactersAlpha()
	{
		if (UITextMeshPro.textInfo != null && UITextMeshPro.textInfo.characterCount > 0)
		{
			for (int i = 0; i < UITextMeshPro.textInfo.characterCount; i++)
			{
				SetSingleCharacterAlpha(i, 0);
			}
		}
	}

	private void Update()
	{
		if (!isTyping || UITextMeshPro.textInfo == null || typingSpeed <= 0f)
		{
			return;
		}
		timer += Time.deltaTime;
		while (timer >= typingSpeed)
		{
			if (currentCharIndex < UITextMeshPro.textInfo.characterCount)
			{
				bool flag = CheckForStopStrings();
				if (flag)
				{
					currentStartActionIndex++;
					whenStartNextWordAction?.Invoke(currentStartActionIndex);
				}
				else
				{
					timer -= typingSpeed;
				}
				SetSingleCharacterAlpha(currentCharIndex, byte.MaxValue);
				currentCharIndex++;
				onTypeNewCharacter?.Invoke(currentShowText, currentCharIndex, flag);
				if (flag)
				{
					break;
				}
			}
			else
			{
				isTyping = false;
				timer = 0f;
			}
		}
	}

	private bool CheckForStopStrings()
	{
		foreach (string stopString in stopStrings)
		{
			if (currentCharIndex + stopString.Length <= currentShowText.Length && currentShowText.Substring(currentCharIndex, stopString.Length) == stopString)
			{
				return true;
			}
		}
		return false;
	}

	private int CalculateNextStopIndex()
	{
		int num = currentShowText.Length;
		if (num <= currentCharIndex)
		{
			return num;
		}
		foreach (string stopString in stopStrings)
		{
			int num2 = currentShowText.IndexOf(stopString, currentCharIndex);
			if (num2 != -1 && num2 < num)
			{
				num = num2;
			}
		}
		return num;
	}

	private void SetSingleCharacterAlpha(int index, byte newAlpha)
	{
		if (UITextMeshPro.textInfo == null || index >= UITextMeshPro.textInfo.characterCount)
		{
			return;
		}
		TMP_CharacterInfo tMP_CharacterInfo = UITextMeshPro.textInfo.characterInfo[index];
		int materialReferenceIndex = tMP_CharacterInfo.materialReferenceIndex;
		int vertexIndex = tMP_CharacterInfo.vertexIndex;
		if (materialReferenceIndex >= UITextMeshPro.textInfo.meshInfo.Length)
		{
			return;
		}
		TMP_MeshInfo tMP_MeshInfo = UITextMeshPro.textInfo.meshInfo[materialReferenceIndex];
		if (vertexIndex >= 0 && vertexIndex + 3 < tMP_MeshInfo.colors32.Length)
		{
			for (int i = 0; i < 4; i++)
			{
				Color32 color = tMP_MeshInfo.colors32[vertexIndex + i];
				color.a = newAlpha;
				tMP_MeshInfo.colors32[vertexIndex + i] = color;
			}
			UITextMeshPro.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
		}
	}

	public Vector3 CalculateCharacterPosition(int charIndex)
	{
		if (UITextMeshPro.textInfo == null || charIndex >= UITextMeshPro.textInfo.characterCount)
		{
			return Vector3.zero;
		}
		TMP_CharacterInfo tMP_CharacterInfo = UITextMeshPro.textInfo.characterInfo[charIndex];
		for (int i = 0; i < UITextMeshPro.textInfo.lineCount; i++)
		{
			TMP_LineInfo tMP_LineInfo = UITextMeshPro.textInfo.lineInfo[i];
			if (charIndex >= tMP_LineInfo.firstCharacterIndex && charIndex <= tMP_LineInfo.lastCharacterIndex)
			{
				float x = ((!tMP_CharacterInfo.isVisible) ? (tMP_CharacterInfo.origin + (tMP_CharacterInfo.xAdvance - tMP_CharacterInfo.origin)) : (tMP_CharacterInfo.bottomLeft.x + (tMP_CharacterInfo.topRight.x - tMP_CharacterInfo.bottomLeft.x)));
				float baseline = tMP_LineInfo.baseline;
				return UITextMeshPro.transform.TransformPoint(new Vector3(x, baseline, 0f));
			}
		}
		return UITextMeshPro.transform.TransformPoint(new Vector3(tMP_CharacterInfo.origin, UITextMeshPro.textInfo.lineInfo[0].baseline, 0f));
	}
}
