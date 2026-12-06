using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MEJPCIAKJNM : FNJFJGIKAEC, IMessage<MEJPCIAKJNM>, IMessage, IEquatable<MEJPCIAKJNM>, IDeepCloneable<MEJPCIAKJNM>
{
	private static readonly MessageParser<MEJPCIAKJNM> MMNJJHHIGGP = new MessageParser<MEJPCIAKJNM>(() => new MEJPCIAKJNM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LLEHIKGPOCD = 2;

	private JPKBLHJDOAI GKJLPCLILHK;

	public const int PJMPDLNKPPL = 3;

	private JPKBLHJDOAI HNBNGENGGEP;

	public const int MBKDANLEPDK = 4;

	private static readonly FieldCodec<uint> ACDMCCKALPC = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> GCMIOPOCHGH = new RepeatedField<uint>();

	public const int DOFINGGKJLP = 5;

	private static readonly MapField<uint, uint>.Codec LPEMKNDHDEB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> AOLNCLONOLG = new MapField<uint, uint>();

	public const int GHIFCDEOIPI = 6;

	private static readonly MapField<uint, uint>.Codec JELOJMDKCAF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> LOFEHIOIAPB = new MapField<uint, uint>();

	public const int AEGDDOBDNJG = 7;

	private static readonly MapField<uint, uint>.Codec GGFHOEBLGNG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> GKFMGGICPMA = new MapField<uint, uint>();

	public const int CKKJNFPOIEF = 8;

	private static readonly FieldCodec<uint> PPBOGNKIBCN = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> DEMNKNDBLGH = new RepeatedField<uint>();

	public const int DPOIHIFCOKL = 9;

	private uint CAFDCMIPLLK;

	[DebuggerNonUserCode]
	public static MessageParser<MEJPCIAKJNM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DevelopProductReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI BFKGDFKGNDA
	{
		get
		{
			return GKJLPCLILHK;
		}
		set
		{
			GKJLPCLILHK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HGLIMNLBAEB
	{
		get
		{
			return HNBNGENGGEP;
		}
		set
		{
			HNBNGENGGEP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NLCEOGLCJCH => GCMIOPOCHGH;

	[DebuggerNonUserCode]
	public MapField<uint, uint> JGCMEDKEPIC => AOLNCLONOLG;

	[DebuggerNonUserCode]
	public MapField<uint, uint> GMGJFNHJEEC => LOFEHIOIAPB;

	[DebuggerNonUserCode]
	public MapField<uint, uint> MEJJHPFBAHJ => GKFMGGICPMA;

	[DebuggerNonUserCode]
	public RepeatedField<uint> AMAINBNGKAK => DEMNKNDBLGH;

	[DebuggerNonUserCode]
	public uint DAKEHBGLHCD
	{
		get
		{
			return CAFDCMIPLLK;
		}
		set
		{
			CAFDCMIPLLK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI IIFHIPEFKBH => BFKGDFKGNDA;

	public JPKBLHJDOAI AOGCOBJPBNN => HGLIMNLBAEB;

	public RepeatedField<uint> PAPJDGEPNMB => NLCEOGLCJCH;

	public MapField<uint, uint> FALMGHEFDMH => JGCMEDKEPIC;

	public MapField<uint, uint> MKNJKLJBBBO => GMGJFNHJEEC;

	public MapField<uint, uint> BLCNHCAAKGK => MEJJHPFBAHJ;

	public RepeatedField<uint> FJPEDDJOIPP => AMAINBNGKAK;

	public uint ACBNAICBKLB => DAKEHBGLHCD;

	[DebuggerNonUserCode]
	public void MergeFrom(MEJPCIAKJNM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.GKJLPCLILHK != null)
		{
			if (GKJLPCLILHK == null)
			{
				GKJLPCLILHK = new JPKBLHJDOAI();
			}
			BFKGDFKGNDA.MergeFrom(FAGMGGJEEDO.BFKGDFKGNDA);
		}
		if (FAGMGGJEEDO.HNBNGENGGEP != null)
		{
			if (HNBNGENGGEP == null)
			{
				HNBNGENGGEP = new JPKBLHJDOAI();
			}
			HGLIMNLBAEB.MergeFrom(FAGMGGJEEDO.HGLIMNLBAEB);
		}
		GCMIOPOCHGH.Add(FAGMGGJEEDO.GCMIOPOCHGH);
		AOLNCLONOLG.Add(FAGMGGJEEDO.AOLNCLONOLG);
		LOFEHIOIAPB.Add(FAGMGGJEEDO.LOFEHIOIAPB);
		GKFMGGICPMA.Add(FAGMGGJEEDO.GKFMGGICPMA);
		DEMNKNDBLGH.Add(FAGMGGJEEDO.DEMNKNDBLGH);
		if (FAGMGGJEEDO.DAKEHBGLHCD != 0)
		{
			DAKEHBGLHCD = FAGMGGJEEDO.DAKEHBGLHCD;
		}
	}

	[DebuggerNonUserCode]
	public MEJPCIAKJNM(MEJPCIAKJNM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BFKGDFKGNDA = ((FAGMGGJEEDO.GKJLPCLILHK != null) ? FAGMGGJEEDO.BFKGDFKGNDA.Clone() : null);
		HGLIMNLBAEB = ((FAGMGGJEEDO.HNBNGENGGEP != null) ? FAGMGGJEEDO.HGLIMNLBAEB.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH.Clone();
		AOLNCLONOLG = FAGMGGJEEDO.AOLNCLONOLG.Clone();
		LOFEHIOIAPB = FAGMGGJEEDO.LOFEHIOIAPB.Clone();
		GKFMGGICPMA = FAGMGGJEEDO.GKFMGGICPMA.Clone();
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH.Clone();
		CAFDCMIPLLK = FAGMGGJEEDO.CAFDCMIPLLK;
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
		if (GKJLPCLILHK != null)
		{
			num ^= BFKGDFKGNDA.GetHashCode();
		}
		if (HNBNGENGGEP != null)
		{
			num ^= HGLIMNLBAEB.GetHashCode();
		}
		num ^= GCMIOPOCHGH.GetHashCode();
		num ^= JGCMEDKEPIC.GetHashCode();
		num ^= GMGJFNHJEEC.GetHashCode();
		num ^= MEJJHPFBAHJ.GetHashCode();
		num ^= DEMNKNDBLGH.GetHashCode();
		if (DAKEHBGLHCD != 0)
		{
			num ^= DAKEHBGLHCD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MEJPCIAKJNM Clone()
	{
		return new MEJPCIAKJNM(this);
	}

	[DebuggerNonUserCode]
	public MEJPCIAKJNM()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GKJLPCLILHK != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BFKGDFKGNDA);
		}
		if (HNBNGENGGEP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(HGLIMNLBAEB);
		}
		GCMIOPOCHGH.WriteTo(PIDKCNDGKEF, ACDMCCKALPC);
		AOLNCLONOLG.WriteTo(PIDKCNDGKEF, LPEMKNDHDEB);
		LOFEHIOIAPB.WriteTo(PIDKCNDGKEF, JELOJMDKCAF);
		GKFMGGICPMA.WriteTo(PIDKCNDGKEF, GGFHOEBLGNG);
		DEMNKNDBLGH.WriteTo(PIDKCNDGKEF, PPBOGNKIBCN);
		if (DAKEHBGLHCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(DAKEHBGLHCD);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MEJPCIAKJNM);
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
				if (GKJLPCLILHK == null)
				{
					GKJLPCLILHK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GKJLPCLILHK);
				break;
			case 26u:
				if (HNBNGENGGEP == null)
				{
					HNBNGENGGEP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HNBNGENGGEP);
				break;
			case 32u:
			case 34u:
				GCMIOPOCHGH.AddEntriesFrom(NJLELAOLJLP, ACDMCCKALPC);
				break;
			case 42u:
				AOLNCLONOLG.AddEntriesFrom(NJLELAOLJLP, LPEMKNDHDEB);
				break;
			case 50u:
				LOFEHIOIAPB.AddEntriesFrom(NJLELAOLJLP, JELOJMDKCAF);
				break;
			case 58u:
				GKFMGGICPMA.AddEntriesFrom(NJLELAOLJLP, GGFHOEBLGNG);
				break;
			case 64u:
			case 66u:
				DEMNKNDBLGH.AddEntriesFrom(NJLELAOLJLP, PPBOGNKIBCN);
				break;
			case 72u:
				DAKEHBGLHCD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MEJPCIAKJNM FAGMGGJEEDO)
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
		if (!object.Equals(BFKGDFKGNDA, FAGMGGJEEDO.BFKGDFKGNDA))
		{
			return false;
		}
		if (!object.Equals(HGLIMNLBAEB, FAGMGGJEEDO.HGLIMNLBAEB))
		{
			return false;
		}
		if (!GCMIOPOCHGH.Equals(FAGMGGJEEDO.GCMIOPOCHGH))
		{
			return false;
		}
		if (!JGCMEDKEPIC.Equals(FAGMGGJEEDO.JGCMEDKEPIC))
		{
			return false;
		}
		if (!GMGJFNHJEEC.Equals(FAGMGGJEEDO.GMGJFNHJEEC))
		{
			return false;
		}
		if (!MEJJHPFBAHJ.Equals(FAGMGGJEEDO.MEJJHPFBAHJ))
		{
			return false;
		}
		if (!DEMNKNDBLGH.Equals(FAGMGGJEEDO.DEMNKNDBLGH))
		{
			return false;
		}
		if (DAKEHBGLHCD != FAGMGGJEEDO.DAKEHBGLHCD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GKJLPCLILHK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BFKGDFKGNDA);
		}
		if (HNBNGENGGEP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HGLIMNLBAEB);
		}
		num += GCMIOPOCHGH.CalculateSize(ACDMCCKALPC);
		num += AOLNCLONOLG.CalculateSize(LPEMKNDHDEB);
		num += LOFEHIOIAPB.CalculateSize(JELOJMDKCAF);
		num += GKFMGGICPMA.CalculateSize(GGFHOEBLGNG);
		num += DEMNKNDBLGH.CalculateSize(PPBOGNKIBCN);
		if (DAKEHBGLHCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DAKEHBGLHCD);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
