using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IFPJIEHONLA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class EGLOBKLMAHL
	{
		public GPDEBDJPBAK item;

		public IFPJIEHONLA _003C_003E4__this;

		public EGLOBKLMAHL()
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

		internal void MFLGAJMFPCB()
		{
			_003C_003E4__this.CJOOGFNKPAA(item, GDPKJBBEOOF: true);
		}
	}

	private GPDEBDJPBAK BMDLJDGFOEG;

	private uint NHHNEADEOJC;

	private List<GPDEBDJPBAK> HBHBEKDFHIP = new List<GPDEBDJPBAK>();

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

	private Text PDBODOOLDOD;

	private Text AEAEMNGPIFA;

	private Text JLANDIPLNBF;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private TextImgColorList AHMDJFILKKK;

	private Image GNFGNIFLLDD;

	private TextImgColorList GLPHFLODIGK;

	private Animator KNLOEPNJDIK;

	private RectTransform PLNAOPKANFJ;

	private RectTransform JAHFHGLFHMN;

	private RectTransform BHLALOFIIGL;

	private ScrollRect ODDKEKFADEO;

	private ScrollRect FGCAIJDMMHH;

	private HorizontalLayoutGroup BEAKPCHFOEI;

	private void NOGMBEJEMPA()
	{
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = (GameObject BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA).onClick = (GameObject o) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(HKOJPDINBFE).onClick = (GameObject BPHHALPPCME) =>
		{
			CPCHHGOFGPK.DFPNIAJFIDH(LLODOHKONNJ.NHKPCEKHMKG);
		};
	}

	protected override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
		foreach (GPDEBDJPBAK item in HBHBEKDFHIP)
		{
			item.OOBMAFNFHCM();
		}
	}

	private void EHGDMNEJDCH(uint AMBEGJFIDFJ)
	{
		RectTransform content = ODDKEKFADEO.content;
		RectTransform viewport = ODDKEKFADEO.viewport;
		LayoutRebuilder.ForceRebuildLayoutImmediate(content);
		float num = math.max(0f, content.rect.width - viewport.rect.width);
		int num2 = 0;
		using (List<GPDEBDJPBAK>.Enumerator enumerator = HBHBEKDFHIP.GetEnumerator())
		{
			while (enumerator.MoveNext() && enumerator.Current.GHMPEKMPECH().IHCHOJFOAAJ != AMBEGJFIDFJ)
			{
				num2++;
			}
		}
		if (num2 < HBHBEKDFHIP.Count)
		{
			float minWidth = FAALMOIFKAC.childItem.GetComponent<LayoutElement>().minWidth;
			float spacing = BEAKPCHFOEI.spacing;
			float num3 = 2f * (minWidth + spacing);
			float x = 0f - (math.min(num, (float)num2 * (minWidth + spacing) - num3) - num * content.pivot.x);
			content.anchoredPosition = new Vector2(x, content.anchoredPosition.y);
		}
	}

	private void LOGFFEIGIMI()
	{
		ALKDEBFOGJD aLKDEBFOGJD = Singleton<DJPFBGFCPHG>.Instance.FNPFEPLPGJC();
		CBKAPIIHNKG dataById = LKPKEOCIFAI.GMAHKDHHPPO.GetDataById(aLKDEBFOGJD?.OEHOAGIEBKF ?? 0);
		if (dataById == null)
		{
			return;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			EGLOBKLMAHL CS_0024_003C_003E8__locals7 = new EGLOBKLMAHL();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			GGCJNLGIJMO dataById2 = LKPKEOCIFAI.MPGNODMMEAI.GetDataById(dataById.BJHIGAPDGBP[i]);
			CS_0024_003C_003E8__locals7.item = new GPDEBDJPBAK(FAALMOIFKAC.GHHMGPGKEBD());
			CS_0024_003C_003E8__locals7.item.PKBKGFGNFBL(dataById2, i > 0, () =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.CJOOGFNKPAA(CS_0024_003C_003E8__locals7.item, GDPKJBBEOOF: true);
			});
			CS_0024_003C_003E8__locals7.item.LIGEKHLIBHL(JGOFOKFGDKI: false);
			HBHBEKDFHIP.Add(CS_0024_003C_003E8__locals7.item);
		}
	}

	private void ABAGAICANIH()
	{
		ODDKEKFADEO.horizontalNormalizedPosition = 0f;
		FGCAIJDMMHH.verticalNormalizedPosition = 1f;
	}

	private void LJNODMABOBA()
	{
		GGCJNLGIJMO dataById = LKPKEOCIFAI.MPGNODMMEAI.GetDataById(NHHNEADEOJC);
		if (dataById != null)
		{
			PDBODOOLDOD.text = dataById.OFMPDOCELNF.EFBNCCHMFCE;
			Color color = dataById.BJIPADJCAAE switch
			{
				4u => AHMDJFILKKK.TextColor.get_Item(1), 
				5u => AHMDJFILKKK.TextColor.get_Item(2), 
				_ => AHMDJFILKKK.TextColor.get_Item(0), 
			};
			color.a = PDBODOOLDOD.color.a;
			PDBODOOLDOD.color = color;
			PLNAOPKANFJ.KJKHOEOBEPE(dataById.BJIPADJCAAE == 4);
			BHLALOFIIGL.KJKHOEOBEPE(dataById.BJIPADJCAAE == 5);
			JAHFHGLFHMN.KJKHOEOBEPE(dataById.BJIPADJCAAE != 4 && dataById.BJIPADJCAAE != 5);
			DateTime dateTime = DKPKAKAEJLO.EEOAMDDGONL((uint)dataById.ACFFDNHHDGH);
			DateTime dateTime2 = DKPKAKAEJLO.EEOAMDDGONL((uint)dataById.GINCOJIAGKC);
			AEAEMNGPIFA.text = $"{dateTime:MM/dd hh:mm}-{dateTime2:MM/dd hh:mm}";
			JLANDIPLNBF.text = dataById.BFMLOLHOLPC.EFBNCCHMFCE;
		}
	}

	private void KEIDKDFDFON()
	{
		GGCJNLGIJMO gGCJNLGIJMO = Singleton<DJPFBGFCPHG>.Instance.EGEGKPAEANK();
		if (gGCJNLGIJMO != null)
		{
			foreach (GPDEBDJPBAK item in HBHBEKDFHIP)
			{
				if (item.GHMPEKMPECH().IHCHOJFOAAJ == gGCJNLGIJMO.IHCHOJFOAAJ)
				{
					CJOOGFNKPAA(item);
					break;
				}
			}
		}
		else
		{
			CJOOGFNKPAA(HBHBEKDFHIP.get_Item(0));
		}
		EHGDMNEJDCH(NHHNEADEOJC);
	}

	[CompilerGenerated]
	private void EPBGIPEPEMG(GameObject BPHHALPPCME)
	{
		CPCHHGOFGPK.DFPNIAJFIDH(LLODOHKONNJ.NHKPCEKHMKG);
	}

	private void GMLIMEKHCII(uint AMBEGJFIDFJ, bool AIOGINLADGN)
	{
		NHHNEADEOJC = AMBEGJFIDFJ;
		LJNODMABOBA();
		if (AIOGINLADGN)
		{
			CIJKGGDAPPG();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		AHMDJFILKKK = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_TextName");
		GNFGNIFLLDD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Color");
		GLPHFLODIGK = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Img_Color");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		PLNAOPKANFJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Red");
		JAHFHGLFHMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Yellow");
		BHLALOFIIGL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_White");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
		FGCAIJDMMHH = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpDescribe");
		BEAKPCHFOEI = EBPOFLJGDIC.GMBACJEEACH<HorizontalLayoutGroup>("mHorizontalLayoutGroup_Content");
	}

	private void CIJKGGDAPPG()
	{
		KNLOEPNJDIK.SetTrigger("Switch");
	}

	public IFPJIEHONLA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (GPDEBDJPBAK item in HBHBEKDFHIP)
		{
			item.MHEEICBDOEE();
		}
		HBHBEKDFHIP.Clear();
	}

	private void CJOOGFNKPAA(GPDEBDJPBAK OIAPNLFMIFI, bool GDPKJBBEOOF = false)
	{
		BMDLJDGFOEG?.LIGEKHLIBHL(JGOFOKFGDKI: false);
		OIAPNLFMIFI.LIGEKHLIBHL(JGOFOKFGDKI: true);
		BMDLJDGFOEG = OIAPNLFMIFI;
		GMLIMEKHCII(OIAPNLFMIFI.GHMPEKMPECH().IHCHOJFOAAJ, GDPKJBBEOOF);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ABAGAICANIH();
		NOGMBEJEMPA();
		LOGFFEIGIMI();
		KEIDKDFDFON();
	}

	[CompilerGenerated]
	private void KMLNPOOAOFC(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
