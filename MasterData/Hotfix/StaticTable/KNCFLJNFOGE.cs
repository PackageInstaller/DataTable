using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KNCFLJNFOGE : FNJFJGIKAEC, IMessage<KNCFLJNFOGE>, IMessage, IEquatable<KNCFLJNFOGE>, IDeepCloneable<KNCFLJNFOGE>
{
	private static readonly MessageParser<KNCFLJNFOGE> MMNJJHHIGGP = new MessageParser<KNCFLJNFOGE>(() => new KNCFLJNFOGE());

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int FGLBPGIOFDM = 2;

	private static readonly FieldCodec<uint> HPLLLOCIEAN = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> KAAHDHPBBDI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KNCFLJNFOGE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDarkovLootReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DDJBFOIOGCC => KAAHDHPBBDI;

	[DebuggerNonUserCode]
	public void MergeFrom(KNCFLJNFOGE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			KAAHDHPBBDI.Add(FAGMGGJEEDO.KAAHDHPBBDI);
		}
	}

	[DebuggerNonUserCode]
	public KNCFLJNFOGE Clone()
	{
		return new KNCFLJNFOGE(this);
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				KAAHDHPBBDI.AddEntriesFrom(NJLELAOLJLP, HPLLLOCIEAN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		KAAHDHPBBDI.WriteTo(PIDKCNDGKEF, HPLLLOCIEAN);
	}

	[DebuggerNonUserCode]
	public bool Equals(KNCFLJNFOGE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (!KAAHDHPBBDI.Equals(FAGMGGJEEDO.KAAHDHPBBDI))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KNCFLJNFOGE()
	{
	}

	public override long GetID()
	{
		return NEHAAJCANMG;
	}

	[DebuggerNonUserCode]
	public KNCFLJNFOGE(KNCFLJNFOGE FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		KAAHDHPBBDI = FAGMGGJEEDO.KAAHDHPBBDI.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		return num ^ KAAHDHPBBDI.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		return num + KAAHDHPBBDI.CalculateSize(HPLLLOCIEAN);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KNCFLJNFOGE);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
