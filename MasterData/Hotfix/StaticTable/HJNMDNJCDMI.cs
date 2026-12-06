using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HJNMDNJCDMI : FNJFJGIKAEC, IMessage<HJNMDNJCDMI>, IMessage, IEquatable<HJNMDNJCDMI>, IDeepCloneable<HJNMDNJCDMI>
{
	private static readonly MessageParser<HJNMDNJCDMI> MMNJJHHIGGP = new MessageParser<HJNMDNJCDMI>(() => new HJNMDNJCDMI());

	public const int FDKHLMIMDFN = 1;

	private uint KNMOEHPGIFE;

	public const int LKMFBFFEDAK = 2;

	private static readonly FieldCodec<uint> BLFAHEALEDJ = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JIBLHLBHOCC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HJNMDNJCDMI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AuditionStageReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GICFPAGICGE => JIBLHLBHOCC;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HJNMDNJCDMI);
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				JIBLHLBHOCC.AddEntriesFrom(NJLELAOLJLP, BLFAHEALEDJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HJNMDNJCDMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			JIBLHLBHOCC.Add(FAGMGGJEEDO.JIBLHLBHOCC);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		JIBLHLBHOCC.WriteTo(PIDKCNDGKEF, BLFAHEALEDJ);
	}

	[DebuggerNonUserCode]
	public HJNMDNJCDMI(HJNMDNJCDMI FAGMGGJEEDO)
		: this()
	{
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC.Clone();
	}

	[DebuggerNonUserCode]
	public HJNMDNJCDMI Clone()
	{
		return new HJNMDNJCDMI(this);
	}

	public override long GetID()
	{
		return NIGNAOPNOIE;
	}

	[DebuggerNonUserCode]
	public bool Equals(HJNMDNJCDMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (!JIBLHLBHOCC.Equals(FAGMGGJEEDO.JIBLHLBHOCC))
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
	public int CalculateSize()
	{
		int num = 0;
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		return num + JIBLHLBHOCC.CalculateSize(BLFAHEALEDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		return num ^ JIBLHLBHOCC.GetHashCode();
	}

	[DebuggerNonUserCode]
	public HJNMDNJCDMI()
	{
	}
}
