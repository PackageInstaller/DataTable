using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IKGBOHOFDOP : FNJFJGIKAEC, IMessage<IKGBOHOFDOP>, IMessage, IEquatable<IKGBOHOFDOP>, IDeepCloneable<IKGBOHOFDOP>
{
	private static readonly MessageParser<IKGBOHOFDOP> MMNJJHHIGGP = new MessageParser<IKGBOHOFDOP>(() => new IKGBOHOFDOP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NBMCDAMBFKJ = 2;

	private uint HCIJEDALKGB;

	[DebuggerNonUserCode]
	public static MessageParser<IKGBOHOFDOP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreExchangeShoppingcartReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GMEFJJIBKEN
	{
		get
		{
			return HCIJEDALKGB;
		}
		set
		{
			HCIJEDALKGB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LAGNDCAIEBK => GMEFJJIBKEN;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GMEFJJIBKEN != 0)
		{
			num ^= GMEFJJIBKEN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IKGBOHOFDOP()
	{
	}

	[DebuggerNonUserCode]
	public IKGBOHOFDOP Clone()
	{
		return new IKGBOHOFDOP(this);
	}

	[DebuggerNonUserCode]
	public IKGBOHOFDOP(IKGBOHOFDOP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HCIJEDALKGB = FAGMGGJEEDO.HCIJEDALKGB;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GMEFJJIBKEN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMEFJJIBKEN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IKGBOHOFDOP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GMEFJJIBKEN != 0)
			{
				GMEFJJIBKEN = FAGMGGJEEDO.GMEFJJIBKEN;
			}
		}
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
				GMEFJJIBKEN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GMEFJJIBKEN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GMEFJJIBKEN);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IKGBOHOFDOP);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(IKGBOHOFDOP FAGMGGJEEDO)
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
		if (GMEFJJIBKEN != FAGMGGJEEDO.GMEFJJIBKEN)
		{
			return false;
		}
		return true;
	}
}
