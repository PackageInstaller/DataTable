using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BHFEBIIJJEC : FNJFJGIKAEC, IMessage<BHFEBIIJJEC>, IMessage, IEquatable<BHFEBIIJJEC>, IDeepCloneable<BHFEBIIJJEC>
{
	private static readonly MessageParser<BHFEBIIJJEC> MMNJJHHIGGP = new MessageParser<BHFEBIIJJEC>(() => new BHFEBIIJJEC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FMHMCJBHDFE = 2;

	private uint LOCEMOIDIOG;

	public const int KDNDIOKOEIB = 3;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int IIJLMANDBCK = 4;

	private static readonly MapField<uint, uint>.Codec EDJFHGKBPGB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> OJKCAECCLBH = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BHFEBIIJJEC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattlepassTeamReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PMJOOFNCDFA
	{
		get
		{
			return LOCEMOIDIOG;
		}
		set
		{
			LOCEMOIDIOG = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public MapField<uint, uint> JENONGBFPIO => OJKCAECCLBH;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CMAEJDFPKHC => PMJOOFNCDFA;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public MapField<uint, uint> FLJJFIHABDC => JENONGBFPIO;

	[DebuggerNonUserCode]
	public BHFEBIIJJEC Clone()
	{
		return new BHFEBIIJJEC(this);
	}

	[DebuggerNonUserCode]
	public BHFEBIIJJEC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BHFEBIIJJEC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PMJOOFNCDFA != 0)
			{
				PMJOOFNCDFA = FAGMGGJEEDO.PMJOOFNCDFA;
			}
			CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
			OJKCAECCLBH.Add(FAGMGGJEEDO.OJKCAECCLBH);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(BHFEBIIJJEC FAGMGGJEEDO)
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
		if (PMJOOFNCDFA != FAGMGGJEEDO.PMJOOFNCDFA)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (!JENONGBFPIO.Equals(FAGMGGJEEDO.JENONGBFPIO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public BHFEBIIJJEC(BHFEBIIJJEC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LOCEMOIDIOG = FAGMGGJEEDO.LOCEMOIDIOG;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		OJKCAECCLBH = FAGMGGJEEDO.OJKCAECCLBH.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PMJOOFNCDFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMJOOFNCDFA);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		return num + OJKCAECCLBH.CalculateSize(EDJFHGKBPGB);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PMJOOFNCDFA != 0)
		{
			num ^= PMJOOFNCDFA.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		return num ^ JENONGBFPIO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BHFEBIIJJEC);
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
				PMJOOFNCDFA = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 34u:
				OJKCAECCLBH.AddEntriesFrom(NJLELAOLJLP, EDJFHGKBPGB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PMJOOFNCDFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PMJOOFNCDFA);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		OJKCAECCLBH.WriteTo(PIDKCNDGKEF, EDJFHGKBPGB);
	}
}
