using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BOKEFNEENHH : IMessage<BOKEFNEENHH>, IMessage, IEquatable<BOKEFNEENHH>, IDeepCloneable<BOKEFNEENHH>, IBufferMessage
{
	public enum LKICNBOMLCP
	{
		None,
		NrtPvpBrief,
		RankBrief,
		SocialBrief,
		PvpBrief,
		ThemeBrief,
		BattlepassBrief,
		HighPvpBrief,
		AsyncPvpBrief,
		BattlepassTimeLimtBrief
	}

	private static readonly MessageParser<BOKEFNEENHH> MMNJJHHIGGP = new MessageParser<BOKEFNEENHH>(() => new BOKEFNEENHH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JLBEINLJPOI = 1;

	public const int GEFMNOMOKJB = 2;

	public const int KAOHGDFHCJE = 3;

	public const int MGPOFDMBOKB = 4;

	public const int GLCLELIMIMI = 5;

	public const int NCJGJCLKPOI = 6;

	public const int PCAOBBHHGLI = 7;

	public const int DGMAOJIDEPI = 8;

	public const int IIMDNOCBPOG = 9;

	private object POEGDCFJMKK;

	private LKICNBOMLCP OILJPGGBLPL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BOKEFNEENHH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(33);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GKPKLDMGNMN GAELCJAFNJJ
	{
		get
		{
			if (OILJPGGBLPL != LKICNBOMLCP.NrtPvpBrief)
			{
				return null;
			}
			return (GKPKLDMGNMN)POEGDCFJMKK;
		}
		set
		{
			POEGDCFJMKK = value;
			OILJPGGBLPL = ((value != null) ? LKICNBOMLCP.NrtPvpBrief : LKICNBOMLCP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HGCAHOADLPI CCJGNHAHEJF
	{
		get
		{
			if (OILJPGGBLPL != LKICNBOMLCP.RankBrief)
			{
				return null;
			}
			return (HGCAHOADLPI)POEGDCFJMKK;
		}
		set
		{
			POEGDCFJMKK = value;
			OILJPGGBLPL = ((value != null) ? LKICNBOMLCP.RankBrief : LKICNBOMLCP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKOCCKAIFLO MFNIJKLGHCN
	{
		get
		{
			if (OILJPGGBLPL != LKICNBOMLCP.SocialBrief)
			{
				return null;
			}
			return (HKOCCKAIFLO)POEGDCFJMKK;
		}
		set
		{
			POEGDCFJMKK = value;
			OILJPGGBLPL = ((value != null) ? LKICNBOMLCP.SocialBrief : LKICNBOMLCP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BACGPHLLBGD GPJLMINIGAB
	{
		get
		{
			if (OILJPGGBLPL != LKICNBOMLCP.PvpBrief)
			{
				return null;
			}
			return (BACGPHLLBGD)POEGDCFJMKK;
		}
		set
		{
			POEGDCFJMKK = value;
			OILJPGGBLPL = ((value != null) ? LKICNBOMLCP.PvpBrief : LKICNBOMLCP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BBJBKGDNJNM DEMHEPFPLED
	{
		get
		{
			if (OILJPGGBLPL != LKICNBOMLCP.ThemeBrief)
			{
				return null;
			}
			return (BBJBKGDNJNM)POEGDCFJMKK;
		}
		set
		{
			POEGDCFJMKK = value;
			OILJPGGBLPL = ((value != null) ? LKICNBOMLCP.ThemeBrief : LKICNBOMLCP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GOBDOMJGIEA JKHLLLIMJDM
	{
		get
		{
			if (OILJPGGBLPL != LKICNBOMLCP.BattlepassBrief)
			{
				return null;
			}
			return (GOBDOMJGIEA)POEGDCFJMKK;
		}
		set
		{
			POEGDCFJMKK = value;
			OILJPGGBLPL = ((value != null) ? LKICNBOMLCP.BattlepassBrief : LKICNBOMLCP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFBHMPCMKMP BNBMICPIONC
	{
		get
		{
			if (OILJPGGBLPL != LKICNBOMLCP.HighPvpBrief)
			{
				return null;
			}
			return (AFBHMPCMKMP)POEGDCFJMKK;
		}
		set
		{
			POEGDCFJMKK = value;
			OILJPGGBLPL = ((value != null) ? LKICNBOMLCP.HighPvpBrief : LKICNBOMLCP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFHKEDJDEBB MNDEKBDPGAI
	{
		get
		{
			if (OILJPGGBLPL != LKICNBOMLCP.AsyncPvpBrief)
			{
				return null;
			}
			return (IFHKEDJDEBB)POEGDCFJMKK;
		}
		set
		{
			POEGDCFJMKK = value;
			OILJPGGBLPL = ((value != null) ? LKICNBOMLCP.AsyncPvpBrief : LKICNBOMLCP.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MDODHMOBPOE JIHCNIJLAAK
	{
		get
		{
			if (OILJPGGBLPL != LKICNBOMLCP.BattlepassTimeLimtBrief)
			{
				return null;
			}
			return (MDODHMOBPOE)POEGDCFJMKK;
		}
		set
		{
			POEGDCFJMKK = value;
			OILJPGGBLPL = ((value != null) ? LKICNBOMLCP.BattlepassTimeLimtBrief : LKICNBOMLCP.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LKICNBOMLCP JLFIMOANPAE => OILJPGGBLPL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OILJPGGBLPL == LKICNBOMLCP.NrtPvpBrief)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GAELCJAFNJJ);
		}
		if (OILJPGGBLPL == LKICNBOMLCP.RankBrief)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CCJGNHAHEJF);
		}
		if (OILJPGGBLPL == LKICNBOMLCP.SocialBrief)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MFNIJKLGHCN);
		}
		if (OILJPGGBLPL == LKICNBOMLCP.PvpBrief)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GPJLMINIGAB);
		}
		if (OILJPGGBLPL == LKICNBOMLCP.ThemeBrief)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DEMHEPFPLED);
		}
		if (OILJPGGBLPL == LKICNBOMLCP.BattlepassBrief)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JKHLLLIMJDM);
		}
		if (OILJPGGBLPL == LKICNBOMLCP.HighPvpBrief)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BNBMICPIONC);
		}
		if (OILJPGGBLPL == LKICNBOMLCP.AsyncPvpBrief)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MNDEKBDPGAI);
		}
		if (OILJPGGBLPL == LKICNBOMLCP.BattlepassTimeLimtBrief)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JIHCNIJLAAK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BOKEFNEENHH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BOKEFNEENHH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.JLFIMOANPAE)
		{
		case LKICNBOMLCP.NrtPvpBrief:
			if (GAELCJAFNJJ == null)
			{
				GAELCJAFNJJ = new GKPKLDMGNMN();
			}
			GAELCJAFNJJ.MergeFrom(FAGMGGJEEDO.GAELCJAFNJJ);
			break;
		case LKICNBOMLCP.RankBrief:
			if (CCJGNHAHEJF == null)
			{
				CCJGNHAHEJF = new HGCAHOADLPI();
			}
			CCJGNHAHEJF.MergeFrom(FAGMGGJEEDO.CCJGNHAHEJF);
			break;
		case LKICNBOMLCP.SocialBrief:
			if (MFNIJKLGHCN == null)
			{
				MFNIJKLGHCN = new HKOCCKAIFLO();
			}
			MFNIJKLGHCN.MergeFrom(FAGMGGJEEDO.MFNIJKLGHCN);
			break;
		case LKICNBOMLCP.PvpBrief:
			if (GPJLMINIGAB == null)
			{
				GPJLMINIGAB = new BACGPHLLBGD();
			}
			GPJLMINIGAB.MergeFrom(FAGMGGJEEDO.GPJLMINIGAB);
			break;
		case LKICNBOMLCP.ThemeBrief:
			if (DEMHEPFPLED == null)
			{
				DEMHEPFPLED = new BBJBKGDNJNM();
			}
			DEMHEPFPLED.MergeFrom(FAGMGGJEEDO.DEMHEPFPLED);
			break;
		case LKICNBOMLCP.BattlepassBrief:
			if (JKHLLLIMJDM == null)
			{
				JKHLLLIMJDM = new GOBDOMJGIEA();
			}
			JKHLLLIMJDM.MergeFrom(FAGMGGJEEDO.JKHLLLIMJDM);
			break;
		case LKICNBOMLCP.HighPvpBrief:
			if (BNBMICPIONC == null)
			{
				BNBMICPIONC = new AFBHMPCMKMP();
			}
			BNBMICPIONC.MergeFrom(FAGMGGJEEDO.BNBMICPIONC);
			break;
		case LKICNBOMLCP.AsyncPvpBrief:
			if (MNDEKBDPGAI == null)
			{
				MNDEKBDPGAI = new IFHKEDJDEBB();
			}
			MNDEKBDPGAI.MergeFrom(FAGMGGJEEDO.MNDEKBDPGAI);
			break;
		case LKICNBOMLCP.BattlepassTimeLimtBrief:
			if (JIHCNIJLAAK == null)
			{
				JIHCNIJLAAK = new MDODHMOBPOE();
			}
			JIHCNIJLAAK.MergeFrom(FAGMGGJEEDO.JIHCNIJLAAK);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BOKEFNEENHH(BOKEFNEENHH FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.JLFIMOANPAE)
		{
		case LKICNBOMLCP.NrtPvpBrief:
			GAELCJAFNJJ = FAGMGGJEEDO.GAELCJAFNJJ.Clone();
			break;
		case LKICNBOMLCP.RankBrief:
			CCJGNHAHEJF = FAGMGGJEEDO.CCJGNHAHEJF.Clone();
			break;
		case LKICNBOMLCP.SocialBrief:
			MFNIJKLGHCN = FAGMGGJEEDO.MFNIJKLGHCN.Clone();
			break;
		case LKICNBOMLCP.PvpBrief:
			GPJLMINIGAB = FAGMGGJEEDO.GPJLMINIGAB.Clone();
			break;
		case LKICNBOMLCP.ThemeBrief:
			DEMHEPFPLED = FAGMGGJEEDO.DEMHEPFPLED.Clone();
			break;
		case LKICNBOMLCP.BattlepassBrief:
			JKHLLLIMJDM = FAGMGGJEEDO.JKHLLLIMJDM.Clone();
			break;
		case LKICNBOMLCP.HighPvpBrief:
			BNBMICPIONC = FAGMGGJEEDO.BNBMICPIONC.Clone();
			break;
		case LKICNBOMLCP.AsyncPvpBrief:
			MNDEKBDPGAI = FAGMGGJEEDO.MNDEKBDPGAI.Clone();
			break;
		case LKICNBOMLCP.BattlepassTimeLimtBrief:
			JIHCNIJLAAK = FAGMGGJEEDO.JIHCNIJLAAK.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 10u:
			{
				GKPKLDMGNMN gKPKLDMGNMN = new GKPKLDMGNMN();
				if (OILJPGGBLPL == LKICNBOMLCP.NrtPvpBrief)
				{
					gKPKLDMGNMN.MergeFrom(GAELCJAFNJJ);
				}
				NJLELAOLJLP.ReadMessage(gKPKLDMGNMN);
				GAELCJAFNJJ = gKPKLDMGNMN;
				break;
			}
			case 18u:
			{
				HGCAHOADLPI hGCAHOADLPI = new HGCAHOADLPI();
				if (OILJPGGBLPL == LKICNBOMLCP.RankBrief)
				{
					hGCAHOADLPI.MergeFrom(CCJGNHAHEJF);
				}
				NJLELAOLJLP.ReadMessage(hGCAHOADLPI);
				CCJGNHAHEJF = hGCAHOADLPI;
				break;
			}
			case 26u:
			{
				HKOCCKAIFLO hKOCCKAIFLO = new HKOCCKAIFLO();
				if (OILJPGGBLPL == LKICNBOMLCP.SocialBrief)
				{
					hKOCCKAIFLO.MergeFrom(MFNIJKLGHCN);
				}
				NJLELAOLJLP.ReadMessage(hKOCCKAIFLO);
				MFNIJKLGHCN = hKOCCKAIFLO;
				break;
			}
			case 34u:
			{
				BACGPHLLBGD bACGPHLLBGD = new BACGPHLLBGD();
				if (OILJPGGBLPL == LKICNBOMLCP.PvpBrief)
				{
					bACGPHLLBGD.MergeFrom(GPJLMINIGAB);
				}
				NJLELAOLJLP.ReadMessage(bACGPHLLBGD);
				GPJLMINIGAB = bACGPHLLBGD;
				break;
			}
			case 42u:
			{
				BBJBKGDNJNM bBJBKGDNJNM = new BBJBKGDNJNM();
				if (OILJPGGBLPL == LKICNBOMLCP.ThemeBrief)
				{
					bBJBKGDNJNM.MergeFrom(DEMHEPFPLED);
				}
				NJLELAOLJLP.ReadMessage(bBJBKGDNJNM);
				DEMHEPFPLED = bBJBKGDNJNM;
				break;
			}
			case 50u:
			{
				GOBDOMJGIEA gOBDOMJGIEA = new GOBDOMJGIEA();
				if (OILJPGGBLPL == LKICNBOMLCP.BattlepassBrief)
				{
					gOBDOMJGIEA.MergeFrom(JKHLLLIMJDM);
				}
				NJLELAOLJLP.ReadMessage(gOBDOMJGIEA);
				JKHLLLIMJDM = gOBDOMJGIEA;
				break;
			}
			case 58u:
			{
				AFBHMPCMKMP aFBHMPCMKMP = new AFBHMPCMKMP();
				if (OILJPGGBLPL == LKICNBOMLCP.HighPvpBrief)
				{
					aFBHMPCMKMP.MergeFrom(BNBMICPIONC);
				}
				NJLELAOLJLP.ReadMessage(aFBHMPCMKMP);
				BNBMICPIONC = aFBHMPCMKMP;
				break;
			}
			case 66u:
			{
				IFHKEDJDEBB iFHKEDJDEBB = new IFHKEDJDEBB();
				if (OILJPGGBLPL == LKICNBOMLCP.AsyncPvpBrief)
				{
					iFHKEDJDEBB.MergeFrom(MNDEKBDPGAI);
				}
				NJLELAOLJLP.ReadMessage(iFHKEDJDEBB);
				MNDEKBDPGAI = iFHKEDJDEBB;
				break;
			}
			case 74u:
			{
				MDODHMOBPOE mDODHMOBPOE = new MDODHMOBPOE();
				if (OILJPGGBLPL == LKICNBOMLCP.BattlepassTimeLimtBrief)
				{
					mDODHMOBPOE.MergeFrom(JIHCNIJLAAK);
				}
				NJLELAOLJLP.ReadMessage(mDODHMOBPOE);
				JIHCNIJLAAK = mDODHMOBPOE;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BOKEFNEENHH Clone()
	{
		return new BOKEFNEENHH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BOKEFNEENHH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(GAELCJAFNJJ, FAGMGGJEEDO.GAELCJAFNJJ))
		{
			return false;
		}
		if (!object.Equals(CCJGNHAHEJF, FAGMGGJEEDO.CCJGNHAHEJF))
		{
			return false;
		}
		if (!object.Equals(MFNIJKLGHCN, FAGMGGJEEDO.MFNIJKLGHCN))
		{
			return false;
		}
		if (!object.Equals(GPJLMINIGAB, FAGMGGJEEDO.GPJLMINIGAB))
		{
			return false;
		}
		if (!object.Equals(DEMHEPFPLED, FAGMGGJEEDO.DEMHEPFPLED))
		{
			return false;
		}
		if (!object.Equals(JKHLLLIMJDM, FAGMGGJEEDO.JKHLLLIMJDM))
		{
			return false;
		}
		if (!object.Equals(BNBMICPIONC, FAGMGGJEEDO.BNBMICPIONC))
		{
			return false;
		}
		if (!object.Equals(MNDEKBDPGAI, FAGMGGJEEDO.MNDEKBDPGAI))
		{
			return false;
		}
		if (!object.Equals(JIHCNIJLAAK, FAGMGGJEEDO.JIHCNIJLAAK))
		{
			return false;
		}
		if (JLFIMOANPAE != FAGMGGJEEDO.JLFIMOANPAE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void LOIANKDKPCN()
	{
		OILJPGGBLPL = LKICNBOMLCP.None;
		POEGDCFJMKK = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OILJPGGBLPL == LKICNBOMLCP.NrtPvpBrief)
		{
			num ^= GAELCJAFNJJ.GetHashCode();
		}
		if (OILJPGGBLPL == LKICNBOMLCP.RankBrief)
		{
			num ^= CCJGNHAHEJF.GetHashCode();
		}
		if (OILJPGGBLPL == LKICNBOMLCP.SocialBrief)
		{
			num ^= MFNIJKLGHCN.GetHashCode();
		}
		if (OILJPGGBLPL == LKICNBOMLCP.PvpBrief)
		{
			num ^= GPJLMINIGAB.GetHashCode();
		}
		if (OILJPGGBLPL == LKICNBOMLCP.ThemeBrief)
		{
			num ^= DEMHEPFPLED.GetHashCode();
		}
		if (OILJPGGBLPL == LKICNBOMLCP.BattlepassBrief)
		{
			num ^= JKHLLLIMJDM.GetHashCode();
		}
		if (OILJPGGBLPL == LKICNBOMLCP.HighPvpBrief)
		{
			num ^= BNBMICPIONC.GetHashCode();
		}
		if (OILJPGGBLPL == LKICNBOMLCP.AsyncPvpBrief)
		{
			num ^= MNDEKBDPGAI.GetHashCode();
		}
		if (OILJPGGBLPL == LKICNBOMLCP.BattlepassTimeLimtBrief)
		{
			num ^= JIHCNIJLAAK.GetHashCode();
		}
		num ^= (int)OILJPGGBLPL;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OILJPGGBLPL == LKICNBOMLCP.NrtPvpBrief)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(GAELCJAFNJJ);
		}
		if (OILJPGGBLPL == LKICNBOMLCP.RankBrief)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(CCJGNHAHEJF);
		}
		if (OILJPGGBLPL == LKICNBOMLCP.SocialBrief)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MFNIJKLGHCN);
		}
		if (OILJPGGBLPL == LKICNBOMLCP.PvpBrief)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(GPJLMINIGAB);
		}
		if (OILJPGGBLPL == LKICNBOMLCP.ThemeBrief)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(DEMHEPFPLED);
		}
		if (OILJPGGBLPL == LKICNBOMLCP.BattlepassBrief)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(JKHLLLIMJDM);
		}
		if (OILJPGGBLPL == LKICNBOMLCP.HighPvpBrief)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(BNBMICPIONC);
		}
		if (OILJPGGBLPL == LKICNBOMLCP.AsyncPvpBrief)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(MNDEKBDPGAI);
		}
		if (OILJPGGBLPL == LKICNBOMLCP.BattlepassTimeLimtBrief)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(JIHCNIJLAAK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BOKEFNEENHH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
