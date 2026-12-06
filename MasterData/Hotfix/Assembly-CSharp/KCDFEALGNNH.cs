using System.Collections.Generic;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KCDFEALGNNH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<uint> AJKECFFEPNI = new List<uint>();

	private Dictionary<uint, Dictionary<IDAHHPMGNIM, float>> MPCONIABOMB = new Dictionary<uint, Dictionary<IDAHHPMGNIM, float>>();

	private IBHCEENELCL GCFFILJOPEJ;

	private IBHCEENELCL FFDMCNPDEMH;

	private IBHCEENELCL ECBKFEIMLHG;

	private IBHCEENELCL NKAENOKDCMB;

	private Dictionary<IDAHHPMGNIM, IBHCEENELCL> DBGIJJPJKAH = new Dictionary<IDAHHPMGNIM, IBHCEENELCL>();

	private uint NELDAHGJGIF;

	private uint PCFFBLOCPND;

	private uint LDMGCNCCBDF;

	private IDAHHPMGNIM OBBMNFOHNAO;

	private bool AHIMPDNAHMD;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Text HNJKNIDOJKG;

	private Text MDBNFAOKBDB;

	private RectTransform DDAMOEMFCAE;

	private RectTransform LJFPCJMLFGJ;

	private RectTransform MIFBKDLCEEH;

	private RectTransform POCENKKDAOF;

	private RectTransform ABDALNLHEPI;

	private RectTransform GDPAECIKFNC;

	private RectTransform ECJJMIACKLD;

	private Animator IIELBLPBLKC;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void MPCNKJNKGOL()
	{
		NELDAHGJGIF = 0u;
		PCFFBLOCPND = 0u;
		LDMGCNCCBDF = 0u;
		AJKECFFEPNI.Clear();
		MPCONIABOMB.Clear();
		foreach (KeyValuePair<uint, Dictionary<IDAHHPMGNIM, float>> item in DLPLGNHPJKE.EGCLFLMDNHH())
		{
			Dictionary<IDAHHPMGNIM, float> dictionary = new Dictionary<IDAHHPMGNIM, float>();
			foreach (KeyValuePair<IDAHHPMGNIM, float> item2 in item.Value)
			{
				dictionary.Add(item2.Key, item2.Value);
			}
			AJKECFFEPNI.Add(item.Key);
			MPCONIABOMB.Add(item.Key, dictionary);
		}
	}

	private void GJIICCFIFCD(IDAHHPMGNIM HDLBLNMJEIF)
	{
		if (!DBGIJJPJKAH.TryGetValue(HDLBLNMJEIF, out var value))
		{
			return;
		}
		if (OBBMNFOHNAO == HDLBLNMJEIF)
		{
			AHIMPDNAHMD = true;
			value.JIJMCNJCLGC();
		}
		else
		{
			AHIMPDNAHMD = false;
			if (DBGIJJPJKAH.TryGetValue(OBBMNFOHNAO, out var value2))
			{
				value2.LIFGEAPPCNK(NGADOECMJMP: false);
				value2.KHBLACCDBMC();
			}
			value.LIFGEAPPCNK(NGADOECMJMP: true);
			value.JIJMCNJCLGC();
			OBBMNFOHNAO = HDLBLNMJEIF;
		}
		if (AHIMPDNAHMD)
		{
			AJKECFFEPNI.Reverse();
		}
		else
		{
			AJKECFFEPNI.Sort(IKAPBGIJFDA);
		}
		CMKMNMPAKDE.FHFAPLPACHG(0);
		CMKMNMPAKDE.FHFAPLPACHG(AJKECFFEPNI.Count);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		HNJKNIDOJKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AttackNum");
		MDBNFAOKBDB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DamageNum");
		DDAMOEMFCAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnChr");
		LJFPCJMLFGJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnAttack");
		MIFBKDLCEEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnDamageTaken");
		POCENKKDAOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnHp");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		GDPAECIKFNC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrInfo");
		ECJJMIACKLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Title");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	private void HJOMJBKODMC()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ACMGMJDGJHH;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = ACMGMJDGJHH;
		Button button = DDAMOEMFCAE.GetComponent<UIContainer>().BAELAHFIHKD();
		Button button2 = LJFPCJMLFGJ.GetComponent<UIContainer>().BAELAHFIHKD();
		Button button3 = MIFBKDLCEEH.GetComponent<UIContainer>().BAELAHFIHKD();
		Button button4 = POCENKKDAOF.GetComponent<UIContainer>().BAELAHFIHKD();
		GCFFILJOPEJ = new IBHCEENELCL(button.transform, IDAHHPMGNIM.Gun);
		GCFFILJOPEJ.LNOLELKHBPE(GJIICCFIFCD);
		FFDMCNPDEMH = new IBHCEENELCL(button2.transform, IDAHHPMGNIM.Damage);
		FFDMCNPDEMH.LNOLELKHBPE(GJIICCFIFCD);
		ECBKFEIMLHG = new IBHCEENELCL(button3.transform, IDAHHPMGNIM.TakeDamage);
		ECBKFEIMLHG.LNOLELKHBPE(GJIICCFIFCD);
		NKAENOKDCMB = new IBHCEENELCL(button4.transform, IDAHHPMGNIM.Heal);
		NKAENOKDCMB.LNOLELKHBPE(GJIICCFIFCD);
		DBGIJJPJKAH.set_Item(IDAHHPMGNIM.Gun, GCFFILJOPEJ);
		DBGIJJPJKAH.set_Item(IDAHHPMGNIM.Damage, FFDMCNPDEMH);
		DBGIJJPJKAH.set_Item(IDAHHPMGNIM.TakeDamage, ECBKFEIMLHG);
		DBGIJJPJKAH.set_Item(IDAHHPMGNIM.Heal, NKAENOKDCMB);
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private int IKAPBGIJFDA(uint ACCGGGPIHAM, uint FMDHHEJLPML)
	{
		int num = -1;
		Dictionary<IDAHHPMGNIM, float> dictionary = MPCONIABOMB.get_Item(ACCGGGPIHAM);
		Dictionary<IDAHHPMGNIM, float> dictionary2 = MPCONIABOMB.get_Item(FMDHHEJLPML);
		switch (OBBMNFOHNAO)
		{
		case IDAHHPMGNIM.Gun:
			if (ACCGGGPIHAM <= FMDHHEJLPML)
			{
				return -1;
			}
			return 1;
		case IDAHHPMGNIM.Damage:
			if (dictionary.get_Item(IDAHHPMGNIM.Damage) >= dictionary2.get_Item(IDAHHPMGNIM.Damage))
			{
				return ((!AHIMPDNAHMD) ? 1 : (-1)) * num;
			}
			return (AHIMPDNAHMD ? 1 : (-1)) * num;
		case IDAHHPMGNIM.TakeDamage:
			if (dictionary.get_Item(IDAHHPMGNIM.TakeDamage) >= dictionary2.get_Item(IDAHHPMGNIM.TakeDamage))
			{
				return ((!AHIMPDNAHMD) ? 1 : (-1)) * num;
			}
			return (AHIMPDNAHMD ? 1 : (-1)) * num;
		case IDAHHPMGNIM.Heal:
			if (dictionary.get_Item(IDAHHPMGNIM.Heal) >= dictionary2.get_Item(IDAHHPMGNIM.Heal))
			{
				return ((!AHIMPDNAHMD) ? 1 : (-1)) * num;
			}
			return (AHIMPDNAHMD ? 1 : (-1)) * num;
		default:
			return ((!AHIMPDNAHMD) ? 1 : (-1)) * num;
		}
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < AJKECFFEPNI.Count && OIAPNLFMIFI.DMLAAAJAFLL is GPGKJNNKCDN gPGKJNNKCDN)
		{
			uint num = AJKECFFEPNI.get_Item(JFDBEBMJNEE);
			gPGKJNNKCDN.PKBKGFGNFBL(num, MPCONIABOMB.get_Item(num));
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MPCNKJNKGOL();
		HJOMJBKODMC();
		BLNADMDHGNK();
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

	private void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DMLAAAJAFLL = new GPGKJNNKCDN(OIAPNLFMIFI.HEBBAPGFALO);
	}

	public KCDFEALGNNH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void BLNADMDHGNK()
	{
		HNJKNIDOJKG.text = DLPLGNHPJKE.INILLKBDFCP(IDAHHPMGNIM.Damage).ToString();
		MDBNFAOKBDB.text = DLPLGNHPJKE.INILLKBDFCP(IDAHHPMGNIM.TakeDamage).ToString();
		GJIICCFIFCD(IDAHHPMGNIM.Damage);
	}

	private void ACMGMJDGJHH(GameObject PJIBLJBPEAO)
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
