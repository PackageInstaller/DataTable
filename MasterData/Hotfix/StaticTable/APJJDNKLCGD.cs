using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class APJJDNKLCGD : FNJFJGIKAEC, IMessage<APJJDNKLCGD>, IMessage, IEquatable<APJJDNKLCGD>, IDeepCloneable<APJJDNKLCGD>
{
	private static readonly MessageParser<APJJDNKLCGD> MMNJJHHIGGP = new MessageParser<APJJDNKLCGD>(() => new APJJDNKLCGD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IIKELDLOOFM = 2;

	private uint IHHBEMMENOH;

	public const int HEJDNPFJAJD = 3;

	private static readonly FieldCodec<uint> KDGDFGHDFGC = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> OMGJGEFHFGD = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<APJJDNKLCGD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DailyRewardGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BAAFFGEDLBK => OMGJGEFHFGD;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public RepeatedField<uint> EMPMEEGDDMO => BAAFFGEDLBK;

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
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				OMGJGEFHFGD.AddEntriesFrom(NJLELAOLJLP, KDGDFGHDFGC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		return num + OMGJGEFHFGD.CalculateSize(KDGDFGHDFGC);
	}

	[DebuggerNonUserCode]
	public APJJDNKLCGD(APJJDNKLCGD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		OMGJGEFHFGD = FAGMGGJEEDO.OMGJGEFHFGD.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as APJJDNKLCGD);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(APJJDNKLCGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
			{
				IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
			}
			OMGJGEFHFGD.Add(FAGMGGJEEDO.OMGJGEFHFGD);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		return num ^ OMGJGEFHFGD.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(APJJDNKLCGD FAGMGGJEEDO)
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
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (!OMGJGEFHFGD.Equals(FAGMGGJEEDO.OMGJGEFHFGD))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		OMGJGEFHFGD.WriteTo(PIDKCNDGKEF, KDGDFGHDFGC);
	}

	[DebuggerNonUserCode]
	public APJJDNKLCGD()
	{
	}

	[DebuggerNonUserCode]
	public APJJDNKLCGD Clone()
	{
		return new APJJDNKLCGD(this);
	}
}
