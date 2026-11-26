using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class DieDieLeAddScoreController : MonoBehaviour
{
	[SerializeField]
	private Animation m_RootAnim;

	[SerializeField]
	private string m_RootAnimName = "anim_minigame_addpoints";

	[SerializeField]
	private List<DieDieLeAddScoreSingleController> m_Numbers = new List<DieDieLeAddScoreSingleController>();

	[SerializeField]
	private RectTransform m_DecoRoot;

	[SerializeField]
	private float m_DecoOffsetX = -11.6f;

	public void Init()
	{
		gameObject.SetActive(value: false);
	}

	public void ShowNumber(int number)
	{
		if (number <= 0)
		{
			gameObject.SetActive(value: false);
			return;
		}
		number = Mathf.Clamp(number, 1, 99999);
		string text = number.ToString();
		for (int i = 0; i < m_Numbers.Count; i++)
		{
			bool flag = i < text.Length;
			DieDieLeAddScoreSingleController dieDieLeAddScoreSingleController = m_Numbers.get_Item(i);
			dieDieLeAddScoreSingleController.SetVisible(flag);
			if (!flag)
			{
				UpdateDecoPosition(text.Length);
				continue;
			}
			int number2 = text.get_Chars(i) - 48;
			dieDieLeAddScoreSingleController.SetNumber(number2);
		}
		gameObject.SetActive(value: true);
		if (m_RootAnim != null)
		{
			m_RootAnim.Stop();
			m_RootAnim.Play(m_RootAnimName);
		}
	}

	public void Hide()
	{
		gameObject.SetActive(value: false);
	}

	private int GetDigitCount(int number)
	{
		int num = 0;
		while (number > 0)
		{
			num++;
			number /= 10;
		}
		return Mathf.Max(1, num);
	}

	private void UpdateDecoPosition(int digitCount)
	{
		if (!(m_DecoRoot == null) && digitCount > 0)
		{
			RectTransform rectTransform = m_Numbers.get_Item(digitCount - 1).transform as RectTransform;
			if (!(rectTransform == null))
			{
				Vector2 anchoredPosition = m_DecoRoot.anchoredPosition;
				anchoredPosition.x = rectTransform.anchoredPosition.x + m_DecoOffsetX;
				m_DecoRoot.anchoredPosition = anchoredPosition;
			}
		}
	}
}
