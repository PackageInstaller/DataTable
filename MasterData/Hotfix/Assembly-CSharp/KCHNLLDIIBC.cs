using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class KCHNLLDIIBC
{
	public GameObject HPNCBABFHJB;

	private readonly BBPNDDICLAP EAPFBKLNNOM;

	private bool JAFJDFKPBJH;

	[CompilerGenerated]
	private bool ADBADIHGBDM__BackingField;

	private static List<Renderer> DDLAFGNFLDF = new List<Renderer>();

	public bool EGOJEMFHDFD
	{
		[CompilerGenerated]
		get
		{
			return ADBADIHGBDM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ADBADIHGBDM__BackingField = value;
		}
	}

	public async Task<PFINFPEHDME> HCNACLAIJAB()
	{
		if (!(null != HPNCBABFHJB))
		{
			HPNCBABFHJB = await KOECPJDCLNH();
			if (JAFJDFKPBJH)
			{
				GCOIBHGFMOC();
				return PFINFPEHDME.BAHKNEBAFDF;
			}
		}
		return await GBBKEECNIMO();
	}

	private async Task<PFINFPEHDME> GBBKEECNIMO()
	{
		GameObject hPNCBABFHJB = HPNCBABFHJB;
		if (null == hPNCBABFHJB)
		{
			return PFINFPEHDME.BAHKNEBAFDF;
		}
		if (EAPFBKLNNOM.HKKILDNLJLL)
		{
			hPNCBABFHJB.SetActive(value: false);
		}
		WeaponAssembler weaponAssembler = hPNCBABFHJB.GetComponent<WeaponAssembler>();
		if (null == weaponAssembler)
		{
			LoggerHelper.Error(hPNCBABFHJB.DKGODJFHGNL() + "  不存在 WeaponAssembler 组件的挂载 ");
			return PFINFPEHDME.BAHKNEBAFDF;
		}
		PFINFPEHDME result = new PFINFPEHDME
		{
			LIAEABPMINF = hPNCBABFHJB.gameObject
		};
		int iBDCOGICIAG = EAPFBKLNNOM.IBDCOGICIAG;
		bool gNKDFOFLION = EAPFBKLNNOM.GNKDFOFLION;
		bool fMBALMEJHFD = EAPFBKLNNOM.FMBALMEJHFD;
		EHJPBJFCPOH pILNBAFEOMK = EAPFBKLNNOM.PILNBAFEOMK;
		Dictionary<uint, GameObject> eBGBKKNOIAG = EAPFBKLNNOM.EBGBKKNOIAG;
		bool fJPPJJNCGLN = EAPFBKLNNOM.FJPPJJNCGLN;
		bool mDAJNLKHONK = EAPFBKLNNOM.MDAJNLKHONK;
		bool oMNDFECODEL = EAPFBKLNNOM.OMNDFECODEL;
		GameObject eDHABDCCAGI = EAPFBKLNNOM.EDHABDCCAGI;
		bool dIIEKPHMJEH = EAPFBKLNNOM.DIIEKPHMJEH;
		if (pILNBAFEOMK.POEGAKOOCBN != null)
		{
			weaponAssembler.EMLMAJEFOJL(pILNBAFEOMK.POEGAKOOCBN, eBGBKKNOIAG);
		}
		if (null != eDHABDCCAGI)
		{
			CMHOPOPCEID.ENLBOFHCEDO(eDHABDCCAGI, hPNCBABFHJB.gameObject, oMNDFECODEL);
		}
		try
		{
			if (dIIEKPHMJEH)
			{
				result.LIAEABPMINF.GetComponentsInChildren(DDLAFGNFLDF);
				if (DDLAFGNFLDF != null)
				{
					foreach (Renderer item in DDLAFGNFLDF)
					{
						if (item.gameObject.name.ToLower().Contains("lod"))
						{
							item.enabled = false;
						}
					}
				}
			}
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
		finally
		{
			DDLAFGNFLDF.Clear();
		}
		if (EAPFBKLNNOM.FLALDOKDFIN)
		{
			LODCustomGroup lODCustomGroup = (result.PLPGAAFDHAB = hPNCBABFHJB.gameObject.GGIKAPJFCNL<LODCustomGroup>());
			if (fJPPJJNCGLN)
			{
				lODCustomGroup.MLMEEEDKBPA(DEGIKJNDPNE: true);
			}
			if (gNKDFOFLION)
			{
				lODCustomGroup.CAAALDKMPDM(JMIBAFKJDJF: false);
				lODCustomGroup.FFIIBAOPEDO(NBBDGFKNEIC: true);
			}
			if (mDAJNLKHONK)
			{
				await lODCustomGroup.OANIFNMHBIK(iBDCOGICIAG, fMBALMEJHFD);
			}
			else
			{
				lODCustomGroup.OANIFNMHBIK(iBDCOGICIAG, fMBALMEJHFD);
			}
			weaponAssembler.HGBAHCOFGNH(EAPFBKLNNOM.IBDCOGICIAG);
		}
		return result;
	}

	public void GCOIBHGFMOC()
	{
		JAFJDFKPBJH = true;
		if ((bool)HPNCBABFHJB)
		{
			HPNCBABFHJB.transform.parent = null;
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HPNCBABFHJB);
			HPNCBABFHJB = null;
		}
	}

	private async Task<GameObject> KOECPJDCLNH()
	{
		_ = 1;
		try
		{
			EGOJEMFHDFD = true;
			EHJPBJFCPOH pILNBAFEOMK = EAPFBKLNNOM.PILNBAFEOMK;
			bool iDNEKIDAJPJ = EAPFBKLNNOM.IDNEKIDAJPJ;
			if (!pILNBAFEOMK.AFFJPPPMDLD())
			{
				return null;
			}
			GameObject result;
			if (!iDNEKIDAJPJ)
			{
				if (pILNBAFEOMK.BOANHOCDAHD != 0)
				{
					EHFANEJCICO eHFANEJCICO = WeaponAssembler.DCKPDOMNDNO(pILNBAFEOMK.EICKOKPLAJM, pILNBAFEOMK.BOANHOCDAHD);
					result = FLMPOLDAJCL.FOOBKBDCFAC(Singleton<JIHMNDGPNMF>.Instance.NNPFJPOPOHG(eHFANEJCICO.IPFDFCDNOGE));
				}
				else
				{
					result = FLMPOLDAJCL.FOOBKBDCFAC(pILNBAFEOMK.CGKOJOEJBKG);
				}
			}
			else if (pILNBAFEOMK.BOANHOCDAHD != 0)
			{
				EHFANEJCICO eHFANEJCICO2 = WeaponAssembler.DCKPDOMNDNO(pILNBAFEOMK.EICKOKPLAJM, pILNBAFEOMK.BOANHOCDAHD);
				result = (await FLMPOLDAJCL.LGMHJJHIJIC(Singleton<JIHMNDGPNMF>.Instance.NNPFJPOPOHG(eHFANEJCICO2.IPFDFCDNOGE))).GMBKEIFHFIC;
			}
			else
			{
				result = (await FLMPOLDAJCL.LGMHJJHIJIC(pILNBAFEOMK.CGKOJOEJBKG)).GMBKEIFHFIC;
			}
			EGOJEMFHDFD = false;
			return result;
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
		return null;
	}

	public KCHNLLDIIBC(BBPNDDICLAP LBAGFFMFJLC)
	{
		EAPFBKLNNOM = LBAGFFMFJLC;
	}
}
