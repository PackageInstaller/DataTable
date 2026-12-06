using System.Collections.Generic;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class OFIAFKNDJOD : PENCEDNKCJF, PCGNCEMPIFD, GEPNBLDKMLJ
{
	private Dictionary<int, DGKGADOHDMJ> DFONLLKNFPD;

	private Dictionary<uint, int> GJGGBBOPLDP;

	private Dictionary<int, HashSet<int>> PFMLHNOEMNO;

	public override AAMLGCPGCCG DEEJLMOGKGK
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public bool GHHCCNIPHCO(uint HBHJPAJAFIH, out DGKGADOHDMJ FDDMBOMMIPI)
	{
		if (DFONLLKNFPD == null)
		{
			FDDMBOMMIPI = null;
			return false;
		}
		if (GJGGBBOPLDP.TryGetValue(HBHJPAJAFIH, out var value))
		{
			return DFONLLKNFPD.TryGetValue(value, out FDDMBOMMIPI);
		}
		FDDMBOMMIPI = null;
		return false;
	}

	public void MPGOJKLNDPK(uint JFDBEBMJNEE, FNEMCNBIPPC MPPLOEEBFJH, uint NNCCABNHDEN)
	{
		if (MPPLOEEBFJH != null && MPPLOEEBFJH.EPPABEKNHEO != null)
		{
			switch (MPPLOEEBFJH.EPPABEKNHEO.AEALHBNDCJL)
			{
			case HCCDCKNOLEH.MGNOKAMHBEC.FullRoom:
				_ = MPPLOEEBFJH.EPPABEKNHEO.CDLPOFLEKGF;
				break;
			case HCCDCKNOLEH.MGNOKAMHBEC.None:
			case HCCDCKNOLEH.MGNOKAMHBEC.Grass:
			case HCCDCKNOLEH.MGNOKAMHBEC.Door:
			case HCCDCKNOLEH.MGNOKAMHBEC.DynCover:
			case HCCDCKNOLEH.MGNOKAMHBEC.Floor:
				break;
			}
		}
	}

	public bool BLKOEBLOPKK(int FGGOFDJBDKM, out DGKGADOHDMJ FDDMBOMMIPI)
	{
		return DFONLLKNFPD.TryGetValue(FGGOFDJBDKM, out FDDMBOMMIPI);
	}

	public bool HMBHCJBBEBO(NCNLJOAEJGK PLBJLNMMDCI, out DGKGADOHDMJ FDDMBOMMIPI)
	{
		return GHHCCNIPHCO(PLBJLNMMDCI.HMAFMFPMMAA, PLBJLNMMDCI.PDJKLHDPGMC, out FDDMBOMMIPI);
	}

	public void POPFAGIGNKP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		int jDIHPACIEEP = (int)IHIJNGMLPPK.PGLIFEADPLM;
		int fGGOFDJBDKM = DMAIBPDOCDD.BOIIKMNADAJ.NIBDOIGEGHB;
		if (BLKOEBLOPKK(fGGOFDJBDKM, out var FDDMBOMMIPI))
		{
			FDDMBOMMIPI.DKMBOOGOOGI.POPFAGIGNKP(jDIHPACIEEP);
		}
	}

	public OFIAFKNDJOD()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(615u, POPFAGIGNKP);
	}

	public int IEOBGDIDEMA(NCNLJOAEJGK PLBJLNMMDCI)
	{
		if (PLBJLNMMDCI == null)
		{
			return -1;
		}
		return IEOBGDIDEMA(PLBJLNMMDCI.HMAFMFPMMAA, PLBJLNMMDCI.PDJKLHDPGMC);
	}

	public void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
	}

	public void GMHBJGHPGKD(List<BOGLKKHBNEL> GMBKPCIILCL)
	{
		if (GMBKPCIILCL == null)
		{
			LoggerHelper.Error(" CreateStageArea dZSubSceneLs = null");
			return;
		}
		DFONLLKNFPD = new Dictionary<int, DGKGADOHDMJ>(20);
		GJGGBBOPLDP = new Dictionary<uint, int>(20);
		PFMLHNOEMNO = new Dictionary<int, HashSet<int>>(20);
		for (int i = 0; i < GMBKPCIILCL.Count; i++)
		{
			BOGLKKHBNEL iJDDNKAHFCI = GMBKPCIILCL.get_Item(i);
			byte b = (byte)(i + 1);
			DGKGADOHDMJ dGKGADOHDMJ = new DGKGADOHDMJ(b, iJDDNKAHFCI);
			dGKGADOHDMJ.NPILHIBIGDM(ref GJGGBBOPLDP);
			DFONLLKNFPD.Add(b, dGKGADOHDMJ);
		}
		foreach (DGKGADOHDMJ value in DFONLLKNFPD.Values)
		{
			PFMLHNOEMNO.Add(value.DNFLJBBMKBJ, new HashSet<int>());
			foreach (DGKGADOHDMJ value2 in DFONLLKNFPD.Values)
			{
				if (value.DNFLJBBMKBJ != value2.DNFLJBBMKBJ)
				{
					fixV3 fixV4 = fixV3.LIPKFHHPDOF(value.BKFONFKGBBN(), value2.BKFONFKGBBN());
					fixV3 fixV5 = fixV3.PFGINIDOEPH(value.PGCMAAPABCK(), value2.PGCMAAPABCK());
					if (fix64.GJFPPBMKEJA(fix64.LIPKFHHPDOF(fix64.MEKONCAOKFG(Mathf.Abs(fixV4.x.AEGDKGKFIEC())), fixV5.x), fix64.MEKONCAOKFG(5)) && fix64.GJFPPBMKEJA(fix64.LIPKFHHPDOF(fix64.MEKONCAOKFG(Mathf.Abs(fixV4.z.AEGDKGKFIEC())), fixV5.z), fix64.MEKONCAOKFG(5)))
					{
						PFMLHNOEMNO.get_Item(value.DNFLJBBMKBJ).Add(value2.DNFLJBBMKBJ);
					}
				}
			}
		}
	}

	public bool GHHCCNIPHCO(ushort MDLJCPCEJCM, ushort JNMGEKPDOCF, out DGKGADOHDMJ FDDMBOMMIPI)
	{
		uint hBHJPAJAFIH = OEOECJDKKGM.OOMJHFMKNCA(MDLJCPCEJCM, JNMGEKPDOCF);
		return GHHCCNIPHCO(hBHJPAJAFIH, out FDDMBOMMIPI);
	}

	protected override void OONPKLNIDAK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(615u, POPFAGIGNKP);
		if (DFONLLKNFPD != null)
		{
			foreach (KeyValuePair<int, DGKGADOHDMJ> item in DFONLLKNFPD)
			{
				item.Value.BGEOHDGJPOC();
			}
			DFONLLKNFPD.Clear();
		}
		GJGGBBOPLDP?.Clear();
		PFMLHNOEMNO?.Clear();
	}

	public void COLDJCAAFOG(KCBFBENBHFM IOAOPOGNJNO)
	{
		int num = IOAOPOGNJNO.DFDLCIEFJNF;
		if (!BLKOEBLOPKK(num, out var FDDMBOMMIPI))
		{
			LoggerHelper.Error($"DzRoomLayer Sync roomIndex = {num} node find");
		}
		else
		{
			FDDMBOMMIPI.COLDJCAAFOG(IOAOPOGNJNO);
		}
	}

	public void HKPFMAJNPHC(BDMBBEEBBJP LHNLBNABPBD, int MCOEEHEPCGM, int BPCMDAONJHP)
	{
		if (LHNLBNABPBD != null)
		{
			if (LHNLBNABPBD.BINOPALHLCI)
			{
				MEIGKFFGNAO.HBFIJKNMOIC.KPOBJBNKLJP(MCOEEHEPCGM, BPCMDAONJHP);
			}
			MEIGKFFGNAO.HHLOEKLBEKD.KPOBJBNKLJP(LHNLBNABPBD.EJNJEKKMDMC, MCOEEHEPCGM, BPCMDAONJHP);
		}
	}

	public int IEOBGDIDEMA(ushort FABHKIENPEK, ushort LMBGELDDLDF)
	{
		uint hBHJPAJAFIH = OEOECJDKKGM.OOMJHFMKNCA(FABHKIENPEK, LMBGELDDLDF);
		return IEOBGDIDEMA(hBHJPAJAFIH);
	}

	public void EPNKBJPLJNO(int PLLDFKEDINB)
	{
		if (BLKOEBLOPKK(PLLDFKEDINB, out var FDDMBOMMIPI))
		{
			FDDMBOMMIPI.DKMBOOGOOGI.EPNKBJPLJNO();
		}
	}

	public byte IEOBGDIDEMA(uint HBHJPAJAFIH)
	{
		if (GHHCCNIPHCO(HBHJPAJAFIH, out var FDDMBOMMIPI))
		{
			return (byte)FDDMBOMMIPI.DNFLJBBMKBJ;
		}
		return 0;
	}

	public bool LJJNKNMNIDP(int PCBGAALPLEI, out HashSet<int> JPFCMHEDDEJ)
	{
		if (PFMLHNOEMNO.TryGetValue(PCBGAALPLEI, out JPFCMHEDDEJ))
		{
			return true;
		}
		return false;
	}

	public void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		EPNKBJPLJNO(BLBAOLKJKLI.DNFLJBBMKBJ);
	}
}
