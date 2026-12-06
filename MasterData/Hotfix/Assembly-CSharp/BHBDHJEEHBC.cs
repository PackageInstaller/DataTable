using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BHBDHJEEHBC
{
	[CompilerGenerated]
	private sealed class IHIMBLEAJDM
	{
		public EJNIMGOPKGL weaponData;

		public IHIMBLEAJDM()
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

		internal void MAGIENLNOLH(GameObject go)
		{
			KBFHKGOLKCE.BAOOBAKNEIN(new KCDMAMEOMKH.NBLICLCCCJK
			{
				EICKOKPLAJM = weaponData.IHCHOJFOAAJ,
				EDAIHHBPMAL = KCDMAMEOMKH.BELKMBONICL.GachaPreview
			});
		}
	}

	public uint HFECNFHCGGM;

	private Action<BHBDHJEEHBC> AKGEKNHBLAG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image LBHEJMDLBEI;

	private Image LAPLMAKOKHJ;

	private Image HJJFKAAPBBD;

	private Text DCLHIBHKHKB;

	private RectTransform BHNFPHEOOOF;

	private RectTransform BLDJJFDKDJN;

	private GFButton NAOJFEMEPIJ;

	private GFButton BHMBNPHKLKN;

	private Animator EOBHELMIIEL;

	private ScrollListChild IKLOPAMNBPF;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LBHEJMDLBEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr");
		LAPLMAKOKHJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Weapon");
		HJJFKAAPBBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BHNFPHEOOOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Have");
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
		NAOJFEMEPIJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Preview");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		IKLOPAMNBPF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpStage");
	}

	public void FDLJOFLLPCM(GameObject BPNAMLNEDMJ)
	{
		AKGEKNHBLAG(this);
	}

	public void CNOJEBGJKCK(OIJFLKHENML OEDJAIAEONJ, Action<BHBDHJEEHBC> FAPMMFAGJFE)
	{
		HFECNFHCGGM = OEDJAIAEONJ.IHCHOJFOAAJ;
		DCLHIBHKHKB.text = OEDJAIAEONJ.LOFOELMBDBM.EFBNCCHMFCE;
		HJJFKAAPBBD.color = HOMJKCMHFCE.BNKHNBLJLLJ(OEDJAIAEONJ.LLHOLOLDGHL);
		LBHEJMDLBEI.KJKHOEOBEPE(OEDJAIAEONJ.PAPJDGEPNMB == 10);
		LAPLMAKOKHJ.KJKHOEOBEPE(OEDJAIAEONJ.PAPJDGEPNMB == 20);
		if (OEDJAIAEONJ.PAPJDGEPNMB == 10)
		{
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(HFECNFHCGGM);
			LBHEJMDLBEI.sprite = Singleton<JIHMNDGPNMF>.Instance.DJPIJMGCPPB("Icon/Avatar/Avatar_Half_" + dataById.CLPIBAHMDDP);
			BHNFPHEOOOF.KJKHOEOBEPE(Singleton<JPNCPBHPNLA>.Instance.ODLAOFOHBLF(dataById.HFEHAIICHFN));
			IKLOPAMNBPF.KJKHOEOBEPE(JLDANEKNAAH: false);
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(dataById.IHCHOJFOAAJ);
			if (eOICOPLMKAL != null)
			{
				new AJODGIIMAMM(IKLOPAMNBPF.GHHMGPGKEBD()).PKBKGFGNFBL(eOICOPLMKAL.LLAAIHEOMDD);
				IKLOPAMNBPF.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			ButtonEventTriggerListener.GMBACJEEACH(NAOJFEMEPIJ).onClick = (GameObject PJIBLJBPEAO) =>
			{
				List<int> aAKOKEIHKDG = new List<int>
				{
					(int)HFECNFHCGGM,
					4,
					0
				};
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(4001, NKMHJCKPONM: false, aAKOKEIHKDG);
			};
		}
		else if (OEDJAIAEONJ.PAPJDGEPNMB == 20)
		{
			IHIMBLEAJDM CS_0024_003C_003E8__locals3 = new IHIMBLEAJDM();
			CS_0024_003C_003E8__locals3.weaponData = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(HFECNFHCGGM);
			LAPLMAKOKHJ.sprite = APCFNMEIDEM.LHBOAKNAHIG(CS_0024_003C_003E8__locals3.weaponData.NOAHFPNCGBI);
			BHNFPHEOOOF.KJKHOEOBEPE(Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(20u, HFECNFHCGGM));
			IKLOPAMNBPF.KJKHOEOBEPE(JLDANEKNAAH: false);
			ButtonEventTriggerListener.GMBACJEEACH(NAOJFEMEPIJ).onClick = (GameObject go) =>
			{
				KBFHKGOLKCE.BAOOBAKNEIN(new KCDMAMEOMKH.NBLICLCCCJK
				{
					EICKOKPLAJM = CS_0024_003C_003E8__locals3.weaponData.IHCHOJFOAAJ,
					EDAIHHBPMAL = KCDMAMEOMKH.BELKMBONICL.GachaPreview
				});
			};
		}
		AKGEKNHBLAG = FAPMMFAGJFE;
		ButtonEventTriggerListener.GMBACJEEACH(BHMBNPHKLKN).onClick = FDLJOFLLPCM;
	}

	public BHBDHJEEHBC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	[CompilerGenerated]
	private void MMBAABMCFHP(GameObject PJIBLJBPEAO)
	{
		List<int> aAKOKEIHKDG = new List<int>
		{
			(int)HFECNFHCGGM,
			4,
			0
		};
		Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(4001, NKMHJCKPONM: false, aAKOKEIHKDG);
	}

	public void OCJHPGDFPFE(bool GFDABLKFBKG)
	{
		BHMBNPHKLKN.interactable = !GFDABLKFBKG;
		EOBHELMIIEL.SetTrigger(GFDABLKFBKG ? "Disabled" : "Normal");
	}

	public void MHEEICBDOEE()
	{
	}
}
