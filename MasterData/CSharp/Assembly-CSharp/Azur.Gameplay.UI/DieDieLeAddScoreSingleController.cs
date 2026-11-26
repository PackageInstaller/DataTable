using System;
using System.Collections.Generic;
using Lens.Framework.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class DieDieLeAddScoreSingleController : MonoBehaviour
{
	[Serializable]
	private class NumberSprite
	{
		public Sprite mainSprite;

		public Sprite outlineSprite;
	}

	[SerializeField]
	private LImage m_MainNumber;

	[SerializeField]
	private LImage m_OutlineNumber;

	[SerializeField]
	private List<NumberSprite> m_NumberSprites = new List<NumberSprite>();

	private int m_CurrentNumber;

	public void InitNumber(int number)
	{
		SetNumber(number);
	}

	public void SetNumber(int number)
	{
		if (number < 0 || number >= m_NumberSprites.Count)
		{
			Debug.LogError($"DieDieLeAddScoreSingleController：数字越界，number={number}");
			return;
		}
		NumberSprite numberSprite = m_NumberSprites.get_Item(number);
		m_MainNumber.sprite = numberSprite.mainSprite;
		m_OutlineNumber.sprite = numberSprite.outlineSprite;
		m_CurrentNumber = number;
	}

	public void SetVisible(bool visible)
	{
		gameObject.SetActive(visible);
	}
}
