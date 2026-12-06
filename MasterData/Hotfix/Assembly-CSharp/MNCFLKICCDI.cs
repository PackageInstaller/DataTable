using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;

public class MNCFLKICCDI : PFBMJGNNMAN
{
	[CompilerGenerated]
	private sealed class LCENNDFFCGD
	{
		public NCNLJOAEJGK gridPoint;

		public MNCFLKICCDI _003C_003E4__this;

		public LCENNDFFCGD()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void IIMBAKEKACJ(FPMAOCPFJND assetResult)
		{
			if (!_003C_003E4__this.BJAGBOMBPOK.ContainsKey(gridPoint))
			{
				assetResult.GMBKEIFHFIC.gameObject.SetActive(value: false);
				return;
			}
			assetResult.GMBKEIFHFIC.transform.position = gridPoint.DNDDFBCEICN;
			assetResult.GMBKEIFHFIC.gameObject.SetActive(value: true);
		}
	}

	private const string BEBNADMALDH = "Assets/ArtsResource/Effect/Effect_sum/Buff/warning_active.prefab";

	private Dictionary<NCNLJOAEJGK, HEBCIGFNFDA> HDBKKGDCECH;

	private Dictionary<NCNLJOAEJGK, int> BJAGBOMBPOK;

	private LPAMMIIBJPK NLIPNMDGLHG;

	private readonly List<NCNLJOAEJGK> HBDENLFEIOA = new List<NCNLJOAEJGK>();

	private MADPBOMAJEK FGOAOOLELBI;

	public override void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		base.ANNAMAKHFOD(ref BLBAOLKJKLI);
		foreach (HEBCIGFNFDA value in HDBKKGDCECH.Values)
		{
			value.FPNPPHIPMGF(HAMJCPFIONN: true);
		}
	}

	public void NCKGKMGJEFH(IEnumerable<NCNLJOAEJGK> GLJBHFEGGBB)
	{
		using IEnumerator<NCNLJOAEJGK> enumerator = GLJBHFEGGBB.GetEnumerator();
		while (enumerator.MoveNext())
		{
			LCENNDFFCGD CS_0024_003C_003E8__locals10 = new LCENNDFFCGD();
			CS_0024_003C_003E8__locals10._003C_003E4__this = this;
			CS_0024_003C_003E8__locals10.gridPoint = enumerator.Current;
			if (HDBKKGDCECH.ContainsKey(CS_0024_003C_003E8__locals10.gridPoint))
			{
				BJAGBOMBPOK.get_Item(CS_0024_003C_003E8__locals10.gridPoint)++;
				continue;
			}
			HEBCIGFNFDA hEBCIGFNFDA = NLIPNMDGLHG.KIOMHMGBHLJ();
			HDBKKGDCECH.Add(CS_0024_003C_003E8__locals10.gridPoint, hEBCIGFNFDA);
			BJAGBOMBPOK.Add(CS_0024_003C_003E8__locals10.gridPoint, 1);
			hEBCIGFNFDA.ILPMNIADPKN((FPMAOCPFJND assetResult) =>
			{
				if (!CS_0024_003C_003E8__locals10._003C_003E4__this.BJAGBOMBPOK.ContainsKey(CS_0024_003C_003E8__locals10.gridPoint))
				{
					assetResult.GMBKEIFHFIC.gameObject.SetActive(value: false);
				}
				else
				{
					assetResult.GMBKEIFHFIC.transform.position = CS_0024_003C_003E8__locals10.gridPoint.DNDDFBCEICN;
					assetResult.GMBKEIFHFIC.gameObject.SetActive(value: true);
				}
			});
			hEBCIGFNFDA.CBBBACEDFIK();
			if (hEBCIGFNFDA.MPLBMOBPADA(out var BPNAMLNEDMJ))
			{
				BPNAMLNEDMJ.transform.position = CS_0024_003C_003E8__locals10.gridPoint.DNDDFBCEICN;
				hEBCIGFNFDA.FPNPPHIPMGF(HAMJCPFIONN: true);
			}
		}
	}

	private List<NCNLJOAEJGK> BPFLMPKHJIH(BDMBBEEBBJP JENCAPAELCK)
	{
		HBDENLFEIOA.Clear();
		List<NCNLJOAEJGK> FIACHJEPBAI = HBDENLFEIOA;
		if (JENCAPAELCK.GPOLBJDHLIF.FGIFBGMKINL() == null)
		{
			return HBDENLFEIOA;
		}
		FGOAOOLELBI = DMAIBPDOCDD.DABDNJPPGPF.BBAPJKONMMM(JENCAPAELCK);
		DMAIBPDOCDD.JOFCDBFLMNO.EPKEDHLGLIG.LKPMNJANEIP(JENCAPAELCK.COAJIAIFHLN.FHLDLJFHCML, fix64.MEKONCAOKFG(0), FGOAOOLELBI, ref FIACHJEPBAI, 0);
		return HBDENLFEIOA;
	}

	private void ODJFGFHDGJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BDMBBEEBBJP bDMBBEEBBJP = (BDMBBEEBBJP)DKMPBDOFJNA.PGLIFEADPLM;
		if (bDMBBEEBBJP != null && bDMBBEEBBJP.EOOGFICNNAN == CCPAMCMKACC.InteractObj)
		{
			List<NCNLJOAEJGK> gLJBHFEGGBB = BPFLMPKHJIH(bDMBBEEBBJP);
			bDMBBEEBBJP.DIMLPEDMIBI?.OFHDJHNAEFC?.PNPOLEIIPPE(GFDABLKFBKG: false);
			DMAIBPDOCDD.ILNACBBFILG.COEBBJIMMGB(gLJBHFEGGBB);
		}
	}

	public void COEBBJIMMGB(IEnumerable<NCNLJOAEJGK> GLJBHFEGGBB)
	{
		foreach (NCNLJOAEJGK item in GLJBHFEGGBB)
		{
			if (HDBKKGDCECH.TryGetValue(item, out var value) && BJAGBOMBPOK.TryGetValue(item, out var value2))
			{
				BJAGBOMBPOK.get_Item(item)--;
				if (value2 <= 1)
				{
					value.FPNPPHIPMGF(HAMJCPFIONN: false);
					NLIPNMDGLHG.GCOIBHGFMOC(value);
					HDBKKGDCECH.Remove(item);
					BJAGBOMBPOK.Remove(item);
				}
			}
		}
	}

	public override void FLEEKHBILKG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(2000071u, IFFIKKGNLBD);
		Singleton<MessageSystemEx>.Instance.AddListener(2000072u, ODJFGFHDGJH);
		NLIPNMDGLHG = new LPAMMIIBJPK("Assets/ArtsResource/Effect/Effect_sum/Buff/warning_active.prefab");
		HDBKKGDCECH = new Dictionary<NCNLJOAEJGK, HEBCIGFNFDA>();
		BJAGBOMBPOK = new Dictionary<NCNLJOAEJGK, int>();
	}

	public override void GHPCAEGMIMN()
	{
	}

	private void IFFIKKGNLBD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BDMBBEEBBJP bDMBBEEBBJP = (BDMBBEEBBJP)DKMPBDOFJNA.PGLIFEADPLM;
		if (bDMBBEEBBJP != null && bDMBBEEBBJP.EOOGFICNNAN == CCPAMCMKACC.InteractObj)
		{
			List<NCNLJOAEJGK> gLJBHFEGGBB = BPFLMPKHJIH(bDMBBEEBBJP);
			bool gFDABLKFBKG = PLPFJHHHODC.IBMIGPLNAKJ(bDMBBEEBBJP);
			bDMBBEEBBJP.DIMLPEDMIBI?.OFHDJHNAEFC?.PNPOLEIIPPE(gFDABLKFBKG);
			DMAIBPDOCDD.ILNACBBFILG.NCKGKMGJEFH(gLJBHFEGGBB);
		}
	}

	public override void NICOKPIEMHN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000071u, IFFIKKGNLBD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000072u, ODJFGFHDGJH);
		foreach (KeyValuePair<NCNLJOAEJGK, HEBCIGFNFDA> item in HDBKKGDCECH)
		{
			item.Value.BACGNJEFFDB();
			NLIPNMDGLHG.GCOIBHGFMOC(item.Value);
		}
		HDBKKGDCECH.Clear();
		BJAGBOMBPOK.Clear();
		NLIPNMDGLHG.FCPGOMPBDOK();
	}

	public override void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		base.ECEHICEBJCD(ref BLBAOLKJKLI);
		foreach (HEBCIGFNFDA value in HDBKKGDCECH.Values)
		{
			value.FPNPPHIPMGF(HAMJCPFIONN: false);
		}
	}
}
