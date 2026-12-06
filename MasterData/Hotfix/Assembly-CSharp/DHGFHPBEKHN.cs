using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DarKov.UI;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;

public class DHGFHPBEKHN : NNMDFGDHBIO
{
	public enum CBDILAGHPPG
	{
		PC,
		Mobile
	}

	[CompilerGenerated]
	private sealed class OGDBEEHNJMC
	{
		public DHGFHPBEKHN _003C_003E4__this;

		public int generation;

		public GameObject root;

		internal void APHNGGMDOFN(string path, UnityEngine.Object asset, object data)
		{
			GameObject gameObject = asset as GameObject;
			if (!_003C_003E4__this.KPGAKHIKMJC || generation != _003C_003E4__this.MBMABEFFNLB)
			{
				if (gameObject != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
				if (root != null)
				{
					UnityEngine.Object.Destroy(root);
				}
				return;
			}
			if (gameObject != null)
			{
				try
				{
					_003C_003E4__this.JIIGGMOBAJO = new ADJIAMLDHGO(root, gameObject);
				}
				catch (Exception aJHOHMNKFJH)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
					ICGIBJMKKJL.HCACLDKOOCC("Failed to initialize resident bag: {0}", aJHOHMNKFJH);
				}
			}
			else
			{
				ICGIBJMKKJL.HCACLDKOOCC("Failed to load resident bag: {0}", path);
			}
			if (_003C_003E4__this.JIIGGMOBAJO == null)
			{
				UnityEngine.Object.Destroy(root);
				_003C_003E4__this.OFCBLIKALHJ = false;
				_003C_003E4__this.HGIFFDMBLKP(null);
			}
			else
			{
				_003C_003E4__this.NMIFANMJMDM(generation);
			}
		}

		public OGDBEEHNJMC()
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
	private sealed class FCCMONBHCIG
	{
		public DHGFHPBEKHN _003C_003E4__this;

		public int generation;

		internal void EBLBOJEPFBH(object _)
		{
			if (!_003C_003E4__this.KPGAKHIKMJC || generation != _003C_003E4__this.MBMABEFFNLB)
			{
				return;
			}
			_003C_003E4__this.CKCFLIOCGIA = null;
			bool flag;
			try
			{
				flag = _003C_003E4__this.JIIGGMOBAJO.JLOBCCGBJGO();
			}
			catch (Exception aJHOHMNKFJH)
			{
				ICGIBJMKKJL.HCACLDKOOCC("Failed to preload resident bag content: {0}", aJHOHMNKFJH);
				ADJIAMLDHGO jIIGGMOBAJO = _003C_003E4__this.JIIGGMOBAJO;
				_003C_003E4__this.JIIGGMOBAJO = null;
				_003C_003E4__this.OFCBLIKALHJ = false;
				try
				{
					jIIGGMOBAJO?.AJLAPNAAMPO();
					return;
				}
				finally
				{
					_003C_003E4__this.HGIFFDMBLKP(null);
				}
			}
			if (!flag)
			{
				_003C_003E4__this.NMIFANMJMDM(generation);
				return;
			}
			_003C_003E4__this.OFCBLIKALHJ = false;
			_003C_003E4__this.HGIFFDMBLKP(_003C_003E4__this.JIIGGMOBAJO);
		}

		public FCCMONBHCIG()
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
	private sealed class PCFFAIGBHKE<T> where T : PMGFNCDEIDC, new()
	{
		public BDFKKLCPFGI data;

		public DHGFHPBEKHN _003C_003E4__this;

		internal void PEAJCMDIODL()
		{
			if (data != null)
			{
				_003C_003E4__this.JIEKJGNMANP(data);
			}
		}

		public PCFFAIGBHKE()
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

	private bool KPGAKHIKMJC;

	private KBAAOFFKDDI LDKFMNDJCKD;

	private PMGFNCDEIDC FHMDCOIFELP;

	private PMGFNCDEIDC DKCFMMIPAMI;

	private ADJIAMLDHGO JIIGGMOBAJO;

	private readonly List<Action<ADJIAMLDHGO>> DNOFBMODBOE = new List<Action<ADJIAMLDHGO>>();

	private bool OFCBLIKALHJ;

	private ELFHGMIKNKC CKCFLIOCGIA;

	private int MBMABEFFNLB;

	[CompilerGenerated]
	private CBDILAGHPPG JAAGFNLFOHN__BackingField;

	private readonly LPANIGGEIOP FKPAFJDMHJM = new LPANIGGEIOP();

	private Dictionary<int, global::LPKGJADKMOM<IOEEGAIGBEJ>> DFADMILANGC = new Dictionary<int, global::LPKGJADKMOM<IOEEGAIGBEJ>>(8);

	private UIKeyboardEventMono EGMFEEALCCG;

	private const uint KOAMPGCDDHC = 5u;

	private const uint BOGBKONBNKO = 8u;

	public static bool CCIKDEADFFH = true;

	public static bool HMNCIDHFFLI = true;

	public CBDILAGHPPG GLEPBHJEDJM
	{
		[CompilerGenerated]
		get
		{
			return JAAGFNLFOHN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JAAGFNLFOHN__BackingField = value;
		}
	}

	public bool FLIEAFHCOJM
	{
		get
		{
			if (KPGAKHIKMJC && DKCFMMIPAMI != null && DKCFMMIPAMI.FDIOCHKGNKC && FHMDCOIFELP == DKCFMMIPAMI && DKCFMMIPAMI.NHINJBKIHMN)
			{
				return !FKPAFJDMHJM.NGALKLJCJAI(null);
			}
			return false;
		}
	}

	public string ACMGIJMDJAG => FKPAFJDMHJM.DNPADPBJIKE;

	public event Action<CBDILAGHPPG> AMEBOANIGOC;

	public void IJGLLOFBMID(object AGFOOEIJDHF)
	{
		if (KPGAKHIKMJC)
		{
			FKPAFJDMHJM.KFFMEBCNCFJ(AGFOOEIJDHF);
		}
	}

	public void HBOFFMCBFLO(KeyCode CLPIBAHMDDP)
	{
		if (null == EGMFEEALCCG)
		{
			ICGIBJMKKJL.HCACLDKOOCC("UnRegistrationKeyboard  uiKeyboardEventCore is null");
		}
		else
		{
			EGMFEEALCCG.HBOFFMCBFLO(CLPIBAHMDDP);
		}
	}

	private T OLJLPGOFMEE<T>(int ONMOPBIIKHF) where T : PMGFNCDEIDC, new()
	{
		return LDKFMNDJCKD.OLJLPGOFMEE<T>(ONMOPBIIKHF);
	}

	internal void JLGEINCGLAB(Action<ADJIAMLDHGO> JJKNCOLEFOO)
	{
		OGDBEEHNJMC CS_0024_003C_003E8__locals17 = new OGDBEEHNJMC();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		if (!KPGAKHIKMJC)
		{
			JJKNCOLEFOO?.Invoke(null);
			return;
		}
		if (JIIGGMOBAJO != null && !OFCBLIKALHJ)
		{
			JJKNCOLEFOO?.Invoke(JIIGGMOBAJO);
			return;
		}
		if (JJKNCOLEFOO != null)
		{
			DNOFBMODBOE.Add(JJKNCOLEFOO);
		}
		if (OFCBLIKALHJ)
		{
			return;
		}
		OFCBLIKALHJ = true;
		CS_0024_003C_003E8__locals17.generation = MBMABEFFNLB;
		Transform transform = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Default).NJGOAIEBIIC().transform;
		CS_0024_003C_003E8__locals17.root = ADJIAMLDHGO.MHGNGDAFGBB(transform);
		Singleton<JIHMNDGPNMF>.Instance.ICIKGCOPEJC("ES/PlayerDetails/ESPlayerDetailsPackageItem.prefab", (string path, UnityEngine.Object asset, object data) =>
		{
			GameObject gameObject = asset as GameObject;
			if (!CS_0024_003C_003E8__locals17._003C_003E4__this.KPGAKHIKMJC || CS_0024_003C_003E8__locals17.generation != CS_0024_003C_003E8__locals17._003C_003E4__this.MBMABEFFNLB)
			{
				if (gameObject != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
				if (CS_0024_003C_003E8__locals17.root != null)
				{
					UnityEngine.Object.Destroy(CS_0024_003C_003E8__locals17.root);
				}
			}
			else
			{
				if (gameObject != null)
				{
					try
					{
						CS_0024_003C_003E8__locals17._003C_003E4__this.JIIGGMOBAJO = new ADJIAMLDHGO(CS_0024_003C_003E8__locals17.root, gameObject);
					}
					catch (Exception aJHOHMNKFJH)
					{
						Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
						ICGIBJMKKJL.HCACLDKOOCC("Failed to initialize resident bag: {0}", aJHOHMNKFJH);
					}
				}
				else
				{
					ICGIBJMKKJL.HCACLDKOOCC("Failed to load resident bag: {0}", path);
				}
				if (CS_0024_003C_003E8__locals17._003C_003E4__this.JIIGGMOBAJO == null)
				{
					UnityEngine.Object.Destroy(CS_0024_003C_003E8__locals17.root);
					CS_0024_003C_003E8__locals17._003C_003E4__this.OFCBLIKALHJ = false;
					CS_0024_003C_003E8__locals17._003C_003E4__this.HGIFFDMBLKP(null);
				}
				else
				{
					CS_0024_003C_003E8__locals17._003C_003E4__this.NMIFANMJMDM(CS_0024_003C_003E8__locals17.generation);
				}
			}
		}, null, CS_0024_003C_003E8__locals17.root.transform);
	}

	public void MODICEEOPPK(int EBIKBKEKOHI, Action<IOEEGAIGBEJ> FGNENDIPBHM)
	{
		if (DFADMILANGC.ContainsKey(EBIKBKEKOHI))
		{
			Dictionary<int, global::LPKGJADKMOM<IOEEGAIGBEJ>> dFADMILANGC = DFADMILANGC;
			dFADMILANGC.set_Item(EBIKBKEKOHI, global::LPKGJADKMOM<IOEEGAIGBEJ>.LIPKFHHPDOF(dFADMILANGC.get_Item(EBIKBKEKOHI), FGNENDIPBHM));
		}
	}

	public void CADMIGPKNIM()
	{
		FHMDCOIFELP?.PGNLGPIBOMP();
	}

	private void FJBBAPEFNDN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		EDJCIPJGMJH();
	}

	public void OFDLEJHOCPA(KeyCode CLPIBAHMDDP, Action KKPMHNNMCEE, Action IDKNHFOILJL = null, Action KBDOBBKFELI = null, float KEHNHNCDDKP = 0f)
	{
		if (null == EGMFEEALCCG)
		{
			ICGIBJMKKJL.HCACLDKOOCC("RegistrationKeyboardAction  uiKeyboardEventCore is null");
		}
		else
		{
			EGMFEEALCCG.CPABNECANMF(CLPIBAHMDDP, KKPMHNNMCEE, IDKNHFOILJL, KBDOBBKFELI, KEHNHNCDDKP);
		}
	}

	public void BKLNOBHICGJ(int EBIKBKEKOHI, Action<IOEEGAIGBEJ> FGNENDIPBHM)
	{
		if (!DFADMILANGC.ContainsKey(EBIKBKEKOHI))
		{
			DFADMILANGC.Add(EBIKBKEKOHI, new global::LPKGJADKMOM<IOEEGAIGBEJ>());
		}
		Dictionary<int, global::LPKGJADKMOM<IOEEGAIGBEJ>> dFADMILANGC = DFADMILANGC;
		dFADMILANGC.set_Item(EBIKBKEKOHI, global::LPKGJADKMOM<IOEEGAIGBEJ>.PFGINIDOEPH(dFADMILANGC.get_Item(EBIKBKEKOHI), FGNENDIPBHM));
	}

	public void GADGPIKLDGC(int EBIKBKEKOHI, object DMLAAAJAFLL)
	{
		IOEEGAIGBEJ iOEEGAIGBEJ = null;
	}

	public bool JHBPDKOJIFF(object AGFOOEIJDHF)
	{
		if (KPGAKHIKMJC)
		{
			return FKPAFJDMHJM.NGALKLJCJAI(AGFOOEIJDHF);
		}
		return false;
	}

	private void EDJCIPJGMJH()
	{
		LFDFIFBFDOJ dataById = LKPKEOCIFAI.KKKBDMEEBAJ.GetDataById(5L);
		switch ((DEGGELNAKJC)Singleton<MHJIIPMGNOD>.Instance.KLFPHKLJFPM(dataById))
		{
		case DEGGELNAKJC.Off:
			CCIKDEADFFH = false;
			break;
		case DEGGELNAKJC.On:
			CCIKDEADFFH = true;
			break;
		}
	}

	public T JLAGCKLLMEN<T>(BDFKKLCPFGI DMLAAAJAFLL, params BEIDPJAJEAF[] EGDBNFCGDDA) where T : PMGFNCDEIDC, new()
	{
		FHMDCOIFELP = LDKFMNDJCKD.JLAGCKLLMEN<T>(DMLAAAJAFLL, EGDBNFCGDDA);
		return FHMDCOIFELP as T;
	}

	public override void BIAFEHHDHEF()
	{
		KPGAKHIKMJC = true;
		LDKFMNDJCKD = new KBAAOFFKDDI();
		Singleton<KOOODOBOGBA>.Instance.EBBLDIHOAAK(LODPNJFOIBN.UIDarKovGamePanel);
		Singleton<KOOODOBOGBA>.Instance.EBBLDIHOAAK(LODPNJFOIBN.UIESPlayerDetailsPanel);
		JLGEINCGLAB(null);
		global::HAICEOEAKOA<KJNPGDHCBFG> hAICEOEAKOA = new global::HAICEOEAKOA<KJNPGDHCBFG>();
		hAICEOEAKOA.LPGHBBNLIFA("UICommonFramework/ComTipsItemV2.prefab", new LOJLCPGAJFN());
		LDKFMNDJCKD.IIBABDMBIPF(0, hAICEOEAKOA);
		global::HAICEOEAKOA<KJNPGDHCBFG> hAICEOEAKOA2 = new global::HAICEOEAKOA<KJNPGDHCBFG>();
		hAICEOEAKOA2.LPGHBBNLIFA("UICommonFramework/ComTips2ItemV2.prefab", new LOJLCPGAJFN());
		LDKFMNDJCKD.IIBABDMBIPF(1, hAICEOEAKOA2);
		Singleton<MessageSystemEx>.Instance.AddListener(43020u, FJBBAPEFNDN);
		EDJCIPJGMJH();
	}

	public override void DMACILDKJIL()
	{
		Singleton<KOOODOBOGBA>.Instance.NDAENNBGIOH(NMBFAHLNFFF: false);
	}

	public PMGFNCDEIDC AODCMHPPFDK(DCILKJOMDEC PAPJDGEPNMB)
	{
		return LDKFMNDJCKD?.AODCMHPPFDK(PAPJDGEPNMB);
	}

	public void JIEKJGNMANP(BDFKKLCPFGI DMLAAAJAFLL, params BEIDPJAJEAF[] EGDBNFCGDDA)
	{
		if (FHMDCOIFELP != null && FHMDCOIFELP.MDOEPDEILIN == DMLAAAJAFLL)
		{
			FHMDCOIFELP = LDKFMNDJCKD.FNOPLAOOAJG(EGDBNFCGDDA);
		}
		else
		{
			LDKFMNDJCKD.JIEKJGNMANP(DMLAAAJAFLL, EGDBNFCGDDA);
		}
	}

	public void OIEOBHAPMEJ()
	{
		FHMDCOIFELP?.ALMBCFHECFE();
	}

	public bool FJBPPHEIODA(object AGFOOEIJDHF)
	{
		if (KPGAKHIKMJC)
		{
			return FKPAFJDMHJM.PLPJAIOMIDD(AGFOOEIJDHF);
		}
		return false;
	}

	public void MGBABOEPEIH(params BEIDPJAJEAF[] EGDBNFCGDDA)
	{
		FHMDCOIFELP = LDKFMNDJCKD.FNOPLAOOAJG(EGDBNFCGDDA);
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		FKPAFJDMHJM.OKLKJLAPMGP(DKCFMMIPAMI, DKCFMMIPAMI != null && FHMDCOIFELP != DKCFMMIPAMI);
		if (FHMDCOIFELP != null)
		{
			FHMDCOIFELP.LKOLLIOIEBI(PHLIBECGKMO);
		}
		LDKFMNDJCKD.LKOLLIOIEBI(PHLIBECGKMO);
	}

	public void CPABNECANMF(KeyCode CLPIBAHMDDP, Button ILBHDFODPJI, bool JAHJKNABLFO = false)
	{
		if (null == EGMFEEALCCG)
		{
			ICGIBJMKKJL.HCACLDKOOCC("RegistrationKeyboard  uiKeyboardEventCore is null");
		}
		else
		{
			EGMFEEALCCG.FIEKLPCOAKP(CLPIBAHMDDP, ILBHDFODPJI, JAHJKNABLFO);
		}
	}

	public override void HFDIIEGCJFF()
	{
		KPGAKHIKMJC = false;
		EDDKHDPEGON();
		LDKFMNDJCKD.GCOIBHGFMOC();
		FHMDCOIFELP = null;
		DKCFMMIPAMI = null;
		AMEBOANIGOC = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(43020u, FJBBAPEFNDN);
		FKPAFJDMHJM.NIJCKENBIHJ();
		if (!LBKIEKEGODH.KAKGOBDGHCI())
		{
			DarKovCursor.FJCKNDEFDKB();
		}
	}

	public void LPEDIGADHJC(CBDILAGHPPG GDOKHMHOCKH)
	{
		if (GLEPBHJEDJM != GDOKHMHOCKH)
		{
			GLEPBHJEDJM = GDOKHMHOCKH;
			AMEBOANIGOC?.Invoke(GDOKHMHOCKH);
		}
	}

	private void NMIFANMJMDM(int AFPNBBOHOEO)
	{
		FCCMONBHCIG CS_0024_003C_003E8__locals16 = new FCCMONBHCIG();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.generation = AFPNBBOHOEO;
		CKCFLIOCGIA = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object _) =>
		{
			if (CS_0024_003C_003E8__locals16._003C_003E4__this.KPGAKHIKMJC && CS_0024_003C_003E8__locals16.generation == CS_0024_003C_003E8__locals16._003C_003E4__this.MBMABEFFNLB)
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.CKCFLIOCGIA = null;
				bool flag;
				try
				{
					flag = CS_0024_003C_003E8__locals16._003C_003E4__this.JIIGGMOBAJO.JLOBCCGBJGO();
				}
				catch (Exception aJHOHMNKFJH)
				{
					ICGIBJMKKJL.HCACLDKOOCC("Failed to preload resident bag content: {0}", aJHOHMNKFJH);
					ADJIAMLDHGO jIIGGMOBAJO = CS_0024_003C_003E8__locals16._003C_003E4__this.JIIGGMOBAJO;
					CS_0024_003C_003E8__locals16._003C_003E4__this.JIIGGMOBAJO = null;
					CS_0024_003C_003E8__locals16._003C_003E4__this.OFCBLIKALHJ = false;
					try
					{
						jIIGGMOBAJO?.AJLAPNAAMPO();
						return;
					}
					finally
					{
						CS_0024_003C_003E8__locals16._003C_003E4__this.HGIFFDMBLKP(null);
					}
				}
				if (!flag)
				{
					CS_0024_003C_003E8__locals16._003C_003E4__this.NMIFANMJMDM(CS_0024_003C_003E8__locals16.generation);
				}
				else
				{
					CS_0024_003C_003E8__locals16._003C_003E4__this.OFCBLIKALHJ = false;
					CS_0024_003C_003E8__locals16._003C_003E4__this.HGIFFDMBLKP(CS_0024_003C_003E8__locals16._003C_003E4__this.JIIGGMOBAJO);
				}
			}
		});
	}

	public void NDBMAPFIBKI(PMGFNCDEIDC DOOKDDOEPED, CBDILAGHPPG GDOKHMHOCKH)
	{
		DKCFMMIPAMI = DOOKDDOEPED;
		LPEDIGADHJC(GDOKHMHOCKH);
	}

	private void EDDKHDPEGON()
	{
		MBMABEFFNLB++;
		OFCBLIKALHJ = false;
		CKCFLIOCGIA?.OFCHJEBIIKP();
		CKCFLIOCGIA = null;
		ADJIAMLDHGO jIIGGMOBAJO = JIIGGMOBAJO;
		JIIGGMOBAJO = null;
		try
		{
			jIIGGMOBAJO?.AJLAPNAAMPO();
		}
		finally
		{
			HGIFFDMBLKP(null);
		}
	}

	private void HGIFFDMBLKP(ADJIAMLDHGO MPAEEPBKAFK)
	{
		Action<ADJIAMLDHGO>[] array = DNOFBMODBOE.ToArray();
		DNOFBMODBOE.Clear();
		Action<ADJIAMLDHGO>[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i](MPAEEPBKAFK);
		}
	}

	public void ONOINKGCHKO(OGINJHLMKEB PAPJDGEPNMB)
	{
		LDKFMNDJCKD.ONOINKGCHKO((int)PAPJDGEPNMB);
	}

	public override void IFEOEGOLKAI(float PHLIBECGKMO)
	{
		if (FHMDCOIFELP != null)
		{
			FHMDCOIFELP.IFEOEGOLKAI();
		}
		FKPAFJDMHJM.OKLKJLAPMGP(DKCFMMIPAMI, DKCFMMIPAMI != null && FHMDCOIFELP != DKCFMMIPAMI);
	}

	public void EHALHBPKGIN(object AGFOOEIJDHF)
	{
		if (KPGAKHIKMJC)
		{
			FKPAFJDMHJM.GCOIBHGFMOC(AGFOOEIJDHF);
		}
	}

	public void KMNADPMNPJA(OGINJHLMKEB PAPJDGEPNMB, JJOEEGPJMJH FCMKJABEDAA)
	{
		LDKFMNDJCKD.KMNADPMNPJA((int)PAPJDGEPNMB, FCMKJABEDAA);
	}

	public NFGAGDKJJMC CPCNJPAPJLN<T>(BDFKKLCPFGI DMLAAAJAFLL, Action<T> JGOKJJCEKEH, Action<string> LEDAMGMLLHI, params BEIDPJAJEAF[] EGDBNFCGDDA) where T : PMGFNCDEIDC, new()
	{
		PCFFAIGBHKE<T> CS_0024_003C_003E8__locals6 = new PCFFAIGBHKE<T>();
		CS_0024_003C_003E8__locals6.data = DMLAAAJAFLL;
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		T dOOKDDOEPED = JLAGCKLLMEN<T>(CS_0024_003C_003E8__locals6.data, EGDBNFCGDDA);
		NFGAGDKJJMC nFGAGDKJJMC = new NFGAGDKJJMC(() =>
		{
			if (CS_0024_003C_003E8__locals6.data != null)
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.JIEKJGNMANP(CS_0024_003C_003E8__locals6.data);
			}
		});
		nFGAGDKJJMC.DNGOOEBKGBL(dOOKDDOEPED, JGOKJJCEKEH, LEDAMGMLLHI);
		return nFGAGDKJJMC;
	}

	public void JHKJNFPDCLE(UIKeyboardEventMono FMIMJPGEAEL)
	{
		EGMFEEALCCG = FMIMJPGEAEL;
	}

	public PMGFNCDEIDC LOHECKBOHHM()
	{
		return FHMDCOIFELP;
	}

	public void JFMPBAPKJHD(Transform[] JJDBINEHHEK)
	{
		LDKFMNDJCKD.JFMPBAPKJHD(JJDBINEHHEK);
	}

	public void COIPBFIJLHF(object AGFOOEIJDHF)
	{
		if (KPGAKHIKMJC)
		{
			FKPAFJDMHJM.KNENHEMPCIB(AGFOOEIJDHF);
		}
	}
}
