using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf;
using ProtoObject;

public class FMLHEMPKNAF : PFBMJGNNMAN
{
	public class NABIIGALPPO
	{
		[CompilerGenerated]
		private readonly uint EEHILFMHHOH__BackingField;

		[CompilerGenerated]
		private IGGNGIGKCGC FFOFOBKPMKD__BackingField;

		private uint DHLFKNAPBEB;

		private Dictionary<uint, OKFDNLAHEJO> JGNJANKOAEB = new Dictionary<uint, OKFDNLAHEJO>(16);

		private Dictionary<uint, HashSet<uint>> GPJBLFCGHMI = new Dictionary<uint, HashSet<uint>>(16);

		private HashSet<BDMBBEEBBJP> BFGKEMILACB = new HashSet<BDMBBEEBBJP>();

		private HashSet<OKFDNLAHEJO> KFMHMKOHONG = new HashSet<OKFDNLAHEJO>();

		private HashSet<uint> NNMNMENKAAL = new HashSet<uint>();

		private HashSet<uint> LBEKCPIDLMJ = new HashSet<uint>();

		private HashSet<uint> BLHCJLPPFEK = new HashSet<uint>();

		private Queue<uint> KNNADOIEIEA = new Queue<uint>();

		private Queue<FLEAJOOGLBG> LMLCABAKAIC = new Queue<FLEAJOOGLBG>();

		public float OLHCEDOOEKK = 8f;

		public uint BJHIGAPDGBP
		{
			[CompilerGenerated]
			get
			{
				return EEHILFMHHOH__BackingField;
			}
		}

		public IGGNGIGKCGC BFNMHCFDELN
		{
			[CompilerGenerated]
			get
			{
				return FFOFOBKPMKD__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				FFOFOBKPMKD__BackingField = value;
			}
		}

		public uint OMAIKMJICLN => DHLFKNAPBEB;

		public HashSet<BDMBBEEBBJP> PEFEKEGHKIN => BFGKEMILACB;

		public void Start()
		{
			if (BFNMHCFDELN != IGGNGIGKCGC.Abort)
			{
				BFNMHCFDELN = IGGNGIGKCGC.Running;
				GKMDLFEFNPA(0u);
			}
		}

		private void GDCPEHMNCNP()
		{
			CMHFCBLMKEL("表演{0}:队列结束", BJHIGAPDGBP);
			BFNMHCFDELN = IGGNGIGKCGC.End;
			GPHENGJFBCO();
		}

		public void CMDIPCEEPHO()
		{
			if (BFNMHCFDELN >= IGGNGIGKCGC.End)
			{
				return;
			}
			BFNMHCFDELN = IGGNGIGKCGC.Abort;
			foreach (OKFDNLAHEJO value in JGNJANKOAEB.Values)
			{
				if (value.BFNMHCFDELN < IGGNGIGKCGC.End)
				{
					value.CMDIPCEEPHO();
				}
			}
			GPHENGJFBCO();
		}

		public void BAKBFCDHKBN(FLEAJOOGLBG LPIFLLLNFCA)
		{
			LMLCABAKAIC.Enqueue(LPIFLLLNFCA);
		}

		public void GGMBBFPLMHH()
		{
			DHLFKNAPBEB = 0u;
			JGNJANKOAEB.Clear();
			GPJBLFCGHMI.Clear();
			BFGKEMILACB.Clear();
			KFMHMKOHONG.Clear();
			NNMNMENKAAL.Clear();
			LBEKCPIDLMJ.Clear();
			KNNADOIEIEA.Clear();
		}

		public void CMECAHJGCKI(OKFDNLAHEJO LPIFLLLNFCA, uint NDGHLIBMECM = 0u)
		{
			if (BFNMHCFDELN == IGGNGIGKCGC.Running)
			{
				CMHFCBLMKEL("表演{0}:添加{1}-{2}在事件({3})之后", BJHIGAPDGBP, LPIFLLLNFCA.BJHIGAPDGBP, LPIFLLLNFCA.GetType().Name, NDGHLIBMECM);
			}
			JGNJANKOAEB.Add(LPIFLLLNFCA.BJHIGAPDGBP, LPIFLLLNFCA);
			if (!GPJBLFCGHMI.TryGetValue(NDGHLIBMECM, out var value))
			{
				value = new HashSet<uint>();
				GPJBLFCGHMI.Add(NDGHLIBMECM, value);
			}
			value.Add(LPIFLLLNFCA.BJHIGAPDGBP);
			HashSet<BDMBBEEBBJP> hashSet = LPIFLLLNFCA.DPAMBCHCEKO();
			if (hashSet != null)
			{
				foreach (BDMBBEEBBJP item in hashSet)
				{
					if (!BFGKEMILACB.Contains(item))
					{
						BFGKEMILACB.Add(item);
					}
				}
			}
			hashSet = LPIFLLLNFCA.EIPODMMEHIG();
			if (hashSet == null)
			{
				return;
			}
			foreach (BDMBBEEBBJP item2 in hashSet)
			{
				item2.LJLGPNJMHOH.OLJMHPDBNNA(AAICLHCNDMK.CannotBeTargeted, 1u);
			}
		}

		public uint IANKCGBEOJA()
		{
			DHLFKNAPBEB++;
			return DHLFKNAPBEB;
		}

		public T JCHGNBBGDJO<T>(uint IHCHOJFOAAJ) where T : class, OKFDNLAHEJO
		{
			if (JGNJANKOAEB.TryGetValue(IHCHOJFOAAJ, out var value))
			{
				return (T)value;
			}
			return null;
		}

		public uint JICBBPKPFFC<T>() where T : OKFDNLAHEJO
		{
			foreach (OKFDNLAHEJO value in JGNJANKOAEB.Values)
			{
				if (value is T)
				{
					return value.BJHIGAPDGBP;
				}
			}
			return 0u;
		}

		public void LKOLLIOIEBI(float PHLIBECGKMO)
		{
			if (OLHCEDOOEKK > 0f)
			{
				OLHCEDOOEKK -= PHLIBECGKMO;
				if (OLHCEDOOEKK <= 0f)
				{
					CMDIPCEEPHO();
				}
			}
			if (KFMHMKOHONG.Count > 0)
			{
				foreach (OKFDNLAHEJO item in KFMHMKOHONG)
				{
					if (item.BFNMHCFDELN == IGGNGIGKCGC.Running)
					{
						item.Update(PHLIBECGKMO);
					}
					if (item.BFNMHCFDELN >= IGGNGIGKCGC.End)
					{
						GKMDLFEFNPA(item.BJHIGAPDGBP);
					}
				}
			}
			if (BLHCJLPPFEK.Count > 0)
			{
				foreach (uint item2 in BLHCJLPPFEK)
				{
					GKMDLFEFNPA(item2);
				}
				BLHCJLPPFEK.Clear();
			}
			if (LBEKCPIDLMJ.Count > 0)
			{
				foreach (uint item3 in LBEKCPIDLMJ)
				{
					OKFDNLAHEJO oKFDNLAHEJO = JGNJANKOAEB.get_Item(item3);
					if (KFMHMKOHONG.Contains(oKFDNLAHEJO))
					{
						KFMHMKOHONG.Remove(oKFDNLAHEJO);
					}
					else
					{
						ICGIBJMKKJL.HCACLDKOOCC("表演{0}:运行事件中找不到{1}-{2}", BJHIGAPDGBP, item3, oKFDNLAHEJO.GetType().Name);
					}
				}
				LBEKCPIDLMJ.Clear();
			}
			if (NNMNMENKAAL != null && NNMNMENKAAL.Count > 0)
			{
				foreach (uint item4 in NNMNMENKAAL)
				{
					OKFDNLAHEJO oKFDNLAHEJO2 = JGNJANKOAEB.get_Item(item4);
					if (oKFDNLAHEJO2.KIINJDJJPCF && oKFDNLAHEJO2.BFNMHCFDELN == IGGNGIGKCGC.Wait)
					{
						CMHFCBLMKEL("表演{0}:事件{1}-{2}开始自动执行", BJHIGAPDGBP, item4, oKFDNLAHEJO2.GetType().Name);
						oKFDNLAHEJO2.BCAPDAOGDPO();
					}
					else if (oKFDNLAHEJO2.BFNMHCFDELN == IGGNGIGKCGC.Running)
					{
						CMHFCBLMKEL("表演{0}:事件{1}-{2}已执行", BJHIGAPDGBP, item4, oKFDNLAHEJO2.GetType().Name);
					}
					KFMHMKOHONG.Add(oKFDNLAHEJO2);
				}
				NNMNMENKAAL.Clear();
			}
			if (GPJBLFCGHMI.Count == 0 && KFMHMKOHONG.Count == 0)
			{
				GDCPEHMNCNP();
			}
		}

		private void GKMDLFEFNPA(uint IHCHOJFOAAJ)
		{
			if (GPJBLFCGHMI.TryGetValue(IHCHOJFOAAJ, out var value))
			{
				foreach (uint item2 in value)
				{
					NNMNMENKAAL.Add(item2);
				}
				GPJBLFCGHMI.Remove(IHCHOJFOAAJ);
			}
			if (KNNADOIEIEA.Count > 0 && KNNADOIEIEA.Peek() == IHCHOJFOAAJ)
			{
				KNNADOIEIEA.Dequeue();
			}
			if (IHCHOJFOAAJ != 0)
			{
				OKFDNLAHEJO item = JGNJANKOAEB.get_Item(IHCHOJFOAAJ);
				if (KFMHMKOHONG.Contains(item))
				{
					LBEKCPIDLMJ.Add(IHCHOJFOAAJ);
				}
			}
		}

		public void FLPOOIMFOIA(uint IHCHOJFOAAJ)
		{
			KNNADOIEIEA.Enqueue(IHCHOJFOAAJ);
		}

		public void MCHDLFOLIFB()
		{
			if (BFNMHCFDELN < IGGNGIGKCGC.End && KNNADOIEIEA.Count != 0)
			{
				uint item = KNNADOIEIEA.Dequeue();
				BLHCJLPPFEK.Add(item);
			}
		}

		private void GPHENGJFBCO()
		{
			if (LMLCABAKAIC.Count <= 0)
			{
				return;
			}
			CMHFCBLMKEL($"表演{BJHIGAPDGBP}:开始执行演出后的处理");
			try
			{
				while (LMLCABAKAIC.Count > 0)
				{
					FLEAJOOGLBG fLEAJOOGLBG = LMLCABAKAIC.Dequeue();
					CMHFCBLMKEL("执行{0}", fLEAJOOGLBG.GetType().Name);
					fLEAJOOGLBG.BCAPDAOGDPO();
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
			LMLCABAKAIC.Clear();
		}

		public NABIIGALPPO(uint IHCHOJFOAAJ)
		{
			EEHILFMHHOH__BackingField = IHCHOJFOAAJ;
		}
	}

	[CompilerGenerated]
	private bool MGIMIHPHOJK__BackingField;

	private const float IONDEPMFODF = 10f;

	private float JFBAOCBELFL;

	private Dictionary<uint, NABIIGALPPO> BDJDNCIFHBA = new Dictionary<uint, NABIIGALPPO>(4);

	private Dictionary<uint, int> IBBMCHPHBEG = new Dictionary<uint, int>();

	private uint CDNIHCKJHKI;

	private HashSet<NABIIGALPPO> CIAKIKCNICB = new HashSet<NABIIGALPPO>();

	private HashSet<NABIIGALPPO> BMPEEOGNBIB = new HashSet<NABIIGALPPO>();

	private HashSet<NABIIGALPPO> BDFCOLAPMEF = new HashSet<NABIIGALPPO>();

	private NABIIGALPPO AKFIJMBAJOE;

	private readonly HashSet<Type> NELCGEEALKK = new HashSet<Type>
	{
		typeof(SLGInfo),
		typeof(JIJFKLNPAMD)
	};

	public IAIJEINMJKI FIKCDCHIBLJ = new IAIJEINMJKI();

	public IAIJEINMJKI MPBGDDOGEBL = new IAIJEINMJKI();

	public bool FOBPJKHOMBP
	{
		[CompilerGenerated]
		get
		{
			return MGIMIHPHOJK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MGIMIHPHOJK__BackingField = value;
		}
	}

	private void NBNIJDCKODP(GBDDENNDLIH.AHMHENJLGLJ.IBFKLKEPDHF DKMPBDOFJNA)
	{
		uint num = AKFIJMBAJOE.JICBBPKPFFC<PDGEOIKLCPM>();
		if (num == 0)
		{
			uint num2 = AKFIJMBAJOE.JICBBPKPFFC<PKHIECAIAHC>();
			if (num2 != 0)
			{
				PDGEOIKLCPM pDGEOIKLCPM = new PDGEOIKLCPM(AKFIJMBAJOE);
				pDGEOIKLCPM.LDMLDKJPKDI(DKMPBDOFJNA);
				AKFIJMBAJOE.CMECAHJGCKI(pDGEOIKLCPM, num2);
			}
			else
			{
				ICGIBJMKKJL.HCACLDKOOCC("没有找到合适的更新时机");
			}
		}
		else
		{
			AKFIJMBAJOE.JCHGNBBGDJO<PDGEOIKLCPM>(num).LDMLDKJPKDI(DKMPBDOFJNA);
		}
	}

	private void HDOMGFEMGJL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = FOBPJKHOMBP;
	}

	public override void FLEEKHBILKG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(2000057u, CKHPKPOBDPI);
		Singleton<MessageSystemEx>.Instance.AddListener(2000060u, OMLHJLCCECJ);
		Singleton<MessageSystemEx>.Instance.AddListener(2000062u, HDOMGFEMGJL);
	}

	public void HKLDIBJBAME()
	{
		if (FOBPJKHOMBP)
		{
			CMHFCBLMKEL("结束表演状态");
			GGMBBFPLMHH();
		}
	}

	private void CKHPKPOBDPI(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	private void GGMBBFPLMHH()
	{
		FOBPJKHOMBP = false;
		BDFCOLAPMEF.Clear();
		foreach (NABIIGALPPO item in CIAKIKCNICB)
		{
			if (item.BFNMHCFDELN == IGGNGIGKCGC.Running)
			{
				item.CMDIPCEEPHO();
			}
		}
		CIAKIKCNICB.Clear();
		BMPEEOGNBIB.Clear();
		BDJDNCIFHBA.Clear();
		JFBAOCBELFL = 0f;
	}

	public void CHHNMBBADMK(bool OLNJLCGMCGL)
	{
		if (OLNJLCGMCGL)
		{
			FIKCDCHIBLJ?.HEKHPDNAFMB();
		}
		else
		{
			MPBGDDOGEBL?.HEKHPDNAFMB();
		}
	}

	public bool CHMKFCJJFKB(BDMBBEEBBJP JENCAPAELCK)
	{
		if (AKFIJMBAJOE == null)
		{
			return false;
		}
		return AKFIJMBAJOE.PEFEKEGHKIN.Contains(JENCAPAELCK);
	}

	public void BNOLJJEDKIG<T>(T DMLAAAJAFLL, Action<T> BKAAJALFCPE)
	{
		if (AKFIJMBAJOE != null && AKFIJMBAJOE.BFNMHCFDELN < IGGNGIGKCGC.End)
		{
			CMHFCBLMKEL("延迟Action到表演{0}结束后执行", AKFIJMBAJOE.BJHIGAPDGBP);
			global::KPBJHHIBALI<T> lPIFLLLNFCA = new global::KPBJHHIBALI<T>(DMLAAAJAFLL, BKAAJALFCPE);
			AKFIJMBAJOE.BAKBFCDHKBN(lPIFLLLNFCA);
		}
		else
		{
			BKAAJALFCPE(DMLAAAJAFLL);
		}
	}

	public override void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		JBPFGMBGHOH();
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (!FOBPJKHOMBP)
		{
			return;
		}
		if (BDFCOLAPMEF.Count > 0)
		{
			foreach (NABIIGALPPO item in BDFCOLAPMEF)
			{
				CIAKIKCNICB.Add(item);
				item.Start();
			}
			BDFCOLAPMEF.Clear();
		}
		foreach (NABIIGALPPO item2 in CIAKIKCNICB)
		{
			if (item2.BFNMHCFDELN == IGGNGIGKCGC.Running)
			{
				item2.LKOLLIOIEBI(PHLIBECGKMO);
			}
			if (item2.BFNMHCFDELN >= IGGNGIGKCGC.End)
			{
				BMPEEOGNBIB.Add(item2);
			}
		}
		if (BMPEEOGNBIB.Count > 0)
		{
			foreach (NABIIGALPPO item3 in BMPEEOGNBIB)
			{
				OELJFIKAFPD(item3);
			}
			BMPEEOGNBIB.Clear();
		}
		JFBAOCBELFL -= PHLIBECGKMO;
		if (CIAKIKCNICB.Count == 0)
		{
			HKLDIBJBAME();
		}
		if (CIAKIKCNICB.Count > 0 && JFBAOCBELFL <= 0f)
		{
			CMHFCBLMKEL("保底时间强制结束表演状态");
			JBPFGMBGHOH();
		}
	}

	public override void GHPCAEGMIMN()
	{
	}

	private void OMLHJLCCECJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		EKAOLGIJPIH();
	}

	public override void NICOKPIEMHN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000057u, CKHPKPOBDPI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000060u, OMLHJLCCECJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000062u, HDOMGFEMGJL);
	}

	public void DHPDIENAANC()
	{
		foreach (NABIIGALPPO value in BDJDNCIFHBA.Values)
		{
			uint num = value.JICBBPKPFFC<BHNOALIIEFJ>();
			if (num != 0)
			{
				CMHFCBLMKEL("延迟Revive到表演{0}结束后执行", value.BJHIGAPDGBP);
				BBDEDOJGBJN lPIFLLLNFCA = new BBDEDOJGBJN(value);
				value.CMECAHJGCKI(lPIFLLLNFCA, num);
				break;
			}
		}
	}

	public void CKMJCMHEGON<T>(T DKMPBDOFJNA, Action<T> BKAAJALFCPE) where T : IMessage
	{
		if (AKFIJMBAJOE != null && AKFIJMBAJOE.BFNMHCFDELN < IGGNGIGKCGC.End)
		{
			if (NELCGEEALKK.Contains(typeof(T)))
			{
				CMHFCBLMKEL("延迟消息{0}到表演{1}结束后执行", typeof(T).FullName, AKFIJMBAJOE.BJHIGAPDGBP);
				global::OBNJGJPHOBA<T> lPIFLLLNFCA = new global::OBNJGJPHOBA<T>(DKMPBDOFJNA, BKAAJALFCPE);
				AKFIJMBAJOE.BAKBFCDHKBN(lPIFLLLNFCA);
				return;
			}
			if (DMAIBPDOCDD.CNEGNMJOJDI.PNKEDPKNGDA(MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.Perform) || DMAIBPDOCDD.CNEGNMJOJDI.PNKEDPKNGDA(MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.InteractTo))
			{
				if (DKMPBDOFJNA is GBDDENNDLIH.AHMHENJLGLJ.IBFKLKEPDHF dKMPBDOFJNA)
				{
					NBNIJDCKODP(dKMPBDOFJNA);
					return;
				}
				if (DKMPBDOFJNA is PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC.JHGLPNECNIF.FAFANLDCEPD fAFANLDCEPD)
				{
					if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(fAFANLDCEPD.BJHIGAPDGBP, out var PLJIMODMACH) && AKFIJMBAJOE.PEFEKEGHKIN.Contains(PLJIMODMACH))
					{
						CMHFCBLMKEL("延迟消息{0}到表演{1}结束后执行", typeof(T).FullName, AKFIJMBAJOE.BJHIGAPDGBP);
						global::OBNJGJPHOBA<T> lPIFLLLNFCA2 = new global::OBNJGJPHOBA<T>(DKMPBDOFJNA, BKAAJALFCPE);
						AKFIJMBAJOE.BAKBFCDHKBN(lPIFLLLNFCA2);
						return;
					}
				}
				else if (DKMPBDOFJNA is HCPJIOHJOOK.EHDJAOHOJHG.NPGCAFNECLE nPGCAFNECLE)
				{
					for (int i = 0; i < nPGCAFNECLE.EMDGEONCAAP.Count; i++)
					{
						HCPJIOHJOOK.EHDJAOHOJHG.CMAMIGEMOMM cMAMIGEMOMM = nPGCAFNECLE.EMDGEONCAAP[i].CBAEONKPOGK;
						if (cMAMIGEMOMM == HCPJIOHJOOK.EHDJAOHOJHG.CMAMIGEMOMM.Monster && DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(nPGCAFNECLE.EMDGEONCAAP[i].AHAEDOHAKAD, out var _))
						{
							NABIIGALPPO aKFIJMBAJOE = AKFIJMBAJOE;
							uint num = aKFIJMBAJOE.JICBBPKPFFC<DBAANJALAPE>();
							if (num != 0)
							{
								GIHPHLKAAIB lPIFLLLNFCA3 = new GIHPHLKAAIB(nPGCAFNECLE, aKFIJMBAJOE);
								aKFIJMBAJOE.CMECAHJGCKI(lPIFLLLNFCA3, num);
								return;
							}
						}
					}
				}
			}
			BKAAJALFCPE?.Invoke(DKMPBDOFJNA);
		}
		else
		{
			BKAAJALFCPE?.Invoke(DKMPBDOFJNA);
		}
	}

	public static void CMHFCBLMKEL(string BBKGLKJHKAJ, params object[] OHONBAIHFMB)
	{
	}

	public uint BLPHMPLFDJN()
	{
		CDNIHCKJHKI++;
		return CDNIHCKJHKI;
	}

	public void GAFCCNFELEA(NABIIGALPPO CKGCAOMHEGM)
	{
		FOBPJKHOMBP = true;
		JFBAOCBELFL = 10f;
		BDJDNCIFHBA.Add(CKGCAOMHEGM.BJHIGAPDGBP, CKGCAOMHEGM);
		BDFCOLAPMEF.Add(CKGCAOMHEGM);
		AKFIJMBAJOE = CKGCAOMHEGM;
		foreach (BDMBBEEBBJP item in CKGCAOMHEGM.PEFEKEGHKIN)
		{
			IBBMCHPHBEG.TryGetValue(item.EJNJEKKMDMC, out var value);
			IBBMCHPHBEG.set_Item(item.EJNJEKKMDMC, value + 1);
		}
	}

	private void EKAOLGIJPIH(uint IHCHOJFOAAJ = 0u)
	{
		if (FOBPJKHOMBP)
		{
			if (BDJDNCIFHBA.TryGetValue(IHCHOJFOAAJ, out var value))
			{
				value.MCHDLFOLIFB();
			}
			else
			{
				AKFIJMBAJOE?.MCHDLFOLIFB();
			}
		}
	}

	private void OELJFIKAFPD(NABIIGALPPO CKGCAOMHEGM)
	{
		CIAKIKCNICB.Remove(CKGCAOMHEGM);
		BDJDNCIFHBA.Remove(CKGCAOMHEGM.BJHIGAPDGBP);
		if (CKGCAOMHEGM == AKFIJMBAJOE)
		{
			AKFIJMBAJOE = null;
		}
		foreach (BDMBBEEBBJP item in CKGCAOMHEGM.PEFEKEGHKIN)
		{
			IBBMCHPHBEG.TryGetValue(item.EJNJEKKMDMC, out var value);
			int num = ((value != 0) ? (value - 1) : 0);
			IBBMCHPHBEG.set_Item(item.EJNJEKKMDMC, num);
			if (num == 0)
			{
				item.NKGLAKNLJJM.EDAPCAOIBNC(ACLFMBOGKNM: false);
			}
		}
	}

	public void KINEJOJDFAE(uint CBJNHMPKKCN)
	{
		if (AKFIJMBAJOE == null || AKFIJMBAJOE.BFNMHCFDELN >= IGGNGIGKCGC.End)
		{
			DMAIBPDOCDD.LJDOEGJAKGD.MBKMLPEAIHL(CBJNHMPKKCN);
			return;
		}
		CMHFCBLMKEL("延迟{0}-RemoveUnit到表演{1}结束后执行", CBJNHMPKKCN, AKFIJMBAJOE.BJHIGAPDGBP);
		OFCOCKLMPNL lPIFLLLNFCA = new OFCOCKLMPNL(CBJNHMPKKCN);
		AKFIJMBAJOE.BAKBFCDHKBN(lPIFLLLNFCA);
	}

	private void JBPFGMBGHOH()
	{
		foreach (NABIIGALPPO value in BDJDNCIFHBA.Values)
		{
			value.CMDIPCEEPHO();
		}
		foreach (KeyValuePair<uint, int> item in IBBMCHPHBEG)
		{
			uint key = item.Key;
			if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(key, out var PLJIMODMACH))
			{
				PLJIMODMACH.NKGLAKNLJJM.EDAPCAOIBNC(ACLFMBOGKNM: false);
			}
		}
		IBBMCHPHBEG.Clear();
	}
}
