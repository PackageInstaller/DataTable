using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KJDGBJGCCEG : FNJFJGIKAEC, IMessage<KJDGBJGCCEG>, IMessage, IEquatable<KJDGBJGCCEG>, IDeepCloneable<KJDGBJGCCEG>
{
	private static readonly MessageParser<KJDGBJGCCEG> MMNJJHHIGGP = new MessageParser<KJDGBJGCCEG>(() => new KJDGBJGCCEG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LBCJJNBGBPO = 2;

	private uint HPCJCDKPHHL;

	public const int JKDPKMGMCJA = 3;

	private static readonly FieldCodec<uint> BGCBCMIAAOH = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> BDIGMNLMKHE = new RepeatedField<uint>();

	public const int BFBHLFEHJLP = 4;

	private uint OPACHBFFCGP;

	public const int MJCECLKAAJK = 5;

	private uint LDGAKPEEAFH;

	[DebuggerNonUserCode]
	public static MessageParser<KJDGBJGCCEG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSeriesQuestReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LDAEOACEHHM
	{
		get
		{
			return HPCJCDKPHHL;
		}
		set
		{
			HPCJCDKPHHL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> AFBNLMPLONE => BDIGMNLMKHE;

	[DebuggerNonUserCode]
	public uint OBFOKDJLIDJ
	{
		get
		{
			return OPACHBFFCGP;
		}
		set
		{
			OPACHBFFCGP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint INNKIBGILFJ
	{
		get
		{
			return LDGAKPEEAFH;
		}
		set
		{
			LDGAKPEEAFH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DADJNKCPEJC => LDAEOACEHHM;

	public RepeatedField<uint> BJHDDFBCDBN => AFBNLMPLONE;

	public uint JNFJBLIFJKB => OBFOKDJLIDJ;

	public uint DNBADKPPECF => INNKIBGILFJ;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LDAEOACEHHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LDAEOACEHHM);
		}
		BDIGMNLMKHE.WriteTo(PIDKCNDGKEF, BGCBCMIAAOH);
		if (OBFOKDJLIDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OBFOKDJLIDJ);
		}
		if (INNKIBGILFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(INNKIBGILFJ);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(KJDGBJGCCEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (LDAEOACEHHM != FAGMGGJEEDO.LDAEOACEHHM)
		{
			return false;
		}
		if (!BDIGMNLMKHE.Equals(FAGMGGJEEDO.BDIGMNLMKHE))
		{
			return false;
		}
		if (OBFOKDJLIDJ != FAGMGGJEEDO.OBFOKDJLIDJ)
		{
			return false;
		}
		if (INNKIBGILFJ != FAGMGGJEEDO.INNKIBGILFJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KJDGBJGCCEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LDAEOACEHHM != 0)
			{
				LDAEOACEHHM = FAGMGGJEEDO.LDAEOACEHHM;
			}
			BDIGMNLMKHE.Add(FAGMGGJEEDO.BDIGMNLMKHE);
			if (FAGMGGJEEDO.OBFOKDJLIDJ != 0)
			{
				OBFOKDJLIDJ = FAGMGGJEEDO.OBFOKDJLIDJ;
			}
			if (FAGMGGJEEDO.INNKIBGILFJ != 0)
			{
				INNKIBGILFJ = FAGMGGJEEDO.INNKIBGILFJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public KJDGBJGCCEG Clone()
	{
		return new KJDGBJGCCEG(this);
	}

	[DebuggerNonUserCode]
	public KJDGBJGCCEG()
	{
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
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LDAEOACEHHM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDAEOACEHHM);
		}
		num += BDIGMNLMKHE.CalculateSize(BGCBCMIAAOH);
		if (OBFOKDJLIDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBFOKDJLIDJ);
		}
		if (INNKIBGILFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(INNKIBGILFJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KJDGBJGCCEG);
	}

	[DebuggerNonUserCode]
	public KJDGBJGCCEG(KJDGBJGCCEG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HPCJCDKPHHL = FAGMGGJEEDO.HPCJCDKPHHL;
		BDIGMNLMKHE = FAGMGGJEEDO.BDIGMNLMKHE.Clone();
		OPACHBFFCGP = FAGMGGJEEDO.OPACHBFFCGP;
		LDGAKPEEAFH = FAGMGGJEEDO.LDGAKPEEAFH;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LDAEOACEHHM != 0)
		{
			num ^= LDAEOACEHHM.GetHashCode();
		}
		num ^= BDIGMNLMKHE.GetHashCode();
		if (OBFOKDJLIDJ != 0)
		{
			num ^= OBFOKDJLIDJ.GetHashCode();
		}
		if (INNKIBGILFJ != 0)
		{
			num ^= INNKIBGILFJ.GetHashCode();
		}
		return num;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LDAEOACEHHM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				BDIGMNLMKHE.AddEntriesFrom(NJLELAOLJLP, BGCBCMIAAOH);
				break;
			case 32u:
				OBFOKDJLIDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				INNKIBGILFJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
