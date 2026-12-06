using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CCMKOLKFCPP : FNJFJGIKAEC, IMessage<CCMKOLKFCPP>, IMessage, IEquatable<CCMKOLKFCPP>, IDeepCloneable<CCMKOLKFCPP>
{
	private static readonly MessageParser<CCMKOLKFCPP> MMNJJHHIGGP = new MessageParser<CCMKOLKFCPP>(() => new CCMKOLKFCPP());

	public const int MDMOLDFFMIJ = 1;

	private uint MIKPNECJENM;

	public const int LCCPONNLFDL = 2;

	private static readonly FieldCodec<uint> DKBFFHNJCEB = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> GGFGHKEDIDM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<CCMKOLKFCPP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimRecipeMaterialReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint IAJNLAOGADE
	{
		get
		{
			return MIKPNECJENM;
		}
		set
		{
			MIKPNECJENM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PJANDAKLMFD => GGFGHKEDIDM;

	[DebuggerNonUserCode]
	public CCMKOLKFCPP(CCMKOLKFCPP FAGMGGJEEDO)
		: this()
	{
		MIKPNECJENM = FAGMGGJEEDO.MIKPNECJENM;
		GGFGHKEDIDM = FAGMGGJEEDO.GGFGHKEDIDM.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CCMKOLKFCPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IAJNLAOGADE != 0)
			{
				IAJNLAOGADE = FAGMGGJEEDO.IAJNLAOGADE;
			}
			GGFGHKEDIDM.Add(FAGMGGJEEDO.GGFGHKEDIDM);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IAJNLAOGADE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IAJNLAOGADE);
		}
		return num + GGFGHKEDIDM.CalculateSize(DKBFFHNJCEB);
	}

	[DebuggerNonUserCode]
	public CCMKOLKFCPP()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IAJNLAOGADE != 0)
		{
			num ^= IAJNLAOGADE.GetHashCode();
		}
		return num ^ GGFGHKEDIDM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(CCMKOLKFCPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IAJNLAOGADE != FAGMGGJEEDO.IAJNLAOGADE)
		{
			return false;
		}
		if (!GGFGHKEDIDM.Equals(FAGMGGJEEDO.GGFGHKEDIDM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (IAJNLAOGADE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IAJNLAOGADE);
		}
		GGFGHKEDIDM.WriteTo(PIDKCNDGKEF, DKBFFHNJCEB);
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
				IAJNLAOGADE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				GGFGHKEDIDM.AddEntriesFrom(NJLELAOLJLP, DKBFFHNJCEB);
				break;
			}
		}
	}

	public override long GetID()
	{
		return IAJNLAOGADE;
	}

	[DebuggerNonUserCode]
	public CCMKOLKFCPP Clone()
	{
		return new CCMKOLKFCPP(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CCMKOLKFCPP);
	}
}
