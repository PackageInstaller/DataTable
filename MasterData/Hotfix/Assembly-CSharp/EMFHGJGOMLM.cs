using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EMFHGJGOMLM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class PELFFBAPCDA
	{
		public int tempIndex;

		public EMFHGJGOMLM _003C_003E4__this;

		public PELFFBAPCDA()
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

		internal void EDOHIBDPNGN(string redDotName, int count)
		{
			_003C_003E4__this.JKPGGFKFIGD.get_Item(tempIndex).ECNGOEBKHIL(count > 0);
			_003C_003E4__this.JKPGGFKFIGD.get_Item(tempIndex).LDAEHIJLPDJ(count > 0);
		}
	}

	private List<ANKPCLEFLPB> JKPGGFKFIGD = new List<ANKPCLEFLPB>();

	private List<uint> HBBOCGBFJAB = new List<uint>();

	private Dictionary<uint, List<uint>> OKKEOEAKHMK = new Dictionary<uint, List<uint>>();

	private CIJNDIKNIDF ALFHFLGLHHO;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Button CNIINIAEBBJ;

	private ScrollListChild PGDGAFBNIPD;

	private RectTransform DFEJNGCDMDK;

	private Animator KNLOEPNJDIK;

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void GADBGLENKDN()
	{
		OKKEOEAKHMK = Singleton<DJPFBGFCPHG>.Instance.EFAJANDIFIB();
		foreach (KeyValuePair<uint, List<uint>> item2 in OKKEOEAKHMK)
		{
			HBBOCGBFJAB.Add(item2.Key);
		}
		HBBOCGBFJAB.Sort((uint x, uint y) => x.CompareTo(y));
		for (int num = 0; num < HBBOCGBFJAB.Count; num++)
		{
			PELFFBAPCDA CS_0024_003C_003E8__locals8 = new PELFFBAPCDA();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			if (num <= JKPGGFKFIGD.Count)
			{
				ANKPCLEFLPB item = new ANKPCLEFLPB(PGDGAFBNIPD.GHHMGPGKEBD());
				JKPGGFKFIGD.Add(item);
			}
			GGCJNLGIJMO dataById = LKPKEOCIFAI.MPGNODMMEAI.GetDataById(HBBOCGBFJAB.get_Item(num));
			JKPGGFKFIGD.get_Item(num).PKBKGFGNFBL(dataById.OFMPDOCELNF.EFBNCCHMFCE, MMLHBHBCBLJ, num);
			JKPGGFKFIGD.get_Item(num).PIFGMGFDHBM(Singleton<DJPFBGFCPHG>.Instance.MAHOCGJIBAE >= HBBOCGBFJAB.get_Item(num));
			CS_0024_003C_003E8__locals8.tempIndex = num;
			UIRedPointWatcher.FNHOIPPPNIL(JKPGGFKFIGD.get_Item(CS_0024_003C_003E8__locals8.tempIndex).GFAPEOHCLBI(), "Main/Activity/Activity_GuildWar/Root/SurveyPoint" + CS_0024_003C_003E8__locals8.tempIndex, (string redDotName, int count) =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.JKPGGFKFIGD.get_Item(CS_0024_003C_003E8__locals8.tempIndex).ECNGOEBKHIL(count > 0);
				CS_0024_003C_003E8__locals8._003C_003E4__this.JKPGGFKFIGD.get_Item(CS_0024_003C_003E8__locals8.tempIndex).LDAEHIJLPDJ(count > 0);
			});
		}
		int num2 = HBBOCGBFJAB.IndexOf(Singleton<DJPFBGFCPHG>.Instance.MAHOCGJIBAE);
		MMLHBHBCBLJ((num2 > -1) ? num2 : 0);
	}

	private void MMLHBHBCBLJ(int JFDBEBMJNEE)
	{
		if (HBBOCGBFJAB.Count <= JFDBEBMJNEE)
		{
			return;
		}
		uint num = HBBOCGBFJAB.get_Item(JFDBEBMJNEE);
		if (Singleton<DJPFBGFCPHG>.Instance.MAHOCGJIBAE < num)
		{
			GGCJNLGIJMO dataById = LKPKEOCIFAI.MPGNODMMEAI.GetDataById(num);
			if (dataById != null)
			{
				string arg = NJLJGIPKOMP.DPNHHMCGAOC(dataById.ACFFDNHHDGH);
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260019), arg));
			}
			return;
		}
		if (ALFHFLGLHHO == null)
		{
			ALFHFLGLHHO = new CIJNDIKNIDF(DFEJNGCDMDK);
		}
		OKKEOEAKHMK.TryGetValue(num, out var value);
		if (value != null)
		{
			ALFHFLGLHHO.IPPHGLHMOEI(num, value);
			for (int i = 0; i < JKPGGFKFIGD.Count; i++)
			{
				JKPGGFKFIGD.get_Item(i).NKKEJDKGIKJ(i == JFDBEBMJNEE);
			}
			KNLOEPNJDIK.SetTrigger("Switch");
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JLJCALAECFH();
		GADBGLENKDN();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		CNIINIAEBBJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Description");
		PGDGAFBNIPD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TopRightBtn");
		DFEJNGCDMDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Center");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public EMFHGJGOMLM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void JLJCALAECFH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FNPEFJKOMKG;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		Singleton<DJPFBGFCPHG>.Instance.OPLCAHFGOPJ();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}
}
