using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EDDDHJBMMMP : FNJFJGIKAEC, IMessage<EDDDHJBMMMP>, IMessage, IEquatable<EDDDHJBMMMP>, IDeepCloneable<EDDDHJBMMMP>
{
	private static readonly MessageParser<EDDDHJBMMMP> MMNJJHHIGGP = new MessageParser<EDDDHJBMMMP>(() => new EDDDHJBMMMP());

	public const int CLJOAFDMCBB = 1;

	private uint DBGAODFHNAA;

	public const int MEKHACHLAGF = 2;

	private static readonly FieldCodec<uint> LAPIKFBEOBA = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> MNLDCBAGAKL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EDDDHJBMMMP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbySelfieActionReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BLIEGIBHCGJ
	{
		get
		{
			return DBGAODFHNAA;
		}
		set
		{
			DBGAODFHNAA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> LJEJOEMNIPO => MNLDCBAGAKL;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BLIEGIBHCGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BLIEGIBHCGJ);
		}
		MNLDCBAGAKL.WriteTo(PIDKCNDGKEF, LAPIKFBEOBA);
	}

	public override long GetID()
	{
		return BLIEGIBHCGJ;
	}

	[DebuggerNonUserCode]
	public EDDDHJBMMMP(EDDDHJBMMMP FAGMGGJEEDO)
		: this()
	{
		DBGAODFHNAA = FAGMGGJEEDO.DBGAODFHNAA;
		MNLDCBAGAKL = FAGMGGJEEDO.MNLDCBAGAKL.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BLIEGIBHCGJ != 0)
		{
			num ^= BLIEGIBHCGJ.GetHashCode();
		}
		return num ^ MNLDCBAGAKL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EDDDHJBMMMP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BLIEGIBHCGJ != 0)
			{
				BLIEGIBHCGJ = FAGMGGJEEDO.BLIEGIBHCGJ;
			}
			MNLDCBAGAKL.Add(FAGMGGJEEDO.MNLDCBAGAKL);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EDDDHJBMMMP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BLIEGIBHCGJ != FAGMGGJEEDO.BLIEGIBHCGJ)
		{
			return false;
		}
		if (!MNLDCBAGAKL.Equals(FAGMGGJEEDO.MNLDCBAGAKL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EDDDHJBMMMP()
	{
	}

	[DebuggerNonUserCode]
	public EDDDHJBMMMP Clone()
	{
		return new EDDDHJBMMMP(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EDDDHJBMMMP);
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
				BLIEGIBHCGJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				MNLDCBAGAKL.AddEntriesFrom(NJLELAOLJLP, LAPIKFBEOBA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BLIEGIBHCGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLIEGIBHCGJ);
		}
		return num + MNLDCBAGAKL.CalculateSize(LAPIKFBEOBA);
	}
}
