using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MGGLAEHOMCD : FNJFJGIKAEC, IMessage<MGGLAEHOMCD>, IMessage, IEquatable<MGGLAEHOMCD>, IDeepCloneable<MGGLAEHOMCD>
{
	private static readonly MessageParser<MGGLAEHOMCD> MMNJJHHIGGP = new MessageParser<MGGLAEHOMCD>(() => new MGGLAEHOMCD());

	public const int NBMCDAMBFKJ = 1;

	private uint HCIJEDALKGB;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MGGLAEHOMCD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreExchangeShoppingcartReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GMEFJJIBKEN != 0)
		{
			num ^= GMEFJJIBKEN.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MGGLAEHOMCD Clone()
	{
		return new MGGLAEHOMCD(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GMEFJJIBKEN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GMEFJJIBKEN);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MGGLAEHOMCD);
	}

	public override long GetID()
	{
		return GMEFJJIBKEN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MGGLAEHOMCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GMEFJJIBKEN != 0)
			{
				GMEFJJIBKEN = FAGMGGJEEDO.GMEFJJIBKEN;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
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
				GMEFJJIBKEN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public MGGLAEHOMCD(MGGLAEHOMCD FAGMGGJEEDO)
		: this()
	{
		HCIJEDALKGB = FAGMGGJEEDO.HCIJEDALKGB;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GMEFJJIBKEN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMEFJJIBKEN);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public MGGLAEHOMCD()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MGGLAEHOMCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GMEFJJIBKEN != FAGMGGJEEDO.GMEFJJIBKEN)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
	}
}
