using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FNCDBEGICKL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum CEBEINKLKBF
	{
		CopySelf,
		CopyRankOther
	}

	public class GJFLKEGDGGO
	{
		[CompilerGenerated]
		private sealed class KDDFJKPBLPO
		{
			public EKLJLHLAIFM teamGroup;

			public KDDFJKPBLPO()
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

			internal int GIMODLKDBKD(uint left, uint right)
			{
				int num = NDHMMAOAIGH.GLELHBBIKMD(left);
				int num2 = NDHMMAOAIGH.GLELHBBIKMD(right);
				NDHMMAOAIGH nDHMMAOAIGH = teamGroup.BFDCKDFPLCC(num);
				NDHMMAOAIGH nDHMMAOAIGH2 = teamGroup.BFDCKDFPLCC(num2);
				bool flag = nDHMMAOAIGH.LDANMBHJFMP();
				bool flag2 = nDHMMAOAIGH2.LDANMBHJFMP();
				if ((flag & flag2) || (!flag && !flag2))
				{
					return num - num2;
				}
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
		}

		[CompilerGenerated]
		private sealed class OIMMFNFNFJB
		{
			public EKLJLHLAIFM teamGroup;

			public OIMMFNFNFJB()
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

			internal int CBFHCKPLKPP(uint left, uint right)
			{
				if (left == 0)
				{
					return -1;
				}
				if (right == 0)
				{
					return 1;
				}
				int num = NDHMMAOAIGH.GLELHBBIKMD(left);
				int num2 = NDHMMAOAIGH.GLELHBBIKMD(right);
				NDHMMAOAIGH nDHMMAOAIGH = teamGroup.BFDCKDFPLCC(num);
				NDHMMAOAIGH nDHMMAOAIGH2 = teamGroup.BFDCKDFPLCC(num2);
				bool flag = nDHMMAOAIGH.LDANMBHJFMP();
				bool flag2 = nDHMMAOAIGH2.LDANMBHJFMP();
				if ((flag & flag2) || (!flag && !flag2))
				{
					return num - num2;
				}
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
		}

		[CompilerGenerated]
		private CEBEINKLKBF DJJBOMGCMMH__BackingField;

		[CompilerGenerated]
		private List<uint> JOOAKAMFFNL__BackingField = new List<uint>();

		[CompilerGenerated]
		private Action<int, List<uint>> ILIDGMGIFOJ__BackingField;

		[CompilerGenerated]
		private int HIJAMNPGBNK__BackingField;

		[CompilerGenerated]
		private int HCBIALKAIGB__BackingField;

		public const int DKAOAILIHFJ = 390515;

		public const int OJAAAHIPALB = 390517;

		public CEBEINKLKBF LHDBHFGNLEJ
		{
			[CompilerGenerated]
			get
			{
				return DJJBOMGCMMH__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				DJJBOMGCMMH__BackingField = value;
			}
		}

		public List<uint> ABPMMICPHCB
		{
			[CompilerGenerated]
			get
			{
				return JOOAKAMFFNL__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				JOOAKAMFFNL__BackingField = value;
			}
		}

		public Action<int, List<uint>> JOCLBKEECAA
		{
			[CompilerGenerated]
			get
			{
				return ILIDGMGIFOJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				ILIDGMGIFOJ__BackingField = value;
			}
		}

		public int LKAJCOMJLBN
		{
			[CompilerGenerated]
			get
			{
				return HIJAMNPGBNK__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				HIJAMNPGBNK__BackingField = value;
			}
		}

		public int HGBKGKIJFCN
		{
			[CompilerGenerated]
			get
			{
				return HCBIALKAIGB__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				HCBIALKAIGB__BackingField = value;
			}
		}

		private GJFLKEGDGGO()
		{
		}

		public static GJFLKEGDGGO KHFLNGLLOPF(Action<int, List<uint>> JGIOOHGGMMC, int LKAJCOMJLBN)
		{
			OIMMFNFNFJB CS_0024_003C_003E8__locals5 = new OIMMFNFNFJB();
			GJFLKEGDGGO gJFLKEGDGGO = new GJFLKEGDGGO();
			gJFLKEGDGGO.LHDBHFGNLEJ = CEBEINKLKBF.CopyRankOther;
			gJFLKEGDGGO.HGBKGKIJFCN = 0;
			gJFLKEGDGGO.JOCLBKEECAA = JGIOOHGGMMC;
			gJFLKEGDGGO.LKAJCOMJLBN = LKAJCOMJLBN;
			gJFLKEGDGGO.ABPMMICPHCB.Add(0u);
			if (DMAIBPDOCDD.PLFEPCEOJHB.IKFONLHODML(out CS_0024_003C_003E8__locals5.teamGroup))
			{
				int num = CS_0024_003C_003E8__locals5.teamGroup.LNCEEEKAGBJ();
				for (int i = 0; i < num; i++)
				{
					NDHMMAOAIGH nDHMMAOAIGH = CS_0024_003C_003E8__locals5.teamGroup.BFDCKDFPLCC(i);
					if (nDHMMAOAIGH != null)
					{
						gJFLKEGDGGO.ABPMMICPHCB.Add(nDHMMAOAIGH.BJHIGAPDGBP);
					}
				}
				Comparison<uint> comparison = (uint left, uint right) =>
				{
					if (left == 0)
					{
						return -1;
					}
					if (right == 0)
					{
						return 1;
					}
					int num2 = NDHMMAOAIGH.GLELHBBIKMD(left);
					int num3 = NDHMMAOAIGH.GLELHBBIKMD(right);
					NDHMMAOAIGH nDHMMAOAIGH2 = CS_0024_003C_003E8__locals5.teamGroup.BFDCKDFPLCC(num2);
					NDHMMAOAIGH nDHMMAOAIGH3 = CS_0024_003C_003E8__locals5.teamGroup.BFDCKDFPLCC(num3);
					bool flag = nDHMMAOAIGH2.LDANMBHJFMP();
					bool flag2 = nDHMMAOAIGH3.LDANMBHJFMP();
					if ((flag & flag2) || (!flag && !flag2))
					{
						return num2 - num3;
					}
					return (!flag) ? 1 : (-1);
				};
				gJFLKEGDGGO.ABPMMICPHCB.Sort(comparison);
			}
			return gJFLKEGDGGO;
		}

		public bool ENNCCDDLHJM(HashSet<uint> FENDNNEPMOB)
		{
			bool result = true;
			for (int i = 0; i < ABPMMICPHCB.Count; i++)
			{
				uint num = ABPMMICPHCB.get_Item(i);
				if (num != 0 && FENDNNEPMOB.Contains(num))
				{
					int jFDBEBMJNEE = NDHMMAOAIGH.GLELHBBIKMD(num);
					if (DMAIBPDOCDD.PLFEPCEOJHB.BAOHNOOFGJG(jFDBEBMJNEE, out var GBBGJIHLGHK) && !GBBGJIHLGHK.LDANMBHJFMP())
					{
						result = false;
						break;
					}
				}
			}
			return result;
		}

		public static GJFLKEGDGGO HOAJIECPOHJ(int HGBKGKIJFCN, Action<int, List<uint>> JOCLBKEECAA)
		{
			KDDFJKPBLPO CS_0024_003C_003E8__locals5 = new KDDFJKPBLPO();
			GJFLKEGDGGO gJFLKEGDGGO = new GJFLKEGDGGO();
			gJFLKEGDGGO.LHDBHFGNLEJ = CEBEINKLKBF.CopySelf;
			gJFLKEGDGGO.HGBKGKIJFCN = HGBKGKIJFCN;
			gJFLKEGDGGO.JOCLBKEECAA = JOCLBKEECAA;
			gJFLKEGDGGO.LKAJCOMJLBN = 390515;
			if (DMAIBPDOCDD.PLFEPCEOJHB.IKFONLHODML(out CS_0024_003C_003E8__locals5.teamGroup))
			{
				int num = CS_0024_003C_003E8__locals5.teamGroup.LNCEEEKAGBJ();
				for (int i = 0; i < num; i++)
				{
					if (i != HGBKGKIJFCN)
					{
						NDHMMAOAIGH nDHMMAOAIGH = CS_0024_003C_003E8__locals5.teamGroup.BFDCKDFPLCC(i);
						if (nDHMMAOAIGH != null)
						{
							gJFLKEGDGGO.ABPMMICPHCB.Add(nDHMMAOAIGH.BJHIGAPDGBP);
						}
					}
				}
				Comparison<uint> comparison = (uint left, uint right) =>
				{
					int num2 = NDHMMAOAIGH.GLELHBBIKMD(left);
					int num3 = NDHMMAOAIGH.GLELHBBIKMD(right);
					NDHMMAOAIGH nDHMMAOAIGH2 = CS_0024_003C_003E8__locals5.teamGroup.BFDCKDFPLCC(num2);
					NDHMMAOAIGH nDHMMAOAIGH3 = CS_0024_003C_003E8__locals5.teamGroup.BFDCKDFPLCC(num3);
					bool flag = nDHMMAOAIGH2.LDANMBHJFMP();
					bool flag2 = nDHMMAOAIGH3.LDANMBHJFMP();
					if ((flag & flag2) || (!flag && !flag2))
					{
						return num2 - num3;
					}
					return (!flag) ? 1 : (-1);
				};
				gJFLKEGDGGO.ABPMMICPHCB.Sort(comparison);
			}
			return gJFLKEGDGGO;
		}
	}

	private GJFLKEGDGGO NEEBPPIPBBP;

	private HashSet<uint> FENDNNEPMOB = new HashSet<uint>();

	private Dictionary<uint, ACDFAIEBPKA> FJCKKPPFOEF = new Dictionary<uint, ACDFAIEBPKA>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button DFKHKPJCBEP;

	private Button GDAFPBPJKPG;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private Text ALECGJNLLNK;

	private Text PNDCIAEAIHM;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform PODOHNDNMOJ;

	private RectTransform KFPDFFOMOMP;

	private GFButton GHJOPHJLBDE;

	private ScrollRect PJHPHFAJCJF;

	private void LCIGKMELKOO(GameObject PJIBLJBPEAO)
	{
		if (FENDNNEPMOB.Count == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(620070));
		}
		else if (NEEBPPIPBBP.LHDBHFGNLEJ == CEBEINKLKBF.CopySelf)
		{
			if (NEEBPPIPBBP.ENNCCDDLHJM(FENDNNEPMOB))
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
				NEEBPPIPBBP.JOCLBKEECAA?.Invoke(NEEBPPIPBBP.HGBKGKIJFCN, FENDNNEPMOB.ToList());
				return;
			}
			MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(620072), (object BPNAMLNEDMJ) =>
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
				NEEBPPIPBBP.JOCLBKEECAA?.Invoke(NEEBPPIPBBP.HGBKGKIJFCN, FENDNNEPMOB.ToList());
			});
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			NEEBPPIPBBP.JOCLBKEECAA?.Invoke(NEEBPPIPBBP.HGBKGKIJFCN, FENDNNEPMOB.ToList());
		}
	}

	public FNCDBEGICKL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		PODOHNDNMOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SelfTitle");
		KFPDFFOMOMP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OtherTitle");
		GHJOPHJLBDE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_OtherTips");
		PJHPHFAJCJF = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScroll_GunRoot");
	}

	private void HCKKJMKGFLP(GameObject PJIBLJBPEAO)
	{
		MessageBox.GDIJNFPJOMH(HOMJKCMHFCE.OEFJKLGKDEC(390521), HOMJKCMHFCE.OEFJKLGKDEC(390522));
	}

	private void BECGLGNGOJH()
	{
		if (!DMAIBPDOCDD.PLFEPCEOJHB.IKFONLHODML(out var NLNIODAMACF))
		{
			ICGIBJMKKJL.HCACLDKOOCC("没有获取到编队数据");
			return;
		}
		switch (NEEBPPIPBBP.LHDBHFGNLEJ)
		{
		case CEBEINKLKBF.CopySelf:
		{
			AGAKLCLLJEN.FPNPPHIPMGF(PODOHNDNMOJ, ECACABAAFDJ: true);
			AGAKLCLLJEN.FPNPPHIPMGF(KFPDFFOMOMP, ECACABAAFDJ: false);
			DMAIBPDOCDD.PLFEPCEOJHB.BAOHNOOFGJG(NEEBPPIPBBP.HGBKGKIJFCN, out var GBBGJIHLGHK);
			ALECGJNLLNK.text = GBBGJIHLGHK.BJHIGAPDGBP.ToString();
			PNDCIAEAIHM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(620069), GBBGJIHLGHK.NHPNKOLHADO());
			break;
		}
		case CEBEINKLKBF.CopyRankOther:
			AGAKLCLLJEN.FPNPPHIPMGF(PODOHNDNMOJ, ECACABAAFDJ: false);
			AGAKLCLLJEN.FPNPPHIPMGF(KFPDFFOMOMP, ECACABAAFDJ: true);
			break;
		}
		List<uint> list = NEEBPPIPBBP.ABPMMICPHCB;
		for (int i = 0; i < list.Count; i++)
		{
			ACDFAIEBPKA aCDFAIEBPKA = new ACDFAIEBPKA(FAALMOIFKAC.JBJILGPFMHJ());
			uint num = list.get_Item(i);
			if (num == 0)
			{
				aCDFAIEBPKA.BOPCJNPONPC(EHLCJCIMCFK);
				FJCKKPPFOEF.Add(num, aCDFAIEBPKA);
				continue;
			}
			int hGBKGKIJFCN = NDHMMAOAIGH.GLELHBBIKMD(num);
			NDHMMAOAIGH gBBGJIHLGHK = NLNIODAMACF.BFDCKDFPLCC(hGBKGKIJFCN);
			aCDFAIEBPKA.MOOFMFGKGKE(gBBGJIHLGHK, EHLCJCIMCFK);
			FJCKKPPFOEF.Add(num, aCDFAIEBPKA);
		}
		AGAKLCLLJEN.MANOOFEBNEE(PJHPHFAJCJF);
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void MLOMNAPBLFO(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FALCDMCOLAO()
	{
		foreach (ACDFAIEBPKA value in FJCKKPPFOEF.Values)
		{
			value.FALCDMCOLAO();
		}
		FJCKKPPFOEF.Clear();
		EBPOFLJGDIC.BOMPAAMLPKN();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EFNGIBDCLCK).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(GHJOPHJLBDE).onClick = null;
		FAALMOIFKAC.PNIJEOPHBEE();
		base.FALCDMCOLAO();
	}

	private void MPCNKJNKGOL()
	{
		NEEBPPIPBBP = (GJFLKEGDGGO)MMCIMBBDCPD.CEGOMBCLFEM;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void EHLCJCIMCFK(uint GNICMPBBMDI, bool BBIDFCCAKMM)
	{
		if (BBIDFCCAKMM)
		{
			FENDNNEPMOB.Add(GNICMPBBMDI);
			if (GNICMPBBMDI == 0 || NEEBPPIPBBP.LHDBHFGNLEJ != CEBEINKLKBF.CopyRankOther)
			{
				return;
			}
			uint item = uint.MaxValue;
			foreach (uint item2 in FENDNNEPMOB)
			{
				if (item2 != 0 && item2 != GNICMPBBMDI)
				{
					item = item2;
					FJCKKPPFOEF.TryGetValue(item2, out var value);
					value?.NKKEJDKGIKJ(NMBFAHLNFFF: false);
					break;
				}
			}
			FENDNNEPMOB.Remove(item);
		}
		else
		{
			FENDNNEPMOB.Remove(GNICMPBBMDI);
		}
	}

	private void OONPCFFJLGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void DFJBPHMMKCO(object BPNAMLNEDMJ)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		NEEBPPIPBBP.JOCLBKEECAA?.Invoke(NEEBPPIPBBP.HGBKGKIJFCN, FENDNNEPMOB.ToList());
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = OONPCFFJLGJ;
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = OONPCFFJLGJ;
		MHCKECCEIAH.DCCGIKDBLPO(EFNGIBDCLCK).onClick = MLOMNAPBLFO;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = LCIGKMELKOO;
		MHCKECCEIAH.DCCGIKDBLPO(GHJOPHJLBDE).onClick = HCKKJMKGFLP;
		MPCNKJNKGOL();
		BECGLGNGOJH();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		Text text = AHPKDCHMMLK.GetComponent<LuaBindingNew>()?.GMBACJEEACH<Text>("mText_Name");
		if (text != null)
		{
			text.text = HOMJKCMHFCE.OEFJKLGKDEC(NEEBPPIPBBP.LKAJCOMJLBN);
		}
	}
}
