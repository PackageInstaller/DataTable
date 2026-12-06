using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IJGKBHEBJDN : FNJFJGIKAEC, IMessage<IJGKBHEBJDN>, IMessage, IEquatable<IJGKBHEBJDN>, IDeepCloneable<IJGKBHEBJDN>
{
	private static readonly MessageParser<IJGKBHEBJDN> MMNJJHHIGGP = new MessageParser<IJGKBHEBJDN>(() => new IJGKBHEBJDN());

	public const int CMMFHHFLDFE = 1;

	private uint IOCGOBLDNOB;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IJGKBHEBJDN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponModShowReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MFCPLPCDJOK
	{
		get
		{
			return IOCGOBLDNOB;
		}
		set
		{
			IOCGOBLDNOB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public IJGKBHEBJDN()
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
				MFCPLPCDJOK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IJGKBHEBJDN);
	}

	[DebuggerNonUserCode]
	public IJGKBHEBJDN(IJGKBHEBJDN FAGMGGJEEDO)
		: this()
	{
		IOCGOBLDNOB = FAGMGGJEEDO.IOCGOBLDNOB;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(IJGKBHEBJDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MFCPLPCDJOK != FAGMGGJEEDO.MFCPLPCDJOK)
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
	public void MergeFrom(IJGKBHEBJDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MFCPLPCDJOK != 0)
			{
				MFCPLPCDJOK = FAGMGGJEEDO.MFCPLPCDJOK;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MFCPLPCDJOK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFCPLPCDJOK);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MFCPLPCDJOK != 0)
		{
			num ^= MFCPLPCDJOK.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	public override long GetID()
	{
		return MFCPLPCDJOK;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MFCPLPCDJOK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MFCPLPCDJOK);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public IJGKBHEBJDN Clone()
	{
		return new IJGKBHEBJDN(this);
	}
}
