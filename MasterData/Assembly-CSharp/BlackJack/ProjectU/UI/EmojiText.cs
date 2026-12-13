using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EmojiText : Text
{
	public class PosStringTuple
	{
		public int pos;

		public int expressionKey;

		public PosStringTuple(int _1, int _1)
		{
			pos = ((_1 >= 0) ? _1 : 0);
			expressionKey = _1;
		}
	}

	protected string m_content;

	private string m_emSpace;

	private string m_regexParamStr;

	private int m_richTextIndexOffSet;

	private float m_fontSize;

	private float m_offsetX;

	private float m_offsetY;

	private Image m_imageToClone;

	private List<UIVertex> m_listUIVertex = new List<UIVertex>();

	public void Init(SmallExpressionParseDesc _1, Image _1)
	{
		m_imageToClone = _1;
		int count = ConfigDataLoader.Instance.GetAllConfigDataSmallExpressionInfo().Count;
		m_emSpace = $"<size={_1.m_emSpace}>\u2001</size>";
		m_richTextIndexOffSet = m_emSpace.Length;
		m_regexParamStr = string.Format("{0}[0-9]{1}{2}{3}", "#", "{1,", count.ToString().Length, "}");
		m_fontSize = _1.m_emSpace;
		m_offsetX = _1.m_offsetX;
		m_offsetY = _1.m_offsetY;
	}

	public void SetContent(string _1)
	{
		_1 = _1.Replace("\r\n", "");
		_1 = _1.Replace("\n", "");
		ParseEmoji(_1, out var _2);
		text = _2;
		m_content = _1;
		SetVerticesDirty();
	}

	protected override void OnPopulateMesh(VertexHelper _1)
	{
		base.OnPopulateMesh(_1);
		if (!string.IsNullOrEmpty(m_content))
		{
			_1.GetUIVertexStream(m_listUIVertex);
			if (gameObject.activeInHierarchy)
			{
				StartCoroutine(SetUITextWithSmallExpression(this, m_content));
			}
		}
	}

	private IEnumerator SetUITextWithSmallExpression(Text _1, string _1)
	{
		yield return null;
		List<PosStringTuple> list = ParseEmoji(_1, out var _2);
		_1.text = _2;
		List<Image> list2 = new List<Image>();
		foreach (Transform item in _1.transform)
		{
			if (!(item == _1.transform))
			{
				item.gameObject.SetActive(value: false);
				Image component = item.GetComponent<Image>();
				if (component != null)
				{
					list2.Add(component);
				}
			}
		}
		if (_1.transform.childCount < list.Count)
		{
			for (int num = list.Count - _1.transform.childCount; num > 0; num--)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_imageToClone.gameObject);
				gameObject.SetActive(value: false);
				gameObject.transform.SetParent(_1.transform, worldPositionStays: false);
				gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(m_fontSize, m_fontSize);
				list2.Add(gameObject.GetComponent<Image>());
			}
		}
		TextGenerator textGenerator = _1.cachedTextGeneratorForLayout;
		if (textGenerator == null || textGenerator.vertexCount == 0)
		{
			_ = _1.cachedTextGenerator;
		}
		for (int i = 0; i < list.Count; i++)
		{
			int num2 = list.get_Item(i).pos * 6;
			if (m_listUIVertex.Count > num2)
			{
				Image image = list2.get_Item(i);
				Vector3 localPosition = new Vector3(m_listUIVertex.get_Item(num2).position.x + m_offsetX, m_listUIVertex.get_Item(num2).position.y + m_offsetY, 0f);
				image.GetComponent<RectTransform>().localPosition = localPosition;
				ConfigDataSmallExpressionInfo configDataSmallExpressionInfo = ConfigDataLoader.Instance.GetConfigDataSmallExpressionInfo(list.get_Item(i).expressionKey);
				image.sprite = AssetUtility.GetSprite(configDataSmallExpressionInfo.IconPath);
				image.gameObject.SetActive(value: true);
			}
		}
	}

	private List<PosStringTuple> ParseEmoji(string _1, out string _1)
	{
		List<PosStringTuple> list = new List<PosStringTuple>();
		MatchCollection matchCollection = new Regex(m_regexParamStr).Matches(_1);
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		int num2 = 0;
		foreach (Match item in matchCollection)
		{
			int index = item.Index;
			stringBuilder.Append(_1.Substring(num, index - num));
			stringBuilder.Append(m_emSpace);
			string s = _1.Substring(index + 1, item.Length - 1);
			int result = 0;
			if (!int.TryParse(s, out result))
			{
				result = 1;
			}
			num2++;
			if (supportRichText)
			{
				int plainTextLength = GetPlainTextLength(stringBuilder.ToString());
				list.Add(new PosStringTuple(plainTextLength - 1, result));
			}
			else
			{
				list.Add(new PosStringTuple(stringBuilder.Length + num2 - 1 - m_richTextIndexOffSet * num2, result));
			}
			num = index + item.Length;
		}
		if (num < _1.Length)
		{
			stringBuilder.Append(_1.Substring(num, _1.Length - num));
		}
		_1 = stringBuilder.ToString();
		return list;
	}

	private int GetPlainTextLength(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return 0;
		}
		return Regex.Replace(_1, "<.*?>", string.Empty).Length;
	}

	protected string ReplaceEmoji(string _1)
	{
		MatchCollection matchCollection = new Regex(m_regexParamStr).Matches(_1);
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		int num2 = 0;
		foreach (Match item in matchCollection)
		{
			num2 = item.Index;
			stringBuilder.Append(_1.Substring(num, num2 - num));
			stringBuilder.Append(m_emSpace);
			string s = _1.Substring(num2 + 1, item.Length - 1);
			int result = 0;
			if (!int.TryParse(s, out result))
			{
				result = 1;
			}
			num = num2 + item.Length;
		}
		if (num < _1.Length)
		{
			stringBuilder.Append(_1.Substring(num, _1.Length - num));
		}
		return stringBuilder.ToString();
	}
}
