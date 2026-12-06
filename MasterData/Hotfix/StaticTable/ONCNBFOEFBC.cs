using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ONCNBFOEFBC : FNJFJGIKAEC, IMessage<ONCNBFOEFBC>, IMessage, IEquatable<ONCNBFOEFBC>, IDeepCloneable<ONCNBFOEFBC>
{
	private static readonly MessageParser<ONCNBFOEFBC> MMNJJHHIGGP = new MessageParser<ONCNBFOEFBC>(() => new ONCNBFOEFBC());

	public const int OAHBOIHFGID = 1;

	private uint BICKHKBBNGF;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ONCNBFOEFBC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RogueChapterCofigReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KCMEANHBLBM
	{
		get
		{
			return BICKHKBBNGF;
		}
		set
		{
			BICKHKBBNGF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ONCNBFOEFBC);
	}

	[DebuggerNonUserCode]
	public bool Equals(ONCNBFOEFBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KCMEANHBLBM != FAGMGGJEEDO.KCMEANHBLBM)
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
	public ONCNBFOEFBC()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KCMEANHBLBM != 0)
		{
			num ^= KCMEANHBLBM.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KCMEANHBLBM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KCMEANHBLBM);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public ONCNBFOEFBC(ONCNBFOEFBC FAGMGGJEEDO)
		: this()
	{
		BICKHKBBNGF = FAGMGGJEEDO.BICKHKBBNGF;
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
				KCMEANHBLBM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public ONCNBFOEFBC Clone()
	{
		return new ONCNBFOEFBC(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KCMEANHBLBM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KCMEANHBLBM);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ONCNBFOEFBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KCMEANHBLBM != 0)
			{
				KCMEANHBLBM = FAGMGGJEEDO.KCMEANHBLBM;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	public override long GetID()
	{
		return KCMEANHBLBM;
	}
}
