using System.Collections.Generic;
using System.Linq;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MEOBOCMJAKH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private class ACCNKPOCNIK
	{
		public uint BJHIGAPDGBP;

		public uint NJAPFKJDJBP;

		public string MOLMKCBPIAH;

		public string GPCAEFFCAME;

		public uint MHNDHHHNDFB;

		public uint DNKINNAGKKE;

		public uint NLCEOGLCJCH;

		public ACCNKPOCNIK()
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
	}

	private Dictionary<uint, string> MBCGJBEEHED = new Dictionary<uint, string>
	{
		{ 0u, "" },
		{ 1u, "+{0}" },
		{ 2u, "+{0}%" },
		{ 3u, "-{0}%" },
		{ 4u, "-{0}" }
	};

	private List<ACCNKPOCNIK> MDDHMMCJNKA = new List<ACCNKPOCNIK>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button DCIBENLFOJL;

	private Text BALPIFAECBK;

	private SuperChatScrollerController KFLFCDMFNNK;

	private ScrollListChild BPBNPJJHEKA;

	private RectTransform ABDALNLHEPI;

	public MEOBOCMJAKH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		CABFAEFNFJI();
	}

	protected override void FALCDMCOLAO()
	{
		KOLLBCBJPCF.BMEMGGNDHLN();
		BPBNPJJHEKA.PNIJEOPHBEE();
		base.FALCDMCOLAO();
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is DBFGHKKFHPP dBFGHKKFHPP)
		{
			ACCNKPOCNIK aCCNKPOCNIK = MDDHMMCJNKA.get_Item(JFDBEBMJNEE);
			uint dNKINNAGKKE = aCCNKPOCNIK.DNKINNAGKKE;
			if (dNKINNAGKKE == 0)
			{
				dBFGHKKFHPP.PKBKGFGNFBL(APCFNMEIDEM.INFDKHBCLGO(aCCNKPOCNIK.GPCAEFFCAME), aCCNKPOCNIK.MOLMKCBPIAH, "");
				return;
			}
			string value = "";
			MBCGJBEEHED.TryGetValue(aCCNKPOCNIK.MHNDHHHNDFB, out value);
			string iMBDBDFDNLH = string.Format(value, dNKINNAGKKE);
			dBFGHKKFHPP.PKBKGFGNFBL(APCFNMEIDEM.INFDKHBCLGO(aCCNKPOCNIK.GPCAEFFCAME), aCCNKPOCNIK.MOLMKCBPIAH, iMBDBDFDNLH, aCCNKPOCNIK.NLCEOGLCJCH);
		}
	}

	private void GKLOCCJHCMN(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DCIBENLFOJL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseBg");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		KFLFCDMFNNK = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mVirtualist");
		BPBNPJJHEKA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = PMFPKGHKKNI;
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, GDAFPBPJKPG);
		KFLFCDMFNNK.FNDPOPNPFMI = GKLOCCJHCMN;
		KFLFCDMFNNK.PLPAJEHLGFB = LONFKADMIAH;
		IKNJDCOHGPN iKNJDCOHGPN = IKNJDCOHGPN.GMBACJEEACH();
		BALPIFAECBK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381122), iKNJDCOHGPN.CEFEFBPFNEF.BCAILEPFNEG(), iKNJDCOHGPN.CEFEFBPFNEF.OCKBGLHBJIJ());
		MDDHMMCJNKA.Clear();
		Dictionary<uint, NodeTree.Node> nodeMap = iKNJDCOHGPN.CEFEFBPFNEF.DMPGPBOGBFI.NodeMap;
		Dictionary<uint, ACCNKPOCNIK> dictionary = new Dictionary<uint, ACCNKPOCNIK>();
		foreach (NodeTree.Node value2 in nodeMap.Values)
		{
			if (value2.State != NodeTree.FEOOLECBNMD.Activated)
			{
				continue;
			}
			OBOENNOBDPO oBOENNOBDPO = iKNJDCOHGPN.CEFEFBPFNEF.NJJMPIFMEFB(value2.Id);
			if (oBOENNOBDPO == null)
			{
				continue;
			}
			uint num = 0u;
			if (oBOENNOBDPO.PHLAJNMOBMF == null || oBOENNOBDPO.PHLAJNMOBMF.Count <= 0)
			{
				continue;
			}
			uint num2 = 0u;
			using (IEnumerator<KeyValuePair<uint, uint>> enumerator2 = oBOENNOBDPO.PHLAJNMOBMF.GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					num2 = enumerator2.Current.Key;
				}
			}
			num = num2;
			if (!dictionary.TryGetValue(num, out var value))
			{
				value = new ACCNKPOCNIK();
				value.BJHIGAPDGBP = num;
				value.NJAPFKJDJBP = num2;
				CDEOOJMEHCH dataById = LKPKEOCIFAI.GOOPJPOLKHG.GetDataById(num);
				value.MOLMKCBPIAH = dataById.LOFOELMBDBM.EFBNCCHMFCE;
				value.GPCAEFFCAME = oBOENNOBDPO.AEBKKCMDGII;
				value.MHNDHHHNDFB = oBOENNOBDPO.ACFCFDPDKEH;
				value.DNKINNAGKKE = 0u;
				value.NLCEOGLCJCH = dataById.PAPJDGEPNMB;
				dictionary.Add(num, value);
			}
			if (iKNJDCOHGPN.CEFEFBPFNEF.PDCCDAECOKO.Contains(oBOENNOBDPO.GNHLOGBGEIM))
			{
				if (oBOENNOBDPO.CNAOKJFCGIG == 2)
				{
					value.DNKINNAGKKE = (uint)Mathf.Max(value.DNKINNAGKKE, oBOENNOBDPO.PHLAJNMOBMF[num2]);
				}
				else
				{
					value.DNKINNAGKKE += oBOENNOBDPO.PHLAJNMOBMF[num2];
				}
			}
		}
		ABDALNLHEPI.gameObject.SetActive(dictionary.Count == 0);
		if (dictionary.Count > 0)
		{
			MDDHMMCJNKA = dictionary.Values.ToList();
			MDDHMMCJNKA.Sort((ACCNKPOCNIK a, ACCNKPOCNIK b) => a.BJHIGAPDGBP.CompareTo(b.BJHIGAPDGBP));
			KFLFCDMFNNK.NDHGHLJMJKB = MDDHMMCJNKA.Count;
			KFLFCDMFNNK.OOBMAFNFHCM();
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
