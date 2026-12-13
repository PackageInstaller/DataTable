using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.BJFramework.Runtime.UI;

public class CharTextPool
{
	public Stack<GameObject> m_unusedText;

	public CharTextPool()
	{
		m_unusedText = new Stack<GameObject>();
	}

	public Text Request()
	{
		if (m_unusedText.Count > 0)
		{
			Text component = m_unusedText.Pop().GetComponent<Text>();
			component.alignment = TextAnchor.MiddleCenter;
			return component;
		}
		Text text = new GameObject("char").AddComponent<Text>();
		text.alignment = TextAnchor.MiddleCenter;
		return text;
	}

	public void Recycle(GameObject _1)
	{
		m_unusedText.Push(_1);
	}

	public void Release()
	{
		m_unusedText.Clear();
	}
}
