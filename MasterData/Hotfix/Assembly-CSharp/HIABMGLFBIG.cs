using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class HIABMGLFBIG
{
	private CMHOPOPCEID JCDBKBHFKAI;

	private BBPNDDICLAP LBAGFFMFJLC;

	public HLOHGNEAHAE HEOJINBAGIF = new HLOHGNEAHAE();

	public CCLIEPEBJPB KJFHHKPMFLH;

	private EJNIMGOPKGL AJFNINAENJM;

	private GameObject KFGDHNELEOC;

	public bool FLALDOKDFIN;

	private GameObject LGOIFCPHGNC;

	private Transform OKGEOMLLOJE;

	private IReadOnlyList<Renderer> PHMLHJAIJJA;

	private Vector3 LGHLBLCPNJM = new Vector3(-10000f, -10000f, -10000f);

	public bool AJOCDGNEOAL = true;

	public bool ANLGMLCFKPE = true;

	[CompilerGenerated]
	private bool FGPFCNGPAKC__BackingField;

	private bool CEDLAOPNKIO;

	private EHJPBJFCPOH DIJEFJCIIJB;

	private uint CLEJHENANDK;

	public int IBDCOGICIAG = 1;

	public GameObject EFEBPCOPONK
	{
		get
		{
			if (null == LGOIFCPHGNC)
			{
				return LBAGFFMFJLC?.LDODPLIDHMB;
			}
			return LGOIFCPHGNC;
		}
	}

	public bool EFPIIBJIGCB
	{
		[CompilerGenerated]
		get
		{
			return FGPFCNGPAKC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FGPFCNGPAKC__BackingField = value;
		}
	}

	public void IBCBOAOGLLO(uint EICKOKPLAJM, CCLIEPEBJPB GLJCEGGBFHC = null)
	{
		CLEJHENANDK = EICKOKPLAJM;
		EHJPBJFCPOH eHJPBJFCPOH = AANBCFGOIDC(EICKOKPLAJM, GLJCEGGBFHC?.HGMCBKNLAEM);
		EFPIIBJIGCB = DIJEFJCIIJB.JECAEOBFMFA(eHJPBJFCPOH) && null != LGOIFCPHGNC;
		KJFHHKPMFLH = GLJCEGGBFHC;
		AJFNINAENJM = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(EICKOKPLAJM);
		DIJEFJCIIJB = eHJPBJFCPOH;
	}

	public void FKBEHNIDJED()
	{
		HEOJINBAGIF.CLKGDNFMIEO();
		GENJAPLEAPK();
	}

	public void KEPMKPPGGPA(Transform PPJGFEAOAKE)
	{
		OKGEOMLLOJE = PPJGFEAOAKE;
	}

	public void GENJAPLEAPK()
	{
		HHEBKGAAHHB();
		EFPIIBJIGCB = false;
		CLEJHENANDK = 0u;
		KJFHHKPMFLH = null;
		AJFNINAENJM = null;
	}

	private void HHEBKGAAHHB()
	{
		LBAGFFMFJLC?.HHEBKGAAHHB();
		LBAGFFMFJLC = null;
		LGOIFCPHGNC = null;
		if (null != KFGDHNELEOC)
		{
			WeaponAssembler component = KFGDHNELEOC.GetComponent<WeaponAssembler>();
			if (null != component)
			{
				component.HMBHJLNJCCC.JIACLGOPPIA();
			}
		}
		EFPIIBJIGCB = false;
	}

	private EHJPBJFCPOH AANBCFGOIDC(uint HIDGHHIFBCC, HGMCBKNLAEM OHOBGIGFMNL)
	{
		if (OHOBGIGFMNL != null)
		{
			return OHOBGIGFMNL.IKIIFMIIPCD();
		}
		uint num = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(HIDGHHIFBCC)?.CMJCEJMNODO ?? HIDGHHIFBCC;
		AJFNINAENJM = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(num);
		string oICLNGFHCKK = AJFNINAENJM.DMLMEKCKICG;
		return new EHJPBJFCPOH
		{
			EICKOKPLAJM = num,
			CGKOJOEJBKG = Singleton<JIHMNDGPNMF>.Instance.EBKOMGGCDEB(oICLNGFHCKK)
		};
	}

	public void IBCBOAOGLLO(HGMCBKNLAEM OHOBGIGFMNL)
	{
		CLEJHENANDK = OHOBGIGFMNL?.HOHEFNPLCLH ?? 0;
		EHJPBJFCPOH eHJPBJFCPOH = AANBCFGOIDC(CLEJHENANDK, OHOBGIGFMNL);
		EFPIIBJIGCB = DIJEFJCIIJB.JECAEOBFMFA(eHJPBJFCPOH) && null != LGOIFCPHGNC;
		KJFHHKPMFLH = null;
		AJFNINAENJM = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(CLEJHENANDK);
		DIJEFJCIIJB = eHJPBJFCPOH;
	}

	public void BHADCGHBAEJ(CODGBPCDCNP LKJJDDCIOML, GameObject FNPFMHCBJOA)
	{
		if (CLEJHENANDK == 0 || null == FNPFMHCBJOA || null == LGOIFCPHGNC)
		{
			return;
		}
		KFGDHNELEOC = FNPFMHCBJOA;
		if (LKJJDDCIOML != CODGBPCDCNP.Merge)
		{
			return;
		}
		LGOIFCPHGNC.transform.position = LGHLBLCPNJM;
		if (JCDBKBHFKAI != null)
		{
			JCDBKBHFKAI.GGMBBFPLMHH();
			JCDBKBHFKAI = null;
		}
		JCDBKBHFKAI = new CMHOPOPCEID(LGOIFCPHGNC);
		JCDBKBHFKAI.ENLBOFHCEDO(FNPFMHCBJOA, MBHJIDNJNOF: true, KAEODKBHCMG: false);
		PHMLHJAIJJA = JCDBKBHFKAI.BBMEMCMILHO;
		if (PHMLHJAIJJA == null)
		{
			return;
		}
		foreach (Renderer item in PHMLHJAIJJA)
		{
			GameObject gameObject = item.gameObject;
			try
			{
				if (item is SkinnedMeshRenderer skinnedMeshRenderer)
				{
					skinnedMeshRenderer.updateWhenOffscreen = true;
				}
				OCPKOJOMJJE.IBHLNCGFODE(gameObject, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
				if (gameObject.name.ToLower().Contains("lod"))
				{
					item.enabled = false;
				}
			}
			catch (Exception message)
			{
				LoggerHelper.Error(message);
			}
		}
	}

	private void NMHLDFIODAD()
	{
		if (!(null == OKGEOMLLOJE) && !(null == LGOIFCPHGNC))
		{
			LGOIFCPHGNC.transform.parent = OKGEOMLLOJE;
			OCPKOJOMJJE.IBHLNCGFODE(LGOIFCPHGNC, OKGEOMLLOJE.gameObject.layer, DEGIKJNDPNE: true);
		}
	}

	public async Task<PFINFPEHDME> MJPFBJJGMND(BBPNDDICLAP ACAPFEHHJGN = null, GameObject KFGDHNELEOC = null)
	{
		GameObject kHIHPOCOBKE = null;
		if (LBAGFFMFJLC != null)
		{
			LGOIFCPHGNC = null;
			if (!LBAGFFMFJLC.LPKOKEOFMCD(DIJEFJCIIJB))
			{
				LBAGFFMFJLC.HHEBKGAAHHB();
				LBAGFFMFJLC = null;
			}
			if (LBAGFFMFJLC != null)
			{
				kHIHPOCOBKE = LBAGFFMFJLC.LDODPLIDHMB;
			}
		}
		if (CLEJHENANDK == 0)
		{
			if (null != LGOIFCPHGNC)
			{
				LGOIFCPHGNC.SetActive(value: false);
			}
			EFPIIBJIGCB = true;
			HEOJINBAGIF.KPOBJBNKLJP();
			return PFINFPEHDME.BAHKNEBAFDF;
		}
		if (ACAPFEHHJGN == null)
		{
			LBAGFFMFJLC = EKKKPNLJHHA.HKLKNDGMIDF(NGPFJAOCAOD.Normal, KFGDHNELEOC, DIJEFJCIIJB);
			LBAGFFMFJLC.IDNEKIDAJPJ = AJOCDGNEOAL;
			LBAGFFMFJLC.HKKILDNLJLL = ANLGMLCFKPE;
			LBAGFFMFJLC.FLALDOKDFIN = FLALDOKDFIN;
			LBAGFFMFJLC.IBDCOGICIAG = IBDCOGICIAG;
		}
		else
		{
			LBAGFFMFJLC = ACAPFEHHJGN;
		}
		if (JCDBKBHFKAI != null)
		{
			JCDBKBHFKAI.GGMBBFPLMHH();
			JCDBKBHFKAI = null;
		}
		PFINFPEHDME result = null;
		try
		{
			result = await LBAGFFMFJLC.MJPFBJJGMND(kHIHPOCOBKE);
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
		if (result != null && !result.FFLPOHGNOJL)
		{
			return result;
		}
		LGOIFCPHGNC = result.LIAEABPMINF;
		NMHLDFIODAD();
		EFPIIBJIGCB = true;
		if (!ANLGMLCFKPE || CEDLAOPNKIO)
		{
			LGOIFCPHGNC.gameObject.SetActive(value: true);
		}
		HEOJINBAGIF.KPOBJBNKLJP();
		return result;
	}

	public void FCHGPGONDMM(bool JMIBAFKJDJF)
	{
		CEDLAOPNKIO = JMIBAFKJDJF;
		if (EFPIIBJIGCB && LGOIFCPHGNC != null)
		{
			LGOIFCPHGNC.SetActive(JMIBAFKJDJF);
		}
	}

	public async Task<bool> GFOJBKGOIND(int EJJGABPJGCB)
	{
		if (null == KFGDHNELEOC)
		{
			return false;
		}
		return await KFGDHNELEOC.GetComponent<LODCustomGroup>().GGEFAIMMFAE(EJJGABPJGCB);
	}
}
