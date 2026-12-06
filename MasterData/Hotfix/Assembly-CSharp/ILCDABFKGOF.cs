using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ILCDABFKGOF : EFCONHDMOAA, CMENKALMHHI
{
	private LuaBindingNew PJNLPDCBCCM;

	private LuaBindingNew NGDAGICAGDD;

	private LuaBindingNew NMECNELOCJJ;

	private LuaBindingNew HLHCPDMNLPP;

	private LuaBindingNew DEIGNPNJIIL;

	[CompilerGenerated]
	private int EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private float AFLKGPCMMBH__BackingField;

	[CompilerGenerated]
	private MHJEANKGOCI FJHHADOLMPE__BackingField;

	private IDNKDAHDCBA LHDBHFGNLEJ;

	private object[] PCCOADKMDPB;

	public int BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EEHILFMHHOH__BackingField = value;
		}
	}

	public float FHGFCABIMMN
	{
		[CompilerGenerated]
		get
		{
			return AFLKGPCMMBH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AFLKGPCMMBH__BackingField = value;
		}
	}

	public MHJEANKGOCI IOAPDOPANGH
	{
		[CompilerGenerated]
		get
		{
			return FJHHADOLMPE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FJHHADOLMPE__BackingField = value;
		}
	}

	public void CLMHKIKNFKA()
	{
	}

	public void CILKICDHFOM(IKPMJFDLGPG DMLAAAJAFLL)
	{
		PJNLPDCBCCM.GMBACJEEACH<Text>("mText_Tittle").text = HOMJKCMHFCE.OEFJKLGKDEC(903407);
		PJNLPDCBCCM.GMBACJEEACH<Text>("mText_Name").text = DMLAAAJAFLL.LOFOELMBDBM;
	}

	private void HEIOIBOCHLK()
	{
		switch (LHDBHFGNLEJ)
		{
		case IDNKDAHDCBA.GlobalEvent:
			PJNLPDCBCCM.GMBACJEEACH<Animator>("mAni_EventOpen").SetTrigger("FadeInOut");
			break;
		case IDNKDAHDCBA.UnlockAll:
			PCBLIIIGKCB(0);
			break;
		case IDNKDAHDCBA.EnterNewRoom:
			PCBLIIIGKCB(1);
			break;
		case IDNKDAHDCBA.QuestCompleted:
			DEIGNPNJIIL.GMBACJEEACH<Animator>("mAni_Root").SetTrigger("FadeInOut");
			break;
		}
	}

	public void ENGADFKMDHK()
	{
	}

	public ILCDABFKGOF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE2*/;
	}

	public void GDKHFKIKKPD(string DMLAAAJAFLL)
	{
		switch (LHDBHFGNLEJ)
		{
		case IDNKDAHDCBA.OpenBoxAddGlobalVigi:
			NGDAGICAGDD.GMBACJEEACH<Text>("mText_Title").text = DMLAAAJAFLL;
			break;
		case IDNKDAHDCBA.DarkCarNearEndPoint:
			NGDAGICAGDD.GMBACJEEACH<Text>("mText_Title").text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(int.Parse(DMLAAAJAFLL)), PCCOADKMDPB[2]);
			break;
		default:
			NGDAGICAGDD.GMBACJEEACH<Text>("mText_Title").text = HOMJKCMHFCE.OEFJKLGKDEC(int.Parse(DMLAAAJAFLL));
			break;
		}
	}

	public void BNMIMODLHDJ()
	{
	}

	public void CLJIFOEICJB(int KFHKDLHKMLC)
	{
		HLHCPDMNLPP.GMBACJEEACH<Text>("mText_Title").text = HOMJKCMHFCE.OEFJKLGKDEC(KFHKDLHKMLC);
	}

	protected override void BNFHAFJAGEO()
	{
		LuaBindingNew component = MFAEDABLJDB.GetComponent<LuaBindingNew>();
		NGDAGICAGDD = component.GMBACJEEACH<LuaBindingNew>("mBind_ExploreFind");
		PJNLPDCBCCM = component.GMBACJEEACH<LuaBindingNew>("mBind_Event");
		NMECNELOCJJ = component.GMBACJEEACH<LuaBindingNew>("mBind_ExploreCompletion");
		HLHCPDMNLPP = component.GMBACJEEACH<LuaBindingNew>("mBind_Display");
		DEIGNPNJIIL = component.GMBACJEEACH<LuaBindingNew>("mBind_TaskTips");
	}

	public override void NLIODEOLIOF(JGPBBPNAOMA FCMKJABEDAA)
	{
		if (FCMKJABEDAA is CHJKJFJFAFM cHJKJFJFAFM)
		{
			PCCOADKMDPB = cHJKJFJFAFM.DMLAAAJAFLL as object[];
			LHDBHFGNLEJ = (IDNKDAHDCBA)PCCOADKMDPB[0];
			BJHIGAPDGBP = cHJKJFJFAFM.BJHIGAPDGBP;
			for (int i = 0; i < PCCOADKMDPB.Length; i++)
			{
			}
		}
	}

	public void EPNFGGEDEPN(int DMLAAAJAFLL)
	{
		NMECNELOCJJ.GMBACJEEACH<Text>("mText_Title").text = HOMJKCMHFCE.OEFJKLGKDEC(DMLAAAJAFLL);
		switch (LHDBHFGNLEJ)
		{
		case IDNKDAHDCBA.UnlockAll:
			NMECNELOCJJ.GMBACJEEACH<Image>("mImg_Title").sprite = APCFNMEIDEM.CPEDCPAKLFB("Icon_DarkzoneTip_Exply");
			break;
		case IDNKDAHDCBA.EnterNewRoom:
			NMECNELOCJJ.GMBACJEEACH<Image>("mImg_Title").sprite = APCFNMEIDEM.CPEDCPAKLFB("Icon_DarkzoneTip_Home");
			break;
		}
	}

	private void PCBLIIIGKCB(int IMBDBDFDNLH)
	{
		Animator animator = NMECNELOCJJ.GMBACJEEACH<Animator>("mAni_Root");
		animator.SetInteger("Switch", IMBDBDFDNLH);
		animator.SetTrigger("FadeInOut");
	}

	private void BEHHDOCHMNP(uint BJFOAAEPIGF)
	{
		APCNMHNNPCK dataById = LKPKEOCIFAI.CEDDDADLFOO.GetDataById(BJFOAAEPIGF);
		if (dataById == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("找不到quest配置：{0}", BJFOAAEPIGF);
			return;
		}
		string text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240509), dataById.LPGGDAGEACI.EFBNCCHMFCE);
		DEIGNPNJIIL.GMBACJEEACH<Text>("mText_Title").text = text;
	}

	public void PADJHECFOCO()
	{
		bool flag = LHDBHFGNLEJ == IDNKDAHDCBA.UnlockAll || LHDBHFGNLEJ == IDNKDAHDCBA.EnterNewRoom;
		bool flag2 = LHDBHFGNLEJ == IDNKDAHDCBA.UnlockNew || LHDBHFGNLEJ == IDNKDAHDCBA.GlobalVigilantLevelChange || LHDBHFGNLEJ == IDNKDAHDCBA.AirLevelReduce || LHDBHFGNLEJ == IDNKDAHDCBA.OpenBoxAddGlobalVigi || LHDBHFGNLEJ == IDNKDAHDCBA.FarFromDzCar || LHDBHFGNLEJ == IDNKDAHDCBA.BattleAgainSuccess || LHDBHFGNLEJ == IDNKDAHDCBA.DarkCarEscortEnd || LHDBHFGNLEJ == IDNKDAHDCBA.Common || LHDBHFGNLEJ == IDNKDAHDCBA.DarkCarReachSavePoint || LHDBHFGNLEJ == IDNKDAHDCBA.DarkCarNearEndPoint;
		bool flag3 = LHDBHFGNLEJ == IDNKDAHDCBA.LongDisplay;
		bool flag4 = LHDBHFGNLEJ == IDNKDAHDCBA.TeleportOrRevivePointActive;
		bool flag5 = LHDBHFGNLEJ == IDNKDAHDCBA.QuestCompleted;
		AGAKLCLLJEN.FPNPPHIPMGF(PJNLPDCBCCM.gameObject, LHDBHFGNLEJ == IDNKDAHDCBA.GlobalEvent);
		AGAKLCLLJEN.FPNPPHIPMGF(NMECNELOCJJ.gameObject, flag);
		AGAKLCLLJEN.FPNPPHIPMGF(NGDAGICAGDD.gameObject, flag2);
		AGAKLCLLJEN.FPNPPHIPMGF(HLHCPDMNLPP.gameObject, flag3 | flag4);
		AGAKLCLLJEN.FPNPPHIPMGF(DEIGNPNJIIL.gameObject, flag5);
		if (LHDBHFGNLEJ == IDNKDAHDCBA.GlobalEvent)
		{
			FHGFCABIMMN = 2.64f;
			IKPMJFDLGPG dMLAAAJAFLL = PCCOADKMDPB[1] as IKPMJFDLGPG;
			CILKICDHFOM(dMLAAAJAFLL);
			PJNLPDCBCCM.GMBACJEEACH<Animator>("mAni_EventOpen").keepAnimatorControllerStateOnDisable = true;
		}
		else if (flag2)
		{
			FHGFCABIMMN = 2f;
			GDKHFKIKKPD(PCCOADKMDPB[1].ToString());
		}
		else if (flag)
		{
			FHGFCABIMMN = 2.47f;
			EPNFGGEDEPN(int.Parse(PCCOADKMDPB[1].ToString()));
		}
		else if (flag3)
		{
			FHGFCABIMMN = float.MaxValue;
			CLJIFOEICJB(int.Parse(PCCOADKMDPB[1].ToString()));
		}
		else if (flag4)
		{
			FHGFCABIMMN = 2f;
			CLJIFOEICJB(int.Parse(PCCOADKMDPB[1].ToString()));
		}
		else if (flag5)
		{
			FHGFCABIMMN = 2.5f;
			BEHHDOCHMNP((uint)PCCOADKMDPB[1]);
		}
		HEIOIBOCHLK();
	}

	public override float EKPALGJNNIE()
	{
		return 3f;
	}

	public override float JFDGPGHLCKL()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0007: Stack underflow*/% /*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: Unknown opcode: 0xF7*/;
		}
		if (/*Error near IL_001f: Stack underflow*/ > /*Error near IL_001f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 1;
		/*Error near IL_0020: Not a type handle*/;
	}
}
