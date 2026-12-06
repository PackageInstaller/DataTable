using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HJCNDGDHBAI : FNJFJGIKAEC, IMessage<HJCNDGDHBAI>, IMessage, IEquatable<HJCNDGDHBAI>, IDeepCloneable<HJCNDGDHBAI>
{
	private static readonly MessageParser<HJCNDGDHBAI> MMNJJHHIGGP = new MessageParser<HJCNDGDHBAI>(() => new HJCNDGDHBAI());

	public const int OEHOIPAKFDO = 1;

	private uint HHMHEAEIJNC;

	public const int EKJEKMCIOOH = 2;

	private static readonly FieldCodec<uint> LFPCNLILOFN = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LIIHLGMNBHJ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HJCNDGDHBAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitComboReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KNBIGFFGJJF
	{
		get
		{
			return HHMHEAEIJNC;
		}
		set
		{
			HHMHEAEIJNC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PDMKPKOJOFD => LIIHLGMNBHJ;

	[DebuggerNonUserCode]
	public HJCNDGDHBAI Clone()
	{
		return new HJCNDGDHBAI(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HJCNDGDHBAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KNBIGFFGJJF != 0)
			{
				KNBIGFFGJJF = FAGMGGJEEDO.KNBIGFFGJJF;
			}
			LIIHLGMNBHJ.Add(FAGMGGJEEDO.LIIHLGMNBHJ);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KNBIGFFGJJF != 0)
		{
			num ^= KNBIGFFGJJF.GetHashCode();
		}
		return num ^ LIIHLGMNBHJ.GetHashCode();
	}

	public override long GetID()
	{
		return KNBIGFFGJJF;
	}

	[DebuggerNonUserCode]
	public HJCNDGDHBAI(HJCNDGDHBAI FAGMGGJEEDO)
		: this()
	{
		HHMHEAEIJNC = FAGMGGJEEDO.HHMHEAEIJNC;
		LIIHLGMNBHJ = FAGMGGJEEDO.LIIHLGMNBHJ.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KNBIGFFGJJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KNBIGFFGJJF);
		}
		LIIHLGMNBHJ.WriteTo(PIDKCNDGKEF, LFPCNLILOFN);
	}

	[DebuggerNonUserCode]
	public bool Equals(HJCNDGDHBAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KNBIGFFGJJF != FAGMGGJEEDO.KNBIGFFGJJF)
		{
			return false;
		}
		if (!LIIHLGMNBHJ.Equals(FAGMGGJEEDO.LIIHLGMNBHJ))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KNBIGFFGJJF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNBIGFFGJJF);
		}
		return num + LIIHLGMNBHJ.CalculateSize(LFPCNLILOFN);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HJCNDGDHBAI);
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
				KNBIGFFGJJF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				LIIHLGMNBHJ.AddEntriesFrom(NJLELAOLJLP, LFPCNLILOFN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public HJCNDGDHBAI()
	{
	}
}
