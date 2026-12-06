using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ONABBPKOJDB : FNJFJGIKAEC, IMessage<ONABBPKOJDB>, IMessage, IEquatable<ONABBPKOJDB>, IDeepCloneable<ONABBPKOJDB>
{
	private static readonly MessageParser<ONABBPKOJDB> MMNJJHHIGGP = new MessageParser<ONABBPKOJDB>(() => new ONABBPKOJDB());

	public const int AJEELKEBKOM = 1;

	private uint HGJDICMMJOP;

	public const int PFEOLANIEIO = 2;

	private static readonly FieldCodec<uint> DFCLDLOKEMK = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> OLIPKAMPHLN = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ONABBPKOJDB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeDialogueReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MBKJMJBEAHI
	{
		get
		{
			return HGJDICMMJOP;
		}
		set
		{
			HGJDICMMJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> ACKKEJFBADC => OLIPKAMPHLN;

	[DebuggerNonUserCode]
	public ONABBPKOJDB Clone()
	{
		return new ONABBPKOJDB(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MBKJMJBEAHI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBKJMJBEAHI);
		}
		return num + OLIPKAMPHLN.CalculateSize(DFCLDLOKEMK);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MBKJMJBEAHI != 0)
		{
			num ^= MBKJMJBEAHI.GetHashCode();
		}
		return num ^ OLIPKAMPHLN.GetHashCode();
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
				MBKJMJBEAHI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				OLIPKAMPHLN.AddEntriesFrom(NJLELAOLJLP, DFCLDLOKEMK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MBKJMJBEAHI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MBKJMJBEAHI);
		}
		OLIPKAMPHLN.WriteTo(PIDKCNDGKEF, DFCLDLOKEMK);
	}

	public override long GetID()
	{
		return MBKJMJBEAHI;
	}

	[DebuggerNonUserCode]
	public ONABBPKOJDB(ONABBPKOJDB FAGMGGJEEDO)
		: this()
	{
		HGJDICMMJOP = FAGMGGJEEDO.HGJDICMMJOP;
		OLIPKAMPHLN = FAGMGGJEEDO.OLIPKAMPHLN.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(ONABBPKOJDB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MBKJMJBEAHI != FAGMGGJEEDO.MBKJMJBEAHI)
		{
			return false;
		}
		if (!OLIPKAMPHLN.Equals(FAGMGGJEEDO.OLIPKAMPHLN))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ONABBPKOJDB);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ONABBPKOJDB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MBKJMJBEAHI != 0)
			{
				MBKJMJBEAHI = FAGMGGJEEDO.MBKJMJBEAHI;
			}
			OLIPKAMPHLN.Add(FAGMGGJEEDO.OLIPKAMPHLN);
		}
	}

	[DebuggerNonUserCode]
	public ONABBPKOJDB()
	{
	}
}
