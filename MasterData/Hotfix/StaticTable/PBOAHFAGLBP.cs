using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PBOAHFAGLBP : FNJFJGIKAEC, IMessage<PBOAHFAGLBP>, IMessage, IEquatable<PBOAHFAGLBP>, IDeepCloneable<PBOAHFAGLBP>
{
	private static readonly MessageParser<PBOAHFAGLBP> MMNJJHHIGGP = new MessageParser<PBOAHFAGLBP>(() => new PBOAHFAGLBP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JEKHOIJPCPI = 2;

	private uint PJHMMDAFNKL;

	public const int MGOBGABJPAH = 3;

	private uint ECDFHGINCPC;

	public const int OKMLHDAHKMB = 4;

	private JHCFGJPMEPJ NGCHFKAFNBN;

	[DebuggerNonUserCode]
	public static MessageParser<PBOAHFAGLBP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OutfitCollectionLevelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GEMNABNBKMI
	{
		get
		{
			return PJHMMDAFNKL;
		}
		set
		{
			PJHMMDAFNKL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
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

	public uint BELBBODPENA => GEMNABNBKMI;

	public uint GOLBJICPKEE => LDGIGHCJCIM;

	public JHCFGJPMEPJ MJBEIBBKNIN => CDLGLPAMBLK;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PBOAHFAGLBP);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GEMNABNBKMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GEMNABNBKMI);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (NGCHFKAFNBN != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(CDLGLPAMBLK);
		}
	}

	[DebuggerNonUserCode]
	public PBOAHFAGLBP Clone()
	{
		return new PBOAHFAGLBP(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(PBOAHFAGLBP FAGMGGJEEDO)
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
		if (GEMNABNBKMI != FAGMGGJEEDO.GEMNABNBKMI)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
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
	public void MergeFrom(PBOAHFAGLBP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.GEMNABNBKMI != 0)
		{
			GEMNABNBKMI = FAGMGGJEEDO.GEMNABNBKMI;
		}
		if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
		{
			LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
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
	public PBOAHFAGLBP(PBOAHFAGLBP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PJHMMDAFNKL = FAGMGGJEEDO.PJHMMDAFNKL;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		CDLGLPAMBLK = ((FAGMGGJEEDO.NGCHFKAFNBN != null) ? FAGMGGJEEDO.CDLGLPAMBLK.Clone() : null);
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
				GEMNABNBKMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GEMNABNBKMI != 0)
		{
			num ^= GEMNABNBKMI.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (NGCHFKAFNBN != null)
		{
			num ^= CDLGLPAMBLK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PBOAHFAGLBP()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GEMNABNBKMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEMNABNBKMI);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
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
}
