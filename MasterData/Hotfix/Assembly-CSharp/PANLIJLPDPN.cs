using System;
using System.Collections.Generic;
using UnityEngine;

public class PANLIJLPDPN : IDPDOJIPFOG
{
	private readonly HashSet<uint> GNMGJCODIAP = new HashSet<uint>();

	private readonly char[] ILCNPFCBNDG = new char[4] { ',', ';', '|', ' ' };

	private List<NOIBENINIII> AILKGDCLKJB = new List<NOIBENINIII>();

	public override void HFDIIEGCJFF()
	{
		GNMGJCODIAP.Clear();
		AILKGDCLKJB.Clear();
	}

	private void LPANLJMKLFA()
	{
		AILKGDCLKJB.Clear();
		DMAIBPDOCDD.DDIEJIKCEEN?.LKOGPJGLDIF(GAOIAFMJJNA.NpcEntity, ref AILKGDCLKJB);
		for (int i = 0; i < AILKGDCLKJB.Count; i++)
		{
			NOIBENINIII nOIBENINIII = AILKGDCLKJB.get_Item(i);
			if (nOIBENINIII?.ABFIBOMEJBN != null)
			{
				nOIBENINIII.PAHENLFBJAO?.KFEHILCEHNG();
			}
		}
		AILKGDCLKJB.Clear();
	}

	public void PDOPDLPLCHL(OIIGHEGBGJL OHLLHOPBMBI, bool LDIKKALICGJ)
	{
		if (LDIKKALICGJ)
		{
			GNMGJCODIAP.Clear();
		}
		DPCPPJFAADD(OHLLHOPBMBI);
		LPANLJMKLFA();
	}

	private void DPCPPJFAADD(OIIGHEGBGJL JCEIECIHNLE)
	{
		if (JCEIECIHNLE == null)
		{
			return;
		}
		for (int i = 0; i < JCEIECIHNLE.OIKDPABGGBG.Count; i++)
		{
			uint num = JCEIECIHNLE.OIKDPABGGBG[i];
			if (num != 0)
			{
				GNMGJCODIAP.Add(num);
			}
		}
		for (int j = 0; j < JCEIECIHNLE.EAELNAFGCHL.Count; j++)
		{
			DLFHIPAGKMJ dLFHIPAGKMJ = JCEIECIHNLE.EAELNAFGCHL[j];
			if (dLFHIPAGKMJ != null)
			{
				for (int k = 0; k < dLFHIPAGKMJ.HLGICBKMINE.Count; k++)
				{
					DPCPPJFAADD(dLFHIPAGKMJ.HLGICBKMINE[k]);
				}
			}
		}
	}

	public bool PNFHMBMMCCI(uint BIJHHOMJPNE)
	{
		if (BIJHHOMJPNE != 0)
		{
			return GNMGJCODIAP.Contains(BIJHHOMJPNE);
		}
		return false;
	}

	public bool MOCALALIDID(LHCJKDJHBAK LKLPMOHMOJM, out KLGNFDFNJGG JKLAMMCFAPA)
	{
		JKLAMMCFAPA = null;
		if (LKLPMOHMOJM == null || LKLPMOHMOJM.BJHIGAPDGBP == 0 || LKLPMOHMOJM.IEEGAOKKMNE == 0)
		{
			return false;
		}
		BKMDJICAOOE bKMDJICAOOE = DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>();
		if (bKMDJICAOOE == null || !bKMDJICAOOE.MJEBBHGHNOP(LKLPMOHMOJM.IEEGAOKKMNE, out var DMLAAAJAFLL))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[NpcDialog] EsNpcDepotV1Data missing uid:{LKLPMOHMOJM.IEEGAOKKMNE} npc:{LKLPMOHMOJM.BJHIGAPDGBP}");
			return false;
		}
		CAEDAECMNBG dataById = LKPKEOCIFAI.MCFPAEAAIAH.GetDataById(DMLAAAJAFLL.PLELINGNBKM, ignoreEmpty: true);
		if (dataById == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[NpcDialog] NPCTemplateData missing template:{DMLAAAJAFLL.PLELINGNBKM} uid:{LKLPMOHMOJM.IEEGAOKKMNE} npc:{LKLPMOHMOJM.BJHIGAPDGBP}");
			return false;
		}
		uint num = PCDGFCAOCKD(dataById.LNHFAFFEPHL);
		uint num2 = PCDGFCAOCKD(dataById.HBDNOEKMGFG);
		if (num == 0 || num2 == 0)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[NpcDialog] NPCTemplateData missing ai_config/inter_config template:{dataById.EFIKHAEELLC} npc:{LKLPMOHMOJM.BJHIGAPDGBP}");
			return false;
		}
		JKLAMMCFAPA = new KLGNFDFNJGG
		{
			OIOGIAAKIGN = LKLPMOHMOJM.BJHIGAPDGBP,
			JPLPGLAMCNK = (uint)dataById.EFIKHAEELLC,
			EJNJEKKMDMC = LKLPMOHMOJM.BJHIGAPDGBP,
			CAPFJNDIMAF = LKLPMOHMOJM.CAPFJNDIMAF,
			IJDOCFBBHPN = NBFEICPABGC.GHLNHNCEAKO(LKLPMOHMOJM.BMPKMJAHGJB),
			DIHCNFDOPII = GCGBECBMCNN(DMLAAAJAFLL, LKLPMOHMOJM.BMPKMJAHGJB),
			JMMBCAFFMFE = LKLPMOHMOJM.BJHIGAPDGBP,
			ONACGFGNJJF = num,
			NBFMAIGCMHB = num2,
			HAECHIDIMKE = false,
			HBLADKPFDDG = false,
			CEJBCKFMFMF = LKLPMOHMOJM.KBKONLNFHJL
		};
		FHCOGMKFCOD dataById2 = LKPKEOCIFAI.KBIPJHOOKDL.GetDataById(JKLAMMCFAPA.ONACGFGNJJF, ignoreEmpty: true);
		if (dataById2 != null)
		{
			JKLAMMCFAPA.HNMAKIIFAMF = new BJDKAJNLCPA(dataById2.FPGEFLMBLHH);
			JKLAMMCFAPA.JPKOJNKLDOP = (OAJMNCFBCPF)dataById2.LHLFAFMGAAP;
		}
		else if (dataById.MMLHFJHBGHG != 0)
		{
			JKLAMMCFAPA.HNMAKIIFAMF = new BJDKAJNLCPA(dataById.MMLHFJHBGHG);
		}
		OIGPPMAEKFC(DMLAAAJAFLL, dataById, JKLAMMCFAPA.OPBOGMHCCMA);
		return true;
	}

	private uint PCDGFCAOCKD(string EFAOABPGIJN)
	{
		List<uint> list = DINPECFECIP(EFAOABPGIJN);
		if (list.Count <= 0)
		{
			return 0u;
		}
		return list.get_Item(0);
	}

	private List<uint> DINPECFECIP(string EFAOABPGIJN)
	{
		List<uint> list = new List<uint>();
		if (string.IsNullOrWhiteSpace(EFAOABPGIJN))
		{
			return list;
		}
		string[] array = EFAOABPGIJN.Split(ILCNPFCBNDG, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			if (uint.TryParse(array[i].Trim(), out var result) && result != 0)
			{
				list.Add(result);
			}
		}
		return list;
	}

	private void OIGPPMAEKFC(EPDHJBBJMGM NNOODDHCDFB, CAEDAECMNBG DHMIJOPKNOE, List<uint> PIDKCNDGKEF)
	{
		if (PIDKCNDGKEF == null)
		{
			return;
		}
		List<uint> list = DINPECFECIP(NNOODDHCDFB?.DEEAIMMGHKF);
		List<uint> list2 = ((list.Count > 0) ? list : DINPECFECIP(DHMIJOPKNOE?.OBOFKCMALML));
		for (int i = 0; i < list2.Count; i++)
		{
			uint num = list2.get_Item(i);
			if (num != 0)
			{
				if (LKPKEOCIFAI.MIGDGKOIDJF.GetDataById(num, ignoreEmpty: true) == null)
				{
					ICGIBJMKKJL.JDBICMFCDPD($"[NpcDialog] DialogTreeData missing tree:{num}");
				}
				else
				{
					PIDKCNDGKEF.Add(num);
				}
			}
		}
	}

	private Quaternion GCGBECBMCNN(EPDHJBBJMGM NNOODDHCDFB, BNDOBNBJFBP OPADFCOKLIM)
	{
		if (!string.IsNullOrEmpty(NNOODDHCDFB?.MBBACMGANGM) && KOGHHNJMGHO.DHGJDOMKBDC(NNOODDHCDFB.MBBACMGANGM, ',', out var OMFJJHKHKNC))
		{
			return Quaternion.Euler(OMFJJHKHKNC);
		}
		return Quaternion.Euler(0f, NBFEICPABGC.NFPCDELAPBH(OPADFCOKLIM), 0f);
	}
}
