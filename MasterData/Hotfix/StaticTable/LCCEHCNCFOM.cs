using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LCCEHCNCFOM : FNJFJGIKAEC, IMessage<LCCEHCNCFOM>, IMessage, IEquatable<LCCEHCNCFOM>, IDeepCloneable<LCCEHCNCFOM>
{
	private static readonly MessageParser<LCCEHCNCFOM> MMNJJHHIGGP = new MessageParser<LCCEHCNCFOM>(() => new LCCEHCNCFOM());

	public const int MLAJHANDBLK = 1;

	private uint JKLDGCPGHFM;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LCCEHCNCFOM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AffixGroupReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GIMBAAEHCFJ
	{
		get
		{
			return JKLDGCPGHFM;
		}
		set
		{
			JKLDGCPGHFM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public void MergeFrom(LCCEHCNCFOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GIMBAAEHCFJ != 0)
			{
				GIMBAAEHCFJ = FAGMGGJEEDO.GIMBAAEHCFJ;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public LCCEHCNCFOM(LCCEHCNCFOM FAGMGGJEEDO)
		: this()
	{
		JKLDGCPGHFM = FAGMGGJEEDO.JKLDGCPGHFM;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(LCCEHCNCFOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GIMBAAEHCFJ != FAGMGGJEEDO.GIMBAAEHCFJ)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LCCEHCNCFOM);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GIMBAAEHCFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GIMBAAEHCFJ);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public LCCEHCNCFOM Clone()
	{
		return new LCCEHCNCFOM(this);
	}

	[DebuggerNonUserCode]
	public LCCEHCNCFOM()
	{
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
				GIMBAAEHCFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GIMBAAEHCFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GIMBAAEHCFJ);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GIMBAAEHCFJ != 0)
		{
			num ^= GIMBAAEHCFJ.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	public override long GetID()
	{
		return GIMBAAEHCFJ;
	}
}
