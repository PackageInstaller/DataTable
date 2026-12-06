using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JHGBKJOPBEF : FNJFJGIKAEC, IMessage<JHGBKJOPBEF>, IMessage, IEquatable<JHGBKJOPBEF>, IDeepCloneable<JHGBKJOPBEF>
{
	private static readonly MessageParser<JHGBKJOPBEF> MMNJJHHIGGP = new MessageParser<JHGBKJOPBEF>(() => new JHGBKJOPBEF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MINENHPEAEA = 2;

	private uint CBJCEKMGAIJ;

	public const int MPAOKNIKBNE = 3;

	private uint KLIPMEOMKAH;

	public const int OKMLHDAHKMB = 4;

	private JHCFGJPMEPJ NGCHFKAFNBN;

	public const int KAPAPMMHINJ = 5;

	private bool PEABPKDOIBH;

	[DebuggerNonUserCode]
	public static MessageParser<JHGBKJOPBEF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityPaidSigninCsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint EBBAPBKCNFJ
	{
		get
		{
			return KLIPMEOMKAH;
		}
		set
		{
			KLIPMEOMKAH = value;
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
	public bool IADNFNMCMFF
	{
		get
		{
			return PEABPKDOIBH;
		}
		set
		{
			PEABPKDOIBH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FCOKPLKDGLF => HADLJHNHFNC;

	public uint IKBMOKLIMMA => EBBAPBKCNFJ;

	public JHCFGJPMEPJ MJBEIBBKNIN => CDLGLPAMBLK;

	public bool HOPGLKDFBHC => IADNFNMCMFF;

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
				EBBAPBKCNFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (NGCHFKAFNBN == null)
				{
					NGCHFKAFNBN = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(NGCHFKAFNBN);
				break;
			case 40u:
				IADNFNMCMFF = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JHGBKJOPBEF(JHGBKJOPBEF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		KLIPMEOMKAH = FAGMGGJEEDO.KLIPMEOMKAH;
		CDLGLPAMBLK = ((FAGMGGJEEDO.NGCHFKAFNBN != null) ? FAGMGGJEEDO.CDLGLPAMBLK.Clone() : null);
		PEABPKDOIBH = FAGMGGJEEDO.PEABPKDOIBH;
	}

	[DebuggerNonUserCode]
	public JHGBKJOPBEF Clone()
	{
		return new JHGBKJOPBEF(this);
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
		if (EBBAPBKCNFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EBBAPBKCNFJ);
		}
		if (NGCHFKAFNBN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CDLGLPAMBLK);
		}
		if (IADNFNMCMFF)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JHGBKJOPBEF);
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
		if (EBBAPBKCNFJ != 0)
		{
			num ^= EBBAPBKCNFJ.GetHashCode();
		}
		if (NGCHFKAFNBN != null)
		{
			num ^= CDLGLPAMBLK.GetHashCode();
		}
		if (IADNFNMCMFF)
		{
			num ^= IADNFNMCMFF.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		if (EBBAPBKCNFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EBBAPBKCNFJ);
		}
		if (NGCHFKAFNBN != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(CDLGLPAMBLK);
		}
		if (IADNFNMCMFF)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(IADNFNMCMFF);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JHGBKJOPBEF FAGMGGJEEDO)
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
		if (EBBAPBKCNFJ != FAGMGGJEEDO.EBBAPBKCNFJ)
		{
			return false;
		}
		if (!object.Equals(CDLGLPAMBLK, FAGMGGJEEDO.CDLGLPAMBLK))
		{
			return false;
		}
		if (IADNFNMCMFF != FAGMGGJEEDO.IADNFNMCMFF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public JHGBKJOPBEF()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JHGBKJOPBEF FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.EBBAPBKCNFJ != 0)
		{
			EBBAPBKCNFJ = FAGMGGJEEDO.EBBAPBKCNFJ;
		}
		if (FAGMGGJEEDO.NGCHFKAFNBN != null)
		{
			if (NGCHFKAFNBN == null)
			{
				NGCHFKAFNBN = new JHCFGJPMEPJ();
			}
			CDLGLPAMBLK.MergeFrom(FAGMGGJEEDO.CDLGLPAMBLK);
		}
		if (FAGMGGJEEDO.IADNFNMCMFF)
		{
			IADNFNMCMFF = FAGMGGJEEDO.IADNFNMCMFF;
		}
	}
}
