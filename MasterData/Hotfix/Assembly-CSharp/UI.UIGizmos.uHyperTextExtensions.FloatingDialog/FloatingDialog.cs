using System;
using CommonFrameWork;
using UnityEngine;

namespace UI.UIGizmos.uHyperTextExtensions.FloatingDialog;

public class FloatingDialog : MonoBehaviour
{
	[Flags]
	public enum DNBDDEOPOKH
	{
		None = 0,
		Up = 2,
		Down = 4,
		Right = 8,
		Left = 0x10
	}

	public enum GOBKHEKLOBF
	{
		Buff,
		Hint
	}

	public DNBDDEOPOKH ThisDirection = DNBDDEOPOKH.Right;

	public RectTransform rootRect;

	public RectTransform itemRect;

	public Vector2 SafeOffset = new Vector2(16f, 16f);

	public Vector2 SafeOffset2 = new Vector2(32f, 32f);

	public RectTransform GLDNEEPFKBM => rootRect;

	public RectTransform ONGGGJBHNEK
	{
		get
		{
			if (null == itemRect)
			{
				itemRect = gameObject.GetComponent<RectTransform>();
			}
			return itemRect;
		}
	}

	public void PDEFBAPONLP(RectTransform AJCPPGBMDJO)
	{
		float x = (AJCPPGBMDJO.pivot.x - ONGGGJBHNEK.pivot.x) * ONGGGJBHNEK.rect.width;
		float y = (AJCPPGBMDJO.pivot.y - ONGGGJBHNEK.pivot.y) * ONGGGJBHNEK.rect.height;
		ONGGGJBHNEK.position = AJCPPGBMDJO.position;
		ONGGGJBHNEK.anchoredPosition -= new Vector2(x, y);
	}

	public void LMJPEMCENCC(MNNIEEPKAOI.ICNGDIJOFHK GLHGNJAGDFK)
	{
		RectTransform component = GLHGNJAGDFK.NBOGCAGPHDJ.GetComponent<RectTransform>();
		Vector3 position = Singleton<NBADOACPLGH>.Instance.CEDGOPJDDFK(component, GLHGNJAGDFK.KLHFEKGGHDN);
		float width = GLHGNJAGDFK.KLHFEKGGHDN.width;
		int num = (int)ThisDirection;
		ONGGGJBHNEK.position = position;
		Vector2 vector = OJECCFFNNOD(ThisDirection, width);
		if (vector.x < 0f)
		{
			if ((num & 8) > 0)
			{
				num &= -9;
			}
			num |= 0x10;
		}
		else if (vector.x > 0f)
		{
			if ((num & 0x10) > 0)
			{
				num &= -17;
			}
			num |= 8;
		}
		Vector2 zero = Vector2.zero;
		if ((num & 8) > 0)
		{
			zero.x += width + 16f;
		}
		if ((num & 0x10) > 0)
		{
			zero.x -= 16f + ONGGGJBHNEK.rect.width;
		}
		if (vector.y < 0f)
		{
			zero.y -= vector.y + SafeOffset.y;
		}
		else if (vector.y > 0f)
		{
			zero.y += vector.y + SafeOffset.y;
		}
		ONGGGJBHNEK.anchoredPosition += zero;
		Vector3 anchoredPosition3D = ONGGGJBHNEK.anchoredPosition3D;
		anchoredPosition3D = new Vector3(anchoredPosition3D.x, anchoredPosition3D.y, 0f);
		ONGGGJBHNEK.anchoredPosition3D = anchoredPosition3D;
	}

	private Vector2 OJECCFFNNOD(DNBDDEOPOKH MAFGBGEHLBJ, float AADGDGLMPFC)
	{
		Vector2 vector = default;
		Vector2 vector2 = default;
		if ((MAFGBGEHLBJ & DNBDDEOPOKH.Up) > DNBDDEOPOKH.None)
		{
			vector += new Vector2(0f, ONGGGJBHNEK.rect.height / 2f);
		}
		if ((MAFGBGEHLBJ & DNBDDEOPOKH.Down) > DNBDDEOPOKH.None)
		{
			vector += new Vector2(0f, (0f - ONGGGJBHNEK.rect.height) / 2f);
		}
		if ((MAFGBGEHLBJ & DNBDDEOPOKH.Right) > DNBDDEOPOKH.None)
		{
			vector += new Vector2(ONGGGJBHNEK.rect.width / 2f, 0f);
			vector2 += new Vector2(SafeOffset2.x + AADGDGLMPFC, 0f);
		}
		if ((MAFGBGEHLBJ & DNBDDEOPOKH.Left) > DNBDDEOPOKH.None)
		{
			vector += new Vector2((0f - ONGGGJBHNEK.rect.width) / 2f, 0f);
			vector2 += new Vector2(0f - SafeOffset2.x - AADGDGLMPFC, 0f);
		}
		ONGGGJBHNEK.anchoredPosition += vector + vector2;
		Vector2 result = NNHAJKKJGGJ.ICINEKMKMGB(GLDNEEPFKBM, ONGGGJBHNEK);
		ONGGGJBHNEK.anchoredPosition -= vector2;
		return result;
	}

	public void PMLPPGPHPPA(KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF BKMIBLCAJDA)
	{
		rootRect = BKMIBLCAJDA.MJNHLHOIFMD;
	}
}
