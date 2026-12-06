using CommonFrameWork;
using GF2.Data;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;

public class ANBICAAHNEH
{
	public GameObject HKHNLOMKDMN;

	private Transform NBDCJEFOPML;

	private BOJFGPGNBNC GGADCJEKGEP;

	private Transform GDPLGHKIPGI;

	public OTSNameplate HKENDAFNKBE;

	private RectTransform CCLGGJGMFPJ;

	private RectTransform LCKDCMCAAKE;

	private RectTransform AMLMKFIKBPO;

	private Image JDJMIDKLKCE;

	private Image MNBBFADHGDO;

	private bool MPLEMOLEAPP = true;

	private int FGFJOLCACLE;

	private int IPOKJLIHCIO;

	public int BHKOOBJAOIO;

	private CMNMBFLLOEL PBDIFEILALP;

	private CMNMBFLLOEL DKIPLFLIFMA;

	public bool EKPCPAEGPCL;

	private bool HKODAMMFFKF;

	private bool BGBHOHHLBGJ;

	private bool DEPMBGGOAMM;

	public bool JALALEAHFGD;

	public bool GGBGMKDGHIJ;

	private int GFJBCENFBBI;

	private int AIJEGINEDJP;

	private int FFEENLBCEIF;

	private int CFJFHGAEGGN;

	private GEDOJPFMCMG CBIJMMCFJHF;

	protected int FLCFOJKIFFO;

	private int EJMNGEAEJAA;

	private int MBMDEPMIMLK;

	protected int EHCFGBBPBLD
	{
		get
		{
			return MBMDEPMIMLK;
		}
		set
		{
			MBMDEPMIMLK = value;
			if (MBMDEPMIMLK <= 0)
			{
				MBMDEPMIMLK = 0;
			}
		}
	}

	public void GCOIBHGFMOC()
	{
		ALFCODKNEDA();
		HKENDAFNKBE.GCOIBHGFMOC();
		Object.Destroy(HKENDAFNKBE.gameObject);
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(101091u, LEJLAKHPGEE);
		Singleton<MessageSystemEx>.Instance.AddListener(5u, KNLHPLIAMEA);
		Singleton<MessageSystemEx>.Instance.AddListener(101035u, CPBEHOOBMBP);
		Singleton<MessageSystemEx>.Instance.AddListener(634u, IPFGBPGMHBH);
		Singleton<MessageSystemEx>.Instance.AddListener(604u, EAHOCDHNLBO);
		Singleton<MessageSystemEx>.Instance.AddListener(611u, ANDBHPJELFJ);
	}

	public void MLCBIPNBJLE(GEDOJPFMCMG IOJPEFJHEJM)
	{
		GGADCJEKGEP = IOJPEFJHEJM.AEMIODFJKKJ as BOJFGPGNBNC;
		CBIJMMCFJHF = IOJPEFJHEJM;
		EHCFGBBPBLD = IOJPEFJHEJM.FNLEFMLEHNK;
		EJMNGEAEJAA = IOJPEFJHEJM.JMJGDAGECHD(DevelopProperty.ShieldHp);
		FLCFOJKIFFO = IOJPEFJHEJM.JMJGDAGECHD(DevelopProperty.WillValue);
		HKENDAFNKBE.MLCBIPNBJLE(IOJPEFJHEJM);
	}

	private void LEJLAKHPGEE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		DCMHJHEFLHK dCMHJHEFLHK = (DCMHJHEFLHK)IHIJNGMLPPK.PGLIFEADPLM;
		if (CBIJMMCFJHF != null && CBIJMMCFJHF.GPNEDNDNELJ == dCMHJHEFLHK.NNABKFKCLGO && dCMHJHEFLHK.BANOLNNMFIL)
		{
			if (dCMHJHEFLHK.DNKINNAGKKE != 0 && EHCFGBBPBLD > 0)
			{
				EHCFGBBPBLD -= (int)dCMHJHEFLHK.DNKINNAGKKE;
				HKENDAFNKBE.KGOPGBGLAAM(EHCFGBBPBLD);
			}
			if (dCMHJHEFLHK.GPOOKNOKPHP != 0 && EJMNGEAEJAA > 0)
			{
				EJMNGEAEJAA -= (int)dCMHJHEFLHK.GPOOKNOKPHP;
				int nBDFPGJJKDD = dCMHJHEFLHK.LIIMLHOEIMM - (int)dCMHJHEFLHK.PEIGOKOFDKO;
				HKENDAFNKBE.FNKEGAOPJHD(EJMNGEAEJAA, nBDFPGJJKDD);
			}
		}
	}

	public void KBIEPEIGKDF(Camera NKAPEHMHMDB, Camera CHDILGJOOFN)
	{
		if (NKAPEHMHMDB == null || GGADCJEKGEP == null || CBIJMMCFJHF == null || CBIJMMCFJHF.LADOMFNPHAO)
		{
			return;
		}
		PNKNHPBGGFG pNKNHPBGGFG = GGADCJEKGEP.MPJKALMKEDE(PIMILFHPNJI.ChestNode);
		if (pNKNHPBGGFG == null)
		{
			return;
		}
		HNPDKPBBNJF.JBILCBECIBG(CHDILGJOOFN, pNKNHPBGGFG.OPADFCOKLIM, LCKDCMCAAKE, CCLGGJGMFPJ, NKAPEHMHMDB, new Vector2(0f, 0f));
		if ((!HKODAMMFFKF && Singleton<OGNDAJIEOHA>.Instance.NHFPDMLHCEM && BGBHOHHLBGJ) || (JALALEAHFGD && BHKOOBJAOIO >= 6 && GGBGMKDGHIJ && BGBHOHHLBGJ))
		{
			for (int i = 0; i < 4; i++)
			{
				HKENDAFNKBE.LineList.get_Item(i).SetActive(value: false);
			}
			Vector3 vector = NKAPEHMHMDB.WorldToScreenPoint(pNKNHPBGGFG.OPADFCOKLIM);
			if (vector.x > 484f && (float)FGFJOLCACLE - vector.x < 484f)
			{
				if (vector.y > 310f && (float)IPOKJLIHCIO - vector.y < 330f)
				{
					GFJBCENFBBI = 2;
					AIJEGINEDJP = -200;
					FFEENLBCEIF = -92;
					CFJFHGAEGGN = 2;
				}
				else
				{
					GFJBCENFBBI = 3;
					AIJEGINEDJP = -200;
					FFEENLBCEIF = 92;
					CFJFHGAEGGN = 2;
				}
			}
			else if (vector.y > 310f && (float)IPOKJLIHCIO - vector.y < 330f)
			{
				GFJBCENFBBI = 0;
				AIJEGINEDJP = 200;
				FFEENLBCEIF = -92;
				CFJFHGAEGGN = 1;
			}
			else
			{
				GFJBCENFBBI = 1;
				AIJEGINEDJP = 200;
				FFEENLBCEIF = 92;
				CFJFHGAEGGN = 1;
			}
			DEPMBGGOAMM = true;
			HKODAMMFFKF = true;
			GGBGMKDGHIJ = false;
		}
		CCLGGJGMFPJ.localPosition = new Vector3(CCLGGJGMFPJ.localPosition.x + (float)AIJEGINEDJP, CCLGGJGMFPJ.localPosition.y + (float)FFEENLBCEIF, CCLGGJGMFPJ.localPosition.z);
		BHKOOBJAOIO++;
	}

	private void CPBEHOOBMBP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		long num = (long)IHIJNGMLPPK.PGLIFEADPLM;
		if (!(IHIJNGMLPPK.NGKDJOAJPGD is DGOMPFDLPNC dGOMPFDLPNC))
		{
			return;
		}
		GEDOJPFMCMG cBIJMMCFJHF = CBIJMMCFJHF;
		if (cBIJMMCFJHF != null && cBIJMMCFJHF.GPNEDNDNELJ == num)
		{
			int pFOFDJHFBLE = dGOMPFDLPNC.PFOFDJHFBLE;
			int num2 = CBIJMMCFJHF.JMJGDAGECHD(DevelopProperty.WillValue);
			if (FLCFOJKIFFO != num2)
			{
				int nDLMLAFKFII = CBIJMMCFJHF.JMJGDAGECHD(DevelopProperty.MaxWillValue);
				HKENDAFNKBE.MJKMGPHLLMF(num2, nDLMLAFKFII, GMFHBPGCDKC: true, pFOFDJHFBLE);
				FLCFOJKIFFO = num2;
			}
		}
	}

	public void FILLMFAJCPJ(bool NMBFAHLNFFF)
	{
		BGBHOHHLBGJ = NMBFAHLNFFF;
	}

	public void GGMBBFPLMHH()
	{
		DEPMBGGOAMM = false;
	}

	protected void EAHOCDHNLBO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.PGLIFEADPLM is FEAOJHGABFL fEAOJHGABFL && fEAOJHGABFL == CBIJMMCFJHF)
		{
			HKENDAFNKBE.OMLNKICEMJG(fEAOJHGABFL);
		}
	}

	public void ALFCODKNEDA()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(101091u, LEJLAKHPGEE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(5u, KNLHPLIAMEA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101035u, CPBEHOOBMBP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(634u, IPFGBPGMHBH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(604u, EAHOCDHNLBO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(611u, ANDBHPJELFJ);
	}

	private void ANDBHPJELFJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.PGLIFEADPLM is GEDOJPFMCMG gEDOJPFMCMG && CBIJMMCFJHF != null && CBIJMMCFJHF.GPNEDNDNELJ == gEDOJPFMCMG.GPNEDNDNELJ)
		{
			HKENDAFNKBE.ACELMFBJKAL();
		}
	}

	protected void IPFGBPGMHBH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		long num = (long)IHIJNGMLPPK.PGLIFEADPLM;
		if (CBIJMMCFJHF != null && num == CBIJMMCFJHF.GPNEDNDNELJ)
		{
			int num2 = CBIJMMCFJHF.JMJGDAGECHD(DevelopProperty.ShieldHp);
			int nBDFPGJJKDD = CBIJMMCFJHF.OEOOIJHDHDH;
			if (EJMNGEAEJAA != num2)
			{
				HKENDAFNKBE.FNKEGAOPJHD(num2, nBDFPGJJKDD);
			}
			EJMNGEAEJAA = num2;
		}
	}

	public void MABMPLIEKMO(bool ECACABAAFDJ, bool MIIJHNDPKFF = false)
	{
		HKHNLOMKDMN.gameObject.SetActive(ECACABAAFDJ);
		if (PBDIFEILALP == null)
		{
			PBDIFEILALP = new CMNMBFLLOEL(HKHNLOMKDMN, BNNFHJFCMOF: false);
		}
		if (ECACABAAFDJ)
		{
			PBDIFEILALP.FJCKNDEFDKB();
		}
		else if (MIIJHNDPKFF)
		{
			HKHNLOMKDMN?.SetActive(ECACABAAFDJ);
		}
		else
		{
			PBDIFEILALP.AKPGFBCHOBE();
		}
	}

	public void LPGHBBNLIFA(Transform CIKOMNEDFOD)
	{
		if (HKHNLOMKDMN == null)
		{
			HKHNLOMKDMN = Singleton<KACKDCBAFGE>.Instance.LPDINHOOIPE<GameObject>("Combat/OTSNameplateV3.prefab");
		}
		HKENDAFNKBE = HKHNLOMKDMN.GetComponent<OTSNameplate>();
		HKHNLOMKDMN.transform.SetParent(CIKOMNEDFOD, worldPositionStays: false);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		FGFJOLCACLE = Screen.width;
		IPOKJLIHCIO = Screen.height;
		LCKDCMCAAKE = CIKOMNEDFOD.GetComponent<RectTransform>();
		CCLGGJGMFPJ = HKHNLOMKDMN.GetComponent<RectTransform>();
		HKENDAFNKBE.LPGHBBNLIFA();
		BKLNOBHICGJ();
	}

	public void Update()
	{
		if (DEPMBGGOAMM && EKPCPAEGPCL && HKODAMMFFKF)
		{
			MABMPLIEKMO(ECACABAAFDJ: true);
			HKENDAFNKBE.LineList.get_Item(GFJBCENFBBI).SetActive(value: true);
			HKENDAFNKBE.IHLANAMBBKM(CFJFHGAEGGN);
			DEPMBGGOAMM = false;
		}
	}

	protected void KNLHPLIAMEA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		long num = (long)IHIJNGMLPPK.PGLIFEADPLM;
		if (CBIJMMCFJHF != null && num == CBIJMMCFJHF.GPNEDNDNELJ)
		{
			if (EHCFGBBPBLD != CBIJMMCFJHF.FNLEFMLEHNK)
			{
				HKENDAFNKBE.KGOPGBGLAAM(CBIJMMCFJHF.FNLEFMLEHNK);
			}
			EHCFGBBPBLD = CBIJMMCFJHF.FNLEFMLEHNK;
			int num2 = CBIJMMCFJHF.JMJGDAGECHD(DevelopProperty.ShieldHp);
			int nBDFPGJJKDD = CBIJMMCFJHF.OEOOIJHDHDH;
			if (EJMNGEAEJAA != num2)
			{
				HKENDAFNKBE.FNKEGAOPJHD(num2, nBDFPGJJKDD);
			}
			EJMNGEAEJAA = num2;
			int num3 = CBIJMMCFJHF.JMJGDAGECHD(DevelopProperty.WillValue);
			if (FLCFOJKIFFO != num3)
			{
				int pFOFDJHFBLE = FLCFOJKIFFO - num3;
				int nDLMLAFKFII = CBIJMMCFJHF.JMJGDAGECHD(DevelopProperty.MaxWillValue);
				HKENDAFNKBE.MJKMGPHLLMF(num3, nDLMLAFKFII, GMFHBPGCDKC: true, pFOFDJHFBLE);
			}
			FLCFOJKIFFO = num3;
		}
	}

	public void GONMDIAFIKN()
	{
		HKENDAFNKBE.GONMDIAFIKN();
	}
}
