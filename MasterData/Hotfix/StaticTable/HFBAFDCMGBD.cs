using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HFBAFDCMGBD : FNJFJGIKAEC, IMessage<HFBAFDCMGBD>, IMessage, IEquatable<HFBAFDCMGBD>, IDeepCloneable<HFBAFDCMGBD>
{
	private static readonly MessageParser<HFBAFDCMGBD> MMNJJHHIGGP = new MessageParser<HFBAFDCMGBD>(() => new HFBAFDCMGBD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FKGONPEBNEP = 2;

	private static readonly MapField<uint, uint>.Codec CBLHBHIENOP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 18u);

	private readonly MapField<uint, uint> PGGLFEKAPON = new MapField<uint, uint>();

	public const int GKLIOGEFGCF = 3;

	private static readonly MapField<uint, uint>.Codec PMCGIDJKALE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> LAIOMNEPMFJ = new MapField<uint, uint>();

	public const int IKPOKHFAOML = 4;

	private static readonly MapField<uint, uint>.Codec FJBDFIPHKKJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> BMIPJMCIMNM = new MapField<uint, uint>();

	public const int LACGPMPMAJC = 5;

	private static readonly MapField<uint, uint>.Codec MKPFBKGFCHH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> DIOMLIJEICJ = new MapField<uint, uint>();

	public const int NPJPKBLOABD = 6;

	private static readonly MapField<uint, uint>.Codec FHJNICABCEJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> MBGALGJGMNB = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HFBAFDCMGBD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeMapReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MapField<uint, uint> DFNBAFDNAFI => PGGLFEKAPON;

	[DebuggerNonUserCode]
	public MapField<uint, uint> IMGIMCCAHEI => LAIOMNEPMFJ;

	[DebuggerNonUserCode]
	public MapField<uint, uint> AOIFLEIODCI => BMIPJMCIMNM;

	[DebuggerNonUserCode]
	public MapField<uint, uint> NBHACPBPPCI => DIOMLIJEICJ;

	[DebuggerNonUserCode]
	public MapField<uint, uint> IIAPNONPEFE => MBGALGJGMNB;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public MapField<uint, uint> IMBMCDOCLFE => DFNBAFDNAFI;

	public MapField<uint, uint> CBNKAIFDNLH => IMGIMCCAHEI;

	public MapField<uint, uint> FIBPFHBMILK => AOIFLEIODCI;

	public MapField<uint, uint> PJGFBPLEMOJ => NBHACPBPPCI;

	public MapField<uint, uint> EGEEEKEHNMO => IIAPNONPEFE;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += PGGLFEKAPON.CalculateSize(CBLHBHIENOP);
		num += LAIOMNEPMFJ.CalculateSize(PMCGIDJKALE);
		num += BMIPJMCIMNM.CalculateSize(FJBDFIPHKKJ);
		num += DIOMLIJEICJ.CalculateSize(MKPFBKGFCHH);
		return num + MBGALGJGMNB.CalculateSize(FHJNICABCEJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(HFBAFDCMGBD FAGMGGJEEDO)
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
		if (!DFNBAFDNAFI.Equals(FAGMGGJEEDO.DFNBAFDNAFI))
		{
			return false;
		}
		if (!IMGIMCCAHEI.Equals(FAGMGGJEEDO.IMGIMCCAHEI))
		{
			return false;
		}
		if (!AOIFLEIODCI.Equals(FAGMGGJEEDO.AOIFLEIODCI))
		{
			return false;
		}
		if (!NBHACPBPPCI.Equals(FAGMGGJEEDO.NBHACPBPPCI))
		{
			return false;
		}
		if (!IIAPNONPEFE.Equals(FAGMGGJEEDO.IIAPNONPEFE))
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

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HFBAFDCMGBD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			PGGLFEKAPON.Add(FAGMGGJEEDO.PGGLFEKAPON);
			LAIOMNEPMFJ.Add(FAGMGGJEEDO.LAIOMNEPMFJ);
			BMIPJMCIMNM.Add(FAGMGGJEEDO.BMIPJMCIMNM);
			DIOMLIJEICJ.Add(FAGMGGJEEDO.DIOMLIJEICJ);
			MBGALGJGMNB.Add(FAGMGGJEEDO.MBGALGJGMNB);
		}
	}

	[DebuggerNonUserCode]
	public HFBAFDCMGBD()
	{
	}

	[DebuggerNonUserCode]
	public HFBAFDCMGBD(HFBAFDCMGBD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PGGLFEKAPON = FAGMGGJEEDO.PGGLFEKAPON.Clone();
		LAIOMNEPMFJ = FAGMGGJEEDO.LAIOMNEPMFJ.Clone();
		BMIPJMCIMNM = FAGMGGJEEDO.BMIPJMCIMNM.Clone();
		DIOMLIJEICJ = FAGMGGJEEDO.DIOMLIJEICJ.Clone();
		MBGALGJGMNB = FAGMGGJEEDO.MBGALGJGMNB.Clone();
	}

	[DebuggerNonUserCode]
	public HFBAFDCMGBD Clone()
	{
		return new HFBAFDCMGBD(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		PGGLFEKAPON.WriteTo(PIDKCNDGKEF, CBLHBHIENOP);
		LAIOMNEPMFJ.WriteTo(PIDKCNDGKEF, PMCGIDJKALE);
		BMIPJMCIMNM.WriteTo(PIDKCNDGKEF, FJBDFIPHKKJ);
		DIOMLIJEICJ.WriteTo(PIDKCNDGKEF, MKPFBKGFCHH);
		MBGALGJGMNB.WriteTo(PIDKCNDGKEF, FHJNICABCEJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= DFNBAFDNAFI.GetHashCode();
		num ^= IMGIMCCAHEI.GetHashCode();
		num ^= AOIFLEIODCI.GetHashCode();
		num ^= NBHACPBPPCI.GetHashCode();
		return num ^ IIAPNONPEFE.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HFBAFDCMGBD);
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
			case 18u:
				PGGLFEKAPON.AddEntriesFrom(NJLELAOLJLP, CBLHBHIENOP);
				break;
			case 26u:
				LAIOMNEPMFJ.AddEntriesFrom(NJLELAOLJLP, PMCGIDJKALE);
				break;
			case 34u:
				BMIPJMCIMNM.AddEntriesFrom(NJLELAOLJLP, FJBDFIPHKKJ);
				break;
			case 42u:
				DIOMLIJEICJ.AddEntriesFrom(NJLELAOLJLP, MKPFBKGFCHH);
				break;
			case 50u:
				MBGALGJGMNB.AddEntriesFrom(NJLELAOLJLP, FHJNICABCEJ);
				break;
			}
		}
	}
}
