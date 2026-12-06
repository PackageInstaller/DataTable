using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MEEAPLAMAPD : IMessage<MEEAPLAMAPD>, IMessage, IEquatable<MEEAPLAMAPD>, IDeepCloneable<MEEAPLAMAPD>, IBufferMessage
{
	public enum HABMAINDIPD
	{
		None = 0,
		Fire = 11,
		BulletHit = 12,
		Item = 13,
		Skill = 14,
		Buff = 15,
		SkillHit = 16,
		SkillSummon = 17,
		SkillCell = 18
	}

	private static readonly MessageParser<MEEAPLAMAPD> MMNJJHHIGGP = new MessageParser<MEEAPLAMAPD>(() => new MEEAPLAMAPD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BNLFHLJBCFI = 11;

	public const int NFFNMMBDPCC = 12;

	public const int ADPDJHAPKEB = 13;

	public const int LKLGFFBMGNN = 14;

	public const int AFDLJKJACPF = 15;

	public const int GDLICBODOHH = 16;

	public const int GNIJMHCOHOO = 17;

	public const int IBJJLMHCICJ = 18;

	private object HGGBCBMHKGE;

	private HABMAINDIPD ALPCAKGLDBH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MEEAPLAMAPD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovCombatReflection.Descriptor.MessageTypes.get_Item(15);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JFMMLKABKLD MGKGKLHBNBM
	{
		get
		{
			if (ALPCAKGLDBH != HABMAINDIPD.Fire)
			{
				return null;
			}
			return (JFMMLKABKLD)HGGBCBMHKGE;
		}
		set
		{
			HGGBCBMHKGE = value;
			ALPCAKGLDBH = ((value != null) ? HABMAINDIPD.Fire : HABMAINDIPD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MDJCKLFHKFC LNOOKDODCKB
	{
		get
		{
			if (ALPCAKGLDBH != HABMAINDIPD.BulletHit)
			{
				return null;
			}
			return (MDJCKLFHKFC)HGGBCBMHKGE;
		}
		set
		{
			HGGBCBMHKGE = value;
			ALPCAKGLDBH = ((value != null) ? HABMAINDIPD.BulletHit : HABMAINDIPD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MKCHKADOGFN BBIPLPPPFFN
	{
		get
		{
			if (ALPCAKGLDBH != HABMAINDIPD.Item)
			{
				return null;
			}
			return (MKCHKADOGFN)HGGBCBMHKGE;
		}
		set
		{
			HGGBCBMHKGE = value;
			ALPCAKGLDBH = ((value != null) ? HABMAINDIPD.Item : HABMAINDIPD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GIMAAMJCJAN AMOOGBFOCCJ
	{
		get
		{
			if (ALPCAKGLDBH != HABMAINDIPD.Skill)
			{
				return null;
			}
			return (GIMAAMJCJAN)HGGBCBMHKGE;
		}
		set
		{
			HGGBCBMHKGE = value;
			ALPCAKGLDBH = ((value != null) ? HABMAINDIPD.Skill : HABMAINDIPD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EACLCGJAFJE JECALPKCGAH
	{
		get
		{
			if (ALPCAKGLDBH != HABMAINDIPD.Buff)
			{
				return null;
			}
			return (EACLCGJAFJE)HGGBCBMHKGE;
		}
		set
		{
			HGGBCBMHKGE = value;
			ALPCAKGLDBH = ((value != null) ? HABMAINDIPD.Buff : HABMAINDIPD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MMKNPKIIDFA JLOHPADANOA
	{
		get
		{
			if (ALPCAKGLDBH != HABMAINDIPD.SkillHit)
			{
				return null;
			}
			return (MMKNPKIIDFA)HGGBCBMHKGE;
		}
		set
		{
			HGGBCBMHKGE = value;
			ALPCAKGLDBH = ((value != null) ? HABMAINDIPD.SkillHit : HABMAINDIPD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KIDEGKCKNOP BDPILBNMDBB
	{
		get
		{
			if (ALPCAKGLDBH != HABMAINDIPD.SkillSummon)
			{
				return null;
			}
			return (KIDEGKCKNOP)HGGBCBMHKGE;
		}
		set
		{
			HGGBCBMHKGE = value;
			ALPCAKGLDBH = ((value != null) ? HABMAINDIPD.SkillSummon : HABMAINDIPD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FDJDLPLGJKP NEKKMEJFDLF
	{
		get
		{
			if (ALPCAKGLDBH != HABMAINDIPD.SkillCell)
			{
				return null;
			}
			return (FDJDLPLGJKP)HGGBCBMHKGE;
		}
		set
		{
			HGGBCBMHKGE = value;
			ALPCAKGLDBH = ((value != null) ? HABMAINDIPD.SkillCell : HABMAINDIPD.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HABMAINDIPD MLMAOABPAKA => ALPCAKGLDBH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ALPCAKGLDBH == HABMAINDIPD.Fire)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MGKGKLHBNBM);
		}
		if (ALPCAKGLDBH == HABMAINDIPD.BulletHit)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LNOOKDODCKB);
		}
		if (ALPCAKGLDBH == HABMAINDIPD.Item)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BBIPLPPPFFN);
		}
		if (ALPCAKGLDBH == HABMAINDIPD.Skill)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AMOOGBFOCCJ);
		}
		if (ALPCAKGLDBH == HABMAINDIPD.Buff)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JECALPKCGAH);
		}
		if (ALPCAKGLDBH == HABMAINDIPD.SkillHit)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JLOHPADANOA);
		}
		if (ALPCAKGLDBH == HABMAINDIPD.SkillSummon)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(BDPILBNMDBB);
		}
		if (ALPCAKGLDBH == HABMAINDIPD.SkillCell)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NEKKMEJFDLF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			case 90u:
			{
				JFMMLKABKLD jFMMLKABKLD = new JFMMLKABKLD();
				if (ALPCAKGLDBH == HABMAINDIPD.Fire)
				{
					jFMMLKABKLD.MergeFrom(MGKGKLHBNBM);
				}
				NJLELAOLJLP.ReadMessage(jFMMLKABKLD);
				MGKGKLHBNBM = jFMMLKABKLD;
				break;
			}
			case 98u:
			{
				MDJCKLFHKFC mDJCKLFHKFC = new MDJCKLFHKFC();
				if (ALPCAKGLDBH == HABMAINDIPD.BulletHit)
				{
					mDJCKLFHKFC.MergeFrom(LNOOKDODCKB);
				}
				NJLELAOLJLP.ReadMessage(mDJCKLFHKFC);
				LNOOKDODCKB = mDJCKLFHKFC;
				break;
			}
			case 106u:
			{
				MKCHKADOGFN mKCHKADOGFN = new MKCHKADOGFN();
				if (ALPCAKGLDBH == HABMAINDIPD.Item)
				{
					mKCHKADOGFN.MergeFrom(BBIPLPPPFFN);
				}
				NJLELAOLJLP.ReadMessage(mKCHKADOGFN);
				BBIPLPPPFFN = mKCHKADOGFN;
				break;
			}
			case 114u:
			{
				GIMAAMJCJAN gIMAAMJCJAN = new GIMAAMJCJAN();
				if (ALPCAKGLDBH == HABMAINDIPD.Skill)
				{
					gIMAAMJCJAN.MergeFrom(AMOOGBFOCCJ);
				}
				NJLELAOLJLP.ReadMessage(gIMAAMJCJAN);
				AMOOGBFOCCJ = gIMAAMJCJAN;
				break;
			}
			case 122u:
			{
				EACLCGJAFJE eACLCGJAFJE = new EACLCGJAFJE();
				if (ALPCAKGLDBH == HABMAINDIPD.Buff)
				{
					eACLCGJAFJE.MergeFrom(JECALPKCGAH);
				}
				NJLELAOLJLP.ReadMessage(eACLCGJAFJE);
				JECALPKCGAH = eACLCGJAFJE;
				break;
			}
			case 130u:
			{
				MMKNPKIIDFA mMKNPKIIDFA = new MMKNPKIIDFA();
				if (ALPCAKGLDBH == HABMAINDIPD.SkillHit)
				{
					mMKNPKIIDFA.MergeFrom(JLOHPADANOA);
				}
				NJLELAOLJLP.ReadMessage(mMKNPKIIDFA);
				JLOHPADANOA = mMKNPKIIDFA;
				break;
			}
			case 138u:
			{
				KIDEGKCKNOP kIDEGKCKNOP = new KIDEGKCKNOP();
				if (ALPCAKGLDBH == HABMAINDIPD.SkillSummon)
				{
					kIDEGKCKNOP.MergeFrom(BDPILBNMDBB);
				}
				NJLELAOLJLP.ReadMessage(kIDEGKCKNOP);
				BDPILBNMDBB = kIDEGKCKNOP;
				break;
			}
			case 146u:
			{
				FDJDLPLGJKP fDJDLPLGJKP = new FDJDLPLGJKP();
				if (ALPCAKGLDBH == HABMAINDIPD.SkillCell)
				{
					fDJDLPLGJKP.MergeFrom(NEKKMEJFDLF);
				}
				NJLELAOLJLP.ReadMessage(fDJDLPLGJKP);
				NEKKMEJFDLF = fDJDLPLGJKP;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MEEAPLAMAPD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(MGKGKLHBNBM, FAGMGGJEEDO.MGKGKLHBNBM))
		{
			return false;
		}
		if (!object.Equals(LNOOKDODCKB, FAGMGGJEEDO.LNOOKDODCKB))
		{
			return false;
		}
		if (!object.Equals(BBIPLPPPFFN, FAGMGGJEEDO.BBIPLPPPFFN))
		{
			return false;
		}
		if (!object.Equals(AMOOGBFOCCJ, FAGMGGJEEDO.AMOOGBFOCCJ))
		{
			return false;
		}
		if (!object.Equals(JECALPKCGAH, FAGMGGJEEDO.JECALPKCGAH))
		{
			return false;
		}
		if (!object.Equals(JLOHPADANOA, FAGMGGJEEDO.JLOHPADANOA))
		{
			return false;
		}
		if (!object.Equals(BDPILBNMDBB, FAGMGGJEEDO.BDPILBNMDBB))
		{
			return false;
		}
		if (!object.Equals(NEKKMEJFDLF, FAGMGGJEEDO.NEKKMEJFDLF))
		{
			return false;
		}
		if (MLMAOABPAKA != FAGMGGJEEDO.MLMAOABPAKA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ALPCAKGLDBH == HABMAINDIPD.Fire)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(MGKGKLHBNBM);
		}
		if (ALPCAKGLDBH == HABMAINDIPD.BulletHit)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(LNOOKDODCKB);
		}
		if (ALPCAKGLDBH == HABMAINDIPD.Item)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(BBIPLPPPFFN);
		}
		if (ALPCAKGLDBH == HABMAINDIPD.Skill)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(AMOOGBFOCCJ);
		}
		if (ALPCAKGLDBH == HABMAINDIPD.Buff)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteMessage(JECALPKCGAH);
		}
		if (ALPCAKGLDBH == HABMAINDIPD.SkillHit)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteMessage(JLOHPADANOA);
		}
		if (ALPCAKGLDBH == HABMAINDIPD.SkillSummon)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteMessage(BDPILBNMDBB);
		}
		if (ALPCAKGLDBH == HABMAINDIPD.SkillCell)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteMessage(NEKKMEJFDLF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ALPCAKGLDBH == HABMAINDIPD.Fire)
		{
			num ^= MGKGKLHBNBM.GetHashCode();
		}
		if (ALPCAKGLDBH == HABMAINDIPD.BulletHit)
		{
			num ^= LNOOKDODCKB.GetHashCode();
		}
		if (ALPCAKGLDBH == HABMAINDIPD.Item)
		{
			num ^= BBIPLPPPFFN.GetHashCode();
		}
		if (ALPCAKGLDBH == HABMAINDIPD.Skill)
		{
			num ^= AMOOGBFOCCJ.GetHashCode();
		}
		if (ALPCAKGLDBH == HABMAINDIPD.Buff)
		{
			num ^= JECALPKCGAH.GetHashCode();
		}
		if (ALPCAKGLDBH == HABMAINDIPD.SkillHit)
		{
			num ^= JLOHPADANOA.GetHashCode();
		}
		if (ALPCAKGLDBH == HABMAINDIPD.SkillSummon)
		{
			num ^= BDPILBNMDBB.GetHashCode();
		}
		if (ALPCAKGLDBH == HABMAINDIPD.SkillCell)
		{
			num ^= NEKKMEJFDLF.GetHashCode();
		}
		num ^= (int)ALPCAKGLDBH;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MEEAPLAMAPD Clone()
	{
		return new MEEAPLAMAPD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MEEAPLAMAPD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MEEAPLAMAPD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.MLMAOABPAKA)
		{
		case HABMAINDIPD.Fire:
			if (MGKGKLHBNBM == null)
			{
				MGKGKLHBNBM = new JFMMLKABKLD();
			}
			MGKGKLHBNBM.MergeFrom(FAGMGGJEEDO.MGKGKLHBNBM);
			break;
		case HABMAINDIPD.BulletHit:
			if (LNOOKDODCKB == null)
			{
				LNOOKDODCKB = new MDJCKLFHKFC();
			}
			LNOOKDODCKB.MergeFrom(FAGMGGJEEDO.LNOOKDODCKB);
			break;
		case HABMAINDIPD.Item:
			if (BBIPLPPPFFN == null)
			{
				BBIPLPPPFFN = new MKCHKADOGFN();
			}
			BBIPLPPPFFN.MergeFrom(FAGMGGJEEDO.BBIPLPPPFFN);
			break;
		case HABMAINDIPD.Skill:
			if (AMOOGBFOCCJ == null)
			{
				AMOOGBFOCCJ = new GIMAAMJCJAN();
			}
			AMOOGBFOCCJ.MergeFrom(FAGMGGJEEDO.AMOOGBFOCCJ);
			break;
		case HABMAINDIPD.Buff:
			if (JECALPKCGAH == null)
			{
				JECALPKCGAH = new EACLCGJAFJE();
			}
			JECALPKCGAH.MergeFrom(FAGMGGJEEDO.JECALPKCGAH);
			break;
		case HABMAINDIPD.SkillHit:
			if (JLOHPADANOA == null)
			{
				JLOHPADANOA = new MMKNPKIIDFA();
			}
			JLOHPADANOA.MergeFrom(FAGMGGJEEDO.JLOHPADANOA);
			break;
		case HABMAINDIPD.SkillSummon:
			if (BDPILBNMDBB == null)
			{
				BDPILBNMDBB = new KIDEGKCKNOP();
			}
			BDPILBNMDBB.MergeFrom(FAGMGGJEEDO.BDPILBNMDBB);
			break;
		case HABMAINDIPD.SkillCell:
			if (NEKKMEJFDLF == null)
			{
				NEKKMEJFDLF = new FDJDLPLGJKP();
			}
			NEKKMEJFDLF.MergeFrom(FAGMGGJEEDO.NEKKMEJFDLF);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MEEAPLAMAPD()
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MEEAPLAMAPD(MEEAPLAMAPD FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.MLMAOABPAKA)
		{
		case HABMAINDIPD.Fire:
			MGKGKLHBNBM = FAGMGGJEEDO.MGKGKLHBNBM.Clone();
			break;
		case HABMAINDIPD.BulletHit:
			LNOOKDODCKB = FAGMGGJEEDO.LNOOKDODCKB.Clone();
			break;
		case HABMAINDIPD.Item:
			BBIPLPPPFFN = FAGMGGJEEDO.BBIPLPPPFFN.Clone();
			break;
		case HABMAINDIPD.Skill:
			AMOOGBFOCCJ = FAGMGGJEEDO.AMOOGBFOCCJ.Clone();
			break;
		case HABMAINDIPD.Buff:
			JECALPKCGAH = FAGMGGJEEDO.JECALPKCGAH.Clone();
			break;
		case HABMAINDIPD.SkillHit:
			JLOHPADANOA = FAGMGGJEEDO.JLOHPADANOA.Clone();
			break;
		case HABMAINDIPD.SkillSummon:
			BDPILBNMDBB = FAGMGGJEEDO.BDPILBNMDBB.Clone();
			break;
		case HABMAINDIPD.SkillCell:
			NEKKMEJFDLF = FAGMGGJEEDO.NEKKMEJFDLF.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void PINEPMFBLAL()
	{
		ALPCAKGLDBH = HABMAINDIPD.None;
		HGGBCBMHKGE = null;
	}
}
