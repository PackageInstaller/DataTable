using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KHAKBJENBDL : FNJFJGIKAEC, IMessage<KHAKBJENBDL>, IMessage, IEquatable<KHAKBJENBDL>, IDeepCloneable<KHAKBJENBDL>
{
	private static readonly MessageParser<KHAKBJENBDL> MMNJJHHIGGP = new MessageParser<KHAKBJENBDL>(() => new KHAKBJENBDL());

	public const int GPAHCEKJFDJ = 1;

	private uint KNKIHEFAGNA;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KHAKBJENBDL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BpRewardDescReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PCILPNCKCPP
	{
		get
		{
			return KNKIHEFAGNA;
		}
		set
		{
			KNKIHEFAGNA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PCILPNCKCPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PCILPNCKCPP);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				PCILPNCKCPP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KHAKBJENBDL(KHAKBJENBDL FAGMGGJEEDO)
		: this()
	{
		KNKIHEFAGNA = FAGMGGJEEDO.KNKIHEFAGNA;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public KHAKBJENBDL Clone()
	{
		return new KHAKBJENBDL(this);
	}

	public override long GetID()
	{
		return PCILPNCKCPP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KHAKBJENBDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PCILPNCKCPP != 0)
			{
				PCILPNCKCPP = FAGMGGJEEDO.PCILPNCKCPP;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PCILPNCKCPP != 0)
		{
			num ^= PCILPNCKCPP.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PCILPNCKCPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCILPNCKCPP);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public bool Equals(KHAKBJENBDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PCILPNCKCPP != FAGMGGJEEDO.PCILPNCKCPP)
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
		return Equals(FAGMGGJEEDO as KHAKBJENBDL);
	}

	[DebuggerNonUserCode]
	public KHAKBJENBDL()
	{
	}
}
