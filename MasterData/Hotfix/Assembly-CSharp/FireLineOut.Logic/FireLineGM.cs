using System.Collections.Generic;
using System.Text.RegularExpressions;
using CommonFrameWork;
using UnityEngine;

namespace FireLineOut.Logic;

public class FireLineGM : MonoBehaviour
{
	public string SkillId = "";

	private LNPFBNJKMML CPFJLLBPLIG = new LNPFBNJKMML();

	public string MonsterId = "";

	public string BornPointId = "";

	private const uint ENHDDLIKOKH = 510832101u;

	public List<string> _attrDes = new List<string>();

	public List<BHOOFNDNCPL> _gmSkillDatas = new List<BHOOFNDNCPL>();

	public List<AOOAENBOONC> _gmResultDatas = new List<AOOAENBOONC>();

	public List<OHEDKBODKEJ> _buffResultDatas = new List<OHEDKBODKEJ>();

	public void CAMALEICPDH()
	{
		if (CEDDLMPJLJD())
		{
			Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA();
			HLOFELBABKB.CHAENMGOPIE(5);
		}
	}

	public void ELNPBOLAHGP()
	{
		if (CEDDLMPJLJD())
		{
			JMKLFMHKNJN hLENOEFFOKD = Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA();
			(Singleton<OPBJLPKHLLO>.Instance.GEJCCALCACH(510832101u, hLENOEFFOKD) as NHHHFCMBPBL)?.PNMHAKMJFBI(1);
		}
	}

	public void JBKGLJHOFNA()
	{
	}

	public void ACIANAGPJAE()
	{
		if (!HBBIPFBAOFM(MonsterId) || !HBBIPFBAOFM(BornPointId))
		{
			Debug.LogError("请输入正确的id");
		}
		else if (CEDDLMPJLJD())
		{
			Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().JIKKPAIMPFI().LJLOBGKBOFK(MonsterId.KBPCOLMMOPB(), BornPointId.BGEHJPHGIKO());
		}
	}

	public void EJCDCCGOOIA()
	{
		if (CEDDLMPJLJD())
		{
			IKNOOOPANME iKNOOOPANME = Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().LPDJFDAAJIK;
			iKNOOOPANME.LDGIGHCJCIM += 5;
			iKNOOOPANME.OOPCDMFNNIE += 5;
			iKNOOOPANME.HKLEHDCGJPI += 5;
			Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM.LHDFDLKGDBD(5, iKNOOOPANME.LDGIGHCJCIM);
			Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM.LOCGECLNBLI(iKNOOOPANME.HKLEHDCGJPI);
			Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM.GOKEACMGECB(iKNOOOPANME.OOPCDMFNNIE);
		}
	}

	public void NEGALFCNBAI()
	{
		string[] array = SkillId.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (!HBBIPFBAOFM(array[i]))
			{
				Debug.LogError("请输入正确的id");
				return;
			}
		}
		for (int j = 0; j < array.Length; j++)
		{
			if (CEDDLMPJLJD())
			{
				JMKLFMHKNJN hLENOEFFOKD = Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA();
				if (LKPKEOCIFAI.HNNIHDEPNOJ.GetDataById(array[j].KBPCOLMMOPB()) == null)
				{
					break;
				}
				Singleton<OPBJLPKHLLO>.Instance.CDJJFMAHDBO(array[j].KBPCOLMMOPB(), hLENOEFFOKD);
			}
		}
	}

	private bool HBBIPFBAOFM(string OBKGLHMPHHD)
	{
		return new Regex("^[0-9]*[1-9][0-9]*$").IsMatch(OBKGLHMPHHD.Trim());
	}

	private bool CEDDLMPJLJD()
	{
		return Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL() != null;
	}

	public void KLDLPHKMECJ()
	{
		_attrDes.Clear();
		_gmSkillDatas.Clear();
		_gmResultDatas.Clear();
		_buffResultDatas.Clear();
		if (!CEDDLMPJLJD())
		{
			return;
		}
		OCGAJBLMNAC oCGAJBLMNAC = Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA();
		_attrDes.Add($"当前生命 : {oCGAJBLMNAC.BJGCMDALLIH()}");
		_attrDes.Add($"当前额外生命 : {oCGAJBLMNAC.CBIOPCCOCMM()}");
		for (LKLMENKHLFH lKLMENKHLFH = LKLMENKHLFH.HpMax; lKLMENKHLFH < LKLMENKHLFH.Max; lKLMENKHLFH++)
		{
			float num = oCGAJBLMNAC.OPODKNHGLMD(lKLMENKHLFH);
			string item = $"{NNIOMOPACHA.NIGKHJDMIPO(lKLMENKHLFH)} : {num}";
			_attrDes.Add(item);
		}
		List<uint> list = oCGAJBLMNAC.OECJHHOLDLL();
		for (int i = 0; i < list.Count; i++)
		{
			FMAJOMGLFGL dataById = LKPKEOCIFAI.HNNIHDEPNOJ.GetDataById(list.get_Item(i));
			BHOOFNDNCPL bHOOFNDNCPL = new BHOOFNDNCPL();
			bHOOFNDNCPL.BOEJKPDMCBH = list.get_Item(i);
			bHOOFNDNCPL.NAMLFGPIBPA = JPKBLHJDOAI.MEKONCAOKFG(dataById.NAMLFGPIBPA);
			bHOOFNDNCPL.LHKCILHBHHD = string.Join(",", dataById.JBGAPMEEFPB);
			_gmSkillDatas.Add(bHOOFNDNCPL);
		}
		List<EABFGOFLDAK> list2 = oCGAJBLMNAC.DIKKGLMDMIN();
		for (int j = 0; j < list2.Count; j++)
		{
			if (!list2.get_Item(j).LNNLPNAHFGH)
			{
				if (list2.get_Item(j).JNJMGPMMKMM == PJAIJCGIBEH.SkillResult)
				{
					IPIFBFAEOOO iPIFBFAEOOO = list2.get_Item(j) as IPIFBFAEOOO;
					KMMDLPJFIDF kMMDLPJFIDF = new KMMDLPJFIDF();
					NIGLDFLIHPB lEMNENGFMGC = iPIFBFAEOOO.LEMNENGFMGC;
					kMMDLPJFIDF.BJHIGAPDGBP = lEMNENGFMGC.BJHIGAPDGBP;
					kMMDLPJFIDF.LFGKLDPELDJ = lEMNENGFMGC.LFGKLDPELDJ;
					kMMDLPJFIDF.JNJMGPMMKMM = IPIFBFAEOOO.IGLCILGFEEO((NDHOCJCPLCP)lEMNENGFMGC.KMJFHKHIHJC);
					kMMDLPJFIDF.BOBNPLGBHPO = iPIFBFAEOOO.AFGFGBMEKJD();
					kMMDLPJFIDF.FLIDBOPDCLF = string.Join(",", lEMNENGFMGC.GIJACPNFDLI);
					_gmResultDatas.Add(kMMDLPJFIDF);
				}
				else if (list2.get_Item(j).JNJMGPMMKMM == PJAIJCGIBEH.Buff)
				{
					AIAMOKHKEJG aIAMOKHKEJG = list2.get_Item(j) as AIAMOKHKEJG;
					EBOHKMGKIEM eBOHKMGKIEM = new EBOHKMGKIEM();
					OBMCHEEFBLL oOFNHKBPKHK = aIAMOKHKEJG.OOFNHKBPKHK;
					LKBAIMDPCLA lICBEEKJNFM = aIAMOKHKEJG.NGNENMAGGEC().LICBEEKJNFM;
					eBOHKMGKIEM.BJHIGAPDGBP = oOFNHKBPKHK.BJHIGAPDGBP;
					eBOHKMGKIEM.OCOOAOBGNGM = JPKBLHJDOAI.MEKONCAOKFG(oOFNHKBPKHK.OCOOAOBGNGM);
					eBOHKMGKIEM.BOBNPLGBHPO = aIAMOKHKEJG.MLHKADFJLFG();
					eBOHKMGKIEM.LCIEMBJLFDA = aIAMOKHKEJG.CKFJEAHGBBK();
					eBOHKMGKIEM.PGLFKGMIOIB = AIAMOKHKEJG.GDMJIBDIKEN((NBCKPKBLDHA)aIAMOKHKEJG.NGNENMAGGEC().LICBEEKJNFM.BHJJHABHLIL);
					eBOHKMGKIEM.NBLJEGMCCML = string.Join(",", lICBEEKJNFM.GHNIPGEEMII);
					_gmResultDatas.Add(eBOHKMGKIEM);
				}
			}
		}
		List<GEJDDAMFEIB> list3 = oCGAJBLMNAC.IBDMPMCICHH();
		for (int k = 0; k < list3.Count; k++)
		{
			if (!list3.get_Item(k).LNNLPNAHFGH)
			{
				OHEDKBODKEJ oHEDKBODKEJ = new OHEDKBODKEJ();
				GECFJGCHJLE ePPBMNECGHD = list3.get_Item(k).EPPBMNECGHD;
				oHEDKBODKEJ.BJHIGAPDGBP = ePPBMNECGHD.BJHIGAPDGBP;
				oHEDKBODKEJ.EDMGGMFEMBB = ePPBMNECGHD.LFGKLDPELDJ;
				oHEDKBODKEJ.JNJMGPMMKMM = GEJDDAMFEIB.OBKDHNJCAEJ((OJMNMLEPNHP)ePPBMNECGHD.GHNIPGEEMII);
				oHEDKBODKEJ.BOBNPLGBHPO = list3.get_Item(k).EGOLILKGCHH();
				_buffResultDatas.Add(oHEDKBODKEJ);
			}
		}
	}

	public void NNNEBHMPJHF()
	{
	}

	public void ACCLEMPIGFH()
	{
	}

	public void IIDHJLGEKCK()
	{
		if (CEDDLMPJLJD())
		{
			Singleton<LLDABKLNGOM>.Instance.CGOHGBMEDLN(KKGNCKOGBJP.Pause, IMBDBDFDNLH: true);
		}
	}

	public void LACHIEMFGEE()
	{
	}

	public void BAIHNNAHCDK()
	{
		if (CEDDLMPJLJD())
		{
			Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA().EMFMNCDAPEC(KHGDKGNNICC.Invincible, CPFJLLBPLIG);
		}
	}

	public void PKFMHMALCGP()
	{
		if (CEDDLMPJLJD())
		{
			IKNOOOPANME iKNOOOPANME = Singleton<LLDABKLNGOM>.Instance.GECNIGDFLJL().LPDJFDAAJIK;
			iKNOOOPANME.LDGIGHCJCIM += 1000;
			iKNOOOPANME.OOPCDMFNNIE += 1000;
			iKNOOOPANME.HKLEHDCGJPI += 1000;
			Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM.LHDFDLKGDBD(5, iKNOOOPANME.LDGIGHCJCIM);
			Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM.LOCGECLNBLI(iKNOOOPANME.HKLEHDCGJPI);
			Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM.GOKEACMGECB(iKNOOOPANME.OOPCDMFNNIE);
		}
	}

	public void MEAGCHDMJBL()
	{
		if (CEDDLMPJLJD())
		{
			Singleton<LLDABKLNGOM>.Instance.CGOHGBMEDLN(KKGNCKOGBJP.Pause, IMBDBDFDNLH: false);
		}
	}

	public void OJLOJAPBGIJ()
	{
		if (CEDDLMPJLJD())
		{
			Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA().PDIBKJCPEKK(KHGDKGNNICC.Invincible, CPFJLLBPLIG);
		}
	}
}
