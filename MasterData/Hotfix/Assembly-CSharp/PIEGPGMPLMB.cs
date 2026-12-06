using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PIEGPGMPLMB
{
	[CompilerGenerated]
	private sealed class LHECFFDJGFB
	{
		public PIEGPGMPLMB _003C_003E4__this;

		public Transform txt;

		public AJKNCHEJGEA timer;

		public LHECFFDJGFB()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void JPHBAFENGLH(object o)
		{
			_003C_003E4__this.EHFFJNBGLOB(txt);
			_003C_003E4__this.ACCIOGIALGG.Remove(timer);
		}
	}

	private Camera CHDILGJOOFN;

	private RectTransform AJCPPGBMDJO;

	private Transform NMMILDIJDLE;

	private Camera MGKHHCLFKHN;

	private List<AJKNCHEJGEA> ACCIOGIALGG;

	private Vector3 MICLJJNHJEA;

	private Func<Transform> LHEJPDEAPHK;

	private Action<Transform> EHFFJNBGLOB;

	public void NAEHOKCDHHC(Vector3 OPADFCOKLIM, int GBLJEPILGAB, int PGDLEPENCMN = 0, bool DFOHHLDOJHC = false)
	{
		LHECFFDJGFB CS_0024_003C_003E8__locals13 = new LHECFFDJGFB();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		if (GBLJEPILGAB > 0 && !(AJCPPGBMDJO == null))
		{
			Vector3 vector = MGKHHCLFKHN.WorldToScreenPoint(OPADFCOKLIM);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(AJCPPGBMDJO, vector, CHDILGJOOFN, out var localPoint);
			localPoint.x = UnityEngine.Random.Range(localPoint.x - 20f, localPoint.x + 20f);
			localPoint.y = UnityEngine.Random.Range(localPoint.y - 20f, localPoint.y + 20f);
			CS_0024_003C_003E8__locals13.txt = LHEJPDEAPHK();
			CS_0024_003C_003E8__locals13.txt.transform.SetParent(NMMILDIJDLE);
			CS_0024_003C_003E8__locals13.txt.transform.localScale = MICLJJNHJEA;
			CS_0024_003C_003E8__locals13.txt.transform.localPosition = localPoint;
			LuaBindingNew component = CS_0024_003C_003E8__locals13.txt.GetComponent<LuaBindingNew>();
			Text text = component.GMBACJEEACH<Text>("mText_Num");
			Animator animator = component.GMBACJEEACH<Animator>("mAnimator_Root");
			if (DFOHHLDOJHC)
			{
				animator.SetTrigger("Crit");
			}
			else
			{
				animator.SetTrigger("Base");
			}
			animator.SetInteger("Switch", PGDLEPENCMN);
			text.text = GBLJEPILGAB.ToString();
			CS_0024_003C_003E8__locals13.timer = null;
			CS_0024_003C_003E8__locals13.timer = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(0.3f, (object o) =>
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.EHFFJNBGLOB(CS_0024_003C_003E8__locals13.txt);
				CS_0024_003C_003E8__locals13._003C_003E4__this.ACCIOGIALGG.Remove(CS_0024_003C_003E8__locals13.timer);
			});
			ACCIOGIALGG.Add(CS_0024_003C_003E8__locals13.timer);
		}
	}

	public void KLKFBCHLEIK(Camera MGKHHCLFKHN, Func<Transform> LHEJPDEAPHK, Action<Transform> EHFFJNBGLOB)
	{
		this.MGKHHCLFKHN = MGKHHCLFKHN;
		this.LHEJPDEAPHK = LHEJPDEAPHK;
		this.EHFFJNBGLOB = EHFFJNBGLOB;
	}

	public void PKBKGFGNFBL(Camera CHDILGJOOFN, RectTransform AJCPPGBMDJO, Transform NMMILDIJDLE)
	{
		this.CHDILGJOOFN = CHDILGJOOFN;
		this.AJCPPGBMDJO = AJCPPGBMDJO;
		this.NMMILDIJDLE = NMMILDIJDLE;
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < ACCIOGIALGG.Count; i++)
		{
			ACCIOGIALGG.get_Item(i).OFCHJEBIIKP();
		}
		ACCIOGIALGG.Clear();
	}

	public PIEGPGMPLMB(Camera MGKHHCLFKHN)
	{
		MICLJJNHJEA = new Vector3(1.5f, 1.5f, 1.5f);
		this.MGKHHCLFKHN = MGKHHCLFKHN;
		ACCIOGIALGG = new List<AJKNCHEJGEA>();
	}
}
