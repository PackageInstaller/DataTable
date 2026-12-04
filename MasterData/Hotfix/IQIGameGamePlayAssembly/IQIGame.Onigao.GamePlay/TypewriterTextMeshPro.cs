using TMPro;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class TypewriterTextMeshPro : TextMeshProUGUI
{
	private float _time;

	private int _visibleCharacters;

	private int _totalCharacters;

	private float _characterStep = 0.1f;

	public string typewriterText
	{
		set
		{
			text = value;
			_time = 0f;
			ForceMeshUpdate();
			TMP_TextInfo tMP_TextInfo = textInfo;
			_totalCharacters = tMP_TextInfo.characterCount;
			for (int i = 0; i < _totalCharacters; i++)
			{
				int materialReferenceIndex = tMP_TextInfo.characterInfo[i].materialReferenceIndex;
				int vertexIndex = tMP_TextInfo.characterInfo[i].vertexIndex;
				Color32[] colors = tMP_TextInfo.meshInfo[materialReferenceIndex].colors32;
				Color32 color = new Color32(colors[vertexIndex].r, colors[vertexIndex].g, colors[vertexIndex].b, 0);
				for (int j = 0; j < 4; j++)
				{
					colors[vertexIndex + j] = color;
				}
			}
			_visibleCharacters = 0;
			UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (_totalCharacters <= _visibleCharacters)
		{
			return;
		}
		_time += deltaTime;
		if (!(_time < _characterStep))
		{
			_time -= _characterStep;
			int visibleCharacters = _visibleCharacters;
			int materialReferenceIndex = textInfo.characterInfo[visibleCharacters].materialReferenceIndex;
			int vertexIndex = textInfo.characterInfo[visibleCharacters].vertexIndex;
			Color32[] colors = textInfo.meshInfo[materialReferenceIndex].colors32;
			Color32 color = new Color32(colors[vertexIndex].r, colors[vertexIndex].g, colors[vertexIndex].b, byte.MaxValue);
			for (int i = 0; i < 4; i++)
			{
				colors[vertexIndex + i] = color;
			}
			UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
			_visibleCharacters++;
		}
	}
}
