using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KNIOEIAIJNI : FNJFJGIKAEC, IMessage<KNIOEIAIJNI>, IMessage, IEquatable<KNIOEIAIJNI>, IDeepCloneable<KNIOEIAIJNI>
{
	private static readonly MessageParser<KNIOEIAIJNI> MMNJJHHIGGP = new MessageParser<KNIOEIAIJNI>(() => new KNIOEIAIJNI());

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int AKHKEHGPHOI = 2;

	private uint AMLBKGNHFEK;

	public const int OBINEADKPKA = 3;

	private static readonly FieldCodec<uint> BIIOMBONHPJ = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> EEPKKLFPLCJ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KNIOEIAIJNI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SandboxBossBattleScoreReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BGFDAEPILFP
	{
		get
		{
			return AMLBKGNHFEK;
		}
		set
		{
			AMLBKGNHFEK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CEIIOJGHBMB => EEPKKLFPLCJ;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint GKHDCEDMCNH => BGFDAEPILFP;

	public RepeatedField<uint> PGKEDALCCNF => CEIIOJGHBMB;

	[DebuggerNonUserCode]
	public bool Equals(KNIOEIAIJNI FAGMGGJEEDO)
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
		if (BGFDAEPILFP != FAGMGGJEEDO.BGFDAEPILFP)
		{
			return false;
		}
		if (!EEPKKLFPLCJ.Equals(FAGMGGJEEDO.EEPKKLFPLCJ))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (BGFDAEPILFP != 0)
		{
			num ^= BGFDAEPILFP.GetHashCode();
		}
		return num ^ EEPKKLFPLCJ.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KNIOEIAIJNI()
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BGFDAEPILFP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				EEPKKLFPLCJ.AddEntriesFrom(NJLELAOLJLP, BIIOMBONHPJ);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (BGFDAEPILFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BGFDAEPILFP);
		}
		EEPKKLFPLCJ.WriteTo(PIDKCNDGKEF, BIIOMBONHPJ);
	}

	[DebuggerNonUserCode]
	public KNIOEIAIJNI Clone()
	{
		return new KNIOEIAIJNI(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KNIOEIAIJNI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KNIOEIAIJNI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.BGFDAEPILFP != 0)
			{
				BGFDAEPILFP = FAGMGGJEEDO.BGFDAEPILFP;
			}
			EEPKKLFPLCJ.Add(FAGMGGJEEDO.EEPKKLFPLCJ);
		}
	}

	[DebuggerNonUserCode]
	public KNIOEIAIJNI(KNIOEIAIJNI FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		AMLBKGNHFEK = FAGMGGJEEDO.AMLBKGNHFEK;
		EEPKKLFPLCJ = FAGMGGJEEDO.EEPKKLFPLCJ.Clone();
	}

	public override long GetID()
	{
		return GICFPAGICGE;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (BGFDAEPILFP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BGFDAEPILFP);
		}
		return num + EEPKKLFPLCJ.CalculateSize(BIIOMBONHPJ);
	}
}
