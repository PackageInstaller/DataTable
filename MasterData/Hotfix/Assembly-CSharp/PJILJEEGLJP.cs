using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PJILJEEGLJP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NIGEHPMMCGI
	{
		[CompilerGenerated]
		private ENNDBGGHLEC LNLIMIHDPMK__BackingField;

		public ENNDBGGHLEC KENCAHHFCJN
		{
			[CompilerGenerated]
			get
			{
				return LNLIMIHDPMK__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				LNLIMIHDPMK__BackingField = value;
			}
		}

		public NIGEHPMMCGI(ENNDBGGHLEC OINGEAGOEFI)
		{
			KENCAHHFCJN = OINGEAGOEFI;
		}
	}

	private class FIEECOAACDG : global::IEHFMHJIOKH<(ENNDBGGHLEC ctrl, int phaseIndex)>
	{
		private Text MDAFFBKLJLD;

		private RectTransform FNJBCHEKNKP;

		private RectTransform POJNPJPABKE;

		private Button OPCEBOGODAP;

		private Component BBDGJJNNGND;

		private Text IPHOOGNNKBI;

		private ScrollListChild BPBNPJJHEKA;

		private Action<int> DALNIJFAHFB;

		private readonly List<MJHJCPICCOD> OEBGDILGMMH = new List<MJHJCPICCOD>();

		private void PHLAOKNOHEO(GameObject PJIBLJBPEAO)
		{
			DALNIJFAHFB?.Invoke(JPCDKDEOKMG.Item2);
		}

		public FIEECOAACDG(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			MDAFFBKLJLD = componentInChildren.GMBACJEEACH<Text>("txtNum");
			FNJBCHEKNKP = componentInChildren.GMBACJEEACH<RectTransform>("transUnFinish");
			POJNPJPABKE = componentInChildren.GMBACJEEACH<RectTransform>("transFinish");
			OPCEBOGODAP = componentInChildren.GMBACJEEACH<Button>("transReceive");
			BBDGJJNNGND = componentInChildren.GMBACJEEACH<Component>("mText_CollectNum");
			IPHOOGNNKBI = componentInChildren.GMBACJEEACH<Text>("mText_UnFinish");
			BPBNPJJHEKA = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild");
			MHCKECCEIAH.DCCGIKDBLPO(OPCEBOGODAP).onClick = PHLAOKNOHEO;
		}

		protected override void IBFLLHDMMKE()
		{
			foreach (MJHJCPICCOD item in OEBGDILGMMH)
			{
				item.MHEEICBDOEE();
			}
			OEBGDILGMMH.Clear();
			base.IBFLLHDMMKE();
		}

		private void INEGDKFJAKL()
		{
			foreach (MJHJCPICCOD item2 in OEBGDILGMMH)
			{
				item2.FPNPPHIPMGF(JMIBAFKJDJF: false);
			}
			IList<KeyValuePair<uint, uint>> list = JPCDKDEOKMG.Item1?.MPNGOBNBKAE(JPCDKDEOKMG.Item2);
			if (list != null)
			{
				int num = list.Count - OEBGDILGMMH.Count;
				for (int i = 0; i < num; i++)
				{
					MJHJCPICCOD item = new MJHJCPICCOD(BPBNPJJHEKA.GHHMGPGKEBD().GetComponent<RectTransform>());
					OEBGDILGMMH.Add(item);
				}
				for (int j = 0; j < list.Count; j++)
				{
					MJHJCPICCOD mJHJCPICCOD = OEBGDILGMMH.get_Item(j);
					uint key = list.get_Item(j).Key;
					uint value = list.get_Item(j).Value;
					OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key);
					mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
					mJHJCPICCOD.AGBIEHDPONB(dataById, (int)value, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
				}
			}
		}

		private void LODNKPAEEKB()
		{
			EBMJOALOLCG eBMJOALOLCG = JPCDKDEOKMG.Item1.FJIFFLAONCF(JPCDKDEOKMG.Item2);
			FNJBCHEKNKP.gameObject.BOCNBCKMHOI(eBMJOALOLCG == EBMJOALOLCG.CannotReceive);
			OPCEBOGODAP.gameObject.BOCNBCKMHOI(eBMJOALOLCG == EBMJOALOLCG.CanReceive);
			POJNPJPABKE.gameObject.BOCNBCKMHOI(eBMJOALOLCG == EBMJOALOLCG.Received);
		}

		public EBMJOALOLCG FJIFFLAONCF()
		{
			return JPCDKDEOKMG.Item1?.FJIFFLAONCF(JPCDKDEOKMG.Item2) ?? EBMJOALOLCG.CannotReceive;
		}

		public override void OOBMAFNFHCM()
		{
			if (JPCDKDEOKMG.Item1 != null)
			{
				uint num = Math.Min(JPCDKDEOKMG.Item1.KJLPJPCEGBF(), JPCDKDEOKMG.Item1.FEFGHHIJJJL(JPCDKDEOKMG.Item2));
				MDAFFBKLJLD.text = num + "<color=#b5b8bf> /" + JPCDKDEOKMG.Item1.FEFGHHIJJJL(JPCDKDEOKMG.Item2) + "</color>";
				INEGDKFJAKL();
				LODNKPAEEKB();
			}
		}

		public void KFEHMMKEJLO(Action<int> JJKNCOLEFOO)
		{
			DALNIJFAHFB = JJKNCOLEFOO;
		}
	}

	private Button GDAFPBPJKPG;

	private Button DCIBENLFOJL;

	private RectTransform HFGHFMJGDEH;

	private Text AMFPGGLMNAH;

	private ScrollRect AHJCLFANHBC;

	private Text KFILOGLMBMI;

	private ScrollListChild BPBNPJJHEKA;

	private readonly List<FIEECOAACDG> MIKKLKJFEFB = new List<FIEECOAACDG>();

	private NIGEHPMMCGI ADDKIFNONCJ;

	private ENNDBGGHLEC OINGEAGOEFI;

	private void PHLAOKNOHEO(int PPPGJIJLPFN)
	{
		DLODMMBEMDK(NGADOECMJMP: false);
		OINGEAGOEFI.BKLOADMHJGG(PPPGJIJLPFN, (int CLPIBAHMDDP) =>
		{
			DLODMMBEMDK(NGADOECMJMP: true);
			if (CLPIBAHMDDP.PDGJBGCPCDD())
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
		});
	}

	protected override void FALCDMCOLAO()
	{
		foreach (FIEECOAACDG item in MIKKLKJFEFB)
		{
			item.GCOIBHGFMOC();
		}
		MIKKLKJFEFB.Clear();
		base.FALCDMCOLAO();
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = componentInChildren.GMBACJEEACH<Button>("mBtn_Close");
		DCIBENLFOJL = componentInChildren.GMBACJEEACH<Button>("mBtn_CloseBg");
		HFGHFMJGDEH = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Content");
		AMFPGGLMNAH = componentInChildren.GMBACJEEACH<Text>("mText_Progress");
		AHJCLFANHBC = componentInChildren.GMBACJEEACH<ScrollRect>("mScrollRect_TargetList");
		KFILOGLMBMI = componentInChildren.GMBACJEEACH<Text>("mText_ProgressTitle");
		BPBNPJJHEKA = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild");
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = PMFPKGHKKNI;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		ADDKIFNONCJ = (NIGEHPMMCGI)MMCIMBBDCPD.CEGOMBCLFEM;
		OINGEAGOEFI = ADDKIFNONCJ.KENCAHHFCJN;
		List<IList<KeyValuePair<uint, uint>>> list = OINGEAGOEFI.EIELEOEGMFC();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				FIEECOAACDG fIEECOAACDG = new FIEECOAACDG(BPBNPJJHEKA.AGKMMNILDEP());
				fIEECOAACDG.PKBKGFGNFBL((OINGEAGOEFI, i));
				fIEECOAACDG.KFEHMMKEJLO(PHLAOKNOHEO);
				MIKKLKJFEFB.Add(fIEECOAACDG);
			}
		}
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CGECMKLPJAO();
	}

	[CompilerGenerated]
	private void KKJLGAFJKCA(int CLPIBAHMDDP)
	{
		DLODMMBEMDK(NGADOECMJMP: true);
		if (CLPIBAHMDDP.PDGJBGCPCDD())
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		}
	}

	protected override void CADMIGPKNIM()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)/*Error near IL_0002: ldloc 3 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}

	public PJILJEEGLJP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		EIJFLKEIEOB = false;
		NGHOELNANMG = false;
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
		foreach (FIEECOAACDG item in MIKKLKJFEFB)
		{
			item.OOBMAFNFHCM();
		}
		KFILOGLMBMI.text = HOMJKCMHFCE.OEFJKLGKDEC(103101);
		AMFPGGLMNAH.text = OINGEAGOEFI.KJLPJPCEGBF().ToString();
	}
}
