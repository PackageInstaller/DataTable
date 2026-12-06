using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ANMNJLEFDIB : FNJFJGIKAEC, IMessage<ANMNJLEFDIB>, IMessage, IEquatable<ANMNJLEFDIB>, IDeepCloneable<ANMNJLEFDIB>
{
	private static readonly MessageParser<ANMNJLEFDIB> MMNJJHHIGGP = new MessageParser<ANMNJLEFDIB>(() => new ANMNJLEFDIB());

	public const int HCADNPFCBOA = 1;

	private uint KJHDPMEKIEL;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ANMNJLEFDIB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MissionAffixReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NHPBMHOLNIJ
	{
		get
		{
			return KJHDPMEKIEL;
		}
		set
		{
			KJHDPMEKIEL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ANMNJLEFDIB);
	}

	[DebuggerNonUserCode]
	public ANMNJLEFDIB()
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
				NHPBMHOLNIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	public override long GetID()
	{
		return NHPBMHOLNIJ;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ANMNJLEFDIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NHPBMHOLNIJ != 0)
			{
				NHPBMHOLNIJ = FAGMGGJEEDO.NHPBMHOLNIJ;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ANMNJLEFDIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NHPBMHOLNIJ != FAGMGGJEEDO.NHPBMHOLNIJ)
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
	public ANMNJLEFDIB(ANMNJLEFDIB FAGMGGJEEDO)
		: this()
	{
		KJHDPMEKIEL = FAGMGGJEEDO.KJHDPMEKIEL;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NHPBMHOLNIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NHPBMHOLNIJ);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NHPBMHOLNIJ != 0)
		{
			num ^= NHPBMHOLNIJ.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NHPBMHOLNIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHPBMHOLNIJ);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public ANMNJLEFDIB Clone()
	{
		return new ANMNJLEFDIB(this);
	}
}
