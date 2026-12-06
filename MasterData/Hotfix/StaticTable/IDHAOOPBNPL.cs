using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IDHAOOPBNPL : FNJFJGIKAEC, IMessage<IDHAOOPBNPL>, IMessage, IEquatable<IDHAOOPBNPL>, IDeepCloneable<IDHAOOPBNPL>
{
	private static readonly MessageParser<IDHAOOPBNPL> MMNJJHHIGGP = new MessageParser<IDHAOOPBNPL>(() => new IDHAOOPBNPL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MINENHPEAEA = 2;

	private uint CBJCEKMGAIJ;

	public const int PMCJCDGEONL = 3;

	private uint KMPIAKPNIMF;

	public const int OKMLHDAHKMB = 4;

	private JHCFGJPMEPJ NGCHFKAFNBN;

	public const int IOEELKIMELJ = 5;

	private JHCFGJPMEPJ IPMEAFLIHMH;

	[DebuggerNonUserCode]
	public static MessageParser<IDHAOOPBNPL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventSigninRewardReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MHGAHHKJAFJ
	{
		get
		{
			return KMPIAKPNIMF;
		}
		set
		{
			KMPIAKPNIMF = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ CDLGLPAMBLK
	{
		get
		{
			return NGCHFKAFNBN;
		}
		set
		{
			NGCHFKAFNBN = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ FEAPIMEDFDH
	{
		get
		{
			return IPMEAFLIHMH;
		}
		set
		{
			IPMEAFLIHMH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BBADBPKMNDA => HADLJHNHFNC;

	public uint LLGJDPHPFBC => MHGAHHKJAFJ;

	public JHCFGJPMEPJ MJBEIBBKNIN => CDLGLPAMBLK;

	public JHCFGJPMEPJ GJHJLKJGHDK => FEAPIMEDFDH;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IDHAOOPBNPL(IDHAOOPBNPL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		KMPIAKPNIMF = FAGMGGJEEDO.KMPIAKPNIMF;
		CDLGLPAMBLK = ((FAGMGGJEEDO.NGCHFKAFNBN != null) ? FAGMGGJEEDO.CDLGLPAMBLK.Clone() : null);
		FEAPIMEDFDH = ((FAGMGGJEEDO.IPMEAFLIHMH != null) ? FAGMGGJEEDO.FEAPIMEDFDH.Clone() : null);
	}

	[DebuggerNonUserCode]
	public IDHAOOPBNPL Clone()
	{
		return new IDHAOOPBNPL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(IDHAOOPBNPL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (MHGAHHKJAFJ != FAGMGGJEEDO.MHGAHHKJAFJ)
		{
			return false;
		}
		if (!object.Equals(CDLGLPAMBLK, FAGMGGJEEDO.CDLGLPAMBLK))
		{
			return false;
		}
		if (!object.Equals(FEAPIMEDFDH, FAGMGGJEEDO.FEAPIMEDFDH))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDHAOOPBNPL);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		if (MHGAHHKJAFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MHGAHHKJAFJ);
		}
		if (NGCHFKAFNBN != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(CDLGLPAMBLK);
		}
		if (IPMEAFLIHMH != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(FEAPIMEDFDH);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		if (MHGAHHKJAFJ != 0)
		{
			num ^= MHGAHHKJAFJ.GetHashCode();
		}
		if (NGCHFKAFNBN != null)
		{
			num ^= CDLGLPAMBLK.GetHashCode();
		}
		if (IPMEAFLIHMH != null)
		{
			num ^= FEAPIMEDFDH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MHGAHHKJAFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (NGCHFKAFNBN == null)
				{
					NGCHFKAFNBN = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(NGCHFKAFNBN);
				break;
			case 42u:
				if (IPMEAFLIHMH == null)
				{
					IPMEAFLIHMH = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(IPMEAFLIHMH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IDHAOOPBNPL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.HADLJHNHFNC != 0)
		{
			HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
		}
		if (FAGMGGJEEDO.MHGAHHKJAFJ != 0)
		{
			MHGAHHKJAFJ = FAGMGGJEEDO.MHGAHHKJAFJ;
		}
		if (FAGMGGJEEDO.NGCHFKAFNBN != null)
		{
			if (NGCHFKAFNBN == null)
			{
				NGCHFKAFNBN = new JHCFGJPMEPJ();
			}
			CDLGLPAMBLK.MergeFrom(FAGMGGJEEDO.CDLGLPAMBLK);
		}
		if (FAGMGGJEEDO.IPMEAFLIHMH != null)
		{
			if (IPMEAFLIHMH == null)
			{
				IPMEAFLIHMH = new JHCFGJPMEPJ();
			}
			FEAPIMEDFDH.MergeFrom(FAGMGGJEEDO.FEAPIMEDFDH);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		if (MHGAHHKJAFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHGAHHKJAFJ);
		}
		if (NGCHFKAFNBN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CDLGLPAMBLK);
		}
		if (IPMEAFLIHMH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FEAPIMEDFDH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IDHAOOPBNPL()
	{
	}
}
