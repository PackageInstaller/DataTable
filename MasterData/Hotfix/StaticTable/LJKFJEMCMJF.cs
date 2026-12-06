using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LJKFJEMCMJF : FNJFJGIKAEC, IMessage<LJKFJEMCMJF>, IMessage, IEquatable<LJKFJEMCMJF>, IDeepCloneable<LJKFJEMCMJF>
{
	private static readonly MessageParser<LJKFJEMCMJF> MMNJJHHIGGP = new MessageParser<LJKFJEMCMJF>(() => new LJKFJEMCMJF());

	public const int MINENHPEAEA = 1;

	private uint CBJCEKMGAIJ;

	public const int BNKKNAFEJLO = 2;

	private static readonly FieldCodec<uint> PJLILCJPJDO = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> ICFBKCJAPOK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LJKFJEMCMJF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FitnessgameLevelReflection.Descriptor.MessageTypes.get_Item(2);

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
	public RepeatedField<uint> KJCIKGFCDEP => ICFBKCJAPOK;

	[DebuggerNonUserCode]
	public bool Equals(LJKFJEMCMJF FAGMGGJEEDO)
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
		if (!ICFBKCJAPOK.Equals(FAGMGGJEEDO.ICFBKCJAPOK))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return HADLJHNHFNC;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LJKFJEMCMJF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HADLJHNHFNC != 0)
			{
				HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
			}
			ICFBKCJAPOK.Add(FAGMGGJEEDO.ICFBKCJAPOK);
		}
	}

	[DebuggerNonUserCode]
	public LJKFJEMCMJF(LJKFJEMCMJF FAGMGGJEEDO)
		: this()
	{
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		ICFBKCJAPOK = FAGMGGJEEDO.ICFBKCJAPOK.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		return num + ICFBKCJAPOK.CalculateSize(PJLILCJPJDO);
	}

	[DebuggerNonUserCode]
	public LJKFJEMCMJF Clone()
	{
		return new LJKFJEMCMJF(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		return num ^ ICFBKCJAPOK.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJKFJEMCMJF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		ICFBKCJAPOK.WriteTo(PIDKCNDGKEF, PJLILCJPJDO);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LJKFJEMCMJF()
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
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				ICFBKCJAPOK.AddEntriesFrom(NJLELAOLJLP, PJLILCJPJDO);
				break;
			}
		}
	}
}
