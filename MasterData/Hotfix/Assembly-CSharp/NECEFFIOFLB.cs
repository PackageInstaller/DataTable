using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class NECEFFIOFLB
{
	[CompilerGenerated]
	private NodeTree NCGEFPOPACK__BackingField;

	[CompilerGenerated]
	private List<uint> HOLGNLBPMON__BackingField = new List<uint>();

	[CompilerGenerated]
	private EJLFDCCKODJ PONGCECFPAI__BackingField = new EJLFDCCKODJ();

	[CompilerGenerated]
	private Dictionary<uint, OBOENNOBDPO> OOCNAPINCIG__BackingField = new Dictionary<uint, OBOENNOBDPO>();

	private uint LMPNNOAMICJ;

	private IKNJDCOHGPN NEEBPPIPBBP;

	public NodeTree DMPGPBOGBFI
	{
		[CompilerGenerated]
		get
		{
			return NCGEFPOPACK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NCGEFPOPACK__BackingField = value;
		}
	}

	public List<uint> PDCCDAECOKO
	{
		[CompilerGenerated]
		get
		{
			return HOLGNLBPMON__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HOLGNLBPMON__BackingField = value;
		}
	}

	public EJLFDCCKODJ DBGOLOGCEBL
	{
		[CompilerGenerated]
		get
		{
			return PONGCECFPAI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PONGCECFPAI__BackingField = value;
		}
	}

	public Dictionary<uint, OBOENNOBDPO> NKGGKNLHLFM
	{
		[CompilerGenerated]
		get
		{
			return OOCNAPINCIG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OOCNAPINCIG__BackingField = value;
		}
	}

	public void HGMKMKCOHII(uint JIAMIFPFOKO)
	{
		if (LMPNNOAMICJ == JIAMIFPFOKO)
		{
			return;
		}
		LMPNNOAMICJ = JIAMIFPFOKO;
		PHGOLGFEFCH dataById = LKPKEOCIFAI.DFFPLONAOGH.GetDataById(LMPNNOAMICJ);
		NKGGKNLHLFM.Clear();
		Dictionary<uint, uint[]> dictionary = new Dictionary<uint, uint[]>(16);
		LKPKEOCIFAI.AJJBFHMJICG.ForcePreLoadAll();
		foreach (OBOENNOBDPO item in LKPKEOCIFAI.AJJBFHMJICG.GetList())
		{
			if (item.NIGNAOPNOIE == dataById.CCLOIPPAACA)
			{
				NKGGKNLHLFM.Add(item.GNHLOGBGEIM, item);
				uint[] value = item.OPHHLFEIINH.ToArray();
				dictionary.Add(item.GNHLOGBGEIM, value);
			}
		}
		if (dictionary.Count == 0)
		{
			LoggerHelper.Error($"找不到{LMPNNOAMICJ}赛季的天赋配置");
			return;
		}
		BNAGGNJJPFE gLAMPMNAGPP = new BNAGGNJJPFE(234, 140, 300, Vector2Int.right);
		CGEOJCHEAJN jFGKEPDJENL = new CGEOJCHEAJN(0, NodeTree.KPEDMFNMDCN.QuarterCircle);
		EIFCIMALHCP eIFCIMALHCP = new EIFCIMALHCP(gLAMPMNAGPP, jFGKEPDJENL);
		eIFCIMALHCP.BNPEMEPKKAM(dictionary);
		DMPGPBOGBFI = eIFCIMALHCP.GIEEHAKHJHP();
		eIFCIMALHCP.GCOIBHGFMOC();
		foreach (NodeTree.Node value2 in DMPGPBOGBFI.NodeMap.Values)
		{
			OBOENNOBDPO dataById2 = LKPKEOCIFAI.AJJBFHMJICG.GetDataById(value2.Id);
			value2.Cost = new Dictionary<uint, uint>();
			value2.Cost.Add(dataById.ALHBKKJKIEO, dataById2.KPLBBCMGMKJ);
		}
	}

	public int OCKBGLHBJIJ()
	{
		return DMPGPBOGBFI.NodeMap.Count;
	}

	public NECEFFIOFLB(IKNJDCOHGPN DMLAAAJAFLL)
	{
		NEEBPPIPBBP = DMLAAAJAFLL;
	}

	public int CJMNFHKFDHC(ANJMNDMNJDA LCBALGMABIC)
	{
		return DBGOLOGCEBL.JOKJKBCBJAG(LCBALGMABIC);
	}

	public void EEPEFFFHLEL(RepeatedField<uint> FGJIMDMJBCA)
	{
		PDCCDAECOKO.Clear();
		DBGOLOGCEBL.GGMBBFPLMHH();
		foreach (uint item in FGJIMDMJBCA)
		{
			PDCCDAECOKO.Add(item);
		}
		IOJIPEPLOEK.JBGBEADBNIJ(DMPGPBOGBFI, PDCCDAECOKO, NEEBPPIPBBP.PFINJNBFBFG);
	}

	public int BCAILEPFNEG()
	{
		return PDCCDAECOKO.Count;
	}

	private void JLELGGNMDPE(uint DJNFPLOFLIE, uint IMBDBDFDNLH)
	{
		switch ((ANJMNDMNJDA)DJNFPLOFLIE)
		{
		case ANJMNDMNJDA.ShopRefresh:
		{
			int num4 = CJMNFHKFDHC(ANJMNDMNJDA.ShopRefresh);
			num4 += (int)IMBDBDFDNLH;
			DBGOLOGCEBL.HPBNKJPDKIC(ANJMNDMNJDA.ShopRefresh, num4);
			break;
		}
		case ANJMNDMNJDA.SkipBattle:
		{
			int iMBDBDFDNLH = CJMNFHKFDHC(ANJMNDMNJDA.SkipBattle);
			DBGOLOGCEBL.HPBNKJPDKIC(ANJMNDMNJDA.SkipBattle, iMBDBDFDNLH);
			break;
		}
		case ANJMNDMNJDA.ChipRefresh:
		{
			int num3 = CJMNFHKFDHC(ANJMNDMNJDA.ChipRefresh);
			num3 += (int)IMBDBDFDNLH;
			DBGOLOGCEBL.HPBNKJPDKIC(ANJMNDMNJDA.ChipRefresh, num3);
			break;
		}
		case ANJMNDMNJDA.GunRefresh:
		{
			int num2 = CJMNFHKFDHC(ANJMNDMNJDA.GunRefresh);
			num2 += (int)IMBDBDFDNLH;
			DBGOLOGCEBL.HPBNKJPDKIC(ANJMNDMNJDA.GunRefresh, num2);
			break;
		}
		case ANJMNDMNJDA.GradepointDiscount:
		{
			int num = CJMNFHKFDHC(ANJMNDMNJDA.GradepointDiscount);
			num += (int)IMBDBDFDNLH;
			DBGOLOGCEBL.HPBNKJPDKIC(ANJMNDMNJDA.GradepointDiscount, num);
			break;
		}
		}
	}

	public bool HIIEBPJCGFN()
	{
		if (DMPGPBOGBFI == null)
		{
			return false;
		}
		return AHADIJFKFAO.NJDMPAIDLJC(DMPGPBOGBFI);
	}

	public OBOENNOBDPO NJJMPIFMEFB(uint LCOENBNFJBE)
	{
		if (NKGGKNLHLFM.TryGetValue(LCOENBNFJBE, out var value))
		{
			return value;
		}
		return null;
	}
}
