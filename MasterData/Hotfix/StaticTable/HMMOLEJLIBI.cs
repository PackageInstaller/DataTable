using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HMMOLEJLIBI : FNJFJGIKAEC, IMessage<HMMOLEJLIBI>, IMessage, IEquatable<HMMOLEJLIBI>, IDeepCloneable<HMMOLEJLIBI>
{
	private static readonly MessageParser<HMMOLEJLIBI> MMNJJHHIGGP = new MessageParser<HMMOLEJLIBI>(() => new HMMOLEJLIBI());

	public const int EBPKCGOHPKD = 1;

	private uint ADIGBNCLOPB;

	public const int KOBPLCHKMEH = 2;

	private static readonly FieldCodec<uint> BGBFDBFKAAP = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> HKPAGMNFIAO = new RepeatedField<uint>();

	public const int LGJGEALGIBK = 3;

	private static readonly FieldCodec<uint> ECOFOPBJGDK = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> JCGGNJMJEHE = new RepeatedField<uint>();

	public const int EBBMEAIFNOL = 4;

	private static readonly FieldCodec<uint> HLANLFNEKDG = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> BMGEPDBPBBM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HMMOLEJLIBI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EquipPlanReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PHDMPPPPJEF => HKPAGMNFIAO;

	[DebuggerNonUserCode]
	public RepeatedField<uint> OOPCDMFNNIE => JCGGNJMJEHE;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ANNLMAGEEPN => BMGEPDBPBBM;

	public uint JCBIJCJMMHJ => PFINJNBFBFG;

	public RepeatedField<uint> MOPGBDEGJPA => PHDMPPPPJEF;

	public RepeatedField<uint> CFPDINLKEEA => OOPCDMFNNIE;

	public RepeatedField<uint> FEKIGIELLEH => ANNLMAGEEPN;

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
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				HKPAGMNFIAO.AddEntriesFrom(NJLELAOLJLP, BGBFDBFKAAP);
				break;
			case 24u:
			case 26u:
				JCGGNJMJEHE.AddEntriesFrom(NJLELAOLJLP, ECOFOPBJGDK);
				break;
			case 32u:
			case 34u:
				BMGEPDBPBBM.AddEntriesFrom(NJLELAOLJLP, HLANLFNEKDG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public HMMOLEJLIBI(HMMOLEJLIBI FAGMGGJEEDO)
		: this()
	{
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		HKPAGMNFIAO = FAGMGGJEEDO.HKPAGMNFIAO.Clone();
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE.Clone();
		BMGEPDBPBBM = FAGMGGJEEDO.BMGEPDBPBBM.Clone();
	}

	[DebuggerNonUserCode]
	public HMMOLEJLIBI()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		num ^= HKPAGMNFIAO.GetHashCode();
		num ^= JCGGNJMJEHE.GetHashCode();
		return num ^ BMGEPDBPBBM.GetHashCode();
	}

	public override long GetID()
	{
		return PFINJNBFBFG;
	}

	[DebuggerNonUserCode]
	public HMMOLEJLIBI Clone()
	{
		return new HMMOLEJLIBI(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HMMOLEJLIBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PFINJNBFBFG != 0)
			{
				PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
			}
			HKPAGMNFIAO.Add(FAGMGGJEEDO.HKPAGMNFIAO);
			JCGGNJMJEHE.Add(FAGMGGJEEDO.JCGGNJMJEHE);
			BMGEPDBPBBM.Add(FAGMGGJEEDO.BMGEPDBPBBM);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(HMMOLEJLIBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (!HKPAGMNFIAO.Equals(FAGMGGJEEDO.HKPAGMNFIAO))
		{
			return false;
		}
		if (!JCGGNJMJEHE.Equals(FAGMGGJEEDO.JCGGNJMJEHE))
		{
			return false;
		}
		if (!BMGEPDBPBBM.Equals(FAGMGGJEEDO.BMGEPDBPBBM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		num += HKPAGMNFIAO.CalculateSize(BGBFDBFKAAP);
		num += JCGGNJMJEHE.CalculateSize(ECOFOPBJGDK);
		return num + BMGEPDBPBBM.CalculateSize(HLANLFNEKDG);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		HKPAGMNFIAO.WriteTo(PIDKCNDGKEF, BGBFDBFKAAP);
		JCGGNJMJEHE.WriteTo(PIDKCNDGKEF, ECOFOPBJGDK);
		BMGEPDBPBBM.WriteTo(PIDKCNDGKEF, HLANLFNEKDG);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HMMOLEJLIBI);
	}
}
