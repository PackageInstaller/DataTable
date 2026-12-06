using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IBGJMHOLCHI : FNJFJGIKAEC, IMessage<IBGJMHOLCHI>, IMessage, IEquatable<IBGJMHOLCHI>, IDeepCloneable<IBGJMHOLCHI>
{
	private static readonly MessageParser<IBGJMHOLCHI> MMNJJHHIGGP = new MessageParser<IBGJMHOLCHI>(() => new IBGJMHOLCHI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OIOIAIJKDPD = 2;

	private uint PBIAOLFIJOP;

	public const int CLKBMCBCLOL = 3;

	private uint KLMNMBODILG;

	public const int LDGPGPCDINE = 4;

	private static readonly FieldCodec<uint> EDPOLMNFAEJ = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> GHNFLAFOHHP = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IBGJMHOLCHI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RubyMainReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PIHBNHNJLDK
	{
		get
		{
			return KLMNMBODILG;
		}
		set
		{
			KLMNMBODILG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IPMOALBAPEF => GHNFLAFOHHP;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public uint NOPEGPEMAEC => PIHBNHNJLDK;

	public RepeatedField<uint> NAHIMIAAIDL => IPMOALBAPEF;

	[DebuggerNonUserCode]
	public IBGJMHOLCHI(IBGJMHOLCHI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		KLMNMBODILG = FAGMGGJEEDO.KLMNMBODILG;
		GHNFLAFOHHP = FAGMGGJEEDO.GHNFLAFOHHP.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IBGJMHOLCHI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.PIHBNHNJLDK != 0)
			{
				PIHBNHNJLDK = FAGMGGJEEDO.PIHBNHNJLDK;
			}
			GHNFLAFOHHP.Add(FAGMGGJEEDO.GHNFLAFOHHP);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IBGJMHOLCHI FAGMGGJEEDO)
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
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (PIHBNHNJLDK != FAGMGGJEEDO.PIHBNHNJLDK)
		{
			return false;
		}
		if (!GHNFLAFOHHP.Equals(FAGMGGJEEDO.GHNFLAFOHHP))
		{
			return false;
		}
		return true;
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
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (PIHBNHNJLDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PIHBNHNJLDK);
		}
		GHNFLAFOHHP.WriteTo(PIDKCNDGKEF, EDPOLMNFAEJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (PIHBNHNJLDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PIHBNHNJLDK);
		}
		return num + GHNFLAFOHHP.CalculateSize(EDPOLMNFAEJ);
	}

	[DebuggerNonUserCode]
	public IBGJMHOLCHI Clone()
	{
		return new IBGJMHOLCHI(this);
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
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PIHBNHNJLDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				GHNFLAFOHHP.AddEntriesFrom(NJLELAOLJLP, EDPOLMNFAEJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (PIHBNHNJLDK != 0)
		{
			num ^= PIHBNHNJLDK.GetHashCode();
		}
		return num ^ GHNFLAFOHHP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public IBGJMHOLCHI()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBGJMHOLCHI);
	}
}
