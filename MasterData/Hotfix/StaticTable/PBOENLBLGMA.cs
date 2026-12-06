using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PBOENLBLGMA : FNJFJGIKAEC, IMessage<PBOENLBLGMA>, IMessage, IEquatable<PBOENLBLGMA>, IDeepCloneable<PBOENLBLGMA>
{
	private static readonly MessageParser<PBOENLBLGMA> MMNJJHHIGGP = new MessageParser<PBOENLBLGMA>(() => new PBOENLBLGMA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EKIKEFIKCAJ = 2;

	private static readonly FieldCodec<double> HHNCGFKLBBF = FieldCodec.ForDouble(18u);

	private readonly RepeatedField<double> GAFCECJMPLB = new RepeatedField<double>();

	public const int BGKOLIOFAJK = 3;

	private static readonly FieldCodec<double> MFKDFKPNECJ = FieldCodec.ForDouble(26u);

	private readonly RepeatedField<double> LFNJFGIMFHM = new RepeatedField<double>();

	[DebuggerNonUserCode]
	public static MessageParser<PBOENLBLGMA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDarkovBadgeUniformReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<double> NHOIFJNFBBJ => GAFCECJMPLB;

	[DebuggerNonUserCode]
	public RepeatedField<double> MBBACMGANGM => LFNJFGIMFHM;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<double> CIFGCLAPDHI => NHOIFJNFBBJ;

	public RepeatedField<double> LLKOLAIIBDB => MBBACMGANGM;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += GAFCECJMPLB.CalculateSize(HHNCGFKLBBF);
		return num + LFNJFGIMFHM.CalculateSize(MFKDFKPNECJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(PBOENLBLGMA FAGMGGJEEDO)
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
		if (!GAFCECJMPLB.Equals(FAGMGGJEEDO.GAFCECJMPLB))
		{
			return false;
		}
		if (!LFNJFGIMFHM.Equals(FAGMGGJEEDO.LFNJFGIMFHM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public PBOENLBLGMA Clone()
	{
		return new PBOENLBLGMA(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		GAFCECJMPLB.WriteTo(PIDKCNDGKEF, HHNCGFKLBBF);
		LFNJFGIMFHM.WriteTo(PIDKCNDGKEF, MFKDFKPNECJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PBOENLBLGMA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			GAFCECJMPLB.Add(FAGMGGJEEDO.GAFCECJMPLB);
			LFNJFGIMFHM.Add(FAGMGGJEEDO.LFNJFGIMFHM);
		}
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
			case 17u:
			case 18u:
				GAFCECJMPLB.AddEntriesFrom(NJLELAOLJLP, HHNCGFKLBBF);
				break;
			case 25u:
			case 26u:
				LFNJFGIMFHM.AddEntriesFrom(NJLELAOLJLP, MFKDFKPNECJ);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= GAFCECJMPLB.GetHashCode();
		return num ^ LFNJFGIMFHM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public PBOENLBLGMA(PBOENLBLGMA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GAFCECJMPLB = FAGMGGJEEDO.GAFCECJMPLB.Clone();
		LFNJFGIMFHM = FAGMGGJEEDO.LFNJFGIMFHM.Clone();
	}

	[DebuggerNonUserCode]
	public PBOENLBLGMA()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PBOENLBLGMA);
	}
}
