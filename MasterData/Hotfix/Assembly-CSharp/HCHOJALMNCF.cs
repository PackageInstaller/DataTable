using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HCHOJALMNCF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class IMLJMFEFCPE
	{
		public uint BOLPAFLFMCP;

		public IMLJMFEFCPE()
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

	[DefaultMember("Item")]
	private class LJAKCPFAKBO
	{
		[CompilerGenerated]
		private sealed class MJFHFOKPCPN
		{
			public GDFEHAAFFIP qusetData;

			public MJFHFOKPCPN()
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

			internal bool CLIBGCDAKIA(GDFEHAAFFIP q)
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			}

			internal bool DPEMBACHHNN(GDFEHAAFFIP q)
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		public List<GDFEHAAFFIP> KIDLFEFLOGC;

		public List<GDFEHAAFFIP> JNCKECLJBDA;

		public int PLOJGEPEHHL => KIDLFEFLOGC.Count + JNCKECLJBDA.Count;

		// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
		public GDFEHAAFFIP JOKJKBCBJAG(int JFDBEBMJNEE)
		{
			if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= KIDLFEFLOGC.Count + JNCKECLJBDA.Count)
			{
				throw new ArgumentOutOfRangeException("index", $"索引越界：index = {JFDBEBMJNEE}");
			}
			if (JFDBEBMJNEE < KIDLFEFLOGC.Count)
			{
				return KIDLFEFLOGC.get_Item(JFDBEBMJNEE);
			}
			return JNCKECLJBDA.get_Item(JFDBEBMJNEE - KIDLFEFLOGC.Count);
		}

		public GDFEHAAFFIP.JLADLNFPNMA EIPEGPKBAAM(int JFDBEBMJNEE, out int BGFLOBCLIMP)
		{
			if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= KIDLFEFLOGC.Count + JNCKECLJBDA.Count)
			{
				BGFLOBCLIMP = -1;
				return GDFEHAAFFIP.JLADLNFPNMA.Default;
			}
			if (JFDBEBMJNEE < KIDLFEFLOGC.Count)
			{
				BGFLOBCLIMP = JFDBEBMJNEE;
				return GDFEHAAFFIP.JLADLNFPNMA.MainQuest;
			}
			BGFLOBCLIMP = JFDBEBMJNEE - KIDLFEFLOGC.Count;
			return GDFEHAAFFIP.JLADLNFPNMA.SideQuest;
		}

		public int DBDKBBEMDCH(GDFEHAAFFIP JKEBBKJMGHG)
		{
			MJFHFOKPCPN CS_0024_003C_003E8__locals3 = new MJFHFOKPCPN();
			CS_0024_003C_003E8__locals3.qusetData = JKEBBKJMGHG;
			int num = -1;
			if (CS_0024_003C_003E8__locals3.qusetData.NLCEOGLCJCH == GDFEHAAFFIP.JLADLNFPNMA.MainQuest)
			{
				num = KIDLFEFLOGC.FindIndex((GDFEHAAFFIP q) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Not a type handle*/;
				});
			}
			else if (CS_0024_003C_003E8__locals3.qusetData.NLCEOGLCJCH == GDFEHAAFFIP.JLADLNFPNMA.SideQuest)
			{
				num = JNCKECLJBDA.FindIndex((GDFEHAAFFIP q) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Not a type handle*/;
				});
				if (num >= 0)
				{
					num += KIDLFEFLOGC.Count;
				}
			}
			return num;
		}

		public unsafe LJAKCPFAKBO(List<GDFEHAAFFIP> LAHPLLGHJJA)
		{
			KIDLFEFLOGC = LAHPLLGHJJA.Where((GDFEHAAFFIP q) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				Unsafe.Write((void*)(nint)/*Error near IL_0003: Stack underflow*/, /*Error near IL_0003: Stack underflow*/);
				if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}).ToList();
			JNCKECLJBDA = LAHPLLGHJJA.Where((GDFEHAAFFIP q) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				Unsafe.Write((void*)(nint)/*Error near IL_0003: Stack underflow*/, /*Error near IL_0003: Stack underflow*/);
				if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}).ToList();
		}
	}

	private class NAOJNAPBDED
	{
		[CompilerGenerated]
		private sealed class HEGJCKKDDHG
		{
			public GDFEHAAFFIP quest;

			internal bool FKKIBLLKMAN(GDFEHAAFFIP q)
			{
				return q.BJHIGAPDGBP == quest.BJHIGAPDGBP;
			}

			public HEGJCKKDDHG()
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

		public uint CLJKOPMDEHI;

		public List<GDFEHAAFFIP> HDJIJGPCHHM;

		public NAOJNAPBDED(uint CLJKOPMDEHI)
		{
			this.CLJKOPMDEHI = CLJKOPMDEHI;
			HDJIJGPCHHM = new List<GDFEHAAFFIP>();
		}

		public void OJPJAOGNPLN(GDFEHAAFFIP JBMFNALODFH)
		{
			HEGJCKKDDHG CS_0024_003C_003E8__locals3 = new HEGJCKKDDHG();
			CS_0024_003C_003E8__locals3.quest = JBMFNALODFH;
			if (!HDJIJGPCHHM.Exists((GDFEHAAFFIP q) => q.BJHIGAPDGBP == CS_0024_003C_003E8__locals3.quest.BJHIGAPDGBP))
			{
				HDJIJGPCHHM.Add(CS_0024_003C_003E8__locals3.quest);
			}
		}
	}

	public enum EFDKNOOAEHA
	{
		All,
		Acceptable,
		Doing
	}

	[CompilerGenerated]
	private sealed class GIFNNCOEAIF
	{
		public uint npcId;

		public GIFNNCOEAIF()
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

		internal bool JEIOIPMONPN(NAOJNAPBDED q)
		{
			return q.CLJKOPMDEHI == npcId;
		}
	}

	[CompilerGenerated]
	private sealed class AFNEDJOHOHI
	{
		public uint selectQuestId;

		public Predicate<GDFEHAAFFIP> _003C_003E9__0;

		public AFNEDJOHOHI()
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

		internal bool LPNGCKOPACA(GDFEHAAFFIP q)
		{
			return q.BJHIGAPDGBP == selectQuestId;
		}
	}

	[CompilerGenerated]
	private sealed class FGCNOKLGIGH
	{
		public uint npcId;

		public FGCNOKLGIGH()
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

		internal bool BGNMBDNJOLI(NAOJNAPBDED q)
		{
			return q.CLJKOPMDEHI == npcId;
		}
	}

	[CompilerGenerated]
	private sealed class PKPNDLIHONO
	{
		public uint npcId;

		internal bool CMNFJJONOHA(NAOJNAPBDED q)
		{
			return q.CLJKOPMDEHI == npcId;
		}

		public PKPNDLIHONO()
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

	[CompilerGenerated]
	private sealed class BBCIILDONDO
	{
		public CIIKCFODJOA obj;

		public BBCIILDONDO()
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

		internal bool DEOHKCNOJJE(NAOJNAPBDED q)
		{
			return q.CLJKOPMDEHI == obj.CLJKOPMDEHI;
		}
	}

	private ABIDHCBEJGJ BCNPNOHMNID;

	private List<NAOJNAPBDED> KPNJICIFPCC = new List<NAOJNAPBDED>();

	private LJAKCPFAKBO GHKNINJKIBC;

	private EFDKNOOAEHA LKCCPCGAPHH;

	private int IGCPEIJANKF;

	private int CCELOIKFPBI;

	private MABFFMCBJKD MDFBEKLNHMG;

	private MABFFMCBJKD DMCAEFOIKNJ;

	private List<BBDMLIIENOC> FHOGPNMNIFE = new List<BBDMLIIENOC>();

	private List<CIIKCFODJOA> MOAJKNCDNKB = new List<CIIKCFODJOA>();

	private IMLJMFEFCPE JKDLNFGCMHA;

	private LuaBindingNew EBPOFLJGDIC;

	private Text FJEAONFIMDO;

	private Text HCENMEJPKJA;

	private Button MDOKDHOMPNJ;

	private Button CKIIOHPFJBF;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private ScrollListChild FEAMEJNNALG;

	private ScrollListChild KPPMOEMFFAC;

	private ScrollListChild AABKHJJJHIK;

	private RectTransform DOELONEKHHO;

	public HCHOJALMNCF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		NGHOELNANMG = true;
		JKDLNFGCMHA = BLBAOLKJKLI.CEGOMBCLFEM as IMLJMFEFCPE;
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(CKIIOHPFJBF).onClick = CDDDGILDONE;
	}

	private void GDLDKNLAAAC()
	{
		PKPNDLIHONO CS_0024_003C_003E8__locals3 = new PKPNDLIHONO();
		CS_0024_003C_003E8__locals3.npcId = KPNJICIFPCC.get_Item(IGCPEIJANKF).CLJKOPMDEHI;
		NAOJNAPBDED nAOJNAPBDED = ((CS_0024_003C_003E8__locals3.npcId != 0) ? KPNJICIFPCC.Find((NAOJNAPBDED q) => q.CLJKOPMDEHI == CS_0024_003C_003E8__locals3.npcId) : KPNJICIFPCC.get_Item(0));
		int num = 0;
		int num2 = 0;
		foreach (GDFEHAAFFIP item in nAOJNAPBDED.HDJIJGPCHHM)
		{
			if (item.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.Acceptable)
			{
				num++;
			}
			if (item.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.ReadyToSubmit)
			{
				num2++;
			}
		}
		FHOGPNMNIFE.get_Item(0).LIECKMJFODD(num > 0);
		FHOGPNMNIFE.get_Item(1).LIECKMJFODD(num2 > 0);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void JBDBPMBIBFC()
	{
		MDFBEKLNHMG?.MHEEICBDOEE();
		DMCAEFOIKNJ?.MHEEICBDOEE();
		FEAMEJNNALG.PNIJEOPHBEE();
		MDFBEKLNHMG = null;
		DMCAEFOIKNJ = null;
		if (GHKNINJKIBC.KIDLFEFLOGC.Count > 0)
		{
			MDFBEKLNHMG = new MABFFMCBJKD(FEAMEJNNALG.DADLGCOOECC());
			MDFBEKLNHMG.JBDBPMBIBFC(GDFEHAAFFIP.JLADLNFPNMA.MainQuest, GHKNINJKIBC.KIDLFEFLOGC, BBNFIADJJMN);
		}
		if (GHKNINJKIBC.JNCKECLJBDA.Count > 0)
		{
			DMCAEFOIKNJ = new MABFFMCBJKD(FEAMEJNNALG.DADLGCOOECC());
			DMCAEFOIKNJ.JBDBPMBIBFC(GDFEHAAFFIP.JLADLNFPNMA.SideQuest, GHKNINJKIBC.JNCKECLJBDA, BBNFIADJJMN);
		}
	}

	private unsafe void IBLBBAHODOB(RectTransform OMFGIGNKLFL, RectTransform PELLKEJMBKO)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		*(int*)(nint)/*Error near IL_0002: Stack underflow*/ = 6;
		if ((int)/*Error near IL_0005: Stack underflow*/ <= 5)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		ANKHKMGHHOB.INOHKOKCDFB(MJNHLHOIFMD, ANKHKMGHHOB.JJPPFNCJNIA.Common, null);
		KJOJHAMCLGM();
		PAJMOAMBHPK();
		JBDBPMBIBFC();
		EDGGFDHLKLI();
		GDLDKNLAAAC();
	}

	private void FFLLEMEBFNJ(MABFFMCBJKD CNGLIDNNJBP, int BGFLOBCLIMP)
	{
		if (CNGLIDNNJBP != null)
		{
			FLEJFJGKAGE(FEAMEJNNALG, CNGLIDNNJBP.MODANPOJFOJ(BGFLOBCLIMP));
		}
	}

	private void MJIBFOINDBM(bool GCCNNIANGIB)
	{
		uint num = 0u;
		if (IGCPEIJANKF >= 0 && IGCPEIJANKF < KPNJICIFPCC.Count)
		{
			num = KPNJICIFPCC.get_Item(IGCPEIJANKF).CLJKOPMDEHI;
		}
		KPNJICIFPCC.Clear();
		foreach (GDFEHAAFFIP item in Singleton<FOPPEEBGHKL>.Instance.DNEILMGMDOH)
		{
			if ((item.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.Acceptable || item.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.InProgress || item.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.ReadyToSubmit) && item.HNOBDDMAMNP.MLBONCLPFGJ == 1)
			{
				GIFNNCOEAIF CS_0024_003C_003E8__locals3 = new GIFNNCOEAIF();
				CS_0024_003C_003E8__locals3.npcId = item.HNOBDDMAMNP.AOOPGMPEJHF;
				int num2 = KPNJICIFPCC.FindIndex((NAOJNAPBDED q) => q.CLJKOPMDEHI == CS_0024_003C_003E8__locals3.npcId);
				if (num2 >= 0)
				{
					KPNJICIFPCC.get_Item(num2).OJPJAOGNPLN(item);
					continue;
				}
				NAOJNAPBDED nAOJNAPBDED = new NAOJNAPBDED(CS_0024_003C_003E8__locals3.npcId);
				nAOJNAPBDED.OJPJAOGNPLN(item);
				KPNJICIFPCC.Add(nAOJNAPBDED);
			}
		}
		if (KPNJICIFPCC.Count > 0)
		{
			NAOJNAPBDED nAOJNAPBDED2 = new NAOJNAPBDED(0u);
			foreach (GDFEHAAFFIP item2 in Singleton<FOPPEEBGHKL>.Instance.DNEILMGMDOH)
			{
				if (item2.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.Acceptable || item2.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.InProgress || item2.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.ReadyToSubmit)
				{
					nAOJNAPBDED2.OJPJAOGNPLN(item2);
				}
			}
			KPNJICIFPCC.Insert(0, nAOJNAPBDED2);
		}
		if (KPNJICIFPCC.Count == 0)
		{
			Debug.LogError("没有可显示的任务数据");
			LKCCPCGAPHH = EFDKNOOAEHA.Acceptable;
			IGCPEIJANKF = -1;
			CCELOIKFPBI = -1;
			return;
		}
		KPNJICIFPCC = KPNJICIFPCC.OrderBy((NAOJNAPBDED q) => q.CLJKOPMDEHI).ToList();
		if (IGCPEIJANKF >= KPNJICIFPCC.Count)
		{
			GCCNNIANGIB = true;
		}
		else if (num != KPNJICIFPCC.get_Item(IGCPEIJANKF).CLJKOPMDEHI)
		{
			GCCNNIANGIB = true;
		}
		if (GCCNNIANGIB)
		{
			NECEJMGNJNL();
		}
	}

	private void FLEJFJGKAGE(ScrollListChild FCMKJABEDAA, Transform IEELGIJIDAL)
	{
		if (!(FCMKJABEDAA == null) && !(IEELGIJIDAL == null))
		{
			ScrollRect componentInParent = FCMKJABEDAA.GetComponentInParent<ScrollRect>();
			RectTransform rectTransform = FCMKJABEDAA.transform as RectTransform;
			RectTransform rectTransform2 = IEELGIJIDAL as RectTransform;
			if (!(componentInParent == null) && !(rectTransform == null) && !(rectTransform2 == null))
			{
				IBLBBAHODOB(rectTransform, rectTransform2);
				MHCKECCEIAH.KDGELADDEMN(rectTransform2, componentInParent, rectTransform);
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void DFGOIKCLCHP(uint CLJKOPMDEHI)
	{
		for (int i = 0; i < MOAJKNCDNKB.Count; i++)
		{
			MOAJKNCDNKB.get_Item(i).NKKEJDKGIKJ(BBIDFCCAKMM: false);
			if (MOAJKNCDNKB.get_Item(i).CLJKOPMDEHI == CLJKOPMDEHI)
			{
				IGCPEIJANKF = i;
			}
		}
		PFGCJHNDBEJ();
		JBDBPMBIBFC();
		EDGGFDHLKLI();
		GDLDKNLAAAC();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void HIJJIMEACLD()
	{
		if (IGCPEIJANKF >= 0 && IGCPEIJANKF < MOAJKNCDNKB.Count)
		{
			MOAJKNCDNKB.get_Item(IGCPEIJANKF).NKKEJDKGIKJ(BBIDFCCAKMM: true);
			FLEJFJGKAGE(FAALMOIFKAC, MOAJKNCDNKB.get_Item(IGCPEIJANKF).IIOABMACGMK);
		}
		switch (LKCCPCGAPHH)
		{
		case EFDKNOOAEHA.Acceptable:
			FHOGPNMNIFE.get_Item(0).NKKEJDKGIKJ(BBIDFCCAKMM: true);
			break;
		case EFDKNOOAEHA.Doing:
			FHOGPNMNIFE.get_Item(1).NKKEJDKGIKJ(BBIDFCCAKMM: true);
			break;
		}
		if (CCELOIKFPBI >= 0 && GHKNINJKIBC != null && GHKNINJKIBC.PLOJGEPEHHL > 0 && FHOGPNMNIFE.Count >= 2)
		{
			int BGFLOBCLIMP;
			switch (GHKNINJKIBC.EIPEGPKBAAM(CCELOIKFPBI, out BGFLOBCLIMP))
			{
			case GDFEHAAFFIP.JLADLNFPNMA.MainQuest:
				MDFBEKLNHMG.LHGFPOCOEIL(BGFLOBCLIMP);
				FFLLEMEBFNJ(MDFBEKLNHMG, BGFLOBCLIMP);
				break;
			case GDFEHAAFFIP.JLADLNFPNMA.SideQuest:
				DMCAEFOIKNJ.LHGFPOCOEIL(BGFLOBCLIMP);
				FFLLEMEBFNJ(DMCAEFOIKNJ, BGFLOBCLIMP);
				break;
			}
		}
	}

	private void PAJMOAMBHPK()
	{
		EMDFAECEFCL.PNIJEOPHBEE();
		FHOGPNMNIFE.Clear();
		BBDMLIIENOC bBDMLIIENOC = new BBDMLIIENOC(EMDFAECEFCL.DADLGCOOECC());
		bBDMLIIENOC.PKBKGFGNFBL(EFDKNOOAEHA.Acceptable, HAFFAJPDMJM);
		FHOGPNMNIFE.Add(bBDMLIIENOC);
		BBDMLIIENOC bBDMLIIENOC2 = new BBDMLIIENOC(EMDFAECEFCL.DADLGCOOECC());
		bBDMLIIENOC2.PKBKGFGNFBL(EFDKNOOAEHA.Doing, HAFFAJPDMJM);
		FHOGPNMNIFE.Add(bBDMLIIENOC2);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FJEAONFIMDO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_None");
		HCENMEJPKJA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BtnMembers");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		CKIIOHPFJBF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnMembers");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		FEAMEJNNALG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_2");
		KPPMOEMFFAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpRight");
		AABKHJJJHIK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpWeaponProps");
		DOELONEKHHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mItem_OutsideAll");
	}

	private void NGKKEAGKGGH()
	{
		AFNEDJOHOHI CS_0024_003C_003E8__locals3 = new AFNEDJOHOHI();
		if (JKDLNFGCMHA == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals3.selectQuestId = JKDLNFGCMHA.BOLPAFLFMCP;
		if (CS_0024_003C_003E8__locals3.selectQuestId != 0)
		{
			for (int i = 0; i < KPNJICIFPCC.Count; i++)
			{
				GDFEHAAFFIP gDFEHAAFFIP = KPNJICIFPCC.get_Item(i).HDJIJGPCHHM.Find((GDFEHAAFFIP q) => q.BJHIGAPDGBP == CS_0024_003C_003E8__locals3.selectQuestId);
				if (gDFEHAAFFIP != null)
				{
					if (gDFEHAAFFIP.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.Acceptable)
					{
						LKCCPCGAPHH = EFDKNOOAEHA.Acceptable;
					}
					else
					{
						LKCCPCGAPHH = EFDKNOOAEHA.Doing;
					}
					IGCPEIJANKF = i;
					PFGCJHNDBEJ();
					CCELOIKFPBI = GHKNINJKIBC.DBDKBBEMDCH(gDFEHAAFFIP);
					break;
				}
			}
		}
		JKDLNFGCMHA = null;
	}

	private void EDGGFDHLKLI()
	{
		BCNPNOHMNID.IOAHPGBIFOF();
		KPPMOEMFFAC.KJKHOEOBEPE(JLDANEKNAAH: true);
		FJEAONFIMDO.KJKHOEOBEPE(JLDANEKNAAH: false);
		HIJJIMEACLD();
		if (IGCPEIJANKF < 0 || CCELOIKFPBI < 0 || GHKNINJKIBC.PLOJGEPEHHL <= 0)
		{
			FJEAONFIMDO.KJKHOEOBEPE(JLDANEKNAAH: true);
			KPPMOEMFFAC.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			GDFEHAAFFIP dPLPAIDKJJN = GHKNINJKIBC.JOKJKBCBJAG(CCELOIKFPBI);
			BCNPNOHMNID.BIKFKNAMNIA(dPLPAIDKJJN);
		}
	}

	private void EOKDPGHAONG(GDFEHAAFFIP OIAPNLFMIFI)
	{
		int iGCPEIJANKF = IGCPEIJANKF;
		int cCELOIKFPBI = CCELOIKFPBI;
		uint num = OIAPNLFMIFI.BJHIGAPDGBP;
		if (GHKNINJKIBC.JOKJKBCBJAG(cCELOIKFPBI).BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.Completed)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		}
		MJIBFOINDBM(GCCNNIANGIB: false);
		PFGCJHNDBEJ();
		if (GHKNINJKIBC.PLOJGEPEHHL > cCELOIKFPBI && num == GHKNINJKIBC.JOKJKBCBJAG(cCELOIKFPBI).BJJDGJBHGNC)
		{
			IGCPEIJANKF = iGCPEIJANKF;
			CCELOIKFPBI = cCELOIKFPBI;
		}
		KJOJHAMCLGM();
		GOEPGKHHJPJ();
		JBDBPMBIBFC();
		EDGGFDHLKLI();
		GDLDKNLAAAC();
	}

	private void GOEPGKHHJPJ()
	{
		using List<CIIKCFODJOA>.Enumerator enumerator = MOAJKNCDNKB.GetEnumerator();
		while (enumerator.MoveNext())
		{
			BBCIILDONDO CS_0024_003C_003E8__locals4 = new BBCIILDONDO();
			CS_0024_003C_003E8__locals4.obj = enumerator.Current;
			if (CS_0024_003C_003E8__locals4.obj.CLJKOPMDEHI != 0)
			{
				NAOJNAPBDED nAOJNAPBDED = KPNJICIFPCC.Find((NAOJNAPBDED q) => q.CLJKOPMDEHI == CS_0024_003C_003E8__locals4.obj.CLJKOPMDEHI);
				if (nAOJNAPBDED != null)
				{
					CS_0024_003C_003E8__locals4.obj.MBKJMCHIMMD(nAOJNAPBDED.CLJKOPMDEHI, nAOJNAPBDED.HDJIJGPCHHM);
				}
			}
		}
	}

	private void CDDDGILDONE(GameObject PJIBLJBPEAO)
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void PFGCJHNDBEJ()
	{
		FGCNOKLGIGH CS_0024_003C_003E8__locals3 = new FGCNOKLGIGH();
		List<GDFEHAAFFIP> list = new List<GDFEHAAFFIP>();
		if (IGCPEIJANKF < 0 || KPNJICIFPCC.Count <= 0)
		{
			CCELOIKFPBI = -1;
			return;
		}
		CS_0024_003C_003E8__locals3.npcId = KPNJICIFPCC.get_Item(IGCPEIJANKF).CLJKOPMDEHI;
		NAOJNAPBDED nAOJNAPBDED = ((CS_0024_003C_003E8__locals3.npcId != 0) ? KPNJICIFPCC.Find((NAOJNAPBDED q) => q.CLJKOPMDEHI == CS_0024_003C_003E8__locals3.npcId) : KPNJICIFPCC.get_Item(0));
		foreach (GDFEHAAFFIP item in nAOJNAPBDED.HDJIJGPCHHM)
		{
			switch (LKCCPCGAPHH)
			{
			case EFDKNOOAEHA.All:
				if (item.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.Acceptable || item.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.InProgress || item.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.ReadyToSubmit)
				{
					list.Add(item);
				}
				break;
			case EFDKNOOAEHA.Acceptable:
				if (item.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.Acceptable)
				{
					list.Add(item);
				}
				break;
			case EFDKNOOAEHA.Doing:
				if (item.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.InProgress || item.BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.ReadyToSubmit)
				{
					list.Add(item);
				}
				break;
			}
		}
		GHKNINJKIBC = new LJAKCPFAKBO(list);
		if (GHKNINJKIBC.PLOJGEPEHHL > 0)
		{
			CCELOIKFPBI = 0;
		}
		else
		{
			CCELOIKFPBI = -1;
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		PFGCJHNDBEJ();
		NGKKEAGKGGH();
		BCNPNOHMNID.EPGAGJDEGAD(EOKDPGHAONG);
	}

	private void KJOJHAMCLGM()
	{
		MOAJKNCDNKB.Clear();
		FAALMOIFKAC.PNIJEOPHBEE();
		foreach (NAOJNAPBDED item in KPNJICIFPCC)
		{
			if (item.CLJKOPMDEHI == 0)
			{
				CIIKCFODJOA cIIKCFODJOA = new CIIKCFODJOA(DOELONEKHHO);
				cIIKCFODJOA.AICCGIJDKBF();
				cIIKCFODJOA.BBMFFFNGJKJ(DFGOIKCLCHP);
				MOAJKNCDNKB.Add(cIIKCFODJOA);
			}
			else
			{
				CIIKCFODJOA cIIKCFODJOA2 = new CIIKCFODJOA(FAALMOIFKAC.DADLGCOOECC());
				cIIKCFODJOA2.MBKJMCHIMMD(item.CLJKOPMDEHI, item.HDJIJGPCHHM);
				cIIKCFODJOA2.BBMFFFNGJKJ(DFGOIKCLCHP);
				MOAJKNCDNKB.Add(cIIKCFODJOA2);
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		MJIBFOINDBM(GCCNNIANGIB: true);
		BCNPNOHMNID = new ABIDHCBEJGJ(KPPMOEMFFAC.JBJILGPFMHJ(), EANLGNOHIBE);
	}

	private void NECEJMGNJNL()
	{
		LKCCPCGAPHH = EFDKNOOAEHA.Acceptable;
		IGCPEIJANKF = 0;
		CCELOIKFPBI = -1;
		for (int i = 0; i < KPNJICIFPCC.get_Item(IGCPEIJANKF).HDJIJGPCHHM.Count; i++)
		{
			if (KPNJICIFPCC.get_Item(IGCPEIJANKF).HDJIJGPCHHM.get_Item(i).BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.ReadyToSubmit)
			{
				LKCCPCGAPHH = EFDKNOOAEHA.Doing;
				CCELOIKFPBI = i;
				break;
			}
		}
		if (CCELOIKFPBI > -1)
		{
			return;
		}
		for (int j = 0; j < KPNJICIFPCC.get_Item(IGCPEIJANKF).HDJIJGPCHHM.Count; j++)
		{
			if (KPNJICIFPCC.get_Item(IGCPEIJANKF).HDJIJGPCHHM.get_Item(j).BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.Acceptable)
			{
				LKCCPCGAPHH = EFDKNOOAEHA.Acceptable;
				CCELOIKFPBI = j;
				break;
			}
		}
		if (CCELOIKFPBI <= -1)
		{
			CCELOIKFPBI = 0;
			if (KPNJICIFPCC.get_Item(IGCPEIJANKF).HDJIJGPCHHM.get_Item(CCELOIKFPBI).BFNMHCFDELN == GDFEHAAFFIP.OALJIMKFGNN.Acceptable)
			{
				LKCCPCGAPHH = EFDKNOOAEHA.Acceptable;
			}
			else
			{
				LKCCPCGAPHH = EFDKNOOAEHA.Doing;
			}
		}
	}

	private void BBNFIADJJMN(LFPPNEDHHMI OIAPNLFMIFI)
	{
		MDFBEKLNHMG?.IFDOLALENLD();
		DMCAEFOIKNJ?.IFDOLALENLD();
		CCELOIKFPBI = GHKNINJKIBC.DBDKBBEMDCH(OIAPNLFMIFI.HHJBEPNMICG);
		BCNPNOHMNID.IOAHPGBIFOF();
		BCNPNOHMNID.BIKFKNAMNIA(OIAPNLFMIFI.HHJBEPNMICG);
	}

	private void HAFFAJPDMJM(BBDMLIIENOC OIAPNLFMIFI)
	{
		foreach (BBDMLIIENOC item in FHOGPNMNIFE)
		{
			item.NKKEJDKGIKJ(BBIDFCCAKMM: false);
		}
		LKCCPCGAPHH = OIAPNLFMIFI.NLCEOGLCJCH;
		PFGCJHNDBEJ();
		JBDBPMBIBFC();
		EDGGFDHLKLI();
		GDLDKNLAAAC();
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}
}
