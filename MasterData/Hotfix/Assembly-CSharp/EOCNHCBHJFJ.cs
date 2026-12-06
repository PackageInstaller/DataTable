using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Battle;
using UnityEngine;

public class EOCNHCBHJFJ : KENJABJFHOG, GBGKODMIKAO, KFINOEEEPJJ, CIIEOGNMMGP, ODNDGNACLCE
{
	private readonly Vector3 LPFONKHPBPN = new Vector3(0f, -10000f, 0f);

	private readonly Dictionary<long, DGBHFPIMCAC> NHLFKEDKDII = new Dictionary<long, DGBHFPIMCAC>();

	private readonly List<Dictionary<uint, AIDHEEIEJIH>> KGCAOKDDOJI = new List<Dictionary<uint, AIDHEEIEJIH>>();

	private bool HECFHAEEILH;

	private MLGCBFDMNPA PEIMNEINELE;

	private Dictionary<string, Queue<EFHAFGNGNDK>> FBNBPJKNLCN = new Dictionary<string, Queue<EFHAFGNGNDK>>();

	private KEJEBIGHEIM BMBGJLPGNFE;

	private readonly List<DGBHFPIMCAC.GJFGCFOJEOH> KNKOBGJADHC = new List<DGBHFPIMCAC.GJFGCFOJEOH>(8);

	private int OJMMNBKHOOP;

	private readonly List<KFHECLBJDFD> PJAGCNHMKBL = new List<KFHECLBJDFD>();

	public List<DGBHFPIMCAC.GJFGCFOJEOH> GMPGNOIAOIJ => KNKOBGJADHC;

	public IReadOnlyDictionary<long, DGBHFPIMCAC> IIEGJNKJJEB => NHLFKEDKDII;

	public int IAFJDOGNNLM => OJMMNBKHOOP;

	public List<KFHECLBJDFD> FEDFOKDBFLM => PJAGCNHMKBL;

	public void CAMKBEFAGKH(int PFNPEEJGDCC)
	{
		foreach (KeyValuePair<long, DGBHFPIMCAC> item in NHLFKEDKDII)
		{
			DGBHFPIMCAC value = item.Value;
			bool flag = value.BNFMIPDHKBK != PFNPEEJGDCC;
			if (value.CPBHCKIFHKK != flag)
			{
				value.CPBHCKIFHKK = flag;
				value.NIBEIKBFEJA();
			}
		}
		for (int i = 0; i < KGCAOKDDOJI.Count; i++)
		{
			bool flag2 = i == PFNPEEJGDCC;
			foreach (KeyValuePair<uint, AIDHEEIEJIH> item2 in KGCAOKDDOJI.get_Item(i))
			{
				item2.Value.FPNPPHIPMGF(flag2);
				if (flag2)
				{
					item2.Value.HMPHFGBJMPB();
				}
			}
		}
	}

	public void IDJHAEHEPKK(bool NMBFAHLNFFF)
	{
		foreach (KeyValuePair<long, DGBHFPIMCAC> item in NHLFKEDKDII)
		{
			item.Value.DAMCEKHPADA(NMBFAHLNFFF);
		}
	}

	private Dictionary<uint, AIDHEEIEJIH> BOCNJFJJOMK(int PFNPEEJGDCC)
	{
		if (KGCAOKDDOJI.Count <= PFNPEEJGDCC)
		{
			for (int i = 0; i <= PFNPEEJGDCC; i++)
			{
				if (KGCAOKDDOJI.Count == i)
				{
					KGCAOKDDOJI.Add(new Dictionary<uint, AIDHEEIEJIH>());
				}
			}
		}
		return KGCAOKDDOJI.get_Item(PFNPEEJGDCC);
	}

	private void HJOMJBKODMC()
	{
		PEIMNEINELE.DBKDFKOEEIF.AddListener(661u, OKHBPKGJJAC);
		PEIMNEINELE.DBKDFKOEEIF.AddListener(662u, NAECPLKJEHC);
		PEIMNEINELE.DBKDFKOEEIF.AddListener(622u, KNHJDEGCKBD);
		PEIMNEINELE.DBKDFKOEEIF.AddListener(75u, LEBPAHEBGMP);
		PEIMNEINELE.DBKDFKOEEIF.AddListener(77u, OPMJLMNBMKH);
		PEIMNEINELE.DBKDFKOEEIF.AddListener(713u, EDCLFMNBDGO);
	}

	public void HAAKBDOIDJP(uint HBHJPAJAFIH, List<DGBHFPIMCAC> PLDNADKNAIA)
	{
		foreach (KeyValuePair<long, DGBHFPIMCAC> item in NHLFKEDKDII)
		{
			if (item.Value.PPGIAPCPFCP.Contains(HBHJPAJAFIH))
			{
				PLDNADKNAIA.Add(item.Value);
			}
		}
	}

	public void HIPMANPIAAN(DGBHFPIMCAC LPKOOABGPFF, bool MHKLJMECMIP, int BCJDLMGNIEJ)
	{
		if (LPKOOABGPFF != null)
		{
			LJDMKEIMDCM lJDMKEIMDCM = LPKOOABGPFF.GNMPEMELNBJ;
			Dictionary<uint, AIDHEEIEJIH> dictionary = BOCNJFJJOMK(LPKOOABGPFF.BNFMIPDHKBK);
			if (dictionary.TryGetValue(lJDMKEIMDCM.IPPIOEIBEEM, out var value))
			{
				value.GEAJDFPLJBD(MHKLJMECMIP, BCJDLMGNIEJ);
				return;
			}
			value = new AIDHEEIEJIH(PEIMNEINELE, LPKOOABGPFF.BNFMIPDHKBK, lJDMKEIMDCM, this);
			dictionary.Add(lJDMKEIMDCM.IPPIOEIBEEM, value);
			value.GEAJDFPLJBD(MHKLJMECMIP, BCJDLMGNIEJ);
			value.APEDGCGGJFN();
		}
	}

	private void EDCLFMNBDGO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		foreach (KeyValuePair<long, DGBHFPIMCAC> item in NHLFKEDKDII)
		{
			if (item.Value.PPGIAPCPFCP.Contains(num) || item.Value.PPGIAPCPFCP.Contains(num))
			{
				item.Value.NIBEIKBFEJA();
				BNEDIGDLMGC(item.Value, num);
			}
		}
	}

	public void Release()
	{
		ALFCODKNEDA();
		NIJCKENBIHJ();
	}

	public void BNEDIGDLMGC(DGBHFPIMCAC LPKOOABGPFF, uint ONBKHOCOGAL)
	{
		if (LPKOOABGPFF == null)
		{
			return;
		}
		LJDMKEIMDCM lJDMKEIMDCM = LPKOOABGPFF.GNMPEMELNBJ;
		if (BOCNJFJJOMK(LPKOOABGPFF.BNFMIPDHKBK).TryGetValue(lJDMKEIMDCM.IPPIOEIBEEM, out var value))
		{
			NCNLJOAEJGK nCNLJOAEJGK = PEIMNEINELE.JINMJKMEGOE.EFNOKNLJFLE(ONBKHOCOGAL);
			if (nCNLJOAEJGK != null)
			{
				value.LDNICEHJBKE(nCNLJOAEJGK.GPNEDNDNELJ, nCNLJOAEJGK.BEKHOLNEJPB);
			}
		}
	}

	public void FDCHEKJPFDJ(IBNIPDLJNJP MJCKAFAFJCH)
	{
		foreach (CBKMGCONGGK item in MJCKAFAFJCH.EEEHJLMIHPK)
		{
			CAFAFMICHCI(item);
		}
	}

	public void NIJCKENBIHJ()
	{
		foreach (Dictionary<uint, AIDHEEIEJIH> item in KGCAOKDDOJI)
		{
			foreach (KeyValuePair<uint, AIDHEEIEJIH> item2 in item)
			{
				if (item2.Value != null)
				{
					item2.Value.GCOIBHGFMOC();
				}
			}
			item.Clear();
		}
		KGCAOKDDOJI.Clear();
		foreach (KeyValuePair<long, DGBHFPIMCAC> item3 in NHLFKEDKDII)
		{
			item3.Value.GCOIBHGFMOC();
		}
		NHLFKEDKDII.Clear();
		OJMMNBKHOOP++;
		MPNABFCDPAE();
		foreach (KeyValuePair<string, Queue<EFHAFGNGNDK>> item4 in FBNBPJKNLCN)
		{
			foreach (EFHAFGNGNDK item5 in item4.Value)
			{
				item5.ICNEAHCIBDP();
			}
			item4.Value.Clear();
		}
		FBNBPJKNLCN.Clear();
		if (BMBGJLPGNFE != null)
		{
			BMBGJLPGNFE.NIJCKENBIHJ();
		}
		BMBGJLPGNFE = null;
	}

	public void LNBGFGNGJFI(APNGBKIIAJG NOKEFCCMOLA)
	{
		if (!NHLFKEDKDII.TryGetValue(NOKEFCCMOLA.GPNEDNDNELJ, out var value))
		{
			Debug.LogWarning($"尝试同步法术场时无法找到对应的法术场 ID = {NOKEFCCMOLA.GPNEDNDNELJ}");
			return;
		}
		value.LNPDEAHDGOF(NOKEFCCMOLA);
		OJMMNBKHOOP++;
		HIPMANPIAAN(value, MHKLJMECMIP: false, 0);
	}

	private void ALFCODKNEDA()
	{
		if (PEIMNEINELE != null)
		{
			PEIMNEINELE.DBKDFKOEEIF.RemoveListener(661u, OKHBPKGJJAC);
			PEIMNEINELE.DBKDFKOEEIF.RemoveListener(662u, NAECPLKJEHC);
			PEIMNEINELE.DBKDFKOEEIF.RemoveListener(622u, KNHJDEGCKBD);
			PEIMNEINELE.DBKDFKOEEIF.RemoveListener(75u, LEBPAHEBGMP);
			PEIMNEINELE.DBKDFKOEEIF.RemoveListener(77u, OPMJLMNBMKH);
			PEIMNEINELE.DBKDFKOEEIF.RemoveListener(713u, EDCLFMNBDGO);
		}
	}

	public DGBHFPIMCAC BIIJACPOLML(uint HBHJPAJAFIH)
	{
		foreach (KeyValuePair<long, DGBHFPIMCAC> item in NHLFKEDKDII)
		{
			if (item.Value.PPGIAPCPFCP.Contains(HBHJPAJAFIH))
			{
				return item.Value;
			}
		}
		return null;
	}

	private void NAECPLKJEHC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IDJHAEHEPKK(NMBFAHLNFFF: true);
	}

	public void IOJJBCHGHEE(GameObject OEHBJHOIKDN)
	{
		if (BMBGJLPGNFE != null)
		{
			BMBGJLPGNFE.FGMPIHLHFMJ(OEHBJHOIKDN);
		}
	}

	public ICollection<uint> IFLHIKANLHE(long FGBALLEPPIP)
	{
		if (NHLFKEDKDII.TryGetValue(FGBALLEPPIP, out var value))
		{
			return value.PPGIAPCPFCP;
		}
		return Array.Empty<uint>();
	}

	public void CHNJIPKCIKE(long IHCHOJFOAAJ)
	{
		if (!NHLFKEDKDII.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			Debug.LogWarning($"尝试销毁法术场时无法找到对应的法术场 ID = {IHCHOJFOAAJ}");
			return;
		}
		value.BGEOHDGJPOC();
		HIPMANPIAAN(value, MHKLJMECMIP: true, 1);
		NHLFKEDKDII.Remove(IHCHOJFOAAJ);
		OJMMNBKHOOP++;
	}

	private void OKHBPKGJJAC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IDJHAEHEPKK(NMBFAHLNFFF: false);
	}

	public void LNHHHKLEAGF(string LJOKKHADJFE, EFHAFGNGNDK OEHBJHOIKDN)
	{
		if (!FBNBPJKNLCN.TryGetValue(LJOKKHADJFE, out var value))
		{
			value = new Queue<EFHAFGNGNDK>(8);
			FBNBPJKNLCN.Add(LJOKKHADJFE, value);
		}
		OEHBJHOIKDN.IKFEKJOELCN(LPFONKHPBPN);
		value.Enqueue(OEHBJHOIKDN);
	}

	public void MPNABFCDPAE()
	{
		foreach (DGBHFPIMCAC.GJFGCFOJEOH item in KNKOBGJADHC)
		{
			LNHHHKLEAGF(item.LPKNPCOLKDJ, item.OJBADDCFKGM);
		}
		KNKOBGJADHC.Clear();
	}

	private void LEBPAHEBGMP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		foreach (KeyValuePair<long, DGBHFPIMCAC> item in NHLFKEDKDII)
		{
			item.Value.NIBEIKBFEJA();
		}
	}

	public DGBHFPIMCAC LBGDDGJAOBL(long FGBALLEPPIP)
	{
		if (NHLFKEDKDII.TryGetValue(FGBALLEPPIP, out var value))
		{
			return value;
		}
		return null;
	}

	public void Update()
	{
		if (!HECFHAEEILH)
		{
			return;
		}
		HECFHAEEILH = false;
		foreach (KeyValuePair<long, DGBHFPIMCAC> item in NHLFKEDKDII)
		{
			item.Value.NIBEIKBFEJA();
		}
	}

	public void CAFAFMICHCI(CBKMGCONGGK CBJNHMPKKCN)
	{
		if (NHLFKEDKDII.ContainsKey(CBJNHMPKKCN.GPNEDNDNELJ))
		{
			Debug.LogWarning($"重复创建法术场{CBJNHMPKKCN.GPNEDNDNELJ}");
			return;
		}
		if (CBJNHMPKKCN.PPGIAPCPFCP.Count == 0)
		{
			Debug.LogWarning($"创建法术场{CBJNHMPKKCN.GPNEDNDNELJ}时，格子数组为空！");
			return;
		}
		DGBHFPIMCAC dGBHFPIMCAC = new DGBHFPIMCAC(PEIMNEINELE, this, CBJNHMPKKCN, FEEBKCEFLHH.eMagicField);
		dGBHFPIMCAC.DAMCEKHPADA(DOPNDNCHIAB: true);
		NHLFKEDKDII.Add(dGBHFPIMCAC.GPNEDNDNELJ, dGBHFPIMCAC);
		OJMMNBKHOOP++;
		HIPMANPIAAN(dGBHFPIMCAC, MHKLJMECMIP: false, CBJNHMPKKCN.BAFGCBANOIH);
	}

	public void ENOLNNGDAMD(uint OFOAMMBLHFG, uint HBHJPAJAFIH)
	{
		LJDMKEIMDCM dataById = LKPKEOCIFAI.KKOOMGPLPPI.GetDataById(OFOAMMBLHFG);
		if (dataById == null)
		{
			return;
		}
		for (int i = 0; i < dataById.CMMCFNBMNNI.Count; i++)
		{
			PJMCJFAEDFP pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.ICELANLPIMM(HBHJPAJAFIH);
			if (pJMCJFAEDFP != null && (!pJMCJFAEDFP.NDINPIDCIKK(HBHJPAJAFIH) || !pJMCJFAEDFP.BJLHJLFKMMM(HBHJPAJAFIH)))
			{
				continue;
			}
			EFHAFGNGNDK eFHAFGNGNDK = LDHBLDALELJ(dataById.CMMCFNBMNNI[i]);
			NCNLJOAEJGK nCNLJOAEJGK = PEIMNEINELE.JINMJKMEGOE.EFNOKNLJFLE(HBHJPAJAFIH);
			Vector3 vector = nCNLJOAEJGK.DNDDFBCEICN;
			float num = FOPLKIKKCGG.BFGOCOCOBBP(dataById.CMMCFNBMNNI.Count, i);
			eFHAFGNGNDK.BMPKMJAHGJB = new Vector3(vector.x + num, vector.y + 0.7f, vector.z);
			eFHAFGNGNDK.OJCMHBFMPAM = Vector3.one;
			foreach (KeyValuePair<long, DGBHFPIMCAC> item in IIEGJNKJJEB)
			{
				item.Value.PEFKMMPFBNA(HBHJPAJAFIH);
			}
			KNKOBGJADHC.Add(new DGBHFPIMCAC.GJFGCFOJEOH
			{
				JEPIDDBKLIN = HBHJPAJAFIH,
				OJBADDCFKGM = eFHAFGNGNDK,
				CFCEILEOJIB = nCNLJOAEJGK.BEKHOLNEJPB,
				LPKNPCOLKDJ = dataById.CMMCFNBMNNI[i]
			});
		}
	}

	private void KNHJDEGCKBD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OGNDAJIEOHA oGNDAJIEOHA = Singleton<OGNDAJIEOHA>.Instance;
		IDJHAEHEPKK(oGNDAJIEOHA == null || oGNDAJIEOHA.MKFKIGOPDGB?.PIIILPPHICJ?.MOAJPNJBOCC != BBBBFBEABIE.TPS);
	}

	public EFHAFGNGNDK LDHBLDALELJ(string LJOKKHADJFE)
	{
		if (!FBNBPJKNLCN.TryGetValue(LJOKKHADJFE, out var value) || value.Count == 0)
		{
			EFHAFGNGNDK eFHAFGNGNDK = Singleton<INILNBIPACN>.Instance.KHDPGFEPIBA(LJOKKHADJFE);
			eFHAFGNGNDK.PADJHECFOCO();
			if (eFHAFGNGNDK.EDKDAPFBELC<MagicFieldEffectCtrl>() == null)
			{
				eFHAFGNGNDK.KDKIIMDDIBM<MagicFieldEffectCtrl>();
			}
			return eFHAFGNGNDK;
		}
		return value.Dequeue();
	}

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
		PEIMNEINELE = LBAGFFMFJLC as MLGCBFDMNPA;
		HJOMJBKODMC();
	}

	public GameObject ECBKDJFMJJO()
	{
		if (BMBGJLPGNFE == null)
		{
			BMBGJLPGNFE = new KEJEBIGHEIM();
			BMBGJLPGNFE.LPGHBBNLIFA(Singleton<BACPBJAAMDE>.Instance.JKGHCGJAIDE.gameObject, (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("GridSfx/GridBorderNew", MOAEJIFDJCF: false));
		}
		return BMBGJLPGNFE.AKDOHIKDENN();
	}

	public void NIBEIKBFEJA()
	{
		HECFHAEEILH = true;
	}

	private void OPMJLMNBMKH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FEAOJHGABFL obj = DKMPBDOFJNA.PGLIFEADPLM as FEAOJHGABFL;
		uint item = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		uint item2 = obj.HCPKAHOHHNO.GPNEDNDNELJ;
		foreach (KeyValuePair<long, DGBHFPIMCAC> item3 in NHLFKEDKDII)
		{
			if (item3.Value.PPGIAPCPFCP.Contains(item) || item3.Value.PPGIAPCPFCP.Contains(item2))
			{
				item3.Value.NIBEIKBFEJA();
			}
		}
	}

	public void AGOCBNJKFCJ()
	{
		NIJCKENBIHJ();
		foreach (KeyValuePair<long, DGBHFPIMCAC> item in NHLFKEDKDII)
		{
			item.Value.GCOIBHGFMOC();
		}
		NHLFKEDKDII.Clear();
		OJMMNBKHOOP++;
		foreach (Dictionary<uint, AIDHEEIEJIH> item2 in KGCAOKDDOJI)
		{
			foreach (KeyValuePair<uint, AIDHEEIEJIH> item3 in item2)
			{
				if (item3.Value != null)
				{
					item3.Value.GCOIBHGFMOC();
				}
			}
			item2.Clear();
		}
		KGCAOKDDOJI.Clear();
	}

	public DGBHFPIMCAC BIIJACPOLML(uint HBHJPAJAFIH, int JFDBEBMJNEE)
	{
		foreach (KeyValuePair<long, DGBHFPIMCAC> item in NHLFKEDKDII)
		{
			DGBHFPIMCAC value = item.Value;
			if (!value.FNPEKDGCHHJ && value.GNMPEMELNBJ != null && value.PPGIAPCPFCP.Contains(HBHJPAJAFIH) && JFDBEBMJNEE-- == 0)
			{
				return value;
			}
		}
		return null;
	}

	public void BHENDENNKBB()
	{
		foreach (Dictionary<uint, AIDHEEIEJIH> item in KGCAOKDDOJI)
		{
			foreach (KeyValuePair<uint, AIDHEEIEJIH> item2 in item)
			{
				if (item2.Value != null)
				{
					item2.Value.NDKFMADJJAA();
				}
			}
		}
	}
}
