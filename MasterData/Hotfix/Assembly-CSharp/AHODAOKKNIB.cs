using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AHODAOKKNIB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class NCIBMMJHJIP
	{
		public AHODAOKKNIB _003C_003E4__this;

		public int index;

		internal void PPKOOPKCBPO(int code)
		{
			_003C_003E4__this.BPNJKLDIACD(index + 1);
		}

		public NCIBMMJHJIP()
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

	private List<uint> BGPMHAKMOPN = new List<uint>();

	private List<PMHGNLHKNKN> NJCPAAGCFIA = new List<PMHGNLHKNKN>();

	private Button OMBLGEKENFA;

	private Text DCLHIBHKHKB;

	private ScrollListChild OMMDMJDGJJE;

	private Animator EOBHELMIIEL;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		NJCPAAGCFIA.Clear();
		OMMDMJDGJJE.PNIJEOPHBEE();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		BLNADMDHGNK();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		component.DEEGNNPPAOH<Button>("mBtn_Back", out OMBLGEKENFA);
		component.DEEGNNPPAOH<Text>("mText_Name", out DCLHIBHKHKB);
		component.DEEGNNPPAOH<ScrollListChild>("mScrollList", out OMMDMJDGJJE);
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		CABFAEFNFJI(MLLNNPOCEDM.transform);
	}

	private void CFHIPHDPNFF(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ == 0)
		{
			PDOCNHDPILG.LMNJKPJOPIG(381163);
			return;
		}
		JILGJAOINLB jILGJAOINLB = IHNMOEOLPGL.NBALAEIFIEO(IHCHOJFOAAJ);
		if (jILGJAOINLB != null)
		{
			jILGJAOINLB.DOHDOPNKGLC();
			IHNMOEOLPGL.HECCFFFHAPH(IHCHOJFOAAJ);
			uint num = jILGJAOINLB.NLCEOGLCJCH;
			if (num == 1)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueMainPanel);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueV2MainPanel);
			}
		}
	}

	private void BLNADMDHGNK()
	{
		foreach (PMHGNLHKNKN nJCPAAGCFIum in NJCPAAGCFIA)
		{
			nJCPAAGCFIum.OOBMAFNFHCM();
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = PMFPKGHKKNI;
		OMMDMJDGJJE.PNIJEOPHBEE();
		DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		LKPKEOCIFAI.FOCPJFFIMGC.ForcePreLoadAll();
		List<OLLKCJPJHII> list = LKPKEOCIFAI.FOCPJFFIMGC.GetList();
		if (list.Count > 0)
		{
			list.Sort((OLLKCJPJHII a, OLLKCJPJHII b) => a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ));
		}
		int num = Mathf.Max(list.Count + 1, 4);
		int num2 = 0;
		for (int num3 = 0; num3 < num + 1; num3++)
		{
			if (num3 >= list.Count)
			{
				PMHGNLHKNKN pMHGNLHKNKN = new PMHGNLHKNKN(OMMDMJDGJJE.JBJILGPFMHJ(), CFHIPHDPNFF);
				pMHGNLHKNKN.NBOILJEKBNC();
				NJCPAAGCFIA.Add(pMHGNLHKNKN);
			}
			else
			{
				OLLKCJPJHII oLLKCJPJHII = list.get_Item(num3);
				if (!IHNMOEOLPGL.NBALAEIFIEO(oLLKCJPJHII.JCBIJCJMMHJ).CPFDFBDLDFF())
				{
					continue;
				}
				BGPMHAKMOPN.Add(oLLKCJPJHII.JCBIJCJMMHJ);
				PMHGNLHKNKN pMHGNLHKNKN2 = new PMHGNLHKNKN(OMMDMJDGJJE.JBJILGPFMHJ(), CFHIPHDPNFF);
				pMHGNLHKNKN2.FEFCMDCNIAL(num2, oLLKCJPJHII.JCBIJCJMMHJ, oLLKCJPJHII.FGEANDDHBBM.EFBNCCHMFCE, oLLKCJPJHII.BFMLOLHOLPC.EFBNCCHMFCE, oLLKCJPJHII.OFCGONAHHGK, oLLKCJPJHII.DEMILDDLMBN);
				NJCPAAGCFIA.Add(pMHGNLHKNKN2);
			}
			num2++;
		}
		BLNADMDHGNK();
		BPNJKLDIACD(0);
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		BLNADMDHGNK();
	}

	public AHODAOKKNIB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
	}

	private void BPNJKLDIACD(int JFDBEBMJNEE)
	{
		NCIBMMJHJIP CS_0024_003C_003E8__locals6 = new NCIBMMJHJIP();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.index = JFDBEBMJNEE;
		if (CS_0024_003C_003E8__locals6.index >= BGPMHAKMOPN.Count)
		{
			BLNADMDHGNK();
			return;
		}
		IHNMOEOLPGL.FGKLIMNOBDB(BGPMHAKMOPN.get_Item(CS_0024_003C_003E8__locals6.index), (int code) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.BPNJKLDIACD(CS_0024_003C_003E8__locals6.index + 1);
		});
	}
}
