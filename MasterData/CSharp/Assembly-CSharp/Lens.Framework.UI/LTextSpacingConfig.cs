using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Lens.Framework.UI;

[CreateAssetMenu(fileName = "NewTextSpacingConfig", menuName = "CreateCustomAsset/字符间距配置表")]
public class LTextSpacingConfig : ScriptableObject
{
	[SerializeField]
	private List<char> _characters = new List<char>();

	[SerializeField]
	private float[] _matrixData;

	[SerializeField]
	private List<CharAdditionalParams> _additionalParams = new List<CharAdditionalParams>();

	public List<char> Characters => _characters;

	public List<CharAdditionalParams> AdditionalParams => _additionalParams;

	public float GetValue(int i, int j)
	{
		return _matrixData[i * _characters.Count + j];
	}

	public void SetValue(int i, int j, float value)
	{
		_matrixData[i * _characters.Count + j] = value;
	}

	public CharAdditionalParams GetAdditionalParams(char c)
	{
		CharAdditionalParams charAdditionalParams = _additionalParams.FirstOrDefault((CharAdditionalParams p) => p.character == c);
		if (charAdditionalParams == null)
		{
			charAdditionalParams = new CharAdditionalParams(c);
			_additionalParams.Add(charAdditionalParams);
		}
		return charAdditionalParams;
	}

	public void SetAdditionalParams(char c, float param1, float param2)
	{
		CharAdditionalParams additionalParams = GetAdditionalParams(c);
		additionalParams.m_leftMargin = param1;
		additionalParams.m_RightMargin = param2;
	}

	public float GetValueByChars(char first, char second)
	{
		int num = _characters.IndexOf(first);
		int num2 = _characters.IndexOf(second);
		if (num >= 0 && num2 >= 0 && num < _characters.Count && num2 < _characters.Count)
		{
			return GetValue(num, num2);
		}
		return 1f;
	}

	public void ResizeMatrix()
	{
		int count = _characters.Count;
		int num = count * count;
		if (_matrixData != null && _matrixData.Length == num)
		{
			return;
		}
		float[] array = new float[num];
		if (_matrixData != null)
		{
			int num2 = (int)Mathf.Sqrt(_matrixData.Length);
			int num3 = Mathf.Min(num2, count);
			for (int i = 0; i < num3; i++)
			{
				for (int j = 0; j < num3; j++)
				{
					array[i * count + j] = _matrixData[i * num2 + j];
				}
			}
		}
		for (int k = 0; k < count; k++)
		{
			for (int l = 0; l < count; l++)
			{
				if (k >= count || l >= count || array[k * count + l] == 0f)
				{
					array[k * count + l] = 1f;
				}
			}
		}
		_matrixData = array;
	}
}
