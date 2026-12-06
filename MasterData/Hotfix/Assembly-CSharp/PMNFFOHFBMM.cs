using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PMNFFOHFBMM
{
	[CompilerGenerated]
	private sealed class OEMHEGIHAKC
	{
		public PMNFFOHFBMM _003C_003E4__this;

		public bool show;

		public OEMHEGIHAKC()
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

		internal void GNJLHKOOPCH(object o)
		{
			_003C_003E4__this.AGHHMENBCAK(show);
		}
	}

	public bool CLBCBMHCDLA;

	private GFJIOAACBDE NALFOHPJFIN;

	private POKAMNDNFBE ODJCNLBFNJB;

	private LJGMDBKLNAH CHBOLNFBGLK;

	private AJKNCHEJGEA IDGPEKCBJBL;

	private IJIMICKLFLP CDMAKNJFINA;

	private List<RaycastResult> MJMMPFPONPF = new List<RaycastResult>();

	private List<IJIMICKLFLP> MMMPMNBJAFJ = new List<IJIMICKLFLP>
	{
		IJIMICKLFLP.Camera,
		IJIMICKLFLP.Animator,
		IJIMICKLFLP.Render
	};

	private List<KOOBNHKOJHI> MEHOHEFMACC = new List<KOOBNHKOJHI>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button CHACLAKJJDD;

	private GFButton MGAHLCBDJFI;

	private RectTransform HLAEFJHPAHA;

	private RectTransform MKHIDAGGAKH;

	private RectTransform KOKCFBPODFL;

	private Animator LABLFHMGGLE;

	private ScrollListChild JPMFLDJEKAF;

	public void OKGGHBJDBFL(uint GLMHFKJLMDP)
	{
		List<ADCEECEKCGL> list = ODJCNLBFNJB.EGDAMKAAOEA();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).OMPKIALFHKL == GLMHFKJLMDP)
			{
				ODJCNLBFNJB.OKGGHBJDBFL(i);
			}
		}
	}

	private void IGNIHIDABIB()
	{
		if (!CLBCBMHCDLA)
		{
			AEHEKFDGHAJ.EEFLMMGLLHL = true;
		}
		else if (EventSystem.current != null)
		{
			PointerEventData eventData = new PointerEventData(EventSystem.current)
			{
				position = GFInput.mousePosition
			};
			EventSystem.current.RaycastAll(eventData, MJMMPFPONPF);
			if (MJMMPFPONPF.Count > 0)
			{
				if (MJMMPFPONPF.get_Item(0).gameObject == IIOABMACGMK.gameObject || MJMMPFPONPF.get_Item(0).gameObject.transform.IsChildOf(IIOABMACGMK))
				{
					AEHEKFDGHAJ.EEFLMMGLLHL = false;
				}
				else
				{
					AEHEKFDGHAJ.EEFLMMGLLHL = true;
				}
			}
		}
		else
		{
			AEHEKFDGHAJ.EEFLMMGLLHL = true;
		}
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(CHACLAKJJDD).onClick = NNHIIEKMBGE;
		MHCKECCEIAH.DCCGIKDBLPO(MGAHLCBDJFI).onClick = LANJGJJHHBM;
		MGAHLCBDJFI.KJKHOEOBEPE(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Normal);
	}

	public void EGEBJJFPHPE()
	{
		ODJCNLBFNJB?.EGEBJJFPHPE();
		IGNIHIDABIB();
	}

	public DJFCOPFGBLA BFHFJBFFLJF(uint GLMHFKJLMDP)
	{
		if (ODJCNLBFNJB != null)
		{
			return ODJCNLBFNJB.BFHFJBFFLJF(GLMHFKJLMDP);
		}
		return DJFCOPFGBLA.None;
	}

	public void MHEEICBDOEE()
	{
		IDGPEKCBJBL?.OFCHJEBIIKP();
		IDGPEKCBJBL = null;
		if (CHBOLNFBGLK != null)
		{
			CHBOLNFBGLK.MHEEICBDOEE();
		}
	}

	public void NNHIIEKMBGE(GameObject PJIBLJBPEAO)
	{
		if (CDMAKNJFINA == IJIMICKLFLP.Animator && ODJCNLBFNJB != null)
		{
			if (!ODJCNLBFNJB.OBGEOGNPEDM())
			{
				ODJCNLBFNJB.NMPGMBPPJGM(IDJOLHPECMD: true);
			}
			else
			{
				ABOELDBLCDH(IDJOLHPECMD: false);
			}
		}
		else
		{
			ABOELDBLCDH(IDJOLHPECMD: false);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CHACLAKJJDD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtnBack");
		MGAHLCBDJFI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtnAlbum");
		HLAEFJHPAHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCamera");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		KOKCFBPODFL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFilter");
		LABLFHMGGLE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimaRoot");
		JPMFLDJEKAF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mGrpListTab");
	}

	private void NKMKAMAAGBN()
	{
		for (int i = 0; i < MMMPMNBJAFJ.Count; i++)
		{
			if (MEHOHEFMACC.Count <= i)
			{
				MEHOHEFMACC.Add(new KOOBNHKOJHI(JPMFLDJEKAF.GHHMGPGKEBD()));
			}
			MEHOHEFMACC.get_Item(i).PKBKGFGNFBL(i, MMMPMNBJAFJ.get_Item(i), BKINLHOILOJ);
		}
		BKINLHOILOJ(0, MMMPMNBJAFJ.get_Item(0));
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void ABOELDBLCDH(bool IDJOLHPECMD)
	{
		OEMHEGIHAKC CS_0024_003C_003E8__locals6 = new OEMHEGIHAKC();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.show = IDJOLHPECMD;
		IDGPEKCBJBL?.OFCHJEBIIKP();
		IDGPEKCBJBL = null;
		CLBCBMHCDLA = CS_0024_003C_003E8__locals6.show;
		if (!CS_0024_003C_003E8__locals6.show)
		{
			LABLFHMGGLE.SetTrigger("FadeOut");
			IDGPEKCBJBL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object o) =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.AGHHMENBCAK(CS_0024_003C_003E8__locals6.show);
			});
		}
		else
		{
			AGHHMENBCAK(IDJOLHPECMD: true);
			BKINLHOILOJ(MMMPMNBJAFJ.IndexOf(CDMAKNJFINA), CDMAKNJFINA);
		}
	}

	public void MFKMAEHMMCK()
	{
		if (ODJCNLBFNJB != null)
		{
			ODJCNLBFNJB.MFKMAEHMMCK();
		}
	}

	public PMNFFOHFBMM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		NKMKAMAAGBN();
		DLOFEACKEEJ();
		CLBCBMHCDLA = true;
	}

	public PNNGEHPGCCC NHHGLKDJGNA(uint GLMHFKJLMDP)
	{
		if (ODJCNLBFNJB != null)
		{
			return ODJCNLBFNJB.NHHGLKDJGNA(GLMHFKJLMDP);
		}
		return PNNGEHPGCCC.None;
	}

	public void BKINLHOILOJ(int JFDBEBMJNEE, IJIMICKLFLP GGFKMNJJDLE)
	{
		CDMAKNJFINA = GGFKMNJJDLE;
		HLAEFJHPAHA.KJKHOEOBEPE(GGFKMNJJDLE == IJIMICKLFLP.Camera);
		MKHIDAGGAKH.KJKHOEOBEPE(GGFKMNJJDLE == IJIMICKLFLP.Animator);
		KOKCFBPODFL.KJKHOEOBEPE(GGFKMNJJDLE == IJIMICKLFLP.Render);
		for (int i = 0; i < MEHOHEFMACC.Count; i++)
		{
			MEHOHEFMACC.get_Item(i).GHFBIPNAGJM(i != JFDBEBMJNEE);
		}
		switch (GGFKMNJJDLE)
		{
		case IJIMICKLFLP.Camera:
			if (NALFOHPJFIN == null)
			{
				NALFOHPJFIN = new GFJIOAACBDE(HLAEFJHPAHA);
			}
			NALFOHPJFIN.IPPHGLHMOEI();
			break;
		case IJIMICKLFLP.Animator:
			if (ODJCNLBFNJB == null)
			{
				ODJCNLBFNJB = new POKAMNDNFBE(MKHIDAGGAKH);
			}
			ODJCNLBFNJB.IPPHGLHMOEI();
			break;
		case IJIMICKLFLP.Render:
			if (CHBOLNFBGLK == null)
			{
				CHBOLNFBGLK = new LJGMDBKLNAH(KOKCFBPODFL);
			}
			CHBOLNFBGLK.IPPHGLHMOEI();
			break;
		}
	}

	private void LANJGJJHHBM(GameObject PJIBLJBPEAO)
	{
		Singleton<MCNEIJBDNHP>.Instance.MLGGHDCNIFB();
	}

	public void GJAHIDKEBMG(bool IDJOLHPECMD)
	{
		if (ODJCNLBFNJB != null)
		{
			ODJCNLBFNJB.GJAHIDKEBMG();
		}
	}
}
