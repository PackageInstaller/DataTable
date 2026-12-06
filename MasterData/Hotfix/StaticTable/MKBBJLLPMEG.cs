using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MKBBJLLPMEG : FNJFJGIKAEC, IMessage<MKBBJLLPMEG>, IMessage, IEquatable<MKBBJLLPMEG>, IDeepCloneable<MKBBJLLPMEG>
{
	private static readonly MessageParser<MKBBJLLPMEG> MMNJJHHIGGP = new MessageParser<MKBBJLLPMEG>(() => new MKBBJLLPMEG());

	public const int OLPPEBKGNOB = 1;

	private int LCHBIDNJBKP;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MKBBJLLPMEG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspTalentReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int LHNKFCFEPCO
	{
		get
		{
			return LCHBIDNJBKP;
		}
		set
		{
			LCHBIDNJBKP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LHNKFCFEPCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LHNKFCFEPCO);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public MKBBJLLPMEG()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LHNKFCFEPCO != 0)
		{
			num ^= LHNKFCFEPCO.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MKBBJLLPMEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LHNKFCFEPCO != 0)
			{
				LHNKFCFEPCO = FAGMGGJEEDO.LHNKFCFEPCO;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MKBBJLLPMEG);
	}

	[DebuggerNonUserCode]
	public MKBBJLLPMEG(MKBBJLLPMEG FAGMGGJEEDO)
		: this()
	{
		LCHBIDNJBKP = FAGMGGJEEDO.LCHBIDNJBKP;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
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
				LHNKFCFEPCO = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MKBBJLLPMEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LHNKFCFEPCO != FAGMGGJEEDO.LHNKFCFEPCO)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return LHNKFCFEPCO;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LHNKFCFEPCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(LHNKFCFEPCO);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MKBBJLLPMEG Clone()
	{
		return new MKBBJLLPMEG(this);
	}
}
