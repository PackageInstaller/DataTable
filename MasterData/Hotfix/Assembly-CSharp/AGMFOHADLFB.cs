using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AGMFOHADLFB
{
	[CompilerGenerated]
	private sealed class EGLEIEKPBJL
	{
		public uint recipeId;

		public uint craftCount;

		public AGMFOHADLFB _003C_003E4__this;

		public Action<Action> _003C_003E9__1;

		public EGLEIEKPBJL()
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

		internal void NOJGPDEAMNL(int ret)
		{
			if (ret != -1000001)
			{
				return;
			}
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(MHJIIPMGNOD.PGOLDNCBFOK((Action close) =>
			{
				BAEEMPIFFFE CS_0024_003C_003E8__locals10 = new BAEEMPIFFFE();
				CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1 = this;
				CS_0024_003C_003E8__locals10.close = close;
				Singleton<MHJIIPMGNOD>.Instance.HOKCELLBIOB(_003C_003E4__this.AIHEPMBNIJA, _003C_003E4__this.MFKPKHGPOCK, recipeId, craftCount, (int againRet) =>
				{
					if (againRet == -1000001)
					{
						CS_0024_003C_003E8__locals10.close?.Invoke();
						EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = Singleton<MHJIIPMGNOD>.Instance.FDLPCOMEKOB(CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.AIHEPMBNIJA);
						EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG cMGICGNOAJD = null;
						if (lENOPOHNOGD != null && CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.MFKPKHGPOCK < lENOPOHNOGD.CGEIPFNNNGC.Count)
						{
							cMGICGNOAJD = lENOPOHNOGD.CGEIPFNNNGC[(int)CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.MFKPKHGPOCK];
						}
						CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.MCLJAJLDLNG(OOCIJJKLLCI: true, CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.AIHEPMBNIJA, CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.MFKPKHGPOCK, cMGICGNOAJD);
						CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.ABMLNPNKJCB?.Invoke();
					}
				});
			}));
			_003C_003E4__this.MCLJAJLDLNG(OOCIJJKLLCI: true, _003C_003E4__this.AIHEPMBNIJA, _003C_003E4__this.MFKPKHGPOCK);
			_003C_003E4__this.ABMLNPNKJCB?.Invoke();
		}

		internal void LKFEHPCKKDO(Action close)
		{
			BAEEMPIFFFE CS_0024_003C_003E8__locals10 = new BAEEMPIFFFE();
			CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals10.close = close;
			Singleton<MHJIIPMGNOD>.Instance.HOKCELLBIOB(_003C_003E4__this.AIHEPMBNIJA, _003C_003E4__this.MFKPKHGPOCK, recipeId, craftCount, (int againRet) =>
			{
				if (againRet == -1000001)
				{
					CS_0024_003C_003E8__locals10.close?.Invoke();
					EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = Singleton<MHJIIPMGNOD>.Instance.FDLPCOMEKOB(CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.AIHEPMBNIJA);
					EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG cMGICGNOAJD = null;
					if (lENOPOHNOGD != null && CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.MFKPKHGPOCK < lENOPOHNOGD.CGEIPFNNNGC.Count)
					{
						cMGICGNOAJD = lENOPOHNOGD.CGEIPFNNNGC[(int)CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.MFKPKHGPOCK];
					}
					CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.MCLJAJLDLNG(OOCIJJKLLCI: true, CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.AIHEPMBNIJA, CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.MFKPKHGPOCK, cMGICGNOAJD);
					CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.ABMLNPNKJCB?.Invoke();
				}
			});
		}
	}

	[CompilerGenerated]
	private sealed class BAEEMPIFFFE
	{
		public Action close;

		public EGLEIEKPBJL CS_0024_003C_003E8__locals1;

		internal void PIJFBAPCOKC(int againRet)
		{
			if (againRet == -1000001)
			{
				close?.Invoke();
				EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = Singleton<MHJIIPMGNOD>.Instance.FDLPCOMEKOB(CS_0024_003C_003E8__locals1._003C_003E4__this.AIHEPMBNIJA);
				EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG cMGICGNOAJD = null;
				if (lENOPOHNOGD != null && CS_0024_003C_003E8__locals1._003C_003E4__this.MFKPKHGPOCK < lENOPOHNOGD.CGEIPFNNNGC.Count)
				{
					cMGICGNOAJD = lENOPOHNOGD.CGEIPFNNNGC[(int)CS_0024_003C_003E8__locals1._003C_003E4__this.MFKPKHGPOCK];
				}
				CS_0024_003C_003E8__locals1._003C_003E4__this.MCLJAJLDLNG(OOCIJJKLLCI: true, CS_0024_003C_003E8__locals1._003C_003E4__this.AIHEPMBNIJA, CS_0024_003C_003E8__locals1._003C_003E4__this.MFKPKHGPOCK, cMGICGNOAJD);
				CS_0024_003C_003E8__locals1._003C_003E4__this.ABMLNPNKJCB?.Invoke();
			}
		}

		public BAEEMPIFFFE()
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
	}

	private bool OMFBLABHILE;

	private long FNCDCLDNEHD;

	private long LKMKJBENFJO = -1L;

	private int GFIICIALIBH = 1;

	private uint AIHEPMBNIJA;

	private uint MFKPKHGPOCK;

	private bool BOJBDCCAODD;

	private Action ABMLNPNKJCB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform NFKIDPLLFGA;

	private RectTransform IIFEABDNMHO;

	private Text AEAEMNGPIFA;

	private Image GCLAMIDCKEG;

	private RectTransform PJDDKBPFDHA;

	private RectTransform BIADDINIJDP;

	private Animator FIOPPNPPLJA;

	private GFButton JJLBABHKKNC;

	private RectTransform HDNOCBKKKCH;

	private RectTransform OKDDFIBONLK;

	private void GIBMDPNCKJG(uint MAHPLAAOBNC)
	{
		if (!(GCLAMIDCKEG == null))
		{
			BFOOMNDFDBJ dataById = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(MAHPLAAOBNC, ignoreEmpty: true);
			if (dataById != null)
			{
				GCLAMIDCKEG.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById.CICBJAGANKJ);
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void DHPIOBFAELO()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESScienceComposeItemDialog, new ENGJHDPDGKC.FEJJDMMPOAE
		{
			GFGAGCCCFNG = AIHEPMBNIJA,
			DPNKBFGMDAP = ((GFIICIALIBH == 2 || GFIICIALIBH == 3) ? ((int)MFKPKHGPOCK) : (-1))
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		IIFEABDNMHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNormal");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		PJDDKBPFDHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFinish");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		FIOPPNPPLJA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ESScienceMainEntranceResItem");
		JJLBABHKKNC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ESScienceMainEntranceResItem");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		OKDDFIBONLK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNew");
	}

	public void APCAJIEHOFK(bool NMBFAHLNFFF)
	{
		BOJBDCCAODD = NMBFAHLNFFF;
	}

	public AGMFOHADLFB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		MHCKECCEIAH.DCCGIKDBLPO(JJLBABHKKNC).onClick = LFOBCGNGCPB;
	}

	private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
	{
		if (AIHEPMBNIJA == 0)
		{
			return;
		}
		if (GFIICIALIBH == 1)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018067, PDJCJKCBEOC.CLIAKGFMLPI((EBOAPJKHDLL)AIHEPMBNIJA)));
			return;
		}
		Singleton<MHJIIPMGNOD>.Instance.OBOGFFEAAHA(AIHEPMBNIJA, MFKPKHGPOCK);
		AAMJDPHIJHI();
		ABMLNPNKJCB?.Invoke();
		if (GFIICIALIBH == 3)
		{
			EGLEIEKPBJL CS_0024_003C_003E8__locals15 = new EGLEIEKPBJL();
			CS_0024_003C_003E8__locals15._003C_003E4__this = this;
			if (CPCHHGOFGPK.NADKMOPHAHO())
			{
				return;
			}
			CPCHHGOFGPK.HLOBHDPCLOL();
			EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = Singleton<MHJIIPMGNOD>.Instance.FDLPCOMEKOB(AIHEPMBNIJA);
			if (lENOPOHNOGD == null || MFKPKHGPOCK >= lENOPOHNOGD.CGEIPFNNNGC.Count)
			{
				return;
			}
			EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG bJOFKALNDIG = lENOPOHNOGD.CGEIPFNNNGC[(int)MFKPKHGPOCK];
			if (bJOFKALNDIG == null || bJOFKALNDIG.PJANDAKLMFD == 0)
			{
				return;
			}
			CS_0024_003C_003E8__locals15.recipeId = bJOFKALNDIG.PJANDAKLMFD;
			CS_0024_003C_003E8__locals15.craftCount = bJOFKALNDIG.PLOJGEPEHHL;
			Singleton<MHJIIPMGNOD>.Instance.GGNAHOIANCI(AIHEPMBNIJA, MFKPKHGPOCK, (int ret) =>
			{
				if (ret == -1000001)
				{
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(MHJIIPMGNOD.PGOLDNCBFOK((Action close) =>
					{
						BAEEMPIFFFE CS_0024_003C_003E8__locals23 = new BAEEMPIFFFE();
						CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals15;
						CS_0024_003C_003E8__locals23.close = close;
						Singleton<MHJIIPMGNOD>.Instance.HOKCELLBIOB(CS_0024_003C_003E8__locals15._003C_003E4__this.AIHEPMBNIJA, CS_0024_003C_003E8__locals15._003C_003E4__this.MFKPKHGPOCK, CS_0024_003C_003E8__locals15.recipeId, CS_0024_003C_003E8__locals15.craftCount, (int againRet) =>
						{
							if (againRet == -1000001)
							{
								CS_0024_003C_003E8__locals23.close?.Invoke();
								EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD2 = Singleton<MHJIIPMGNOD>.Instance.FDLPCOMEKOB(CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1._003C_003E4__this.AIHEPMBNIJA);
								EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG cMGICGNOAJD = null;
								if (lENOPOHNOGD2 != null && CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1._003C_003E4__this.MFKPKHGPOCK < lENOPOHNOGD2.CGEIPFNNNGC.Count)
								{
									cMGICGNOAJD = lENOPOHNOGD2.CGEIPFNNNGC[(int)CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1._003C_003E4__this.MFKPKHGPOCK];
								}
								CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1._003C_003E4__this.MCLJAJLDLNG(OOCIJJKLLCI: true, CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1._003C_003E4__this.AIHEPMBNIJA, CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1._003C_003E4__this.MFKPKHGPOCK, cMGICGNOAJD);
								CS_0024_003C_003E8__locals23.CS_0024_003C_003E8__locals1._003C_003E4__this.ABMLNPNKJCB?.Invoke();
							}
						});
					}));
					CS_0024_003C_003E8__locals15._003C_003E4__this.MCLJAJLDLNG(OOCIJJKLLCI: true, CS_0024_003C_003E8__locals15._003C_003E4__this.AIHEPMBNIJA, CS_0024_003C_003E8__locals15._003C_003E4__this.MFKPKHGPOCK);
					CS_0024_003C_003E8__locals15._003C_003E4__this.ABMLNPNKJCB?.Invoke();
				}
			});
		}
		else if (BOJBDCCAODD || GFIICIALIBH == 0 || GFIICIALIBH == 2)
		{
			DHPIOBFAELO();
		}
	}

	private void JMIMJLGFKGJ()
	{
		HDNOCBKKKCH = IIOABMACGMK.Find("Root/Trans_RedPoint").GetComponent<RectTransform>();
		HDNOCBKKKCH.KJKHOEOBEPE(GFIICIALIBH == 3);
		AAMJDPHIJHI();
	}

	public void LKOLLIOIEBI()
	{
		if (!OMFBLABHILE)
		{
			return;
		}
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= FNCDCLDNEHD)
		{
			OMFBLABHILE = false;
			LKMKJBENFJO = -1L;
			GFIICIALIBH = 3;
			if (FIOPPNPPLJA != null)
			{
				FIOPPNPPLJA.SetInteger("Switch", 3);
			}
			JMIMJLGFKGJ();
			Singleton<MHJIIPMGNOD>.Instance.GMJODIAMIKG(KOIOGLNOFPH: true);
			ABMLNPNKJCB?.Invoke();
		}
		else
		{
			DAENKHHOPEP(KOIOGLNOFPH: false);
		}
	}

	public void MHEEICBDOEE()
	{
		OMFBLABHILE = false;
		LKMKJBENFJO = -1L;
	}

	private void AAMJDPHIJHI()
	{
		bool jLDANEKNAAH = GFIICIALIBH != 3 && GFIICIALIBH != 1 && !Singleton<MHJIIPMGNOD>.Instance.ABOCJAKLKMH(AIHEPMBNIJA, MFKPKHGPOCK);
		OKDDFIBONLK.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private void DAENKHHOPEP(bool KOIOGLNOFPH)
	{
		if (!(AEAEMNGPIFA == null))
		{
			long num = FNCDCLDNEHD - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num < 0)
			{
				num = 0L;
			}
			if (KOIOGLNOFPH || num != LKMKJBENFJO)
			{
				LKMKJBENFJO = num;
				AEAEMNGPIFA.text = NJLJGIPKOMP.KCDFELMIFOO(num);
			}
		}
	}

	public void MCLJAJLDLNG(bool OOCIJJKLLCI, uint AIHEPMBNIJA, uint MFKPKHGPOCK, EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG CMGICGNOAJD = null, Action ABMLNPNKJCB = null)
	{
		this.AIHEPMBNIJA = AIHEPMBNIJA;
		this.MFKPKHGPOCK = MFKPKHGPOCK;
		this.ABMLNPNKJCB = ABMLNPNKJCB;
		OMFBLABHILE = false;
		LKMKJBENFJO = -1L;
		int num = 1;
		if (OOCIJJKLLCI)
		{
			num = ((CMGICGNOAJD != null && CMGICGNOAJD.PJANDAKLMFD != 0) ? ((DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < CMGICGNOAJD.OLHCEDOOEKK) ? 2 : 3) : 0);
		}
		GFIICIALIBH = num;
		if (num == 2 || num == 3)
		{
			GIBMDPNCKJG(CMGICGNOAJD.PJANDAKLMFD);
		}
		if (num == 2)
		{
			FNCDCLDNEHD = CMGICGNOAJD.OLHCEDOOEKK;
			OMFBLABHILE = true;
			DAENKHHOPEP(KOIOGLNOFPH: true);
		}
		if (FIOPPNPPLJA != null)
		{
			FIOPPNPPLJA.SetInteger("Switch", num);
		}
		JMIMJLGFKGJ();
		AAMJDPHIJHI();
	}
}
