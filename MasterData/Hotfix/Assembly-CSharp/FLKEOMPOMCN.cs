using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using UnityEngine;

public class FLKEOMPOMCN : NNADPDJJFJG
{
	public enum OBDHOEHJPCL
	{
		Default,
		Log,
		LogNoneMeta
	}

	public enum FLJIMCHHCBA
	{
		None,
		SendChar,
		WaitEffectOnInputInPage,
		WaitInputInPage,
		OtherCommandInPage,
		WaitEffectOnEndPage,
		WaitInputBrPage
	}

	[SerializeField]
	private OBDHOEHJPCL saveTitleType = OBDHOEHJPCL.Log;

	[SerializeField]
	private float startDelayTime = 0.3f;

	[SerializeField]
	private float firstStepCharCount = 20f;

	[SerializeField]
	private float firstStepFixedTime = 1.5f;

	[SerializeField]
	private float firstStepSecond = 1f;

	[SerializeField]
	private float charCount = 40f;

	[SerializeField]
	private float everyCharFadeTime = 0.2f;

	[SerializeField]
	private float stepSecond = 1.5f;

	[SerializeField]
	private float lastStepCharCount = 120f;

	[SerializeField]
	private bool enableSkipSpeedTag;

	[SerializeField]
	private bool autoInputOnEffectSkipped;

	[SerializeField]
	private bool autoBrPageOnEffectSkipped;

	public global::OCKAAAOJGID<FLKEOMPOMCN> IOKLMPJNDNL = new global::OCKAAAOJGID<FLKEOMPOMCN>();

	public global::OCKAAAOJGID<FLKEOMPOMCN> CKEBMIHOGDG = new global::OCKAAAOJGID<FLKEOMPOMCN>();

	public global::OCKAAAOJGID<FLKEOMPOMCN> JCNPONKEFPC = new global::OCKAAAOJGID<FLKEOMPOMCN>();

	public global::OCKAAAOJGID<FLKEOMPOMCN> HFAGKEBJHKH = new global::OCKAAAOJGID<FLKEOMPOMCN>();

	public global::OCKAAAOJGID<FLKEOMPOMCN> BFDAJLJGNHP = new global::OCKAAAOJGID<FLKEOMPOMCN>();

	public global::OCKAAAOJGID<FLKEOMPOMCN> LPEGGCCNIFM = new global::OCKAAAOJGID<FLKEOMPOMCN>();

	public global::OCKAAAOJGID<FLKEOMPOMCN> LHKLGGKOEDM = new global::OCKAAAOJGID<FLKEOMPOMCN>();

	public global::OCKAAAOJGID<FLKEOMPOMCN> JOFJPBLLFFA = new global::OCKAAAOJGID<FLKEOMPOMCN>();

	public global::OCKAAAOJGID<FLKEOMPOMCN> ONHCBMHGICM = new global::OCKAAAOJGID<FLKEOMPOMCN>();

	public global::OCKAAAOJGID<FLKEOMPOMCN> FGODEAEJFBP = new global::OCKAAAOJGID<FLKEOMPOMCN>();

	private MMKGLALANDI NKBPPKJJMNI;

	[CompilerGenerated]
	private EFEBOJCHMBE JOMAPHBHELH__BackingField;

	[CompilerGenerated]
	private DNKOJFNKIIL KOJGEJFCKPK__BackingField;

	private List<DNKOJFNKIIL> GGEDHOGCGMB = new List<DNKOJFNKIIL>();

	[CompilerGenerated]
	private PBAGJGNGNDN KIMKJANINAN__BackingField;

	[CompilerGenerated]
	private string LJMHNKABAMB__BackingField;

	[CompilerGenerated]
	private int BGIEHMHGBPJ__BackingField;

	[CompilerGenerated]
	private int KKIMMMCMAFE__BackingField;

	private FLJIMCHHCBA PKLHLHFFCLD;

	[CompilerGenerated]
	private bool IPILJOFMPEE__BackingField;

	private HJPHODGOOFO GCOFEFCLCMM = new HJPHODGOOFO();

	private bool HJNBAMGELOE;

	[CompilerGenerated]
	private bool BELBFBPHFEP__BackingField;

	[CompilerGenerated]
	private bool IJAOHKHCDNF__BackingField;

	private float BINLJPMGKHN;

	private float ILBCKAJEKPK;

	private float KIJPOLKLPKH;

	[CompilerGenerated]
	private bool HGFOFODBLHJ__BackingField;

	public OBDHOEHJPCL AHOGKOFFDKM
	{
		get
		{
			return saveTitleType;
		}
		set
		{
			saveTitleType = value;
		}
	}

	public bool BDBJIBCJLGM
	{
		get
		{
			return enableSkipSpeedTag;
		}
		set
		{
			enableSkipSpeedTag = value;
		}
	}

	public bool INBPAALGABF
	{
		get
		{
			return autoInputOnEffectSkipped;
		}
		set
		{
			autoInputOnEffectSkipped = value;
		}
	}

	public bool ACPMDDOBMFP
	{
		get
		{
			return autoBrPageOnEffectSkipped;
		}
		set
		{
			autoBrPageOnEffectSkipped = value;
		}
	}

	public MMKGLALANDI EAOMKDJPILG
	{
		get
		{
			return NKBPPKJJMNI;
		}
		private set
		{
			NKBPPKJJMNI = value;
			ICGIBJMKKJL.HCACLDKOOCC($"SetCurrentData value = {value != null}");
		}
	}

	public bool MHBBGOKNFCH
	{
		get
		{
			int num = EAOMKDJPILG.NAMJIOACIPK.NGDKBFJBFND.IndexOf(EAOMKDJPILG);
			int num2 = EAOMKDJPILG.NAMJIOACIPK.NGDKBFJBFND.Count - 2;
			return num == num2;
		}
	}

	public bool EJGMOKEEEKB => EAOMKDJPILG.NAMJIOACIPK.NGDKBFJBFND.IndexOf(EAOMKDJPILG) == EAOMKDJPILG.NAMJIOACIPK.NGDKBFJBFND.Count - 1;

	public string MCJDABPMAJE
	{
		get
		{
			if (EAOMKDJPILG != null)
			{
				return EAOMKDJPILG.NAMJIOACIPK.MCJDABPMAJE;
			}
			return "";
		}
	}

	public int PHNLHPGCGAO
	{
		get
		{
			if (EAOMKDJPILG != null)
			{
				return EAOMKDJPILG.PHNLHPGCGAO;
			}
			return 0;
		}
	}

	public bool NOJLHCAFLIE
	{
		get
		{
			if (EAOMKDJPILG != null)
			{
				if (EAOMKDJPILG.PHNLHPGCGAO == 0)
				{
					return EAOMKDJPILG.NAMJIOACIPK.NOJLHCAFLIE;
				}
				return false;
			}
			return false;
		}
	}

	public EFEBOJCHMBE NHEIJLGMBFL
	{
		[CompilerGenerated]
		get
		{
			return JOMAPHBHELH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JOMAPHBHELH__BackingField = value;
		}
	}

	public DNKOJFNKIIL GJEBPMGCOCC
	{
		[CompilerGenerated]
		get
		{
			return KOJGEJFCKPK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KOJGEJFCKPK__BackingField = value;
		}
	}

	private List<DNKOJFNKIIL> AHIAHKDMJLF => GGEDHOGCGMB;

	public PBAGJGNGNDN OKODPIHDHIL
	{
		[CompilerGenerated]
		get
		{
			return KIMKJANINAN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KIMKJANINAN__BackingField = value;
		}
	}

	public string IDBHMFEEAAF
	{
		get
		{
			string text = null;
			if (GJEBPMGCOCC == null || !GJEBPMGCOCC.FODBJDFHHJC)
			{
				text = ((OKODPIHDHIL == null) ? "" : OKODPIHDHIL.ONKLCOABJKH);
			}
			else
			{
				text = ((GJEBPMGCOCC == null) ? "" : GJEBPMGCOCC.ILOBDHMFCGH);
			}
			if (text == KFLHJODDAMO.ECJPNHKLFGG)
			{
				text = ((!Singleton<AccountNetCmdHandler>.Instance.IsLogin()) ? text.Replace(KFLHJODDAMO.ECJPNHKLFGG, LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(AdvEngineController.CommanderHintID).EIMFKKINHMG.EFBNCCHMFCE) : text.Replace(KFLHJODDAMO.ECJPNHKLFGG, Singleton<AccountNetCmdHandler>.Instance.GetName()));
			}
			return text;
		}
	}

	public string PPBCIDEJFFH
	{
		get
		{
			if (GJEBPMGCOCC != null && GJEBPMGCOCC.FODBJDFHHJC)
			{
				if (GJEBPMGCOCC != null)
				{
					return GJEBPMGCOCC.PPBCIDEJFFH;
				}
				return "";
			}
			if (OKODPIHDHIL != null)
			{
				return OKODPIHDHIL.MJLOJFKOEED;
			}
			return "";
		}
	}

	public List<string> KHPBIIMNIDN
	{
		get
		{
			if (GJEBPMGCOCC != null && GJEBPMGCOCC.FODBJDFHHJC)
			{
				if (GJEBPMGCOCC != null)
				{
					return GJEBPMGCOCC.KHPBIIMNIDN;
				}
				return null;
			}
			return null;
		}
	}

	public string NHPBAIJCBBG
	{
		[CompilerGenerated]
		get
		{
			return LJMHNKABAMB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LJMHNKABAMB__BackingField = value;
		}
	}

	public int PPLJDNPKFEA
	{
		[CompilerGenerated]
		get
		{
			return BGIEHMHGBPJ__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			BGIEHMHGBPJ__BackingField = value;
		}
	}

	public int CGCGNAAIPCI
	{
		[CompilerGenerated]
		get
		{
			return KKIMMMCMAFE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KKIMMMCMAFE__BackingField = value;
		}
	}

	public char AIJBJEAPBFD => BPAKOGOPOJN.PMOEFCHJCHB;

	public IMLEDMPLOGD BPAKOGOPOJN
	{
		get
		{
			int index = Mathf.Clamp(PPLJDNPKFEA, 0, NHEIJLGMBFL.LFBGOBBCKDE - 1);
			return NHEIJLGMBFL.KJDCCJNMJML.get_Item(index);
		}
	}

	public FLJIMCHHCBA OFCHBADIANN
	{
		get
		{
			return PKLHLHFFCLD;
		}
		set
		{
			if (PKLHLHFFCLD != value)
			{
				PKLHLHFFCLD = value;
				ECPDHDOCJEO = false;
				LHKLGGKOEDM.KPOBJBNKLJP(this);
				switch (OFCHBADIANN)
				{
				case FLJIMCHHCBA.WaitInputInPage:
					JOFJPBLLFFA.KPOBJBNKLJP(this);
					break;
				case FLJIMCHHCBA.WaitInputBrPage:
					ONHCBMHGICM.KPOBJBNKLJP(this);
					break;
				}
			}
		}
	}

	public bool CLHDGOPDAPO => OFCHBADIANN == FLJIMCHHCBA.SendChar;

	public bool LMKFINDJGCA
	{
		get
		{
			if (AFCNKFAELJK.DFHENCCJMJB.OENFKGLOONJ)
			{
				return true;
			}
			FLJIMCHHCBA fLJIMCHHCBA = OFCHBADIANN;
			if ((uint)(fLJIMCHHCBA - 1) <= 2u || (uint)(fLJIMCHHCBA - 5) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	public bool CINELMGCPBI
	{
		[CompilerGenerated]
		get
		{
			return IPILJOFMPEE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IPILJOFMPEE__BackingField = value;
		}
	}

	[Obsolete("Use IsWaitingInputCommand instead")]
	public bool OBNENFENNHB => CINELMGCPBI;

	public bool EOALPAMDOED => OFCHBADIANN == FLJIMCHHCBA.WaitInputBrPage;

	public HJPHODGOOFO EGJEKBGMBHA => GCOFEFCLCMM;

	public new KFLHJODDAMO AFCNKFAELJK => JGOBFFOHCHL.DODOMMJADIE;

	private IIOOCGPIHPI EGIDMIDMDJB => AFCNKFAELJK.EIDEFAGHKBK.BAECKMHJHKB.GIBBPJOLHDH;

	private bool HBMFJILPPHN
	{
		[CompilerGenerated]
		get
		{
			return BELBFBPHFEP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BELBFBPHFEP__BackingField = value;
		}
	}

	public bool ALGEJFPMONE
	{
		[CompilerGenerated]
		get
		{
			return IJAOHKHCDNF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IJAOHKHCDNF__BackingField = value;
		}
	}

	private bool ECPDHDOCJEO
	{
		[CompilerGenerated]
		get
		{
			return HGFOFODBLHJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HGFOFODBLHJ__BackingField = value;
		}
	}

	public float NCFILKLPMDL
	{
		get
		{
			if (!DLOLIGEEFOB())
			{
				return 1f;
			}
			return AFCNKFAELJK.AKFBPHIKGDJ.EFKGIANGNGF;
		}
	}

	private bool FHKBPMEBHPB
	{
		get
		{
			if (NHEIJLGMBFL.LDBDDGDGIFC)
			{
				return true;
			}
			if (NHEIJLGMBFL.KBKBKDDGHHB)
			{
				return false;
			}
			return AFCNKFAELJK.AKFBPHIKGDJ.FGFJPNIGAIG(LHEMLGHEDHP()) <= 0f;
		}
	}

	public bool LHEMLGHEDHP()
	{
		return AFCNKFAELJK.LNHDEEGHNNJ.IFJAEFKKJOB.LHEMLGHEDHP(MCJDABPMAJE, PHNLHPGCGAO);
	}

	public bool ILEMEAMLAIK()
	{
		if (!HJNBAMGELOE)
		{
			return DLOLIGEEFOB();
		}
		return true;
	}

	private void NKAFLOIOKFP(float LDFDKFBCNIF = 0f)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (DNKOJFNKIIL item in AHIAHKDMJLF)
		{
			stringBuilder.Append(item.OLMEAOMAFHC());
			if (item.JLNDMMDBOOP)
			{
				stringBuilder.Append("\n");
			}
		}
		if (Singleton<AccountNetCmdHandler>.Instance.IsLogin())
		{
			stringBuilder.Replace(KFLHJODDAMO.ECJPNHKLFGG, Singleton<AccountNetCmdHandler>.Instance.GetName()).Replace("|", "\n");
		}
		else
		{
			stringBuilder.Replace(KFLHJODDAMO.ECJPNHKLFGG, LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(AdvEngineController.CommanderHintID).EIMFKKINHMG.EFBNCCHMFCE).Replace("|", "\n");
		}
		CGCGNAAIPCI = new EFEBOJCHMBE(stringBuilder.ToString()).LFBGOBBCKDE;
		StringBuilder stringBuilder2 = new StringBuilder();
		for (int i = 0; i < EAOMKDJPILG.AHIAHKDMJLF.Count; i++)
		{
			DNKOJFNKIIL dNKOJFNKIIL = EAOMKDJPILG.AHIAHKDMJLF.get_Item(i);
			stringBuilder2.Append(dNKOJFNKIIL.OLMEAOMAFHC());
			if (dNKOJFNKIIL.JLNDMMDBOOP)
			{
				stringBuilder2.Append("\n");
			}
		}
		if (Singleton<AccountNetCmdHandler>.Instance.IsLogin())
		{
			stringBuilder2.Replace(KFLHJODDAMO.ECJPNHKLFGG, Singleton<AccountNetCmdHandler>.Instance.GetName()).Replace("|", "\n");
		}
		else
		{
			stringBuilder2.Replace(KFLHJODDAMO.ECJPNHKLFGG, LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(AdvEngineController.CommanderHintID).EIMFKKINHMG.EFBNCCHMFCE).Replace("|", "\n");
		}
		NHEIJLGMBFL = new EFEBOJCHMBE(stringBuilder2.ToString());
	}

	protected override void PLLKFFFOLML(bool BKKFILIGFIP)
	{
		NIJCKENBIHJ();
	}

	private void NLOFMPHNNMN()
	{
		if (!AFCNKFAELJK.EIDEFAGHKBK.BAECKMHJHKB.FBEGKAFPJPJ.LGOHHLJIHPB)
		{
			if (ECPDHDOCJEO && ACPMDDOBMFP)
			{
				IFCPADLDJBH();
			}
			else
			{
				OFCHBADIANN = FLJIMCHHCBA.WaitInputBrPage;
			}
		}
		else if (ILEMEAMLAIK())
		{
			AFCNKFAELJK.EIDEFAGHKBK.BAECKMHJHKB.FBEGKAFPJPJ.HJBHOLHDOOF(AFCNKFAELJK);
			ECPDHDOCJEO = true;
			IFCPADLDJBH();
		}
	}

	public bool DLOLIGEEFOB()
	{
		return AFCNKFAELJK.AKFBPHIKGDJ.DLOLIGEEFOB(AFCNKFAELJK.LNHDEEGHNNJ.IFJAEFKKJOB.LHEMLGHEDHP(MCJDABPMAJE, PHNLHPGCGAO));
	}

	private void MACKLIHMEHN()
	{
		if ((AFCNKFAELJK.AKFBPHIKGDJ.LOBBBCCNBKF || AFCNKFAELJK.HFHHKHIGFJG.MHBBGOKNFCH) && !AFCNKFAELJK.EEIOAOJHJIA.AKNCNKBEOHM() && !AFCNKFAELJK.EEIOAOJHJIA.MELOPCDJOJL())
		{
			if (KIJPOLKLPKH > 0f && KIJPOLKLPKH >= AFCNKFAELJK.AKFBPHIKGDJ.HJHEGNBICBP)
			{
				IFCPADLDJBH();
				return;
			}
			if (CGNEFGBKCPP())
			{
				IFCPADLDJBH();
				return;
			}
		}
		if (ILEMEAMLAIK())
		{
			if (HJNBAMGELOE)
			{
				FGODEAEJFBP.KPOBJBNKLJP(this);
			}
			if (AFCNKFAELJK.AKFBPHIKGDJ.DPKIEAGJALF == ODLCBOAGJDH.OnClick)
			{
				AFCNKFAELJK.EEIOAOJHJIA.ENBDEHJKFGM();
			}
			AFCNKFAELJK.EIDEFAGHKBK.BAECKMHJHKB.FBEGKAFPJPJ.HJBHOLHDOOF(AFCNKFAELJK);
			ECPDHDOCJEO = true;
			IFCPADLDJBH();
		}
		else if (AFCNKFAELJK.AKFBPHIKGDJ.LOBBBCCNBKF && !AFCNKFAELJK.EEIOAOJHJIA.AKNCNKBEOHM())
		{
			KIJPOLKLPKH += AFCNKFAELJK.FJGEBJEBPJG.NOINMHMPKMJ;
		}
	}

	public void NPEKLFNBIJH()
	{
		if (Application.isPlaying)
		{
			EPHNCGCIANK();
		}
	}

	private bool CGNEFGBKCPP()
	{
		if ((float)CGCGNAAIPCI >= firstStepCharCount)
		{
			if ((float)CGCGNAAIPCI > lastStepCharCount)
			{
				return ILBCKAJEKPK >= startDelayTime + everyCharFadeTime * (float)CGCGNAAIPCI / 2f + everyCharFadeTime / 2f + (Mathf.Floor(lastStepCharCount / charCount) + 1f) * stepSecond;
			}
			return ILBCKAJEKPK >= startDelayTime + everyCharFadeTime * (float)CGCGNAAIPCI / 2f + everyCharFadeTime / 2f + Mathf.Ceil((float)CGCGNAAIPCI / charCount) * stepSecond;
		}
		return ILBCKAJEKPK >= startDelayTime + firstStepFixedTime + firstStepSecond;
	}

	public void LHBFPKGGNHA(DNKOJFNKIIL EFAOABPGIJN)
	{
		bool flag = EGJEKBGMBHA.IJFAPDJNBCJ;
		GJEBPMGCOCC = EFAOABPGIJN;
		AHIAHKDMJLF.Add(EFAOABPGIJN);
		EGJEKBGMBHA.Update(GJEBPMGCOCC.POLHFIHFEGP);
		if (flag)
		{
			int iMBDBDFDNLH = CGCGNAAIPCI + 1;
			CGCGNAAIPCI = iMBDBDFDNLH;
		}
		EPHNCGCIANK(EFAOABPGIJN.OLNEDDOIPIF);
		AFCNKFAELJK.CAEHMHJDEHC.PHKNECEDHDE();
	}

	private void AJGGFIOLHJG(float NFBMPIGGDEK)
	{
		if (NFBMPIGGDEK <= 0f)
		{
			if (FHKBPMEBHPB)
			{
				PPLJDNPKFEA = CGCGNAAIPCI;
				return;
			}
			NFBMPIGGDEK = 0f;
		}
		BINLJPMGKHN += AFCNKFAELJK.FJGEBJEBPJG.NOINMHMPKMJ;
		ILBCKAJEKPK += AFCNKFAELJK.FJGEBJEBPJG.NOINMHMPKMJ;
		while (BINLJPMGKHN >= 0f)
		{
			int iMBDBDFDNLH = PPLJDNPKFEA + 1;
			PPLJDNPKFEA = iMBDBDFDNLH;
			BINLJPMGKHN -= NFBMPIGGDEK;
			if (PPLJDNPKFEA > CGCGNAAIPCI)
			{
				PPLJDNPKFEA = CGCGNAAIPCI;
				break;
			}
			if (!BPAKOGOPOJN.CJLJCNEAJNB.AANJEIIKHFI)
			{
				NFBMPIGGDEK = AFCNKFAELJK.AKFBPHIKGDJ.FGFJPNIGAIG(LHEMLGHEDHP());
				if (BPAKOGOPOJN.CJLJCNEAJNB.MOCCNNDHOCA && BPAKOGOPOJN.CJLJCNEAJNB.GMLNMKJCLGK >= 0f)
				{
					NFBMPIGGDEK = BPAKOGOPOJN.CJLJCNEAJNB.GMLNMKJCLGK;
				}
				continue;
			}
			break;
		}
	}

	public bool PNJILDMINPF()
	{
		if (AFCNKFAELJK.AKFBPHIKGDJ.GAJBLPFFKON)
		{
			return true;
		}
		return LHEMLGHEDHP();
	}

	public void OLLCIOFNGHK(MMKGLALANDI COFPLPEDNFG)
	{
		HBMFJILPPHN = false;
		EAOMKDJPILG = COFPLPEDNFG;
		if (!EJGMOKEEEKB)
		{
			PPLJDNPKFEA = 0;
			CGCGNAAIPCI = 0;
			BINLJPMGKHN = 0f;
			ILBCKAJEKPK = 0f;
		}
		EGJEKBGMBHA.NIJCKENBIHJ();
		NHEIJLGMBFL = new EFEBOJCHMBE("");
		AHIAHKDMJLF.Clear();
		ILLEHGEPANM();
		NKAFLOIOKFP();
		NHPBAIJCBBG = EAOMKDJPILG.NAMJIOACIPK.HJFJNEJJIJJ;
		if (string.IsNullOrEmpty(NHPBAIJCBBG))
		{
			switch (AHOGKOFFDKM)
			{
			case OBDHOEHJPCL.Log:
				NHPBAIJCBBG = EFEBOJCHMBE.NGNMENMCAKI(NHEIJLGMBFL.DPNNMBAJPLN);
				break;
			case OBDHOEHJPCL.LogNoneMeta:
				NHPBAIJCBBG = new EFEBOJCHMBE(EFEBOJCHMBE.NGNMENMCAKI(NHEIJLGMBFL.DPNNMBAJPLN)).FGPCNPPDKJA;
				break;
			default:
				NHPBAIJCBBG = NHEIJLGMBFL.DPNNMBAJPLN;
				break;
			}
		}
		IOKLMPJNDNL.KPOBJBNKLJP(this);
		AFCNKFAELJK.CAEHMHJDEHC.IOKLMPJNDNL();
		if (!COFPLPEDNFG.DBNPNODONAA())
		{
			AFCNKFAELJK.COICFJGIJMP.MODMDEEDHKF(COFPLPEDNFG.HNKAOIJFNPJ);
		}
	}

	private void AEADOODEEMO()
	{
		if (!AFCNKFAELJK.EIDEFAGHKBK.BAECKMHJHKB.FBEGKAFPJPJ.IJEKBMJGFIP)
		{
			if (ECPDHDOCJEO && INBPAALGABF)
			{
				IFCPADLDJBH();
			}
			else
			{
				OFCHBADIANN = FLJIMCHHCBA.WaitInputInPage;
			}
		}
		if (ILEMEAMLAIK())
		{
			AFCNKFAELJK.EIDEFAGHKBK.BAECKMHJHKB.FBEGKAFPJPJ.CCOCDGFBIMA(AFCNKFAELJK);
			ECPDHDOCJEO = true;
			IFCPADLDJBH();
		}
	}

	public void NIJCKENBIHJ()
	{
		OFCHBADIANN = FLJIMCHHCBA.None;
		EAOMKDJPILG = null;
		PPLJDNPKFEA = 0;
		CGCGNAAIPCI = 0;
		BINLJPMGKHN = 0f;
		ILBCKAJEKPK = 0f;
		EGJEKBGMBHA.NIJCKENBIHJ();
	}

	public void EPHNCGCIANK(float LDFDKFBCNIF = 0f)
	{
		if (EAOMKDJPILG != null)
		{
			if (LDFDKFBCNIF > 0f)
			{
				startDelayTime = LDFDKFBCNIF;
			}
			NKAFLOIOKFP();
			OFCHBADIANN = FLJIMCHHCBA.SendChar;
			if (PPLJDNPKFEA == 0)
			{
				CKEBMIHOGDG.KPOBJBNKLJP(this);
			}
			if (FHKBPMEBHPB || DLOLIGEEFOB() || HBMFJILPPHN)
			{
				DAKFBFNIEFP();
			}
			JCNPONKEFPC.KPOBJBNKLJP(this);
			AFCNKFAELJK.COICFJGIJMP.GLOCFAOFDDN(this, LDFDKFBCNIF);
			AFCNKFAELJK.GLOCFAOFDDN.KPOBJBNKLJP(AFCNKFAELJK);
		}
	}

	public void LHBFPKGGNHA(NOEPKBBAPBJ PGGFCCCIOKL)
	{
		bool flag = EGJEKBGMBHA.IJFAPDJNBCJ;
		EGJEKBGMBHA.Update(PGGFCCCIOKL);
		if (flag)
		{
			int iMBDBDFDNLH = CGCGNAAIPCI + 1;
			CGCGNAAIPCI = iMBDBDFDNLH;
		}
		if (!AFCNKFAELJK.DFHENCCJMJB.OADHMKJJIFN())
		{
			AFCNKFAELJK.CAEHMHJDEHC.PHKNECEDHDE();
		}
	}

	private bool IOOIPEPCGPI()
	{
		if (!ILEMEAMLAIK())
		{
			return false;
		}
		if (BDBJIBCJLGM)
		{
			return true;
		}
		return !BPAKOGOPOJN.CJLJCNEAJNB.MOCCNNDHOCA;
	}

	public void ILLEHGEPANM()
	{
		ALGEJFPMONE = true;
		HBMFJILPPHN = false;
		switch (OFCHBADIANN)
		{
		case FLJIMCHHCBA.SendChar:
			MAMHBHLEKOB();
			HBMFJILPPHN = HJNBAMGELOE;
			break;
		case FLJIMCHHCBA.WaitInputInPage:
		case FLJIMCHHCBA.WaitInputBrPage:
			MACKLIHMEHN();
			break;
		case FLJIMCHHCBA.WaitEffectOnInputInPage:
			AEADOODEEMO();
			break;
		case FLJIMCHHCBA.WaitEffectOnEndPage:
			NLOFMPHNNMN();
			break;
		}
		HJNBAMGELOE = false;
	}

	public void AJDOBNKHDIJ()
	{
		if (EAOMKDJPILG == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("CurrentData = null");
			return;
		}
		OFCHBADIANN = FLJIMCHHCBA.None;
		if (AFCNKFAELJK.AKFBPHIKGDJ.DPKIEAGJALF == ODLCBOAGJDH.OnClick && !EAOMKDJPILG.POGACDCHMBF)
		{
			AFCNKFAELJK.EEIOAOJHJIA.ENBDEHJKFGM();
		}
		AFCNKFAELJK.LNHDEEGHNNJ.IFJAEFKKJOB.GHCBKCABENG(MCJDABPMAJE, PHNLHPGCGAO);
		AFCNKFAELJK.CAEHMHJDEHC.LPEGGCCNIFM();
		LPEGGCCNIFM.KPOBJBNKLJP(this);
		if (!MHBBGOKNFCH)
		{
			PPLJDNPKFEA = 0;
			CGCGNAAIPCI = 0;
			BINLJPMGKHN = 0f;
			ILBCKAJEKPK = 0f;
		}
		EAOMKDJPILG = null;
		EGJEKBGMBHA.NIJCKENBIHJ();
	}

	private void DAKFBFNIEFP()
	{
		BFDAJLJGNHP.KPOBJBNKLJP(this);
		PPLJDNPKFEA = CGCGNAAIPCI;
		if (GJEBPMGCOCC.BKJFIINFCJB && AFCNKFAELJK.DFHENCCJMJB.OADHMKJJIFN())
		{
			IFCPADLDJBH();
		}
		else if (EGJEKBGMBHA.LKICGFNEPOE)
		{
			if (GJEBPMGCOCC.BKJFIINFCJB)
			{
				if (AFCNKFAELJK.EIDEFAGHKBK.BAECKMHJHKB.FBEGKAFPJPJ.LGOHHLJIHPB)
				{
					OFCHBADIANN = FLJIMCHHCBA.WaitEffectOnEndPage;
				}
				else
				{
					OFCHBADIANN = FLJIMCHHCBA.WaitInputBrPage;
				}
			}
			else if (AFCNKFAELJK.EIDEFAGHKBK.BAECKMHJHKB.FBEGKAFPJPJ.IJEKBMJGFIP)
			{
				OFCHBADIANN = FLJIMCHHCBA.WaitEffectOnInputInPage;
			}
			else
			{
				OFCHBADIANN = FLJIMCHHCBA.WaitInputInPage;
			}
			KIJPOLKLPKH = 0f;
		}
		else
		{
			IFCPADLDJBH();
		}
	}

	public void IMDDCDJCNMI()
	{
		HJNBAMGELOE = true;
	}

	private void MAMHBHLEKOB()
	{
		HFAGKEBJHKH.KPOBJBNKLJP(this);
		if (IOOIPEPCGPI())
		{
			DAKFBFNIEFP();
			return;
		}
		float nFBMPIGGDEK = AFCNKFAELJK.AKFBPHIKGDJ.FGFJPNIGAIG(LHEMLGHEDHP());
		if (BPAKOGOPOJN.CJLJCNEAJNB.MOCCNNDHOCA && BPAKOGOPOJN.CJLJCNEAJNB.GMLNMKJCLGK >= 0f)
		{
			nFBMPIGGDEK = BPAKOGOPOJN.CJLJCNEAJNB.GMLNMKJCLGK;
		}
		if (BPAKOGOPOJN.CJLJCNEAJNB.AANJEIIKHFI)
		{
			nFBMPIGGDEK = BPAKOGOPOJN.CJLJCNEAJNB.BBEMADFJCNO;
		}
		AJGGFIOLHJG(nFBMPIGGDEK);
		if (PPLJDNPKFEA >= CGCGNAAIPCI && CGNEFGBKCPP())
		{
			DAKFBFNIEFP();
		}
	}

	private void IFCPADLDJBH()
	{
		PPLJDNPKFEA = CGCGNAAIPCI;
		if (GJEBPMGCOCC.BKJFIINFCJB)
		{
			AFCNKFAELJK.EEIOAOJHJIA.NIFKNICFMKK(0f, 0f);
			OFCHBADIANN = FLJIMCHHCBA.None;
		}
		else
		{
			OFCHBADIANN = FLJIMCHHCBA.OtherCommandInPage;
		}
	}

	public float JDCMKKFKKNB(float LMPKNNDBFFF)
	{
		if (!DLOLIGEEFOB())
		{
			return LMPKNNDBFFF;
		}
		return LMPKNNDBFFF / AFCNKFAELJK.AKFBPHIKGDJ.EFKGIANGNGF;
	}
}
