using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CLCJGFIDCEL : FNJFJGIKAEC, IMessage<CLCJGFIDCEL>, IMessage, IEquatable<CLCJGFIDCEL>, IDeepCloneable<CLCJGFIDCEL>
{
	private static readonly MessageParser<CLCJGFIDCEL> MMNJJHHIGGP = new MessageParser<CLCJGFIDCEL>(() => new CLCJGFIDCEL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int DOGCGOEHEJP = 3;

	private uint AMHGHDNFHPJ;

	public const int CPMDCCDGEOE = 4;

	private static readonly FieldCodec<uint> GCDKDPPICFI = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> GMFDFEDADGB = new RepeatedField<uint>();

	public const int CENPAHLDIBN = 5;

	private uint EEBFAEAAHJP;

	[DebuggerNonUserCode]
	public static MessageParser<CLCJGFIDCEL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ExclusiveWeaponAttachmentReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NCOHJEOJKMJ
	{
		get
		{
			return AMHGHDNFHPJ;
		}
		set
		{
			AMHGHDNFHPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JECGNLBOHDK => GMFDFEDADGB;

	[DebuggerNonUserCode]
	public uint GGBBIKPLCDC
	{
		get
		{
			return EEBFAEAAHJP;
		}
		set
		{
			EEBFAEAAHJP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint FMJHIGHOPMK => NCOHJEOJKMJ;

	public RepeatedField<uint> GGPDMOCONEJ => JECGNLBOHDK;

	public uint JIDIJNPHNEI => GGBBIKPLCDC;

	[DebuggerNonUserCode]
	public CLCJGFIDCEL Clone()
	{
		return new CLCJGFIDCEL(this);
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NCOHJEOJKMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				GMFDFEDADGB.AddEntriesFrom(NJLELAOLJLP, GCDKDPPICFI);
				break;
			case 40u:
				GGBBIKPLCDC = NJLELAOLJLP.ReadUInt32();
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (NCOHJEOJKMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NCOHJEOJKMJ);
		}
		GMFDFEDADGB.WriteTo(PIDKCNDGKEF, GCDKDPPICFI);
		if (GGBBIKPLCDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GGBBIKPLCDC);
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (NCOHJEOJKMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCOHJEOJKMJ);
		}
		num += GMFDFEDADGB.CalculateSize(GCDKDPPICFI);
		if (GGBBIKPLCDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GGBBIKPLCDC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(CLCJGFIDCEL FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (NCOHJEOJKMJ != FAGMGGJEEDO.NCOHJEOJKMJ)
		{
			return false;
		}
		if (!GMFDFEDADGB.Equals(FAGMGGJEEDO.GMFDFEDADGB))
		{
			return false;
		}
		if (GGBBIKPLCDC != FAGMGGJEEDO.GGBBIKPLCDC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CLCJGFIDCEL(CLCJGFIDCEL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		AMHGHDNFHPJ = FAGMGGJEEDO.AMHGHDNFHPJ;
		GMFDFEDADGB = FAGMGGJEEDO.GMFDFEDADGB.Clone();
		EEBFAEAAHJP = FAGMGGJEEDO.EEBFAEAAHJP;
	}

	[DebuggerNonUserCode]
	public CLCJGFIDCEL()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (NCOHJEOJKMJ != 0)
		{
			num ^= NCOHJEOJKMJ.GetHashCode();
		}
		num ^= GMFDFEDADGB.GetHashCode();
		if (GGBBIKPLCDC != 0)
		{
			num ^= GGBBIKPLCDC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CLCJGFIDCEL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CLCJGFIDCEL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.NCOHJEOJKMJ != 0)
			{
				NCOHJEOJKMJ = FAGMGGJEEDO.NCOHJEOJKMJ;
			}
			GMFDFEDADGB.Add(FAGMGGJEEDO.GMFDFEDADGB);
			if (FAGMGGJEEDO.GGBBIKPLCDC != 0)
			{
				GGBBIKPLCDC = FAGMGGJEEDO.GGBBIKPLCDC;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
