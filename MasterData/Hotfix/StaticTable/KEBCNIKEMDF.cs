using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KEBCNIKEMDF : FNJFJGIKAEC, IMessage<KEBCNIKEMDF>, IMessage, IEquatable<KEBCNIKEMDF>, IDeepCloneable<KEBCNIKEMDF>
{
	private static readonly MessageParser<KEBCNIKEMDF> MMNJJHHIGGP = new MessageParser<KEBCNIKEMDF>(() => new KEBCNIKEMDF());

	public const int KEPIOODAHCG = 1;

	private uint JHEPIDBNELK;

	public const int OFKJFHPCGIK = 2;

	private static readonly FieldCodec<uint> GMLGMIMIEAJ = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> FLNBBFMKILD = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KEBCNIKEMDF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPartySectionReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KFONHAGKEMM
	{
		get
		{
			return JHEPIDBNELK;
		}
		set
		{
			JHEPIDBNELK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HLONONMPEDJ => FLNBBFMKILD;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KEBCNIKEMDF);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KFONHAGKEMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KFONHAGKEMM);
		}
		return num + FLNBBFMKILD.CalculateSize(GMLGMIMIEAJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KEBCNIKEMDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KFONHAGKEMM != 0)
			{
				KFONHAGKEMM = FAGMGGJEEDO.KFONHAGKEMM;
			}
			FLNBBFMKILD.Add(FAGMGGJEEDO.FLNBBFMKILD);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KFONHAGKEMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KFONHAGKEMM);
		}
		FLNBBFMKILD.WriteTo(PIDKCNDGKEF, GMLGMIMIEAJ);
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
				KFONHAGKEMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				FLNBBFMKILD.AddEntriesFrom(NJLELAOLJLP, GMLGMIMIEAJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KEBCNIKEMDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KFONHAGKEMM != FAGMGGJEEDO.KFONHAGKEMM)
		{
			return false;
		}
		if (!FLNBBFMKILD.Equals(FAGMGGJEEDO.FLNBBFMKILD))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KEBCNIKEMDF(KEBCNIKEMDF FAGMGGJEEDO)
		: this()
	{
		JHEPIDBNELK = FAGMGGJEEDO.JHEPIDBNELK;
		FLNBBFMKILD = FAGMGGJEEDO.FLNBBFMKILD.Clone();
	}

	[DebuggerNonUserCode]
	public KEBCNIKEMDF()
	{
	}

	public override long GetID()
	{
		return KFONHAGKEMM;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KFONHAGKEMM != 0)
		{
			num ^= KFONHAGKEMM.GetHashCode();
		}
		return num ^ FLNBBFMKILD.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KEBCNIKEMDF Clone()
	{
		return new KEBCNIKEMDF(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
