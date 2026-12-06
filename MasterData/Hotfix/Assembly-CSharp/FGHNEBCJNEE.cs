using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FGHNEBCJNEE
{
	[CompilerGenerated]
	private sealed class OHKKOMNAKJI
	{
		public FGHNEBCJNEE _003C_003E4__this;

		public Action<FGHNEBCJNEE> onClickTaskItemCallback;

		internal void PLOMLJMOFGO()
		{
			_003C_003E4__this.OJCCDAKGFGH(onClickTaskItemCallback);
		}

		public OHKKOMNAKJI()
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

		internal void BPHCECLJPFP()
		{
			_003C_003E4__this.JBBNCAJPFML();
		}
	}

	[CompilerGenerated]
	private sealed class DLOMMFIBMEL
	{
		public FGHNEBCJNEE _003C_003E4__this;

		public Action<FGHNEBCJNEE> onClickTaskItemCallback;

		public Action _003C_003E9__1;

		internal void HOGHIJGIJLD()
		{
			_003C_003E4__this.IMGHLAAAHKD();
			onClickTaskItemCallback?.Invoke(_003C_003E4__this);
			_003C_003E4__this.EAIPKOIFPAA();
			_003C_003E4__this.KLKMGDHCLMC(obj: true);
		}

		public DLOMMFIBMEL()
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

		internal void CAGFMNNGCHH(int no)
		{
			if (no == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
				{
					_003C_003E4__this.IMGHLAAAHKD();
					onClickTaskItemCallback?.Invoke(_003C_003E4__this);
					_003C_003E4__this.EAIPKOIFPAA();
					_003C_003E4__this.KLKMGDHCLMC(obj: true);
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
			else
			{
				_003C_003E4__this.KLKMGDHCLMC(obj: true);
			}
		}
	}

	private EOICOPLMKAL.KEMLMCIDHHN.BNFBENOEGHM AGEEOOJKGOB;

	private Action<bool> KLKMGDHCLMC;

	private List<MJHJCPICCOD> HPKDGCKHMGF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ACHMCPDFFNM;

	private Text EGGFMCMCMOK;

	private Button NMLEDDFACCG;

	private Button NIBLGLHHJDN;

	private ScrollListChild KOAOKFEEHHA;

	private Text ALECGJNLLNK;

	private RectTransform GMJGMENDLDL;

	private RectTransform KKMMGECEJFO;

	private RectTransform ABDALNLHEPI;

	private void EAIPKOIFPAA()
	{
		JHCFGJPMEPJ jHCFGJPMEPJ = AGEEOOJKGOB.DFFBDLFEJMK.EMPMEEGDDMO;
		for (int i = 0; i < jHCFGJPMEPJ.OMLJOLDNBOE.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD = HPKDGCKHMGF.get_Item(i);
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			uint num = jHCFGJPMEPJ.OMLJOLDNBOE[i];
			uint iNBEPFFJIJG = jHCFGJPMEPJ.DNKINNAGKKE[i];
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(num);
			if (oIJFLKHENML != null)
			{
				mJHJCPICCOD.AGBIEHDPONB(oIJFLKHENML, (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
				mJHJCPICCOD.FJMNGEOGJKF(AGEEOOJKGOB.BMPNJPBGDOI == EOICOPLMKAL.KEMLMCIDHHN.KCBJJCNFAHO.Recived);
			}
			else
			{
				mJHJCPICCOD.GGMBBFPLMHH();
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		NIBLGLHHJDN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoOn");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		KKMMGECEJFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotFinished");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
	}

	public FGHNEBCJNEE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	private void BGONNKLCOHL()
	{
		JHCFGJPMEPJ jHCFGJPMEPJ = AGEEOOJKGOB.DFFBDLFEJMK.EMPMEEGDDMO;
		HPKDGCKHMGF = new List<MJHJCPICCOD>();
		if (KOAOKFEEHHA.transform.childCount < 3)
		{
			for (int i = 0; i < 2; i++)
			{
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(KOAOKFEEHHA.GHHMGPGKEBD());
				mJHJCPICCOD.HOODHEPCCMM.KJKHOEOBEPE(JLDANEKNAAH: false);
				HPKDGCKHMGF.Add(mJHJCPICCOD);
			}
			ABDALNLHEPI.SetSiblingIndex(2);
		}
		else
		{
			for (int j = 0; j < 2; j++)
			{
				MJHJCPICCOD item = new MJHJCPICCOD(KOAOKFEEHHA.transform.GetChild(j));
				HPKDGCKHMGF.Add(item);
			}
		}
		EAIPKOIFPAA();
		ABDALNLHEPI.KJKHOEOBEPE(jHCFGJPMEPJ.OMLJOLDNBOE.Count == 1);
		HPKDGCKHMGF.get_Item(1).HOODHEPCCMM.KJKHOEOBEPE(jHCFGJPMEPJ.OMLJOLDNBOE.Count == 2);
	}

	public void JLDCJPBHCEL(EOICOPLMKAL.KEMLMCIDHHN.BNFBENOEGHM KNGGELMJEFN, Action<FGHNEBCJNEE> LIKFOEGBMBI, Action<bool> FOIFOHNKLON)
	{
		OHKKOMNAKJI CS_0024_003C_003E8__locals5 = new OHKKOMNAKJI();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.onClickTaskItemCallback = LIKFOEGBMBI;
		AGEEOOJKGOB = KNGGELMJEFN;
		KLKMGDHCLMC = FOIFOHNKLON;
		HLOLDIMHKNO hLOLDIMHKNO = AGEEOOJKGOB.DFFBDLFEJMK;
		ACHMCPDFFNM.text = hLOLDIMHKNO.LOFOELMBDBM.EFBNCCHMFCE;
		EGGFMCMCMOK.text = hLOLDIMHKNO.CKDEHPPKOEB.EFBNCCHMFCE;
		NMLEDDFACCG.ABKMCKCGHPF(() =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.OJCCDAKGFGH(CS_0024_003C_003E8__locals5.onClickTaskItemCallback);
		});
		NIBLGLHHJDN.ABKMCKCGHPF(() =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.JBBNCAJPFML();
		});
		IMGHLAAAHKD();
		BGONNKLCOHL();
	}

	private void OJCCDAKGFGH(Action<FGHNEBCJNEE> LIKFOEGBMBI)
	{
		DLOMMFIBMEL CS_0024_003C_003E8__locals8 = new DLOMMFIBMEL();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.onClickTaskItemCallback = LIKFOEGBMBI;
		KLKMGDHCLMC(obj: false);
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.GunExamine, AGEEOOJKGOB.DFFBDLFEJMK.IHCHOJFOAAJ, (int no) =>
		{
			if (no == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
				{
					CS_0024_003C_003E8__locals8._003C_003E4__this.IMGHLAAAHKD();
					CS_0024_003C_003E8__locals8.onClickTaskItemCallback?.Invoke(CS_0024_003C_003E8__locals8._003C_003E4__this);
					CS_0024_003C_003E8__locals8._003C_003E4__this.EAIPKOIFPAA();
					CS_0024_003C_003E8__locals8._003C_003E4__this.KLKMGDHCLMC(obj: true);
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
			else
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.KLKMGDHCLMC(obj: true);
			}
		});
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void JBBNCAJPFML()
	{
		KLKMGDHCLMC(obj: false);
		Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)AGEEOOJKGOB.DFFBDLFEJMK.HDJGHIGNODI);
	}

	private void IMGHLAAAHKD()
	{
		if (AGEEOOJKGOB.BMPNJPBGDOI == EOICOPLMKAL.KEMLMCIDHHN.KCBJJCNFAHO.Recived)
		{
			ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(400105, AGEEOOJKGOB.OCGKIPODAEB, AGEEOOJKGOB.OCGKIPODAEB);
		}
		else
		{
			uint num = Math.Min(AGEEOOJKGOB.OGHMGIMNKIL, AGEEOOJKGOB.OCGKIPODAEB);
			ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(400105, num, AGEEOOJKGOB.OCGKIPODAEB);
		}
		GMJGMENDLDL.KJKHOEOBEPE(AGEEOOJKGOB.BMPNJPBGDOI == EOICOPLMKAL.KEMLMCIDHHN.KCBJJCNFAHO.Recived);
		KKMMGECEJFO.KJKHOEOBEPE(AGEEOOJKGOB.BMPNJPBGDOI == EOICOPLMKAL.KEMLMCIDHHN.KCBJJCNFAHO.UnCompleted);
		NMLEDDFACCG.transform.parent.KJKHOEOBEPE(AGEEOOJKGOB.BMPNJPBGDOI == EOICOPLMKAL.KEMLMCIDHHN.KCBJJCNFAHO.Completed);
		NIBLGLHHJDN.transform.parent.KJKHOEOBEPE(AGEEOOJKGOB.BMPNJPBGDOI == EOICOPLMKAL.KEMLMCIDHHN.KCBJJCNFAHO.UnCompletedJump);
	}
}
