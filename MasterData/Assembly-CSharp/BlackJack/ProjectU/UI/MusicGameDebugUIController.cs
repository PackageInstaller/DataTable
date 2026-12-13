using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MusicGameDebugUIController : UIControllerBase
{
	private List<GameObject> m_lines = new List<GameObject>();

	private GameObject m_sliderTextGameObject;

	private static bool s_enableDebugInfo;

	private static EncryptInt s_enableAutoGame = new EncryptInt
	{
		Value = 0
	};

	public static bool IsEnableDebugInfo
	{
		get
		{
			return s_enableDebugInfo;
		}
		set
		{
			s_enableDebugInfo = value;
			if (OnEnableDebugInfoChanged != null)
			{
				OnEnableDebugInfoChanged(s_enableDebugInfo);
			}
		}
	}

	public static bool IsEnableAutoGame => s_enableAutoGame.Value == 1025;

	public static int EnableAutoGame
	{
		set
		{
			s_enableAutoGame.Value = value;
			if (OnEnableAutoGameChanged != null)
			{
				OnEnableAutoGameChanged(IsEnableAutoGame);
			}
		}
	}

	public static event Action<bool> OnEnableDebugInfoChanged;

	public static event Action<bool> OnEnableAutoGameChanged;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public MusicGameDebugUIController DrawDebugLine(string _1, Color _1, Transform _1, Vector2 _1)
	{
		_1 = $"debug${_1}";
		GameObject gameObject = m_lines.Find((GameObject gameObject2) => gameObject2.name == _1);
		if (gameObject == null)
		{
			gameObject = new GameObject(_1, typeof(Image));
			m_lines.Add(gameObject);
		}
		Image orAddComponent = gameObject.GetOrAddComponent<Image>();
		orAddComponent.color = _1;
		orAddComponent.raycastTarget = false;
		gameObject.SetActive(value: true);
		gameObject.transform.SetParent(_1, worldPositionStays: false);
		gameObject.transform.localScale = Vector3.one;
		RectTransform rectTransform = gameObject.transform as RectTransform;
		if ((bool)rectTransform)
		{
			rectTransform.sizeDelta = new Vector2(2f, 4000f);
			rectTransform.anchoredPosition = _1;
		}
		return this;
	}

	public void CleanPathwayDebugLines()
	{
		foreach (GameObject line in m_lines)
		{
			line.SetActive(value: false);
		}
	}

	public void CreateDebugSliderValue(Transform _1)
	{
		string text = "debug$sliderText";
		if (m_sliderTextGameObject == null)
		{
			m_sliderTextGameObject = new GameObject(text);
		}
		m_sliderTextGameObject.transform.SetParent(_1, worldPositionStays: false);
		m_sliderTextGameObject.transform.localScale = Vector3.one;
		m_sliderTextGameObject.SetActive(value: true);
		Text text2 = m_sliderTextGameObject.GetComponent<Text>();
		if (text2 == null)
		{
			text2 = m_sliderTextGameObject.AddComponent<Text>();
			text2.rectTransform.anchoredPosition = new Vector2(0f, -40f);
			text2.rectTransform.sizeDelta = new Vector2(200f, 50f);
			text2.raycastTarget = false;
			text2.alignment = TextAnchor.MiddleCenter;
			text2.color = Color.white;
			text2.supportRichText = false;
			text2.fontSize = 30;
			text2.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
			text2.verticalOverflow = VerticalWrapMode.Overflow;
			text2.horizontalOverflow = HorizontalWrapMode.Overflow;
		}
		text2.text = string.Empty;
		if (m_sliderTextGameObject.GetComponent<Outline>() == null)
		{
			m_sliderTextGameObject.AddComponent<Outline>().effectColor = Color.black;
		}
	}

	public void SetDebugSliderText(string _1)
	{
		if (m_sliderTextGameObject != null)
		{
			Text component = m_sliderTextGameObject.GetComponent<Text>();
			if (component != null)
			{
				component.text = _1;
			}
		}
	}
}
