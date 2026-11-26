using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LTextMeshProShake : MonoBehaviour, IMeshModifier
{
	private LTextMeshProUGUI _mainText;

	private TMP_MeshInfo[] cachedMeshInfo;

	private TextPreprocessor textPreprocessor;

	private float curTime;

	[Header("抖动设置")]
	[Tooltip("抖动强度")]
	public float amplitude = 10f;

	[Tooltip("抖动频率")]
	public float frequency = 1f;

	[Header("每个字符的噪声偏移，避免一起同步运动")]
	public float charNoiseOffset = 0.25f;

	protected void Awake()
	{
		_mainText = GetComponent<LTextMeshProUGUI>();
		textPreprocessor = _mainText.textPreprocessor as TextPreprocessor;
		if (textPreprocessor == null)
		{
			textPreprocessor = new TextPreprocessor();
			_mainText.textPreprocessor = textPreprocessor;
		}
		textPreprocessor.AddCustomRichLabel("shake");
	}

	protected void Update()
	{
		List<TextPreprocessor.CustomRichResult> customRichResult = textPreprocessor.GetCustomRichResult("shake");
		if (customRichResult == null || customRichResult.Count == 0)
		{
			return;
		}
		TMP_TextInfo textInfo = _mainText.textInfo;
		int characterCount = textInfo.characterCount;
		if (characterCount == 0)
		{
			return;
		}
		if (!IsCachedMeshInfoValid(textInfo))
		{
			cachedMeshInfo = textInfo.CopyMeshInfoVertexData();
			return;
		}
		curTime += Time.deltaTime * frequency;
		if (curTime > 100000f)
		{
			curTime -= 100000f;
		}
		for (int i = 0; i < textInfo.meshInfo.Length; i++)
		{
			Vector3[] vertices = cachedMeshInfo[i].vertices;
			Vector3[] vertices2 = textInfo.meshInfo[i].vertices;
			Array.Copy(vertices, vertices2, vertices.Length);
		}
		foreach (TextPreprocessor.CustomRichResult item in customRichResult)
		{
			int num = Mathf.Clamp(item.from, 0, characterCount - 1);
			int num2 = Mathf.Clamp(item.to, 0, characterCount - 1);
			for (int j = num; j <= num2; j++)
			{
				TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[j];
				if (tMP_CharacterInfo.isVisible)
				{
					int materialReferenceIndex = tMP_CharacterInfo.materialReferenceIndex;
					int vertexIndex = tMP_CharacterInfo.vertexIndex;
					Vector3[] vertices3 = textInfo.meshInfo[materialReferenceIndex].vertices;
					float x = Mathf.PerlinNoise((float)j * charNoiseOffset, curTime) - 0.5f;
					float y = Mathf.PerlinNoise((float)j * charNoiseOffset + 100f, curTime) - 0.5f;
					Vector3 vector = new Vector3(x, y, 0f) * amplitude;
					vertices3[vertexIndex] += vector;
					vertices3[vertexIndex + 1] += vector;
					vertices3[vertexIndex + 2] += vector;
					vertices3[vertexIndex + 3] += vector;
				}
			}
		}
		for (int k = 1; k < textInfo.meshInfo.Length; k++)
		{
			textInfo.meshInfo[k].ClearUnusedVertices();
		}
		_mainText.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
	}

	private bool IsCachedMeshInfoValid(TMP_TextInfo textInfo)
	{
		if (cachedMeshInfo == null || cachedMeshInfo.Length != textInfo.meshInfo.Length)
		{
			return false;
		}
		for (int i = 0; i < textInfo.meshInfo.Length; i++)
		{
			Vector3[] vertices = cachedMeshInfo[i].vertices;
			Vector3[] vertices2 = textInfo.meshInfo[i].vertices;
			if (vertices == null || vertices2 == null || vertices.Length != vertices2.Length)
			{
				return false;
			}
		}
		return true;
	}

	public void ModifyMesh(Mesh mesh)
	{
	}

	public void ModifyMesh(VertexHelper verts)
	{
		if (_mainText != null)
		{
			cachedMeshInfo = _mainText.textInfo.CopyMeshInfoVertexData();
		}
	}
}
