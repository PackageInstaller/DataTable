using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KGBCADOKHHC : FNJFJGIKAEC, IMessage<KGBCADOKHHC>, IMessage, IEquatable<KGBCADOKHHC>, IDeepCloneable<KGBCADOKHHC>
{
	private static readonly MessageParser<KGBCADOKHHC> MMNJJHHIGGP = new MessageParser<KGBCADOKHHC>(() => new KGBCADOKHHC());

	public const int OEAFMFNFEIA = 1;

	private uint HOINLKIANHB;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KGBCADOKHHC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarForceReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CAJMKMAENAM
	{
		get
		{
			return HOINLKIANHB;
		}
		set
		{
			HOINLKIANHB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	public override long GetID()
	{
		return CAJMKMAENAM;
	}

	[DebuggerNonUserCode]
	public bool Equals(KGBCADOKHHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CAJMKMAENAM != FAGMGGJEEDO.CAJMKMAENAM)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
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
				CAJMKMAENAM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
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
	public void MergeFrom(KGBCADOKHHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CAJMKMAENAM != 0)
			{
				CAJMKMAENAM = FAGMGGJEEDO.CAJMKMAENAM;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KGBCADOKHHC);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CAJMKMAENAM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CAJMKMAENAM);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CAJMKMAENAM != 0)
		{
			num ^= CAJMKMAENAM.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KGBCADOKHHC(KGBCADOKHHC FAGMGGJEEDO)
		: this()
	{
		HOINLKIANHB = FAGMGGJEEDO.HOINLKIANHB;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public KGBCADOKHHC()
	{
	}

	[DebuggerNonUserCode]
	public KGBCADOKHHC Clone()
	{
		return new KGBCADOKHHC(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CAJMKMAENAM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CAJMKMAENAM);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}
}
