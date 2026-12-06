using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DBFJFNONJNM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private class HPDBAHOILOC
	{
		public uint BJHIGAPDGBP;

		public uint NLCEOGLCJCH;

		public uint NJAPFKJDJBP;

		public string MOLMKCBPIAH;

		public string GPCAEFFCAME;

		public uint MHNDHHHNDFB;

		public uint DNKINNAGKKE;

		public HPDBAHOILOC()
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

	private Button DCIBENLFOJL;

	private Button GDAFPBPJKPG;

	private Text BALPIFAECBK;

	private SuperChatScrollerController KFLFCDMFNNK;

	private ScrollListChild BPBNPJJHEKA;

	private RectTransform ABDALNLHEPI;

	private List<HPDBAHOILOC> MDDHMMCJNKA = new List<HPDBAHOILOC>();

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		BALPIFAECBK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381122), PBHNNFLPLEH.GMBACJEEACH().FALPIHIKJBA.AFCJNMJPIJP.Count, PBHNNFLPLEH.GMBACJEEACH().NKGGKNLHLFM.Count);
		MDDHMMCJNKA.Clear();
		Dictionary<uint, NodeTree.Node> nodeMap = PBHNNFLPLEH.GMBACJEEACH().DMPGPBOGBFI.NodeMap;
		Dictionary<uint, HPDBAHOILOC> dictionary = new Dictionary<uint, HPDBAHOILOC>();
		foreach (NodeTree.Node value3 in nodeMap.Values)
		{
			if (value3.State != NodeTree.FEOOLECBNMD.Activated)
			{
				continue;
			}
			APGPALLHILI aPGPALLHILI = PBHNNFLPLEH.GMBACJEEACH().NJJMPIFMEFB(value3.Id);
			uint num = 0u;
			if (aPGPALLHILI.FOFDDIEMHCJ != null && aPGPALLHILI.FOFDDIEMHCJ.Count > 0)
			{
				uint num2 = 0u;
				using (IEnumerator<KeyValuePair<uint, uint>> enumerator2 = aPGPALLHILI.FOFDDIEMHCJ.GetEnumerator())
				{
					if (enumerator2.MoveNext())
					{
						num2 = enumerator2.Current.Key;
					}
				}
				num = num2;
				if (!dictionary.TryGetValue(num, out var value))
				{
					value = new HPDBAHOILOC();
					value.BJHIGAPDGBP = num;
					value.NLCEOGLCJCH = 0u;
					value.NJAPFKJDJBP = num2;
					value.MOLMKCBPIAH = aPGPALLHILI.NEPIAEBJNJE.EFBNCCHMFCE;
					value.GPCAEFFCAME = aPGPALLHILI.AEBKKCMDGII;
					value.MHNDHHHNDFB = aPGPALLHILI.ACFCFDPDKEH;
					value.DNKINNAGKKE = 0u;
					dictionary.Add(num, value);
				}
				if (PBHNNFLPLEH.GMBACJEEACH().FALPIHIKJBA != null && PBHNNFLPLEH.GMBACJEEACH().FALPIHIKJBA.AFCJNMJPIJP.Contains(aPGPALLHILI.BJHIGAPDGBP))
				{
					value.DNKINNAGKKE += aPGPALLHILI.FOFDDIEMHCJ[num2];
				}
			}
			else
			{
				if (aPGPALLHILI.PNOLOPIJJNI == null || aPGPALLHILI.PNOLOPIJJNI.Count <= 0)
				{
					continue;
				}
				uint num3 = 0u;
				using (IEnumerator<KeyValuePair<uint, uint>> enumerator2 = aPGPALLHILI.PNOLOPIJJNI.GetEnumerator())
				{
					if (enumerator2.MoveNext())
					{
						num3 = enumerator2.Current.Key;
					}
				}
				num = 1000 + num3;
				if (!dictionary.TryGetValue(num, out var value2))
				{
					value2 = new HPDBAHOILOC();
					value2.BJHIGAPDGBP = num;
					value2.NLCEOGLCJCH = 1u;
					value2.NJAPFKJDJBP = num3;
					value2.MOLMKCBPIAH = aPGPALLHILI.NEPIAEBJNJE.EFBNCCHMFCE;
					value2.GPCAEFFCAME = aPGPALLHILI.AEBKKCMDGII;
					value2.MHNDHHHNDFB = aPGPALLHILI.ACFCFDPDKEH;
					value2.DNKINNAGKKE = 0u;
					dictionary.Add(num, value2);
				}
				if (PBHNNFLPLEH.GMBACJEEACH().FALPIHIKJBA != null && PBHNNFLPLEH.GMBACJEEACH().FALPIHIKJBA.AFCJNMJPIJP.Contains(aPGPALLHILI.BJHIGAPDGBP))
				{
					value2.DNKINNAGKKE += aPGPALLHILI.PNOLOPIJJNI[num3];
				}
			}
		}
		MDDHMMCJNKA = dictionary.Values.ToList();
		MDDHMMCJNKA.Sort((HPDBAHOILOC a, HPDBAHOILOC b) => a.BJHIGAPDGBP.CompareTo(b.BJHIGAPDGBP));
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = PMFPKGHKKNI;
		KFLFCDMFNNK.FNDPOPNPFMI = GKLOCCJHCMN;
		KFLFCDMFNNK.PLPAJEHLGFB = LONFKADMIAH;
		KFLFCDMFNNK.NDHGHLJMJKB = MDDHMMCJNKA.Count;
		KFLFCDMFNNK.OOBMAFNFHCM();
	}

	public DBFJFNONJNM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		if (!(OIAPNLFMIFI.DMLAAAJAFLL is DBFGHKKFHPP dBFGHKKFHPP))
		{
			return;
		}
		HPDBAHOILOC hPDBAHOILOC = MDDHMMCJNKA.get_Item(JFDBEBMJNEE);
		uint num = hPDBAHOILOC.DNKINNAGKKE;
		if (num == 0)
		{
			dBFGHKKFHPP.PKBKGFGNFBL(APCFNMEIDEM.DJPIJMGCPPB("Rogue/" + hPDBAHOILOC.GPCAEFFCAME), hPDBAHOILOC.MOLMKCBPIAH, "");
			return;
		}
		if (hPDBAHOILOC.NLCEOGLCJCH == 0)
		{
			num /= 10;
		}
		string value = "";
		MBCGJBEEHED.TryGetValue(hPDBAHOILOC.MHNDHHHNDFB, out value);
		string iMBDBDFDNLH = string.Format(value, num);
		dBFGHKKFHPP.PKBKGFGNFBL(APCFNMEIDEM.DJPIJMGCPPB("Rogue/" + hPDBAHOILOC.GPCAEFFCAME), hPDBAHOILOC.MOLMKCBPIAH, iMBDBDFDNLH);
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		GDAFPBPJKPG = component.GMBACJEEACH<Button>("mBtn_Close");
		DCIBENLFOJL = component.GMBACJEEACH<Button>("mBtn_CloseBg");
		BALPIFAECBK = component.GMBACJEEACH<Text>("mText_Des");
		KFLFCDMFNNK = component.GMBACJEEACH<SuperChatScrollerController>("mVirtualist");
		BPBNPJJHEKA = component.GMBACJEEACH<ScrollListChild>("mScrollListChild");
		ABDALNLHEPI = component.GMBACJEEACH<RectTransform>("mTrans_Empty");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		BPBNPJJHEKA.PNIJEOPHBEE();
	}

	private void GKLOCCJHCMN(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}
}
