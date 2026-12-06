using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HOIMOEGODPK : FNJFJGIKAEC, IMessage<HOIMOEGODPK>, IMessage, IEquatable<HOIMOEGODPK>, IDeepCloneable<HOIMOEGODPK>
{
	private static readonly MessageParser<HOIMOEGODPK> MMNJJHHIGGP = new MessageParser<HOIMOEGODPK>(() => new HOIMOEGODPK());

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int KDHKLEGOGKI = 2;

	private static readonly FieldCodec<uint> PJLBDILPGGL = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> CKMKDJLLOOL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HOIMOEGODPK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2BattleDescReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BAJFFCLNGAF => CKMKDJLLOOL;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public RepeatedField<uint> NPHBMKNGMID => BAJFFCLNGAF;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(HOIMOEGODPK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (!CKMKDJLLOOL.Equals(FAGMGGJEEDO.CKMKDJLLOOL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public HOIMOEGODPK(HOIMOEGODPK FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		CKMKDJLLOOL = FAGMGGJEEDO.CKMKDJLLOOL.Clone();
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				CKMKDJLLOOL.AddEntriesFrom(NJLELAOLJLP, PJLBDILPGGL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		CKMKDJLLOOL.WriteTo(PIDKCNDGKEF, PJLBDILPGGL);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		return num + CKMKDJLLOOL.CalculateSize(PJLBDILPGGL);
	}

	[DebuggerNonUserCode]
	public HOIMOEGODPK()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		return num ^ CKMKDJLLOOL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HOIMOEGODPK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HOIMOEGODPK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			CKMKDJLLOOL.Add(FAGMGGJEEDO.CKMKDJLLOOL);
		}
	}

	public override long GetID()
	{
		return GICFPAGICGE;
	}

	[DebuggerNonUserCode]
	public HOIMOEGODPK Clone()
	{
		return new HOIMOEGODPK(this);
	}
}
