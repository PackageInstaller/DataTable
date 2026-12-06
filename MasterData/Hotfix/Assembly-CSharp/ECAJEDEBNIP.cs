using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ECAJEDEBNIP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class EIIHCCHFAEC
	{
		public uint PFINJNBFBFG;

		public bool HHDHJNNDNHM;

		public EIIHCCHFAEC()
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

	private enum LOHELPBNKLI
	{
		Chronicle,
		Intelligence
	}

	private class FACEFNGPAGI : global::ILIPKMFINDP<LOHELPBNKLI>
	{
		[CompilerGenerated]
		private sealed class MAJHDJAELHI
		{
			public Action callback;

			public MAJHDJAELHI()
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

			internal void AFKFJFGEMOM(global::ILIPKMFINDP<LOHELPBNKLI> _)
			{
				callback?.Invoke();
			}
		}

		private Text DCLHIBHKHKB;

		private RectTransform HDNOCBKKKCH;

		private RectTransform NDKDJMEBOGA;

		private Animator EOBHELMIIEL;

		public RectTransform AGDPKPFMHHL()
		{
			return NDKDJMEBOGA;
		}

		public void DILHFGKLEHM(bool MDGMOALONOI)
		{
			EOBHELMIIEL.SetBool("Lock", MDGMOALONOI);
		}

		public RectTransform MGBADNGFOHE()
		{
			return HDNOCBKKKCH;
		}

		public FACEFNGPAGI(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			DCLHIBHKHKB = component.GMBACJEEACH<Text>("mText_Name");
			HDNOCBKKKCH = component.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
			NDKDJMEBOGA = component.GMBACJEEACH<RectTransform>("mTrans_GrpNew");
			EOBHELMIIEL = IIHMKDNGOAA.GetComponent<Animator>();
			EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
			DILHFGKLEHM(MDGMOALONOI: false);
			NKKEJDKGIKJ(GFDABLKFBKG: false);
			MGBADNGFOHE().KJKHOEOBEPE(JLDANEKNAAH: false);
			AGDPKPFMHHL().KJKHOEOBEPE(JLDANEKNAAH: false);
		}

		protected override void OHDNOGJGOEC(LOHELPBNKLI GGFKMNJJDLE)
		{
			switch (GGFKMNJJDLE)
			{
			case LOHELPBNKLI.Chronicle:
				DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(399143);
				break;
			case LOHELPBNKLI.Intelligence:
				DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(399144);
				break;
			}
		}

		public void JHMPJCBCGLM(Action JJKNCOLEFOO)
		{
			MAJHDJAELHI CS_0024_003C_003E8__locals2 = new MAJHDJAELHI();
			CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
			OFGHPEHAJFA((global::ILIPKMFINDP<LOHELPBNKLI> _) =>
			{
				CS_0024_003C_003E8__locals2.callback?.Invoke();
			});
		}
	}

	private uint CILOLBFHGEB;

	private bool DNJKHODJANO;

	private Dictionary<LOHELPBNKLI, FACEFNGPAGI> JKLDNGDCEBM = new Dictionary<LOHELPBNKLI, FACEFNGPAGI>();

	private Dictionary<LOHELPBNKLI, global::ONKMKGKDLOA<ECAJEDEBNIP>> PMOMEKBBION = new Dictionary<LOHELPBNKLI, global::ONKMKGKDLOA<ECAJEDEBNIP>>();

	private global::EPGIOMOOBAK<LOHELPBNKLI, ECAJEDEBNIP> FOIDBCKBKLC;

	private LOHELPBNKLI GPBPAADEFEG;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button HOHGBNJIJGN;

	private Button FGDBIJGJKOD;

	private RectTransform EAFKOGAHFHE;

	private RectTransform DMNOKOKKABM;

	private void GDAGKPKHHNM()
	{
		MLMKNPCIAIB(HEODNAMEOGK.OnGuildWarDayRefresh, (DNJBEJGCEKM IHIJNGMLPPK) =>
		{
			if (!DNJKHODJANO)
			{
				Singleton<DJPFBGFCPHG>.Instance.HBEGHIGDLHN((int IOAFJEEHNFO) =>
				{
					if (IOAFJEEHNFO.PDGJBGCPCDD())
					{
						Singleton<DJPFBGFCPHG>.Instance.DOIGABFFGON(CILOLBFHGEB, (int NJGJJINEDHN) =>
						{
							if (NJGJJINEDHN.PDGJBGCPCDD())
							{
								if (Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
								{
									Singleton<DJPFBGFCPHG>.Instance.HHEDAPAEJHP(CILOLBFHGEB, (int CAMCAABEMBG) =>
									{
										if (CAMCAABEMBG.PDGJBGCPCDD())
										{
											BLNADMDHGNK();
										}
									});
								}
								else
								{
									BLNADMDHGNK();
								}
							}
						});
					}
				});
			}
		});
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		KACGLODFFFN();
	}

	private global::ONKMKGKDLOA<ECAJEDEBNIP> PAJLEMDGHCA(LOHELPBNKLI PAPJDGEPNMB)
	{
		global::ONKMKGKDLOA<ECAJEDEBNIP> oNKMKGKDLOA = null;
		switch (PAPJDGEPNMB)
		{
		case LOHELPBNKLI.Chronicle:
			oNKMKGKDLOA = new NEPBOGEKLMI(EAFKOGAHFHE, this, CILOLBFHGEB, DNJKHODJANO);
			break;
		case LOHELPBNKLI.Intelligence:
			oNKMKGKDLOA = new KCALPMICDBH(DMNOKOKKABM, this, CILOLBFHGEB, DNJKHODJANO);
			break;
		}
		if (oNKMKGKDLOA != null)
		{
			PMOMEKBBION.set_Item(PAPJDGEPNMB, oNKMKGKDLOA);
		}
		return oNKMKGKDLOA;
	}

	private ECAJEDEBNIP OAHHLCAIPAH(LOHELPBNKLI PAPJDGEPNMB)
	{
		return this;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		HOHGBNJIJGN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnChronicle");
		FGDBIJGJKOD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnIntelligence");
		EAFKOGAHFHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChronicleList");
		DMNOKOKKABM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Intelligence");
	}

	private void BLNADMDHGNK()
	{
		FOIDBCKBKLC.NAFEKOCCLMC<NEPBOGEKLMI>(LOHELPBNKLI.Chronicle)?.OOBMAFNFHCM();
		FOIDBCKBKLC.NAFEKOCCLMC<KCALPMICDBH>(LOHELPBNKLI.Intelligence)?.OOBMAFNFHCM();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		foreach (global::ONKMKGKDLOA<ECAJEDEBNIP> value in PMOMEKBBION.Values)
		{
			value.Update();
		}
	}

	private void MALDCMAGMNB(LOHELPBNKLI BNNEPNCJAHK, LOHELPBNKLI FEEJEHECLHL)
	{
		GPBPAADEFEG = FEEJEHECLHL;
	}

	[CompilerGenerated]
	private void PHNAGBBCNDE(int NJGJJINEDHN)
	{
		if (!NJGJJINEDHN.PDGJBGCPCDD())
		{
			return;
		}
		if (Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
		{
			Singleton<DJPFBGFCPHG>.Instance.HHEDAPAEJHP(CILOLBFHGEB, (int CAMCAABEMBG) =>
			{
				if (CAMCAABEMBG.PDGJBGCPCDD())
				{
					BLNADMDHGNK();
				}
			});
		}
		else
		{
			BLNADMDHGNK();
		}
	}

	private void GEIBLOHADIF()
	{
		FOIDBCKBKLC = new global::EPGIOMOOBAK<LOHELPBNKLI, ECAJEDEBNIP>();
		FOIDBCKBKLC.LPGHBBNLIFA(LEDMDHLNKCJ, PAJLEMDGHCA, OAHHLCAIPAH, MALDCMAGMNB);
		if (!Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
		{
			JKLDNGDCEBM.get_Item(LOHELPBNKLI.Intelligence).DILHFGKLEHM(MDGMOALONOI: true);
			JKLDNGDCEBM.get_Item(LOHELPBNKLI.Intelligence).JHMPJCBCGLM(() =>
			{
				/*Error: Stack underflow*/;
				_ = 4;
				/*Error near IL_0002: Read out of bounds.*/;
			});
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FOIDBCKBKLC.GCOIBHGFMOC();
	}

	[CompilerGenerated]
	private void BDNJMAOMKLD(int CAMCAABEMBG)
	{
		if (CAMCAABEMBG.PDGJBGCPCDD())
		{
			BLNADMDHGNK();
		}
	}

	[CompilerGenerated]
	private void COCLBEHCAPD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (DNJKHODJANO)
		{
			return;
		}
		Singleton<DJPFBGFCPHG>.Instance.HBEGHIGDLHN((int IOAFJEEHNFO) =>
		{
			if (IOAFJEEHNFO.PDGJBGCPCDD())
			{
				Singleton<DJPFBGFCPHG>.Instance.DOIGABFFGON(CILOLBFHGEB, (int NJGJJINEDHN) =>
				{
					if (NJGJJINEDHN.PDGJBGCPCDD())
					{
						if (Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
						{
							Singleton<DJPFBGFCPHG>.Instance.HHEDAPAEJHP(CILOLBFHGEB, (int CAMCAABEMBG) =>
							{
								if (CAMCAABEMBG.PDGJBGCPCDD())
								{
									BLNADMDHGNK();
								}
							});
						}
						else
						{
							BLNADMDHGNK();
						}
					}
				});
			}
		});
	}

	[CompilerGenerated]
	private void NAEOJOGAKHF(int IOAFJEEHNFO)
	{
		if (!IOAFJEEHNFO.PDGJBGCPCDD())
		{
			return;
		}
		Singleton<DJPFBGFCPHG>.Instance.DOIGABFFGON(CILOLBFHGEB, (int NJGJJINEDHN) =>
		{
			if (NJGJJINEDHN.PDGJBGCPCDD())
			{
				if (Singleton<DJPFBGFCPHG>.Instance.IKEFAGEKPMH())
				{
					Singleton<DJPFBGFCPHG>.Instance.HHEDAPAEJHP(CILOLBFHGEB, (int CAMCAABEMBG) =>
					{
						if (CAMCAABEMBG.PDGJBGCPCDD())
						{
							BLNADMDHGNK();
						}
					});
				}
				else
				{
					BLNADMDHGNK();
				}
			}
		});
	}

	private void KACGLODFFFN()
	{
		FOIDBCKBKLC.MLOGMAKDOEA(LOHELPBNKLI.Intelligence);
		FOIDBCKBKLC.MLOGMAKDOEA(LOHELPBNKLI.Chronicle);
	}

	private global::ILIPKMFINDP<LOHELPBNKLI> LEDMDHLNKCJ(LOHELPBNKLI PAPJDGEPNMB)
	{
		FACEFNGPAGI fACEFNGPAGI = null;
		switch (PAPJDGEPNMB)
		{
		case LOHELPBNKLI.Chronicle:
			fACEFNGPAGI = new FACEFNGPAGI(HOHGBNJIJGN.transform as RectTransform);
			if (!DNJKHODJANO)
			{
				UIRedPointWatcher.FNHOIPPPNIL(fACEFNGPAGI.MGBADNGFOHE(), "Main/Activity/Activity_GuildWar/Root/StoryInformation/Story");
				Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/StoryInformation/Story");
			}
			break;
		case LOHELPBNKLI.Intelligence:
			fACEFNGPAGI = new FACEFNGPAGI(FGDBIJGJKOD.transform as RectTransform);
			if (!DNJKHODJANO)
			{
				UIRedPointWatcher.FNHOIPPPNIL(fACEFNGPAGI.AGDPKPFMHHL(), "Activity_GuildWar_Information");
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Activity_GuildWar_Information");
			}
			break;
		}
		JKLDNGDCEBM.set_Item(PAPJDGEPNMB, fACEFNGPAGI);
		return fACEFNGPAGI;
	}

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
	}

	protected override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
		FOIDBCKBKLC.PPLJNFLDJLE();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		OOBMAFNFHCM();
	}

	public ECAJEDEBNIP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIIHCCHFAEC eIIHCCHFAEC = (EIIHCCHFAEC)BLBAOLKJKLI.CEGOMBCLFEM;
		if (eIIHCCHFAEC != null)
		{
			CILOLBFHGEB = eIIHCCHFAEC.PFINJNBFBFG;
			DNJKHODJANO = eIIHCCHFAEC.HHDHJNNDNHM;
		}
	}

	[CompilerGenerated]
	private void ECPICABEEPJ(GameObject BPHHALPPCME)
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NOGMBEJEMPA();
		GEIBLOHADIF();
		GDAGKPKHHNM();
	}
}
