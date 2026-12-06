using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BPABOMNDNGC : FNJFJGIKAEC, IMessage<BPABOMNDNGC>, IMessage, IEquatable<BPABOMNDNGC>, IDeepCloneable<BPABOMNDNGC>
{
	private static readonly MessageParser<BPABOMNDNGC> MMNJJHHIGGP = new MessageParser<BPABOMNDNGC>(() => new BPABOMNDNGC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MINENHPEAEA = 2;

	private uint CBJCEKMGAIJ;

	public const int PMCJCDGEONL = 3;

	private uint KMPIAKPNIMF;

	public const int OKMLHDAHKMB = 4;

	private JHCFGJPMEPJ NGCHFKAFNBN;

	[DebuggerNonUserCode]
	public static MessageParser<BPABOMNDNGC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventSigninAnniversaryRewardsReflection.Descriptor.MessageTypes.get_Item(0);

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BBADBPKMNDA => HADLJHNHFNC;

	public uint LLGJDPHPFBC => MHGAHHKJAFJ;

	public JHCFGJPMEPJ MJBEIBBKNIN => CDLGLPAMBLK;

	[DebuggerNonUserCode]
	public BPABOMNDNGC Clone()
	{
		return new BPABOMNDNGC(this);
	}

	[DebuggerNonUserCode]
	public BPABOMNDNGC()
	{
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
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BPABOMNDNGC FAGMGGJEEDO)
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
	}

	[DebuggerNonUserCode]
	public BPABOMNDNGC(BPABOMNDNGC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		KMPIAKPNIMF = FAGMGGJEEDO.KMPIAKPNIMF;
		CDLGLPAMBLK = ((FAGMGGJEEDO.NGCHFKAFNBN != null) ? FAGMGGJEEDO.CDLGLPAMBLK.Clone() : null);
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
		return num;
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
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BPABOMNDNGC);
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
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BPABOMNDNGC FAGMGGJEEDO)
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
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
