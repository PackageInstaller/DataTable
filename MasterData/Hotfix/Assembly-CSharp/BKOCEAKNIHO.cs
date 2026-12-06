using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BKOCEAKNIHO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum HJNNBCGFBMN
	{
		CommanderLevelUp = 2,
		Settlement
	}

	public class BBFMIHHBNBB
	{
		public HJNNBCGFBMN NCKJEFLCKJB;

		public bool HJMDAHEDELK;

		public bool BNMFGGKBIDC;

		public bool NMJBCPNMOOA = true;

		public Action FGFAEDLPNDI;
	}

	private class PAEBBEIGFPJ
	{
		public uint JJDBINEHHEK;

		public uint DNDLAODNKKA;

		public List<Dictionary<string, uint>> MKEOLDGOINF;

		public PAEBBEIGFPJ()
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
	private sealed class GHPLBELNDEO
	{
		public BKOCEAKNIHO _003C_003E4__this;

		public float after;

		public float before;

		internal void OEHIMHENGMG(object o)
		{
			_003C_003E4__this.BFECMAMMEGP.KJKHOEOBEPE(JLDANEKNAAH: true);
		}

		internal void IHOKGAOCOBC(object o)
		{
			_003C_003E4__this.KAMJLOEJBPM.text = after.ToString();
			_003C_003E4__this.ACGNCFKMIPG.text = (_003C_003E4__this.IHNJBKGFGPN.JJDBINEHHEK % 10).ToString();
			_003C_003E4__this.HAANNOJADMH.SetTrigger("NumUp");
			if (after > before)
			{
				_003C_003E4__this.HPFJHMHBFHJ.SetTrigger("NumUp");
			}
			_003C_003E4__this.DNDCMGGIKJM = true;
		}

		public GHPLBELNDEO()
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

	private HJNNBCGFBMN NCKJEFLCKJB;

	private object HJMDAHEDELK;

	private Action JJKNCOLEFOO;

	private string EBIDNFMMJIK = "<size=86>Lv.</size>{0}";

	private bool DNDCMGGIKJM;

	private bool NMJBCPNMOOA = true;

	private bool BNMFGGKBIDC;

	private PAEBBEIGFPJ IHNJBKGFGPN = new PAEBBEIGFPJ();

	private AJKNCHEJGEA DPEHEAMBLAL;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator EOBHELMIIEL;

	private Animator HAANNOJADMH;

	private Animator HPFJHMHBFHJ;

	private Button GDAFPBPJKPG;

	private Text HAFFPODKJFA;

	private Text NLCLIDBCLAM;

	private Text ACGNCFKMIPG;

	private Text KAMJLOEJBPM;

	private Text HEKKHOILICA;

	private RectTransform BFECMAMMEGP;

	private Text LMBHCBGDEGI;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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

	[CompilerGenerated]
	private void OMFAMKBBKHB(object BPHHALPPCME)
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		Singleton<AccountNetCmdHandler>.Instance.EIHKBNCHOHM = false;
		Singleton<AccountNetCmdHandler>.Instance.MNGCGEGLBKB();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (DNDCMGGIKJM)
		{
			ENGADFKMDHK();
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private bool KPCIBNFPOPH()
	{
		if (EOBHELMIIEL != null && !HNPDKPBBNJF.HKAJBNMPFNJ(EOBHELMIIEL))
		{
			AnimatorStateInfo currentAnimatorStateInfo = EOBHELMIIEL.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.IsName("UICharacterLevelUpPop") && currentAnimatorStateInfo.normalizedTime < 1f)
			{
				EOBHELMIIEL.Play("UICharacterLevelUpPop", 0, 1f);
				return true;
			}
		}
		return false;
	}

	public BKOCEAKNIHO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is BBFMIHHBNBB bBFMIHHBNBB)
		{
			NCKJEFLCKJB = bBFMIHHBNBB.NCKJEFLCKJB;
			NMJBCPNMOOA = bBFMIHHBNBB.NMJBCPNMOOA;
			BNMFGGKBIDC = bBFMIHHBNBB.BNMFGGKBIDC;
			JJKNCOLEFOO = bBFMIHHBNBB.FGFAEDLPNDI;
		}
	}

	private void ENGADFKMDHK()
	{
		Singleton<AccountNetCmdHandler>.Instance.MNGCGEGLBKB();
		if (!KPCIBNFPOPH())
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			Singleton<AccountNetCmdHandler>.Instance.EIHKBNCHOHM = false;
			Singleton<AccountNetCmdHandler>.Instance.EFMPDALMPCE();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		HAANNOJADMH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimText_1");
		HPFJHMHBFHJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimText_2");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HAFFPODKJFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BeforeLv_1");
		NLCLIDBCLAM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BeforeLv_2");
		ACGNCFKMIPG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv_1");
		KAMJLOEJBPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv_2");
		HEKKHOILICA = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextName");
		BFECMAMMEGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LvUp");
		LMBHCBGDEGI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardText");
	}

	private void LBCCEJJHPBL()
	{
		CLMAOMBINAA();
	}

	private PAEBBEIGFPJ CMEDKLOJHGM()
	{
		PAEBBEIGFPJ pAEBBEIGFPJ = new PAEBBEIGFPJ();
		pAEBBEIGFPJ.JJDBINEHHEK = Singleton<AccountNetCmdHandler>.Instance.GetLevel();
		if (Singleton<AccountNetCmdHandler>.Instance.MAACONMLGJM != 0)
		{
			pAEBBEIGFPJ.DNDLAODNKKA = pAEBBEIGFPJ.JJDBINEHHEK - Singleton<AccountNetCmdHandler>.Instance.MAACONMLGJM;
		}
		else
		{
			pAEBBEIGFPJ.DNDLAODNKKA = Singleton<AccountNetCmdHandler>.Instance.JCBDECGKGCP;
		}
		pAEBBEIGFPJ.MKEOLDGOINF = new List<Dictionary<string, uint>>();
		foreach (KeyValuePair<uint, uint> item2 in LKPKEOCIFAI.PCCIAPPBHLG.GetDataById(pAEBBEIGFPJ.JJDBINEHHEK).BJCLDOAMCNB)
		{
			Dictionary<string, uint> item = new Dictionary<string, uint>
			{
				{ "ItemId", item2.Key },
				{ "ItemNum", item2.Value }
			};
			pAEBBEIGFPJ.MKEOLDGOINF.Add(item);
		}
		return pAEBBEIGFPJ;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void OELJADPNNMF()
	{
		if (DPEHEAMBLAL != null)
		{
			DPEHEAMBLAL.OFCHJEBIIKP();
			DPEHEAMBLAL = null;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		OELJADPNNMF();
		JJKNCOLEFOO?.Invoke();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (NCKJEFLCKJB == HJNNBCGFBMN.CommanderLevelUp)
		{
			IHNJBKGFGPN = CMEDKLOJHGM();
		}
		else if (NCKJEFLCKJB == HJNNBCGFBMN.Settlement)
		{
			IHNJBKGFGPN = CMEDKLOJHGM();
		}
		OELJADPNNMF();
		DPEHEAMBLAL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object BPHHALPPCME) =>
		{
			MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		});
		LBCCEJJHPBL();
	}

	private void CLMAOMBINAA()
	{
		GHPLBELNDEO CS_0024_003C_003E8__locals15 = new GHPLBELNDEO();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		ACGNCFKMIPG.text = (IHNJBKGFGPN.DNDLAODNKKA % 10).ToString();
		HAFFPODKJFA.text = (IHNJBKGFGPN.DNDLAODNKKA % 10).ToString();
		CS_0024_003C_003E8__locals15.before = Mathf.Floor(IHNJBKGFGPN.DNDLAODNKKA / 10);
		CS_0024_003C_003E8__locals15.after = Mathf.Floor(IHNJBKGFGPN.JJDBINEHHEK / 10);
		KAMJLOEJBPM.text = CS_0024_003C_003E8__locals15.before.ToString();
		NLCLIDBCLAM.text = CS_0024_003C_003E8__locals15.before.ToString();
		List<MPCAEBJJGFD> list = new List<MPCAEBJJGFD>();
		int num = 0;
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		for (uint num2 = IHNJBKGFGPN.DNDLAODNKKA + 1; num2 <= IHNJBKGFGPN.JJDBINEHHEK; num2++)
		{
			foreach (KeyValuePair<uint, uint> item in LKPKEOCIFAI.PCCIAPPBHLG.GetDataById(num2).AKBNDKPFJAK)
			{
				if (dictionary.ContainsKey(item.Key))
				{
					dictionary.get_Item(item.Key) += item.Value;
				}
				else
				{
					dictionary.Add(item.Key, item.Value);
				}
			}
		}
		foreach (KeyValuePair<uint, uint> item2 in dictionary)
		{
			MPCAEBJJGFD mPCAEBJJGFD = new MPCAEBJJGFD();
			mPCAEBJJGFD.IMJMMNPMIEH = (int)item2.Key;
			mPCAEBJJGFD.INBEPFFJIJG = (int)item2.Value;
			list.Add(mPCAEBJJGFD);
			num++;
		}
		list.Sort((MPCAEBJJGFD a, MPCAEBJJGFD b) => a.IMJMMNPMIEH.CompareTo(b.IMJMMNPMIEH));
		string text = "";
		string text2 = "";
		foreach (MPCAEBJJGFD item3 in list)
		{
			if (item3.IMJMMNPMIEH == 6)
			{
				text2 = HOMJKCMHFCE.OEFJKLGKDEC(80326, item3.INBEPFFJIJG);
			}
			else if (item3.IMJMMNPMIEH == 101)
			{
				text = HOMJKCMHFCE.OEFJKLGKDEC(80349, item3.INBEPFFJIJG);
			}
		}
		HEKKHOILICA.text = text;
		LMBHCBGDEGI.transform.parent.KJKHOEOBEPE(text2 != "");
		LMBHCBGDEGI.text = text2;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.6f, (object o) =>
		{
			CS_0024_003C_003E8__locals15._003C_003E4__this.KAMJLOEJBPM.text = CS_0024_003C_003E8__locals15.after.ToString();
			CS_0024_003C_003E8__locals15._003C_003E4__this.ACGNCFKMIPG.text = (CS_0024_003C_003E8__locals15._003C_003E4__this.IHNJBKGFGPN.JJDBINEHHEK % 10).ToString();
			CS_0024_003C_003E8__locals15._003C_003E4__this.HAANNOJADMH.SetTrigger("NumUp");
			if (CS_0024_003C_003E8__locals15.after > CS_0024_003C_003E8__locals15.before)
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.HPFJHMHBFHJ.SetTrigger("NumUp");
			}
			CS_0024_003C_003E8__locals15._003C_003E4__this.DNDCMGGIKJM = true;
		});
		if (IHNJBKGFGPN.JJDBINEHHEK == IHNJBKGFGPN.DNDLAODNKKA)
		{
			DNDCMGGIKJM = true;
			return;
		}
		DNDCMGGIKJM = false;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
		{
			CS_0024_003C_003E8__locals15._003C_003E4__this.BFECMAMMEGP.KJKHOEOBEPE(JLDANEKNAAH: true);
		});
	}
}
