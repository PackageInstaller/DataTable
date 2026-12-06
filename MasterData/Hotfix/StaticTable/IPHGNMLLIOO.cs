using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IPHGNMLLIOO : FNJFJGIKAEC, IMessage<IPHGNMLLIOO>, IMessage, IEquatable<IPHGNMLLIOO>, IDeepCloneable<IPHGNMLLIOO>
{
	private static readonly MessageParser<IPHGNMLLIOO> MMNJJHHIGGP = new MessageParser<IPHGNMLLIOO>(() => new IPHGNMLLIOO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CJOKEFPOMHJ = 2;

	private int BIMEECJDGOA;

	public const int HAHJCKNALJB = 3;

	private JPKBLHJDOAI MLDGNPGHBOP;

	public const int JNIJGHJLBBB = 4;

	private JPKBLHJDOAI OMKJHKHJKOF;

	public const int BBAJMGBDFAM = 5;

	private string EOALPDICNKB = "";

	public const int AJKGKDBEBPO = 6;

	private string ALHFLMEADNE = "";

	public const int KCNIBJHKEFO = 7;

	private JPKBLHJDOAI EAJGBLPMFOM;

	public const int FBHJFMPKFJI = 8;

	private AHLIHGAKJPJ LECGHCBBJJC;

	public const int NKCNDHGMJID = 9;

	private uint HHFHMMBGFEP;

	public const int ICFCBCLBCDB = 10;

	private static readonly FieldCodec<uint> BGBKAHEKBHN = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> BAADFJLAPGG = new RepeatedField<uint>();

	public const int JMFAFICKMPD = 11;

	private static readonly FieldCodec<uint> GJHDGNMMNFB = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> BPMOMKKHBBN = new RepeatedField<uint>();

	public const int NDNDFIOCFLA = 12;

	private static readonly FieldCodec<uint> KOCBOAPJMJP = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> HDBPNGFFJOK = new RepeatedField<uint>();

	public const int KAJOLHMDONN = 13;

	private uint NNJEOGABENH;

	public const int FDKADEFGDEG = 14;

	private uint NEOFHHFBBGN;

	public const int BBNPGKGCLOI = 15;

	private static readonly MapField<uint, uint>.Codec CELEKBAPNJI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 122u);

	private readonly MapField<uint, uint> OOBKFNHDNDC = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IPHGNMLLIOO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeeklyShopEventReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MOPDJGFLEAJ
	{
		get
		{
			return BIMEECJDGOA;
		}
		set
		{
			BIMEECJDGOA = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ABLCKAODLNM
	{
		get
		{
			return MLDGNPGHBOP;
		}
		set
		{
			MLDGNPGHBOP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MIBEELFOELK
	{
		get
		{
			return OMKJHKHJKOF;
		}
		set
		{
			OMKJHKHJKOF = value;
		}
	}

	[DebuggerNonUserCode]
	public string BHIGKJKNBGJ
	{
		get
		{
			return EOALPDICNKB;
		}
		set
		{
			EOALPDICNKB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MDNKNAPHCKE
	{
		get
		{
			return ALHFLMEADNE;
		}
		set
		{
			ALHFLMEADNE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HJHABJLIDPO
	{
		get
		{
			return EAJGBLPMFOM;
		}
		set
		{
			EAJGBLPMFOM = value;
		}
	}

	[DebuggerNonUserCode]
	public AHLIHGAKJPJ JJEIJPAPPME
	{
		get
		{
			return LECGHCBBJJC;
		}
		set
		{
			LECGHCBBJJC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NHLLGNICDAD
	{
		get
		{
			return HHFHMMBGFEP;
		}
		set
		{
			HHFHMMBGFEP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> LHHHHMMODEB => BAADFJLAPGG;

	[DebuggerNonUserCode]
	public RepeatedField<uint> BNMAEKLCHLD => BPMOMKKHBBN;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ODMGAMKHBCC => HDBPNGFFJOK;

	[DebuggerNonUserCode]
	public uint CHPDNDLODBJ
	{
		get
		{
			return NNJEOGABENH;
		}
		set
		{
			NNJEOGABENH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BFKFPABMKIH
	{
		get
		{
			return NEOFHHFBBGN;
		}
		set
		{
			NEOFHHFBBGN = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> GEAJNEJHBKI => OOBKFNHDNDC;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int GNFADNMGKFA => MOPDJGFLEAJ;

	public JPKBLHJDOAI OBDIMOACNBE => ABLCKAODLNM;

	public JPKBLHJDOAI JKMBNMKMHMA => MIBEELFOELK;

	public string LMNHBHMNIDB => BHIGKJKNBGJ;

	public string BAEFOCHPGJM => MDNKNAPHCKE;

	public JPKBLHJDOAI FODCPHJECNI => HJHABJLIDPO;

	public AHLIHGAKJPJ ONGNCEJOLOF => JJEIJPAPPME;

	public uint ILGPMICBHJD => NHLLGNICDAD;

	public RepeatedField<uint> NBBICDGOOJE => LHHHHMMODEB;

	public RepeatedField<uint> FNBHBLFGJND => BNMAEKLCHLD;

	public RepeatedField<uint> HGJLBOKJBHD => ODMGAMKHBCC;

	public uint FHNNJAMBFBI => CHPDNDLODBJ;

	public uint LLIBEEMIDDB => BFKFPABMKIH;

	public MapField<uint, uint> ENCKBCJBFGD => GEAJNEJHBKI;

	[DebuggerNonUserCode]
	public IPHGNMLLIOO()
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MOPDJGFLEAJ = NJLELAOLJLP.ReadInt32();
				break;
			case 26u:
				if (MLDGNPGHBOP == null)
				{
					MLDGNPGHBOP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MLDGNPGHBOP);
				break;
			case 34u:
				if (OMKJHKHJKOF == null)
				{
					OMKJHKHJKOF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OMKJHKHJKOF);
				break;
			case 42u:
				BHIGKJKNBGJ = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				MDNKNAPHCKE = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				if (EAJGBLPMFOM == null)
				{
					EAJGBLPMFOM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAJGBLPMFOM);
				break;
			case 64u:
				LECGHCBBJJC = (AHLIHGAKJPJ)NJLELAOLJLP.ReadEnum();
				break;
			case 72u:
				NHLLGNICDAD = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
			case 82u:
				BAADFJLAPGG.AddEntriesFrom(NJLELAOLJLP, BGBKAHEKBHN);
				break;
			case 88u:
			case 90u:
				BPMOMKKHBBN.AddEntriesFrom(NJLELAOLJLP, GJHDGNMMNFB);
				break;
			case 96u:
			case 98u:
				HDBPNGFFJOK.AddEntriesFrom(NJLELAOLJLP, KOCBOAPJMJP);
				break;
			case 104u:
				CHPDNDLODBJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				BFKFPABMKIH = NJLELAOLJLP.ReadUInt32();
				break;
			case 122u:
				OOBKFNHDNDC.AddEntriesFrom(NJLELAOLJLP, CELEKBAPNJI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPHGNMLLIOO);
	}

	[DebuggerNonUserCode]
	public IPHGNMLLIOO(IPHGNMLLIOO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIMEECJDGOA = FAGMGGJEEDO.BIMEECJDGOA;
		ABLCKAODLNM = ((FAGMGGJEEDO.MLDGNPGHBOP != null) ? FAGMGGJEEDO.ABLCKAODLNM.Clone() : null);
		MIBEELFOELK = ((FAGMGGJEEDO.OMKJHKHJKOF != null) ? FAGMGGJEEDO.MIBEELFOELK.Clone() : null);
		EOALPDICNKB = FAGMGGJEEDO.EOALPDICNKB;
		ALHFLMEADNE = FAGMGGJEEDO.ALHFLMEADNE;
		HJHABJLIDPO = ((FAGMGGJEEDO.EAJGBLPMFOM != null) ? FAGMGGJEEDO.HJHABJLIDPO.Clone() : null);
		LECGHCBBJJC = FAGMGGJEEDO.LECGHCBBJJC;
		HHFHMMBGFEP = FAGMGGJEEDO.HHFHMMBGFEP;
		BAADFJLAPGG = FAGMGGJEEDO.BAADFJLAPGG.Clone();
		BPMOMKKHBBN = FAGMGGJEEDO.BPMOMKKHBBN.Clone();
		HDBPNGFFJOK = FAGMGGJEEDO.HDBPNGFFJOK.Clone();
		NNJEOGABENH = FAGMGGJEEDO.NNJEOGABENH;
		NEOFHHFBBGN = FAGMGGJEEDO.NEOFHHFBBGN;
		OOBKFNHDNDC = FAGMGGJEEDO.OOBKFNHDNDC.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOPDJGFLEAJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MOPDJGFLEAJ);
		}
		if (MLDGNPGHBOP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ABLCKAODLNM);
		}
		if (OMKJHKHJKOF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MIBEELFOELK);
		}
		if (BHIGKJKNBGJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BHIGKJKNBGJ);
		}
		if (MDNKNAPHCKE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MDNKNAPHCKE);
		}
		if (EAJGBLPMFOM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HJHABJLIDPO);
		}
		if (JJEIJPAPPME != AHLIHGAKJPJ.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JJEIJPAPPME);
		}
		if (NHLLGNICDAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHLLGNICDAD);
		}
		num += BAADFJLAPGG.CalculateSize(BGBKAHEKBHN);
		num += BPMOMKKHBBN.CalculateSize(GJHDGNMMNFB);
		num += HDBPNGFFJOK.CalculateSize(KOCBOAPJMJP);
		if (CHPDNDLODBJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CHPDNDLODBJ);
		}
		if (BFKFPABMKIH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BFKFPABMKIH);
		}
		return num + OOBKFNHDNDC.CalculateSize(CELEKBAPNJI);
	}

	[DebuggerNonUserCode]
	public IPHGNMLLIOO Clone()
	{
		return new IPHGNMLLIOO(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MOPDJGFLEAJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(MOPDJGFLEAJ);
		}
		if (MLDGNPGHBOP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(ABLCKAODLNM);
		}
		if (OMKJHKHJKOF != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MIBEELFOELK);
		}
		if (BHIGKJKNBGJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BHIGKJKNBGJ);
		}
		if (MDNKNAPHCKE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(MDNKNAPHCKE);
		}
		if (EAJGBLPMFOM != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(HJHABJLIDPO);
		}
		if (JJEIJPAPPME != AHLIHGAKJPJ.None)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteEnum((int)JJEIJPAPPME);
		}
		if (NHLLGNICDAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(NHLLGNICDAD);
		}
		BAADFJLAPGG.WriteTo(PIDKCNDGKEF, BGBKAHEKBHN);
		BPMOMKKHBBN.WriteTo(PIDKCNDGKEF, GJHDGNMMNFB);
		HDBPNGFFJOK.WriteTo(PIDKCNDGKEF, KOCBOAPJMJP);
		if (CHPDNDLODBJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(CHPDNDLODBJ);
		}
		if (BFKFPABMKIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(BFKFPABMKIH);
		}
		OOBKFNHDNDC.WriteTo(PIDKCNDGKEF, CELEKBAPNJI);
	}

	[DebuggerNonUserCode]
	public bool Equals(IPHGNMLLIOO FAGMGGJEEDO)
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
		if (MOPDJGFLEAJ != FAGMGGJEEDO.MOPDJGFLEAJ)
		{
			return false;
		}
		if (!object.Equals(ABLCKAODLNM, FAGMGGJEEDO.ABLCKAODLNM))
		{
			return false;
		}
		if (!object.Equals(MIBEELFOELK, FAGMGGJEEDO.MIBEELFOELK))
		{
			return false;
		}
		if (BHIGKJKNBGJ != FAGMGGJEEDO.BHIGKJKNBGJ)
		{
			return false;
		}
		if (MDNKNAPHCKE != FAGMGGJEEDO.MDNKNAPHCKE)
		{
			return false;
		}
		if (!object.Equals(HJHABJLIDPO, FAGMGGJEEDO.HJHABJLIDPO))
		{
			return false;
		}
		if (JJEIJPAPPME != FAGMGGJEEDO.JJEIJPAPPME)
		{
			return false;
		}
		if (NHLLGNICDAD != FAGMGGJEEDO.NHLLGNICDAD)
		{
			return false;
		}
		if (!BAADFJLAPGG.Equals(FAGMGGJEEDO.BAADFJLAPGG))
		{
			return false;
		}
		if (!BPMOMKKHBBN.Equals(FAGMGGJEEDO.BPMOMKKHBBN))
		{
			return false;
		}
		if (!HDBPNGFFJOK.Equals(FAGMGGJEEDO.HDBPNGFFJOK))
		{
			return false;
		}
		if (CHPDNDLODBJ != FAGMGGJEEDO.CHPDNDLODBJ)
		{
			return false;
		}
		if (BFKFPABMKIH != FAGMGGJEEDO.BFKFPABMKIH)
		{
			return false;
		}
		if (!GEAJNEJHBKI.Equals(FAGMGGJEEDO.GEAJNEJHBKI))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOPDJGFLEAJ != 0)
		{
			num ^= MOPDJGFLEAJ.GetHashCode();
		}
		if (MLDGNPGHBOP != null)
		{
			num ^= ABLCKAODLNM.GetHashCode();
		}
		if (OMKJHKHJKOF != null)
		{
			num ^= MIBEELFOELK.GetHashCode();
		}
		if (BHIGKJKNBGJ.Length != 0)
		{
			num ^= BHIGKJKNBGJ.GetHashCode();
		}
		if (MDNKNAPHCKE.Length != 0)
		{
			num ^= MDNKNAPHCKE.GetHashCode();
		}
		if (EAJGBLPMFOM != null)
		{
			num ^= HJHABJLIDPO.GetHashCode();
		}
		if (JJEIJPAPPME != AHLIHGAKJPJ.None)
		{
			num ^= JJEIJPAPPME.GetHashCode();
		}
		if (NHLLGNICDAD != 0)
		{
			num ^= NHLLGNICDAD.GetHashCode();
		}
		num ^= BAADFJLAPGG.GetHashCode();
		num ^= BPMOMKKHBBN.GetHashCode();
		num ^= HDBPNGFFJOK.GetHashCode();
		if (CHPDNDLODBJ != 0)
		{
			num ^= CHPDNDLODBJ.GetHashCode();
		}
		if (BFKFPABMKIH != 0)
		{
			num ^= BFKFPABMKIH.GetHashCode();
		}
		return num ^ GEAJNEJHBKI.GetHashCode();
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
	public void MergeFrom(IPHGNMLLIOO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MOPDJGFLEAJ != 0)
		{
			MOPDJGFLEAJ = FAGMGGJEEDO.MOPDJGFLEAJ;
		}
		if (FAGMGGJEEDO.MLDGNPGHBOP != null)
		{
			if (MLDGNPGHBOP == null)
			{
				MLDGNPGHBOP = new JPKBLHJDOAI();
			}
			ABLCKAODLNM.MergeFrom(FAGMGGJEEDO.ABLCKAODLNM);
		}
		if (FAGMGGJEEDO.OMKJHKHJKOF != null)
		{
			if (OMKJHKHJKOF == null)
			{
				OMKJHKHJKOF = new JPKBLHJDOAI();
			}
			MIBEELFOELK.MergeFrom(FAGMGGJEEDO.MIBEELFOELK);
		}
		if (FAGMGGJEEDO.BHIGKJKNBGJ.Length != 0)
		{
			BHIGKJKNBGJ = FAGMGGJEEDO.BHIGKJKNBGJ;
		}
		if (FAGMGGJEEDO.MDNKNAPHCKE.Length != 0)
		{
			MDNKNAPHCKE = FAGMGGJEEDO.MDNKNAPHCKE;
		}
		if (FAGMGGJEEDO.EAJGBLPMFOM != null)
		{
			if (EAJGBLPMFOM == null)
			{
				EAJGBLPMFOM = new JPKBLHJDOAI();
			}
			HJHABJLIDPO.MergeFrom(FAGMGGJEEDO.HJHABJLIDPO);
		}
		if (FAGMGGJEEDO.JJEIJPAPPME != AHLIHGAKJPJ.None)
		{
			JJEIJPAPPME = FAGMGGJEEDO.JJEIJPAPPME;
		}
		if (FAGMGGJEEDO.NHLLGNICDAD != 0)
		{
			NHLLGNICDAD = FAGMGGJEEDO.NHLLGNICDAD;
		}
		BAADFJLAPGG.Add(FAGMGGJEEDO.BAADFJLAPGG);
		BPMOMKKHBBN.Add(FAGMGGJEEDO.BPMOMKKHBBN);
		HDBPNGFFJOK.Add(FAGMGGJEEDO.HDBPNGFFJOK);
		if (FAGMGGJEEDO.CHPDNDLODBJ != 0)
		{
			CHPDNDLODBJ = FAGMGGJEEDO.CHPDNDLODBJ;
		}
		if (FAGMGGJEEDO.BFKFPABMKIH != 0)
		{
			BFKFPABMKIH = FAGMGGJEEDO.BFKFPABMKIH;
		}
		OOBKFNHDNDC.Add(FAGMGGJEEDO.OOBKFNHDNDC);
	}
}
