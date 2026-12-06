using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IAIFOCOKFKP : FNJFJGIKAEC, IMessage<IAIFOCOKFKP>, IMessage, IEquatable<IAIFOCOKFKP>, IDeepCloneable<IAIFOCOKFKP>
{
	private static readonly MessageParser<IAIFOCOKFKP> MMNJJHHIGGP = new MessageParser<IAIFOCOKFKP>(() => new IAIFOCOKFKP());

	public const int PPEOADLFBHG = 1;

	private uint ILLNCNILOCD;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IAIFOCOKFKP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonEntryReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint DDAFIKMCAIK
	{
		get
		{
			return ILLNCNILOCD;
		}
		set
		{
			ILLNCNILOCD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IAIFOCOKFKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DDAFIKMCAIK != 0)
			{
				DDAFIKMCAIK = FAGMGGJEEDO.DDAFIKMCAIK;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DDAFIKMCAIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDAFIKMCAIK);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	public override long GetID()
	{
		return DDAFIKMCAIK;
	}

	[DebuggerNonUserCode]
	public IAIFOCOKFKP Clone()
	{
		return new IAIFOCOKFKP(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(IAIFOCOKFKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DDAFIKMCAIK != FAGMGGJEEDO.DDAFIKMCAIK)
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
	public IAIFOCOKFKP(IAIFOCOKFKP FAGMGGJEEDO)
		: this()
	{
		ILLNCNILOCD = FAGMGGJEEDO.ILLNCNILOCD;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public IAIFOCOKFKP()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DDAFIKMCAIK != 0)
		{
			num ^= DDAFIKMCAIK.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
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
				DDAFIKMCAIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IAIFOCOKFKP);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (DDAFIKMCAIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DDAFIKMCAIK);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}
}
