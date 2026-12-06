using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class KPAPOJAFCEN : Singleton<KPAPOJAFCEN>
{
	[CompilerGenerated]
	private sealed class ELEAFBGOAGB
	{
		public KPAPOJAFCEN _003C_003E4__this;

		public uint tableId;

		public bool setLock;

		public bool useOwnedVoice;

		public int contextVersion;

		public int requestVersion;

		public Action<PAKFDMOIIFN> loadedCallback;

		internal void COFLBNKPJBA(PAKFDMOIIFN o)
		{
			if ((o.GHOANJEJADK == _003C_003E4__this.AOGLCINKCFP || _003C_003E4__this.AOGLCINKCFP == 0L) && _003C_003E4__this.HAFOJLFGHPJ != null && !(null == o.LLJMDMEOLKJ) && (_003C_003E4__this.NNLFIJKCHON == null || ((KIBBHKACAFD)o).LCGJGHODNLB == _003C_003E4__this.NNLFIJKCHON.BOHJCMEPBHO))
			{
				BarrackHelper.JPLAOKPLEJF.MAGGFIJLKBI(_003C_003E4__this.HAFOJLFGHPJ.LLJMDMEOLKJ);
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.DLHPIHMPJFI(tableId);
				((KIBBHKACAFD)o).PHHMOJGLJPA();
				_003C_003E4__this.KABNJDKPAML(setLock && eOICOPLMKAL == null);
				Singleton<MessageSystemEx>.Instance.SendMessage(29006u, o);
				o.LLJMDMEOLKJ.GGIKAPJFCNL<GFAnimationEvent>().stopAudioOnDestroy = true;
				Singleton<BBFGJIIADLF>.Instance.LBKFGAEBHME(eOICOPLMKAL);
			}
		}

		internal void EPCKBNODCFP(PAKFDMOIIFN o)
		{
			if (!useOwnedVoice || (contextVersion == _003C_003E4__this.PLAPOPNIIPM && requestVersion == _003C_003E4__this.APGKCACOAIB))
			{
				loadedCallback?.Invoke(o);
			}
		}

		public ELEAFBGOAGB()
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

	[CompilerGenerated]
	private sealed class PCGIOFHBKOG
	{
		public Action<bool> loadedEndCallback;

		public ELEAFBGOAGB CS_0024_003C_003E8__locals1;

		internal void ONHHDHGFLFJ(bool changed)
		{
			if (!CS_0024_003C_003E8__locals1.useOwnedVoice || (CS_0024_003C_003E8__locals1.contextVersion == CS_0024_003C_003E8__locals1._003C_003E4__this.PLAPOPNIIPM && CS_0024_003C_003E8__locals1.requestVersion == CS_0024_003C_003E8__locals1._003C_003E4__this.APGKCACOAIB))
			{
				loadedEndCallback(changed);
			}
		}

		public PCGIOFHBKOG()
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

	[CompilerGenerated]
	private sealed class DAHCFDMNHJC
	{
		public Action callback;

		internal void OPEDHKEGANM(bool b)
		{
			BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.FJCKNDEFDKB(KGLHBNLBMMA: true);
			callback?.Invoke();
		}

		public DAHCFDMNHJC()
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

	public bool CCJIGFFJDJF;

	[CompilerGenerated]
	private long KHAHJCDKNHC__BackingField;

	[CompilerGenerated]
	private EOICOPLMKAL ECGPGKHJEDK__BackingField;

	[CompilerGenerated]
	private long AOBEJOCGPFC__BackingField;

	private static readonly int EBCJNBAPGBF = 3;

	private List<KIBBHKACAFD> JLHBGMMOGBN;

	private HNPFEEOGIDC AOEKGMOJCCI;

	private static string OFLGBMBBNOO = "Effect_sum/Other/EFF_Command_Character_Switch";

	private GameObject LEENIECICIJ;

	private static string ICDGDCAHGBJ = "Effect_sum/Other/EFF_Command_Clothes_Change";

	private GameObject MDCMACKMIGO;

	public Action PDLFODLBCBC;

	private GameObject MOFJLKBNILO;

	[CompilerGenerated]
	private KIBBHKACAFD APAOIMGAAEA__BackingField;

	private bool FKHBPAPAIOI;

	private int PLAPOPNIIPM;

	private int APGKCACOAIB;

	private bool DIFCOLHFMNM;

	private Dictionary<uint, GameObject> KECPGPGDKDN = new Dictionary<uint, GameObject>();

	private GameObject KBIIJPMOENC;

	public uint IHAIMBMHJOG;

	private GameObject OPJOALFIACL;

	public long AOGLCINKCFP
	{
		[CompilerGenerated]
		get
		{
			return KHAHJCDKNHC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KHAHJCDKNHC__BackingField = value;
		}
	}

	public EOICOPLMKAL NNLFIJKCHON
	{
		[CompilerGenerated]
		get
		{
			return ECGPGKHJEDK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ECGPGKHJEDK__BackingField = value;
		}
	}

	public long PAGFJGLLMEB
	{
		[CompilerGenerated]
		get
		{
			return AOBEJOCGPFC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AOBEJOCGPFC__BackingField = value;
		}
	}

	private List<KIBBHKACAFD> LHCNEJDMDOD
	{
		get
		{
			if (JLHBGMMOGBN == null)
			{
				JLHBGMMOGBN = new List<KIBBHKACAFD>();
			}
			return JLHBGMMOGBN;
		}
	}

	public HNPFEEOGIDC HNPFEEOGIDC => AOEKGMOJCCI;

	public bool BJFIHGGNBMB
	{
		get
		{
			if (AOEKGMOJCCI != null)
			{
				return AOEKGMOJCCI.FGGGLNNKBCG();
			}
			return true;
		}
	}

	private GameObject PPGKPMPAEGG => BarrackHelper.GMOEDEAPDJM.KFONEAKIICM;

	public GameObject KFONEAKIICM => PPGKPMPAEGG;

	public GameObject OIKJKOAJIEK
	{
		get
		{
			if (null == MOFJLKBNILO)
			{
				MOFJLKBNILO = new GameObject("TmpGunModelParentObj");
			}
			return MOFJLKBNILO;
		}
	}

	public KIBBHKACAFD HAFOJLFGHPJ
	{
		[CompilerGenerated]
		get
		{
			return APAOIMGAAEA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			APAOIMGAAEA__BackingField = value;
		}
	}

	public bool FKCANDANEMD
	{
		get
		{
			return DIFCOLHFMNM;
		}
		set
		{
			DIFCOLHFMNM = value;
		}
	}

	public bool KJAILMABJBC => BarrackHelper.GMOEDEAPDJM.JKABFCMMLNO == PLDJEJPNAMB.KEFDPJLHFCE.Support;

	public int NNOKJELELHD(uint IHCHOJFOAAJ, uint JACONMNICNN)
	{
		if (LHCNEJDMDOD.Count <= 0)
		{
			return -1;
		}
		for (int i = 0; i < LHCNEJDMDOD.Count; i++)
		{
			if (LHCNEJDMDOD.get_Item(i).LCGJGHODNLB == JACONMNICNN && LHCNEJDMDOD.get_Item(i).GHOANJEJADK == IHCHOJFOAAJ)
			{
				return i;
			}
		}
		return -1;
	}

	public void KEGMCEPFHGI(Action<PAKFDMOIIFN> JJKNCOLEFOO = null)
	{
		if (AOGLCINKCFP != 0L)
		{
			EOICOPLMKAL hFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.DFGCLCEBKAC(AOGLCINKCFP);
			CDODJDILIDJ(hFFBNOLPGEK, JJKNCOLEFOO);
		}
	}

	public void INBOGLABGPL(Action<bool> MBOABMODEAL = null)
	{
		if (AOGLCINKCFP != 0L)
		{
			CCJIGFFJDJF = false;
			AGCGHFJKNEE(MBOABMODEAL);
		}
	}

	public void BNECNPFAIBH(EOICOPLMKAL HFFBNOLPGEK, bool NGDDOAACBCM = true, Action<PAKFDMOIIFN> JJKNCOLEFOO = null, bool LIIDBBPNFOI = true, Action<bool> MBOABMODEAL = null)
	{
		ELEAFBGOAGB CS_0024_003C_003E8__locals26 = new ELEAFBGOAGB();
		CS_0024_003C_003E8__locals26._003C_003E4__this = this;
		CS_0024_003C_003E8__locals26.setLock = LIIDBBPNFOI;
		if (HFFBNOLPGEK == null)
		{
			return;
		}
		if (NNLFIJKCHON != null && !NNLFIJKCHON.ELFJKFACLLH() && HFFBNOLPGEK.ELFJKFACLLH())
		{
			PAGFJGLLMEB = NNLFIJKCHON.IHCHOJFOAAJ;
		}
		AOGLCINKCFP = HFFBNOLPGEK.OMPKIALFHKL;
		NNLFIJKCHON = HFFBNOLPGEK;
		CS_0024_003C_003E8__locals26.tableId = HFFBNOLPGEK.OMPKIALFHKL;
		uint num = HFFBNOLPGEK.BOHJCMEPBHO;
		JJKNCOLEFOO = (Action<PAKFDMOIIFN>)Delegate.Combine(JJKNCOLEFOO, (Action<PAKFDMOIIFN>)((PAKFDMOIIFN o) =>
		{
			if ((o.GHOANJEJADK == CS_0024_003C_003E8__locals26._003C_003E4__this.AOGLCINKCFP || CS_0024_003C_003E8__locals26._003C_003E4__this.AOGLCINKCFP == 0L) && CS_0024_003C_003E8__locals26._003C_003E4__this.HAFOJLFGHPJ != null && !(null == o.LLJMDMEOLKJ) && (CS_0024_003C_003E8__locals26._003C_003E4__this.NNLFIJKCHON == null || ((KIBBHKACAFD)o).LCGJGHODNLB == CS_0024_003C_003E8__locals26._003C_003E4__this.NNLFIJKCHON.BOHJCMEPBHO))
			{
				BarrackHelper.JPLAOKPLEJF.MAGGFIJLKBI(CS_0024_003C_003E8__locals26._003C_003E4__this.HAFOJLFGHPJ.LLJMDMEOLKJ);
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.DLHPIHMPJFI(CS_0024_003C_003E8__locals26.tableId);
				((KIBBHKACAFD)o).PHHMOJGLJPA();
				CS_0024_003C_003E8__locals26._003C_003E4__this.KABNJDKPAML(CS_0024_003C_003E8__locals26.setLock && eOICOPLMKAL == null);
				Singleton<MessageSystemEx>.Instance.SendMessage(29006u, o);
				o.LLJMDMEOLKJ.GGIKAPJFCNL<GFAnimationEvent>().stopAudioOnDestroy = true;
				Singleton<BBFGJIIADLF>.Instance.LBKFGAEBHME(eOICOPLMKAL);
			}
		}));
		CS_0024_003C_003E8__locals26.contextVersion = PLAPOPNIIPM;
		CS_0024_003C_003E8__locals26.requestVersion = ++APGKCACOAIB;
		CS_0024_003C_003E8__locals26.useOwnedVoice = FKHBPAPAIOI;
		CS_0024_003C_003E8__locals26.loadedCallback = JJKNCOLEFOO;
		JJKNCOLEFOO = (PAKFDMOIIFN o) =>
		{
			if (!CS_0024_003C_003E8__locals26.useOwnedVoice || (CS_0024_003C_003E8__locals26.contextVersion == CS_0024_003C_003E8__locals26._003C_003E4__this.PLAPOPNIIPM && CS_0024_003C_003E8__locals26.requestVersion == CS_0024_003C_003E8__locals26._003C_003E4__this.APGKCACOAIB))
			{
				CS_0024_003C_003E8__locals26.loadedCallback?.Invoke(o);
			}
		};
		if (MBOABMODEAL != null)
		{
			PCGIOFHBKOG pCGIOFHBKOG = new PCGIOFHBKOG();
			pCGIOFHBKOG.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals26;
			pCGIOFHBKOG.loadedEndCallback = MBOABMODEAL;
			MBOABMODEAL = (bool changed) =>
			{
				if (!pCGIOFHBKOG.CS_0024_003C_003E8__locals1.useOwnedVoice || (pCGIOFHBKOG.CS_0024_003C_003E8__locals1.contextVersion == pCGIOFHBKOG.CS_0024_003C_003E8__locals1._003C_003E4__this.PLAPOPNIIPM && pCGIOFHBKOG.CS_0024_003C_003E8__locals1.requestVersion == pCGIOFHBKOG.CS_0024_003C_003E8__locals1._003C_003E4__this.APGKCACOAIB))
				{
					pCGIOFHBKOG.loadedEndCallback(changed);
				}
			};
		}
		int num2 = NNOKJELELHD(CS_0024_003C_003E8__locals26.tableId, num);
		if (num2 >= 0)
		{
			KIBBHKACAFD kIBBHKACAFD = LHCNEJDMDOD.get_Item(num2);
			kIBBHKACAFD.ALFGLEAFFCL(FKHBPAPAIOI);
			kIBBHKACAFD.BFGDLCJNHGK(HFFBNOLPGEK);
			if (kIBBHKACAFD.HKIAHPPIIPP)
			{
				if (HAFOJLFGHPJ.GHOANJEJADK == CS_0024_003C_003E8__locals26.tableId && HAFOJLFGHPJ.LCGJGHODNLB == num)
				{
					uint num3 = HFFBNOLPGEK.GOOJKACKHMK?.CMJCEJMNODO ?? HFFBNOLPGEK.GOPBIHCCKAD.FBCJAAKEGHB;
					CCLIEPEBJPB gCJKPDLBMCJ = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(HFFBNOLPGEK.HOHEFNPLCLH);
					HAFOJLFGHPJ.PFLFKMFFHJP(num3, gCJKPDLBMCJ);
					HAFOJLFGHPJ.ENHCKKMNMLG = MBOABMODEAL;
					HAFOJLFGHPJ.FJCKNDEFDKB(KGLHBNLBMMA: true);
					JJKNCOLEFOO?.Invoke(kIBBHKACAFD);
					MBOABMODEAL?.Invoke(obj: false);
				}
				else
				{
					HAFOJLFGHPJ.FJCKNDEFDKB(KGLHBNLBMMA: false);
					HAFOJLFGHPJ.ENHCKKMNMLG = null;
					HAFOJLFGHPJ = kIBBHKACAFD;
					JJKNCOLEFOO?.Invoke(kIBBHKACAFD);
					MBOABMODEAL?.Invoke(obj: false);
				}
			}
			else
			{
				HAFOJLFGHPJ.FJCKNDEFDKB(KGLHBNLBMMA: false);
				HAFOJLFGHPJ.ENHCKKMNMLG = null;
				HAFOJLFGHPJ = kIBBHKACAFD;
				if (CS_0024_003C_003E8__locals26.useOwnedVoice)
				{
					HAFOJLFGHPJ.JBBIPFANPKH = JJKNCOLEFOO;
				}
				JJKNCOLEFOO?.Invoke(kIBBHKACAFD);
				HAFOJLFGHPJ.ENHCKKMNMLG = MBOABMODEAL;
			}
		}
		else
		{
			KIBBHKACAFD kIBBHKACAFD2 = new KIBBHKACAFD();
			kIBBHKACAFD2.ALFGLEAFFCL(FKHBPAPAIOI);
			kIBBHKACAFD2.PAPJDGEPNMB = CPEHLOJBOFN.BarrackGun;
			kIBBHKACAFD2.BFANDOFGJBP = NGDDOAACBCM;
			kIBBHKACAFD2.JBBIPFANPKH = JJKNCOLEFOO;
			kIBBHKACAFD2.ENHCKKMNMLG = MBOABMODEAL;
			kIBBHKACAFD2.PKBKGFGNFBL(HFFBNOLPGEK);
			AHPNMLOOFDI(kIBBHKACAFD2);
			kIBBHKACAFD2.GHHMGPGKEBD();
			EHGCBIIMPEH();
			if (HAFOJLFGHPJ != null)
			{
				HAFOJLFGHPJ.FJCKNDEFDKB(KGLHBNLBMMA: false);
			}
			HAFOJLFGHPJ = kIBBHKACAFD2;
		}
	}

	public void KHMJPPBGPMK(uint CABMHIFLLGP, bool MKEAFHKCNOO = false)
	{
		IHAIMBMHJOG = CABMHIFLLGP;
		CFDHBLJFFLN(CABMHIFLLGP == 0);
		if (CABMHIFLLGP == 0)
		{
			foreach (KeyValuePair<uint, GameObject> item in KECPGPGDKDN)
			{
				item.Value.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			KBIIJPMOENC?.KJKHOEOBEPE(MKEAFHKCNOO);
			Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF?.OJANFKFFDEL(201001u);
			return;
		}
		JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(CABMHIFLLGP);
		if (!KECPGPGDKDN.ContainsKey(CABMHIFLLGP))
		{
			string lJOKKHADJFE = "Assets/ConfigPrefab/Nonbattle_Timeline/SupportTeam_Timeline/" + dataById.CLPIBAHMDDP + "/c_" + dataById.CLPIBAHMDDP + "_Idle.prefab";
			GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
			if (gameObject != null)
			{
				KECPGPGDKDN.Add(CABMHIFLLGP, gameObject);
				gameObject.transform.SetParent(BarrackHelper.GMOEDEAPDJM.CKPAJNGHFNH.transform);
				gameObject.transform.MDCAEBBOIKK();
				gameObject.transform.localEulerAngles = Vector3.up * (float)dataById.AJKEPHLDPAG;
			}
		}
		foreach (KeyValuePair<uint, GameObject> item2 in KECPGPGDKDN)
		{
			item2.Value.KJKHOEOBEPE(item2.Key == CABMHIFLLGP);
			if (item2.Key == CABMHIFLLGP)
			{
				BarrackHelper.JPLAOKPLEJF.MAGGFIJLKBI(item2.Value);
			}
		}
		Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF?.OJANFKFFDEL(dataById.GFKBEMLDKHJ);
		Singleton<KOOODOBOGBA>.Instance.KNEJBIJJEOM(1017u);
		if (KBIIJPMOENC == null)
		{
			KBIIJPMOENC = Singleton<JIHMNDGPNMF>.Instance.ALIEOMDMDBN("ChrScreenPanelV3_Lock_Mesh");
			KBIIJPMOENC.transform.SetParent(BarrackHelper.GMOEDEAPDJM.CKPAJNGHFNH.transform);
			KBIIJPMOENC.transform.MDCAEBBOIKK();
			KBIIJPMOENC.transform.localPosition = Vector3.forward;
		}
		KBIIJPMOENC.KJKHOEOBEPE(MKEAFHKCNOO);
		if (KECPGPGDKDN.ContainsKey(CABMHIFLLGP))
		{
			DitherSetting ditherSetting = KECPGPGDKDN.get_Item(CABMHIFLLGP).GGIKAPJFCNL<DitherSetting>();
			if (MKEAFHKCNOO)
			{
				ditherSetting.shouldHolographic = true;
				ditherSetting.holographicIntensity = 0.33f;
				ditherSetting.holographicWidth = 10f;
			}
			else
			{
				ditherSetting.shouldHolographic = false;
				ditherSetting.holographicIntensity = 0f;
				ditherSetting.holographicWidth = 10f;
			}
			ditherSetting.APNGOKOPEDD();
		}
	}

	public void EMDBMPGBOJC(uint GLMHFKJLMDP, uint JACONMNICNN, Action<bool> MBOABMODEAL = null, bool LIIDBBPNFOI = false)
	{
		EOICOPLMKAL hFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP) ?? Singleton<JPNCPBHPNLA>.Instance.EDIDLJDOPMF(GLMHFKJLMDP);
		EMDBMPGBOJC(hFFBNOLPGEK, JACONMNICNN, MBOABMODEAL, LIIDBBPNFOI);
	}

	public void KABNJDKPAML(bool OLNJLCGMCGL)
	{
		if (HAFOJLFGHPJ != null && null != HAFOJLFGHPJ.LLJMDMEOLKJ)
		{
			HAFOJLFGHPJ.HGGCCKLJBIN(OLNJLCGMCGL);
		}
	}

	public void PAAKLOJHMLO(Action<bool> MBOABMODEAL = null)
	{
		if (PAGFJGLLMEB == 0L)
		{
			LoggerHelper.Error("OriginGunId == 0 不可还原模型！");
		}
		else
		{
			PAAKLOJHMLO((uint)PAGFJGLLMEB, MBOABMODEAL);
		}
	}

	public void AGFOPPBGIAP()
	{
		foreach (KIBBHKACAFD item in LHCNEJDMDOD)
		{
			CriWareAudioController.JDJAIPDKAJB(item.LLJMDMEOLKJ);
		}
	}

	public void NEAKPCGMBJB(Action JJKNCOLEFOO = null)
	{
		DAHCFDMNHJC CS_0024_003C_003E8__locals3 = new DAHCFDMNHJC();
		CS_0024_003C_003E8__locals3.callback = JJKNCOLEFOO;
		ALFGLEAFFCL(DOPNDNCHIAB: false);
		KIBBHKACAFD kIBBHKACAFD = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ;
		uint num = Singleton<AOBGNMCNGKP>.Instance.NPGNMGGGMNG();
		CCJIGFFJDJF = false;
		if (kIBBHKACAFD == null || !kIBBHKACAFD.HKIAHPPIIPP || kIBBHKACAFD.HBDBPEHOLAP || num != BarrackHelper.JNODPEICECO.AOGLCINKCFP)
		{
			EOICOPLMKAL hFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
			BarrackHelper.JNODPEICECO.CDODJDILIDJ(hFFBNOLPGEK, (PAKFDMOIIFN o) =>
			{
				o.FJCKNDEFDKB(KGLHBNLBMMA: true);
				if (o.HKIAHPPIIPP)
				{
					Singleton<AOBGNMCNGKP>.Instance.FPOLHIKDPCK();
				}
			}, LIIDBBPNFOI: true, (bool b) =>
			{
				BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.FJCKNDEFDKB(KGLHBNLBMMA: true);
				CS_0024_003C_003E8__locals3.callback?.Invoke();
			});
		}
		else
		{
			BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.FJCKNDEFDKB(KGLHBNLBMMA: true);
			Singleton<AOBGNMCNGKP>.Instance.FPOLHIKDPCK();
			CS_0024_003C_003E8__locals3.callback?.Invoke();
		}
	}

	public void HIBNODEEAMA(Action<PAKFDMOIIFN> JJKNCOLEFOO = null)
	{
		if (AOGLCINKCFP != 0L)
		{
			EOICOPLMKAL hFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.DFGCLCEBKAC(AOGLCINKCFP, GNNMPHMIFFF: false);
			CDODJDILIDJ(hFFBNOLPGEK, JJKNCOLEFOO);
		}
	}

	private void CFDHBLJFFLN(bool FMDHHEJLPML)
	{
		if (OPJOALFIACL == null)
		{
			string lJOKKHADJFE = "Assets/_UI/Character/Support/ChrSupportMainPanel_Empty_Mesh.prefab";
			OPJOALFIACL = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
			if (OPJOALFIACL != null)
			{
				OPJOALFIACL.transform.SetParent(BarrackHelper.GMOEDEAPDJM.CKPAJNGHFNH.transform);
			}
		}
		OPJOALFIACL.KJKHOEOBEPE(FMDHHEJLPML);
	}

	public void FAJOGIPDLLF()
	{
		Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Barrack);
		Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.HCLHKANHJGB.gameObject.SetActive(value: true);
		Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.PKMCADKMLAF(BBBNMHJHDJO.Base, HPMKKJHLDFO: false);
		Singleton<KPAPOJAFCEN>.Instance.OEEGIHNKBGK(ECACABAAFDJ: true);
	}

	public KIBBHKACAFD JHGFMNEAILO(uint GLMHFKJLMDP, uint JACONMNICNN)
	{
		int num = NNOKJELELHD(GLMHFKJLMDP, JACONMNICNN);
		if (num < 0)
		{
			return null;
		}
		return LHCNEJDMDOD.get_Item(num);
	}

	public void GGJOGOPEAEI()
	{
		foreach (KIBBHKACAFD item in LHCNEJDMDOD)
		{
			item.FJCKNDEFDKB(item.GHOANJEJADK == HAFOJLFGHPJ.GHOANJEJADK && item.LCGJGHODNLB == HAFOJLFGHPJ.LCGJGHODNLB);
		}
		for (int i = 0; i < KFONEAKIICM.transform.childCount; i++)
		{
			Transform child = KFONEAKIICM.transform.GetChild(i);
			if (child.name.Equals("TmpGunModelParentObj") && child.childCount == 0)
			{
				UnityEngine.Object.Destroy(child.gameObject);
			}
		}
	}

	public void FMGBNPAFBAD()
	{
		PAGFJGLLMEB = 0L;
	}

	public double IOMCDIOJKEI(string EFGBOBEHCGC)
	{
		if (HAFOJLFGHPJ == null)
		{
			LoggerHelper.Error("Barrack当前Model为空!");
			return 0.0;
		}
		return HAFOJLFGHPJ.IOMCDIOJKEI(EFGBOBEHCGC);
	}

	public void MOKMENFIJFE()
	{
		if (AOEKGMOJCCI != null && !AOEKGMOJCCI.FGGGLNNKBCG())
		{
			AOEKGMOJCCI.BGEOHDGJPOC();
			AOEKGMOJCCI = null;
		}
	}

	public void AEHKMBMMNGB(KIBBHKACAFD BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ != null && NNOKJELELHD(BPNAMLNEDMJ) >= 0)
		{
			LHCNEJDMDOD.Remove(BPNAMLNEDMJ);
		}
	}

	public void KJBHIMGBIDN()
	{
		AOEKGMOJCCI = new HNPFEEOGIDC();
	}

	public void CDODJDILIDJ(long GLMHFKJLMDP, Action<PAKFDMOIIFN> JJKNCOLEFOO = null, bool LIIDBBPNFOI = true, Action<bool> MBOABMODEAL = null)
	{
		EOICOPLMKAL hFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP) ?? Singleton<JPNCPBHPNLA>.Instance.EDIDLJDOPMF((uint)GLMHFKJLMDP);
		CDODJDILIDJ(hFFBNOLPGEK, JJKNCOLEFOO, LIIDBBPNFOI, MBOABMODEAL);
	}

	public void FJOFADIHJPL(ulong EICKOKPLAJM, CCLIEPEBJPB GCJKPDLBMCJ = null)
	{
		if (GCJKPDLBMCJ == null)
		{
			GCJKPDLBMCJ = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(EICKOKPLAJM);
		}
		if (GCJKPDLBMCJ.KOPEKKOAHAD == 0L)
		{
			return;
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GCJKPDLBMCJ.KOPEKKOAHAD);
		if (eOICOPLMKAL == null)
		{
			return;
		}
		for (int i = 0; i < LHCNEJDMDOD.Count; i++)
		{
			KIBBHKACAFD kIBBHKACAFD = LHCNEJDMDOD.get_Item(i);
			if (LHCNEJDMDOD.get_Item(i).GHOANJEJADK == eOICOPLMKAL.OMPKIALFHKL && kIBBHKACAFD != null && !kIBBHKACAFD.HBDBPEHOLAP && !(null == kIBBHKACAFD.LLJMDMEOLKJ))
			{
				kIBBHKACAFD.PFLFKMFFHJP(EICKOKPLAJM, GCJKPDLBMCJ, AGMBJAFGOMF: true);
			}
		}
	}

	public void IFCMBCDCDEO()
	{
		AOGLCINKCFP = 0L;
	}

	public void LPGHBBNLIFA()
	{
		INBOGLABGPL();
	}

	private void EHGCBIIMPEH()
	{
		int count = LHCNEJDMDOD.Count;
		if (count <= EBCJNBAPGBF)
		{
			return;
		}
		for (int num = count - EBCJNBAPGBF - 1; num >= 0; num--)
		{
			if (LHCNEJDMDOD.get_Item(num).HKIAHPPIIPP)
			{
				LHCNEJDMDOD.get_Item(num).BGEOHDGJPOC();
				AEHKMBMMNGB(LHCNEJDMDOD.get_Item(num));
			}
			else
			{
				LHCNEJDMDOD.get_Item(num).HBDBPEHOLAP = true;
				AEHKMBMMNGB(LHCNEJDMDOD.get_Item(num));
			}
		}
	}

	public void BCFEMHBMJDO(FFNJFLLKPJB JMHKAOIICOG)
	{
		BCFEMHBMJDO(JMHKAOIICOG.ToString());
	}

	public void EMDBMPGBOJC(EOICOPLMKAL HFFBNOLPGEK, uint JACONMNICNN, Action<bool> MBOABMODEAL = null, bool LIIDBBPNFOI = false)
	{
		if (HFFBNOLPGEK == null)
		{
			LoggerHelper.Error("ChangeClothes gunCmdData is null!");
			MBOABMODEAL?.Invoke(obj: false);
		}
		else if (JACONMNICNN == 0)
		{
			LoggerHelper.Error("ChangeClothes clothesId == 0");
			MBOABMODEAL?.Invoke(obj: false);
		}
		else
		{
			HFFBNOLPGEK.PIJGCJOHBDF(JACONMNICNN);
			CDODJDILIDJ(HFFBNOLPGEK, null, LIIDBBPNFOI, MBOABMODEAL);
		}
	}

	public void ALFGLEAFFCL(bool DOPNDNCHIAB)
	{
		if (FKHBPAPAIOI != DOPNDNCHIAB)
		{
			PLAPOPNIIPM++;
		}
		FKHBPAPAIOI = DOPNDNCHIAB;
		foreach (KIBBHKACAFD item in LHCNEJDMDOD)
		{
			item.ALFGLEAFFCL(DOPNDNCHIAB);
		}
	}

	public void HIPBJHOKEGD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IFCMBCDCDEO();
		FMGBNPAFBAD();
	}

	public void AHPNMLOOFDI(KIBBHKACAFD BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ != null)
		{
			int num = NNOKJELELHD(BPNAMLNEDMJ);
			if (num >= 0)
			{
				LHCNEJDMDOD.set_Item(num, BPNAMLNEDMJ);
			}
			if (!(PPGKPMPAEGG == null))
			{
				BPNAMLNEDMJ.CDGBJPIFIIN(PPGKPMPAEGG.transform);
				LHCNEJDMDOD.Add(BPNAMLNEDMJ);
			}
		}
	}

	protected override void PPDFDNHBAIB()
	{
		base.PPDFDNHBAIB();
		Singleton<MessageSystemEx>.Instance.RemoveListener(33008u, HIPBJHOKEGD);
	}

	public void BCFEMHBMJDO(string EFGBOBEHCGC)
	{
		KIBBHKACAFD kIBBHKACAFD = HAFOJLFGHPJ;
		if (kIBBHKACAFD == null)
		{
			Debug.LogError("当前模型为空!");
			return;
		}
		if (EFGBOBEHCGC == FFNJFLLKPJB.BarrackIdle.ToString())
		{
			kIBBHKACAFD.EHMDJBPDNHP(FFNJFLLKPJB.battleIdle.ToString());
			kIBBHKACAFD.AEBPGIHNDFO(HAGLNLAFGNA: false);
			kIBBHKACAFD.KNIJAEIAICJ();
			kIBBHKACAFD.DBNCPILBMEF();
		}
		else if (EFGBOBEHCGC == FFNJFLLKPJB.battleIdle.ToString())
		{
			kIBBHKACAFD.EHMDJBPDNHP(FFNJFLLKPJB.BarrackIdle.ToString());
		}
		kIBBHKACAFD.CIAEDPEJOJI(EFGBOBEHCGC);
	}

	public void OEEGIHNKBGK(bool ECACABAAFDJ, bool PDNMCKDEDBP = true)
	{
		if (PDNMCKDEDBP)
		{
			if (ECACABAAFDJ)
			{
				KBEBLHEANKM.CKHENGIOEJI(PPGKPMPAEGG.transform, KBEBLHEANKM.HFBHJCMDEBI);
			}
			else
			{
				KBEBLHEANKM.CKHENGIOEJI(PPGKPMPAEGG.transform, KBEBLHEANKM.JMFLNCCFENO);
			}
		}
		else
		{
			PPGKPMPAEGG.SetActive(ECACABAAFDJ);
		}
	}

	public void GCOIBHGFMOC()
	{
		if (FKHBPAPAIOI)
		{
			ALFGLEAFFCL(DOPNDNCHIAB: false);
		}
		APGKCACOAIB++;
		foreach (KIBBHKACAFD item in LHCNEJDMDOD)
		{
			item.KNIJAEIAICJ();
			item.BGEOHDGJPOC();
		}
		foreach (KeyValuePair<uint, GameObject> item2 in KECPGPGDKDN)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item2.Value);
		}
		KECPGPGDKDN.Clear();
		LHCNEJDMDOD.Clear();
		AOEKGMOJCCI?.ENGADFKMDHK();
		HAFOJLFGHPJ?.BGEOHDGJPOC();
		HAFOJLFGHPJ = null;
		FKCANDANEMD = false;
		if (null != MOFJLKBNILO)
		{
			if (MOFJLKBNILO.transform.childCount > 0)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(MOFJLKBNILO.transform.GetChild(0).gameObject);
			}
			UnityEngine.Object.DestroyImmediate(MOFJLKBNILO);
		}
		if (KFONEAKIICM != null)
		{
			for (int i = 0; i < PPGKPMPAEGG.transform.childCount; i++)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PPGKPMPAEGG.transform.GetChild(0).gameObject);
			}
		}
		if (null != LEENIECICIJ)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LEENIECICIJ);
		}
	}

	public void OMKLOEPJDKP(string LJOKKHADJFE = null)
	{
		if (null == LEENIECICIJ)
		{
			if (LJOKKHADJFE == null)
			{
				LJOKKHADJFE = OFLGBMBBNOO;
			}
			LEENIECICIJ = Singleton<JIHMNDGPNMF>.Instance.IDOCLMMMDFD(LJOKKHADJFE);
		}
		if (!(null == LEENIECICIJ))
		{
			LEENIECICIJ.SetActive(value: false);
			LEENIECICIJ.SetActive(value: true);
		}
	}

	public void CDODJDILIDJ(EOICOPLMKAL HFFBNOLPGEK, Action<PAKFDMOIIFN> JJKNCOLEFOO = null, bool LIIDBBPNFOI = true, Action<bool> MBOABMODEAL = null)
	{
		if (HFFBNOLPGEK != null)
		{
			BNECNPFAIBH(HFFBNOLPGEK, NGDDOAACBCM: true, JJKNCOLEFOO, LIIDBBPNFOI, MBOABMODEAL);
			uint num = HFFBNOLPGEK.OMPKIALFHKL;
			if (Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF != null)
			{
				Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.LBDGCEOOMOI(num);
			}
			Singleton<KOOODOBOGBA>.Instance.KNEJBIJJEOM(num);
		}
	}

	public void BMLELJKJPBE(string LJOKKHADJFE = null)
	{
		if (null == MDCMACKMIGO)
		{
			if (LJOKKHADJFE == null)
			{
				LJOKKHADJFE = ICDGDCAHGBJ;
			}
			MDCMACKMIGO = Singleton<JIHMNDGPNMF>.Instance.IDOCLMMMDFD(LJOKKHADJFE);
		}
		if (!(null == MDCMACKMIGO))
		{
			MDCMACKMIGO.SetActive(value: false);
			MDCMACKMIGO.SetActive(value: true);
		}
	}

	public int NNOKJELELHD(KIBBHKACAFD FOLFKGHKJJK)
	{
		return NNOKJELELHD(FOLFKGHKJJK.GHOANJEJADK, FOLFKGHKJJK.LCGJGHODNLB);
	}

	protected override void AJDJGIBPJBJ()
	{
		base.AJDJGIBPJBJ();
		Singleton<MessageSystemEx>.Instance.AddListener(33008u, HIPBJHOKEGD);
	}

	private uint DOJDKECEBAL(uint GLMHFKJLMDP)
	{
		return Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP)?.BOHJCMEPBHO ?? LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP).LOOJIMMPAKK;
	}

	public void HPEBKFPJJNJ()
	{
		if ((bool)MDCMACKMIGO)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(MDCMACKMIGO);
		}
	}

	public void OGGJMOACEFK()
	{
		BCFEMHBMJDO(FFNJFLLKPJB.BarrackIdle.ToString());
		HAFOJLFGHPJ.KNIJAEIAICJ();
		HAFOJLFGHPJ.DBNCPILBMEF();
		HAFOJLFGHPJ.AEBPGIHNDFO(HAGLNLAFGNA: false);
	}

	public void PAAKLOJHMLO(uint GLMHFKJLMDP, Action<bool> MBOABMODEAL = null)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP) ?? Singleton<JPNCPBHPNLA>.Instance.EDIDLJDOPMF(GLMHFKJLMDP);
		eOICOPLMKAL.PIJGCJOHBDF(0u);
		CDODJDILIDJ(eOICOPLMKAL, null, LIIDBBPNFOI: false, MBOABMODEAL);
	}

	public void AGCGHFJKNEE(Action<bool> MBOABMODEAL = null)
	{
		if (AOGLCINKCFP == 0L)
		{
			LoggerHelper.Error("RevertGunModel == 0 不可还原模型！");
		}
		else
		{
			PAAKLOJHMLO((uint)AOGLCINKCFP, MBOABMODEAL);
		}
	}

	public void FINIPFLIPKJ(bool KGLHBNLBMMA)
	{
		if (HAFOJLFGHPJ == null)
		{
			LoggerHelper.Error("当前Model为空!");
		}
		else
		{
			HAFOJLFGHPJ.LLJMDMEOLKJ.SetActive(KGLHBNLBMMA);
		}
	}
}
