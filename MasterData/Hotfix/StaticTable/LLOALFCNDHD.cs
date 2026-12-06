using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LLOALFCNDHD : FNJFJGIKAEC, IMessage<LLOALFCNDHD>, IMessage, IEquatable<LLOALFCNDHD>, IDeepCloneable<LLOALFCNDHD>
{
	private static readonly MessageParser<LLOALFCNDHD> MMNJJHHIGGP = new MessageParser<LLOALFCNDHD>(() => new LLOALFCNDHD());

	public const int KIMGIBOPKNH = 1;

	private uint IAFEAACLHCK;

	public const int LKMFBFFEDAK = 2;

	private static readonly FieldCodec<uint> BLFAHEALEDJ = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JIBLHLBHOCC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LLOALFCNDHD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => IwannaStageReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EKHBJHLEMNL
	{
		get
		{
			return IAFEAACLHCK;
		}
		set
		{
			IAFEAACLHCK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GICFPAGICGE => JIBLHLBHOCC;

	[DebuggerNonUserCode]
	public void MergeFrom(LLOALFCNDHD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EKHBJHLEMNL != 0)
			{
				EKHBJHLEMNL = FAGMGGJEEDO.EKHBJHLEMNL;
			}
			JIBLHLBHOCC.Add(FAGMGGJEEDO.JIBLHLBHOCC);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LLOALFCNDHD Clone()
	{
		return new LLOALFCNDHD(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LLOALFCNDHD);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EKHBJHLEMNL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKHBJHLEMNL);
		}
		return num + JIBLHLBHOCC.CalculateSize(BLFAHEALEDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(LLOALFCNDHD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EKHBJHLEMNL != FAGMGGJEEDO.EKHBJHLEMNL)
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
				EKHBJHLEMNL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				JIBLHLBHOCC.AddEntriesFrom(NJLELAOLJLP, BLFAHEALEDJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EKHBJHLEMNL != 0)
		{
			num ^= EKHBJHLEMNL.GetHashCode();
		}
		return num ^ JIBLHLBHOCC.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EKHBJHLEMNL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EKHBJHLEMNL);
		}
		JIBLHLBHOCC.WriteTo(PIDKCNDGKEF, BLFAHEALEDJ);
	}

	[DebuggerNonUserCode]
	public LLOALFCNDHD(LLOALFCNDHD FAGMGGJEEDO)
		: this()
	{
		IAFEAACLHCK = FAGMGGJEEDO.IAFEAACLHCK;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC.Clone();
	}

	[DebuggerNonUserCode]
	public LLOALFCNDHD()
	{
	}

	public override long GetID()
	{
		return EKHBJHLEMNL;
	}
}
