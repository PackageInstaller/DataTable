using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class JGLPGNCALJA
{
	[CompilerGenerated]
	private sealed class CBDDJIEIPEG
	{
		public int captured;

		public JGLPGNCALJA _003C_003E4__this;

		public CBDDJIEIPEG()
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

		internal void DOIDPOGDNAL()
		{
			_003C_003E4__this.ODDMLHJIHPJ(captured);
		}
	}

	private const int INEHGGDNCLL = 8;

	private const float BBHLEPNJBAP = 28f;

	private const float HHNFJCNFFPH = 6f;

	private readonly LEJFFFDIHEO PJPJFLFGNLA;

	private readonly IList<string> POEEIJICKCL;

	private readonly IList<Sprite> DGMEEJKEBEH;

	private readonly Action<int> BBGCIKOICLD;

	private readonly RectTransform KNAMIMPBGML;

	private LEJFFFDIHEO MLFLINLFOIO;

	private LEJFFFDIHEO OGKHJANHKPH;

	private bool ODKBOMHAPFO;

	[CompilerGenerated]
	private int MJBDCNAHPMC__BackingField;

	public int CDNHHGCEBPD
	{
		[CompilerGenerated]
		get
		{
			return MJBDCNAHPMC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MJBDCNAHPMC__BackingField = value;
		}
	}

	public bool HOGJJJOHDFE => ODKBOMHAPFO;

	private float EKCHLHMNALJ()
	{
		return Mathf.Max((PJPJFLFGNLA != null) ? PJPJFLFGNLA.KLHFEKGGHDN.rect.width : 0f, 120f);
	}

	public void IBPDCPJCJML()
	{
		if (ODKBOMHAPFO)
		{
			ENGADFKMDHK();
		}
		else
		{
			PGGIPMNNIKI();
		}
	}

	private Sprite JEAAIENOHHG(int JFDBEBMJNEE)
	{
		if (DGMEEJKEBEH == null || JFDBEBMJNEE < 0 || JFDBEBMJNEE >= DGMEEJKEBEH.Count)
		{
			return null;
		}
		return DGMEEJKEBEH.get_Item(JFDBEBMJNEE);
	}

	private void ODDMLHJIHPJ(int JFDBEBMJNEE)
	{
		CDNHHGCEBPD = JFDBEBMJNEE;
		if (PJPJFLFGNLA != null)
		{
			PJPJFLFGNLA.CNOKAGBIJKI(POEEIJICKCL.get_Item(JFDBEBMJNEE) + " ▼");
			PJPJFLFGNLA.CJPHHKEFHFE(JEAAIENOHHG(JFDBEBMJNEE));
		}
		ENGADFKMDHK();
		if (BBGCIKOICLD != null)
		{
			BBGCIKOICLD(JFDBEBMJNEE);
		}
	}

	public void PGGIPMNNIKI()
	{
		if (!(KNAMIMPBGML == null) && POEEIJICKCL != null && POEEIJICKCL.Count != 0)
		{
			ELMNKGIHNAF();
			COAJIAIFHLN();
			if (OGKHJANHKPH != null)
			{
				OGKHJANHKPH.AMGEEMKONGM.SetActive(value: true);
				OGKHJANHKPH.AMGEEMKONGM.transform.SetAsLastSibling();
			}
			MLFLINLFOIO.AMGEEMKONGM.SetActive(value: true);
			MLFLINLFOIO.AMGEEMKONGM.transform.SetAsLastSibling();
			ODKBOMHAPFO = true;
		}
	}

	public JGLPGNCALJA(LEJFFFDIHEO JGKAHBPHPFO, IList<string> EGDBNFCGDDA, IList<Sprite> GGLECCBNDAP, int FNABKCDNAAD, Action<int> APPJLJHDCIE, RectTransform PEELDABKPBN)
	{
		PJPJFLFGNLA = JGKAHBPHPFO;
		POEEIJICKCL = EGDBNFCGDDA;
		DGMEEJKEBEH = GGLECCBNDAP;
		BBGCIKOICLD = APPJLJHDCIE;
		KNAMIMPBGML = PEELDABKPBN;
		CDNHHGCEBPD = FNABKCDNAAD;
	}

	private float APPKPNDLFFN()
	{
		return (float)Mathf.Min(POEEIJICKCL.Count, 8) * 34f + 12f;
	}

	private void ELMNKGIHNAF()
	{
		if (MLFLINLFOIO != null)
		{
			return;
		}
		OGKHJANHKPH = new LEJFFFDIHEO("DropdownBackdrop", KNAMIMPBGML, FOILLLMNMHF: true, BBPHIDJDMJC: false);
		OGKHJANHKPH.CNKNDIFCNKF();
		OGKHJANHKPH.CGGDBKDMMPF.color = new Color(0f, 0f, 0f, 0f);
		OGKHJANHKPH.LFOBCGNGCPB(ENGADFKMDHK);
		MLFLINLFOIO = new LEJFFFDIHEO("DropdownPopup", KNAMIMPBGML, FOILLLMNMHF: true, BBPHIDJDMJC: false);
		RectTransform kLHFEKGGHDN = MLFLINLFOIO.KLHFEKGGHDN;
		Vector2 anchorMin = (MLFLINLFOIO.KLHFEKGGHDN.anchorMax = new Vector2(0f, 1f));
		kLHFEKGGHDN.anchorMin = anchorMin;
		MLFLINLFOIO.KLHFEKGGHDN.pivot = new Vector2(0f, 1f);
		MLFLINLFOIO.PKOLECOIGEK(GFHFGNBNGKC.IFGFPEEOAAO, GFHFGNBNGKC.CDMJDHGJKLE, 5, 1);
		float num = APPKPNDLFFN();
		MLFLINLFOIO.KLHFEKGGHDN.sizeDelta = new Vector2(EKCHLHMNALJ(), num);
		PDKKCMKOBFH pDKKCMKOBFH = new PDKKCMKOBFH(null, MLFLINLFOIO.KLHFEKGGHDN, PKILOEAGIBG: false);
		using (pDKKCMKOBFH.CPKMPFHDBDO(num - 12f))
		{
			for (int i = 0; i < POEEIJICKCL.Count; i++)
			{
				CBDDJIEIPEG CS_0024_003C_003E8__locals5 = new CBDDJIEIPEG();
				CS_0024_003C_003E8__locals5._003C_003E4__this = this;
				CS_0024_003C_003E8__locals5.captured = i;
				pDKKCMKOBFH.EFDKONBCKGP(POEEIJICKCL.get_Item(i), () =>
				{
					CS_0024_003C_003E8__locals5._003C_003E4__this.ODDMLHJIHPJ(CS_0024_003C_003E8__locals5.captured);
				}, TextAlignmentOptions.Left, 6f, JEAAIENOHHG(i)).MFHFBJCJIML(CS_0024_003C_003E8__locals5.captured == CDNHHGCEBPD);
			}
		}
		pDKKCMKOBFH.HCDNCNAOHCF();
	}

	private void COAJIAIFHLN()
	{
		RectTransform kLHFEKGGHDN = PJPJFLFGNLA.KLHFEKGGHDN;
		Vector3 position = kLHFEKGGHDN.TransformPoint(new Vector3(kLHFEKGGHDN.rect.xMin, kLHFEKGGHDN.rect.yMin, 0f));
		Vector2 vector = KNAMIMPBGML.InverseTransformPoint(position);
		Vector2 vector2 = new Vector2((0f - KNAMIMPBGML.rect.width) * KNAMIMPBGML.pivot.x, KNAMIMPBGML.rect.height * (1f - KNAMIMPBGML.pivot.y));
		MLFLINLFOIO.KLHFEKGGHDN.anchoredPosition = new Vector2(vector.x - vector2.x, vector.y - vector2.y);
		MLFLINLFOIO.KLHFEKGGHDN.sizeDelta = new Vector2(EKCHLHMNALJ(), APPKPNDLFFN());
	}

	public void ENGADFKMDHK()
	{
		ODKBOMHAPFO = false;
		if (MLFLINLFOIO != null)
		{
			MLFLINLFOIO.AMGEEMKONGM.SetActive(value: false);
		}
		if (OGKHJANHKPH != null)
		{
			OGKHJANHKPH.AMGEEMKONGM.SetActive(value: false);
		}
	}
}
