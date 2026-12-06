using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MEJFKEKPICB : FNJFJGIKAEC, IMessage<MEJFKEKPICB>, IMessage, IEquatable<MEJFKEKPICB>, IDeepCloneable<MEJFKEKPICB>
{
	private static readonly MessageParser<MEJFKEKPICB> MMNJJHHIGGP = new MessageParser<MEJFKEKPICB>(() => new MEJFKEKPICB());

	public const int PBNKNHNFGGJ = 1;

	private uint IEIOPDDOMMC;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MEJFKEKPICB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeakMapReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CNNKFMAENOG
	{
		get
		{
			return IEIOPDDOMMC;
		}
		set
		{
			IEIOPDDOMMC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public void MergeFrom(MEJFKEKPICB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CNNKFMAENOG != 0)
			{
				CNNKFMAENOG = FAGMGGJEEDO.CNNKFMAENOG;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public MEJFKEKPICB(MEJFKEKPICB FAGMGGJEEDO)
		: this()
	{
		IEIOPDDOMMC = FAGMGGJEEDO.IEIOPDDOMMC;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(MEJFKEKPICB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CNNKFMAENOG != FAGMGGJEEDO.CNNKFMAENOG)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CNNKFMAENOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CNNKFMAENOG);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MEJFKEKPICB);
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
		if (CNNKFMAENOG != 0)
		{
			num ^= CNNKFMAENOG.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CNNKFMAENOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNNKFMAENOG);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public MEJFKEKPICB()
	{
	}

	[DebuggerNonUserCode]
	public MEJFKEKPICB Clone()
	{
		return new MEJFKEKPICB(this);
	}

	public override long GetID()
	{
		return CNNKFMAENOG;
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
				CNNKFMAENOG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}
}
