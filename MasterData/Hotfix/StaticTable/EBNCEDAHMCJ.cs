using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EBNCEDAHMCJ : FNJFJGIKAEC, IMessage<EBNCEDAHMCJ>, IMessage, IEquatable<EBNCEDAHMCJ>, IDeepCloneable<EBNCEDAHMCJ>
{
	private static readonly MessageParser<EBNCEDAHMCJ> MMNJJHHIGGP = new MessageParser<EBNCEDAHMCJ>(() => new EBNCEDAHMCJ());

	public const int MINENHPEAEA = 1;

	private uint CBJCEKMGAIJ;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EBNCEDAHMCJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TaskRewardReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public EBNCEDAHMCJ(EBNCEDAHMCJ FAGMGGJEEDO)
		: this()
	{
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	public override long GetID()
	{
		return HADLJHNHFNC;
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
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public EBNCEDAHMCJ Clone()
	{
		return new EBNCEDAHMCJ(this);
	}

	[DebuggerNonUserCode]
	public EBNCEDAHMCJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(EBNCEDAHMCJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EBNCEDAHMCJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EBNCEDAHMCJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HADLJHNHFNC != 0)
			{
				HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}
}
