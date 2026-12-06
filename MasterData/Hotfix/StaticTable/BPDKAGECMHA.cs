using System;
using System.Diagnostics;
using System.Reflection;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

[DefaultMember("Item")]
public sealed class BPDKAGECMHA : FNJFJGIKAEC, IMessage<BPDKAGECMHA>, IMessage, IEquatable<BPDKAGECMHA>, IDeepCloneable<BPDKAGECMHA>
{
	private static readonly MessageParser<BPDKAGECMHA> MMNJJHHIGGP = new MessageParser<BPDKAGECMHA>(() => new BPDKAGECMHA());

	public const int OEGNMCLHMML = 1;

	private uint LAJOIKABMPB;

	public const int BBIPDPNEPMA = 2;

	private uint CHPAMEFHNNN;

	public const int OIONIHMKMEF = 3;

	private uint BFNDBGCGNCH;

	public const int KFBDKHGCEAE = 4;

	private static readonly MapField<uint, double>.Codec CLOGCLHCHJH = new MapField<uint, double>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForDouble(17u), 34u);

	private readonly MapField<uint, double> GLKLLJOEHIH = new MapField<uint, double>();

	public const int KJOBJFMKLML = 5;

	private static readonly MapField<uint, double>.Codec CPJBGNGMOME = new MapField<uint, double>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForDouble(17u), 42u);

	private readonly MapField<uint, double> HJGEJKPFCDF = new MapField<uint, double>();

	public const int CHECJFIFIGN = 6;

	private static readonly MapField<uint, double>.Codec DNHOKEIKLDI = new MapField<uint, double>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForDouble(17u), 50u);

	private readonly MapField<uint, double> CPMNCILKNFA = new MapField<uint, double>();

	public const int FIIMOJFKJMN = 7;

	private static readonly MapField<uint, double>.Codec JKBMNJPDCEL = new MapField<uint, double>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForDouble(17u), 58u);

	private readonly MapField<uint, double> JDNNOMHONOC = new MapField<uint, double>();

	public const int NAJKNAGLOFJ = 8;

	private static readonly MapField<uint, double>.Codec AINJOMCFFHC = new MapField<uint, double>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForDouble(17u), 66u);

	private readonly MapField<uint, double> GCEJEIPFMHN = new MapField<uint, double>();

	public const int HAAKLONFDKK = 9;

	private static readonly MapField<uint, double>.Codec OIFHADEGCHB = new MapField<uint, double>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForDouble(17u), 74u);

	private readonly MapField<uint, double> PMKMBBIBCJE = new MapField<uint, double>();

	public const int CBJKJFGOINJ = 10;

	private static readonly MapField<uint, double>.Codec NENAHAAINBI = new MapField<uint, double>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForDouble(17u), 82u);

	private readonly MapField<uint, double> AIJFJOEHGML = new MapField<uint, double>();

	public const int AJDAHHPNEHG = 11;

	private static readonly MapField<uint, double>.Codec OHKABNAIPMG = new MapField<uint, double>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForDouble(17u), 90u);

	private readonly MapField<uint, double> POHHFNDGMHM = new MapField<uint, double>();

	public const int KPPIKBBNGDI = 12;

	private static readonly MapField<uint, double>.Codec EJFEDDLPKEP = new MapField<uint, double>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForDouble(17u), 98u);

	private readonly MapField<uint, double> IKJAKOONINC = new MapField<uint, double>();

	public const int DMKAOOBHMCM = 13;

	private static readonly MapField<uint, double>.Codec FCOGCBKGOJJ = new MapField<uint, double>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForDouble(17u), 106u);

	private readonly MapField<uint, double> PMADODPMIEA = new MapField<uint, double>();

	[DebuggerNonUserCode]
	public static MessageParser<BPDKAGECMHA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2AvatarPathReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KEHBMNINLGN
	{
		get
		{
			return LAJOIKABMPB;
		}
		set
		{
			LAJOIKABMPB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LOHPHPFCDDD
	{
		get
		{
			return CHPAMEFHNNN;
		}
		set
		{
			CHPAMEFHNNN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JPDDDFABMGH
	{
		get
		{
			return BFNDBGCGNCH;
		}
		set
		{
			BFNDBGCGNCH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, double> KLBKLKJJNIL => GLKLLJOEHIH;

	[DebuggerNonUserCode]
	public MapField<uint, double> PMINJIGHHOC => HJGEJKPFCDF;

	[DebuggerNonUserCode]
	public MapField<uint, double> CNDGIHNAOPL => CPMNCILKNFA;

	[DebuggerNonUserCode]
	public MapField<uint, double> DKLPELHPPFK => JDNNOMHONOC;

	[DebuggerNonUserCode]
	public MapField<uint, double> GHBBONFFDLB => GCEJEIPFMHN;

	[DebuggerNonUserCode]
	public MapField<uint, double> KBNHNNDJIAO => PMKMBBIBCJE;

	[DebuggerNonUserCode]
	public MapField<uint, double> NOOMJOKHNHB => AIJFJOEHGML;

	[DebuggerNonUserCode]
	public MapField<uint, double> GNHGIKALAPJ => POHHFNDGMHM;

	[DebuggerNonUserCode]
	public MapField<uint, double> NGFBCJADILF => IKJAKOONINC;

	[DebuggerNonUserCode]
	public MapField<uint, double> PPLAJFDHGCP => PMADODPMIEA;

	public uint LCHMEGGPHNH => KEHBMNINLGN;

	public uint LAOJNHGPICO => LOHPHPFCDDD;

	public uint BFDGHMIKELJ => JPDDDFABMGH;

	public MapField<uint, double> MFJLJMEEJOE => KLBKLKJJNIL;

	public MapField<uint, double> EMFDOPIBLLM => PMINJIGHHOC;

	public MapField<uint, double> KBPILFJOHFP => CNDGIHNAOPL;

	public MapField<uint, double> MNBLINBDDFM => DKLPELHPPFK;

	public MapField<uint, double> OCGINHOEEMO => GHBBONFFDLB;

	public MapField<uint, double> EJNFNMCCHBM => KBNHNNDJIAO;

	public MapField<uint, double> MAKJACFECJM => NOOMJOKHNHB;

	public MapField<uint, double> LFLPHBEJFPM => GNHGIKALAPJ;

	public MapField<uint, double> GPBLJCGHOGE => NGFBCJADILF;

	public MapField<uint, double> FEPGACFBLLL => PPLAJFDHGCP;

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public MapField<uint, double> JOKJKBCBJAG(int HDDAFLOJBLL)
	{
		return HDDAFLOJBLL switch
		{
			1 => MFJLJMEEJOE, 
			2 => EMFDOPIBLLM, 
			3 => KBPILFJOHFP, 
			4 => MNBLINBDDFM, 
			5 => OCGINHOEEMO, 
			6 => EJNFNMCCHBM, 
			7 => MAKJACFECJM, 
			8 => LFLPHBEJFPM, 
			9 => GPBLJCGHOGE, 
			10 => FEPGACFBLLL, 
			_ => null, 
		};
	}

	public override long GetID()
	{
		return KEHBMNINLGN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BPDKAGECMHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KEHBMNINLGN != 0)
			{
				KEHBMNINLGN = FAGMGGJEEDO.KEHBMNINLGN;
			}
			if (FAGMGGJEEDO.LOHPHPFCDDD != 0)
			{
				LOHPHPFCDDD = FAGMGGJEEDO.LOHPHPFCDDD;
			}
			if (FAGMGGJEEDO.JPDDDFABMGH != 0)
			{
				JPDDDFABMGH = FAGMGGJEEDO.JPDDDFABMGH;
			}
			GLKLLJOEHIH.Add(FAGMGGJEEDO.GLKLLJOEHIH);
			HJGEJKPFCDF.Add(FAGMGGJEEDO.HJGEJKPFCDF);
			CPMNCILKNFA.Add(FAGMGGJEEDO.CPMNCILKNFA);
			JDNNOMHONOC.Add(FAGMGGJEEDO.JDNNOMHONOC);
			GCEJEIPFMHN.Add(FAGMGGJEEDO.GCEJEIPFMHN);
			PMKMBBIBCJE.Add(FAGMGGJEEDO.PMKMBBIBCJE);
			AIJFJOEHGML.Add(FAGMGGJEEDO.AIJFJOEHGML);
			POHHFNDGMHM.Add(FAGMGGJEEDO.POHHFNDGMHM);
			IKJAKOONINC.Add(FAGMGGJEEDO.IKJAKOONINC);
			PMADODPMIEA.Add(FAGMGGJEEDO.PMADODPMIEA);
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
				KEHBMNINLGN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LOHPHPFCDDD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JPDDDFABMGH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				GLKLLJOEHIH.AddEntriesFrom(NJLELAOLJLP, CLOGCLHCHJH);
				break;
			case 42u:
				HJGEJKPFCDF.AddEntriesFrom(NJLELAOLJLP, CPJBGNGMOME);
				break;
			case 50u:
				CPMNCILKNFA.AddEntriesFrom(NJLELAOLJLP, DNHOKEIKLDI);
				break;
			case 58u:
				JDNNOMHONOC.AddEntriesFrom(NJLELAOLJLP, JKBMNJPDCEL);
				break;
			case 66u:
				GCEJEIPFMHN.AddEntriesFrom(NJLELAOLJLP, AINJOMCFFHC);
				break;
			case 74u:
				PMKMBBIBCJE.AddEntriesFrom(NJLELAOLJLP, OIFHADEGCHB);
				break;
			case 82u:
				AIJFJOEHGML.AddEntriesFrom(NJLELAOLJLP, NENAHAAINBI);
				break;
			case 90u:
				POHHFNDGMHM.AddEntriesFrom(NJLELAOLJLP, OHKABNAIPMG);
				break;
			case 98u:
				IKJAKOONINC.AddEntriesFrom(NJLELAOLJLP, EJFEDDLPKEP);
				break;
			case 106u:
				PMADODPMIEA.AddEntriesFrom(NJLELAOLJLP, FCOGCBKGOJJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BPDKAGECMHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KEHBMNINLGN != FAGMGGJEEDO.KEHBMNINLGN)
		{
			return false;
		}
		if (LOHPHPFCDDD != FAGMGGJEEDO.LOHPHPFCDDD)
		{
			return false;
		}
		if (JPDDDFABMGH != FAGMGGJEEDO.JPDDDFABMGH)
		{
			return false;
		}
		if (!KLBKLKJJNIL.Equals(FAGMGGJEEDO.KLBKLKJJNIL))
		{
			return false;
		}
		if (!PMINJIGHHOC.Equals(FAGMGGJEEDO.PMINJIGHHOC))
		{
			return false;
		}
		if (!CNDGIHNAOPL.Equals(FAGMGGJEEDO.CNDGIHNAOPL))
		{
			return false;
		}
		if (!DKLPELHPPFK.Equals(FAGMGGJEEDO.DKLPELHPPFK))
		{
			return false;
		}
		if (!GHBBONFFDLB.Equals(FAGMGGJEEDO.GHBBONFFDLB))
		{
			return false;
		}
		if (!KBNHNNDJIAO.Equals(FAGMGGJEEDO.KBNHNNDJIAO))
		{
			return false;
		}
		if (!NOOMJOKHNHB.Equals(FAGMGGJEEDO.NOOMJOKHNHB))
		{
			return false;
		}
		if (!GNHGIKALAPJ.Equals(FAGMGGJEEDO.GNHGIKALAPJ))
		{
			return false;
		}
		if (!NGFBCJADILF.Equals(FAGMGGJEEDO.NGFBCJADILF))
		{
			return false;
		}
		if (!PPLAJFDHGCP.Equals(FAGMGGJEEDO.PPLAJFDHGCP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KEHBMNINLGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEHBMNINLGN);
		}
		if (LOHPHPFCDDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LOHPHPFCDDD);
		}
		if (JPDDDFABMGH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPDDDFABMGH);
		}
		num += GLKLLJOEHIH.CalculateSize(CLOGCLHCHJH);
		num += HJGEJKPFCDF.CalculateSize(CPJBGNGMOME);
		num += CPMNCILKNFA.CalculateSize(DNHOKEIKLDI);
		num += JDNNOMHONOC.CalculateSize(JKBMNJPDCEL);
		num += GCEJEIPFMHN.CalculateSize(AINJOMCFFHC);
		num += PMKMBBIBCJE.CalculateSize(OIFHADEGCHB);
		num += AIJFJOEHGML.CalculateSize(NENAHAAINBI);
		num += POHHFNDGMHM.CalculateSize(OHKABNAIPMG);
		num += IKJAKOONINC.CalculateSize(EJFEDDLPKEP);
		return num + PMADODPMIEA.CalculateSize(FCOGCBKGOJJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KEHBMNINLGN != 0)
		{
			num ^= KEHBMNINLGN.GetHashCode();
		}
		if (LOHPHPFCDDD != 0)
		{
			num ^= LOHPHPFCDDD.GetHashCode();
		}
		if (JPDDDFABMGH != 0)
		{
			num ^= JPDDDFABMGH.GetHashCode();
		}
		num ^= KLBKLKJJNIL.GetHashCode();
		num ^= PMINJIGHHOC.GetHashCode();
		num ^= CNDGIHNAOPL.GetHashCode();
		num ^= DKLPELHPPFK.GetHashCode();
		num ^= GHBBONFFDLB.GetHashCode();
		num ^= KBNHNNDJIAO.GetHashCode();
		num ^= NOOMJOKHNHB.GetHashCode();
		num ^= GNHGIKALAPJ.GetHashCode();
		num ^= NGFBCJADILF.GetHashCode();
		return num ^ PPLAJFDHGCP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public BPDKAGECMHA()
	{
	}

	[DebuggerNonUserCode]
	public BPDKAGECMHA(BPDKAGECMHA FAGMGGJEEDO)
		: this()
	{
		LAJOIKABMPB = FAGMGGJEEDO.LAJOIKABMPB;
		CHPAMEFHNNN = FAGMGGJEEDO.CHPAMEFHNNN;
		BFNDBGCGNCH = FAGMGGJEEDO.BFNDBGCGNCH;
		GLKLLJOEHIH = FAGMGGJEEDO.GLKLLJOEHIH.Clone();
		HJGEJKPFCDF = FAGMGGJEEDO.HJGEJKPFCDF.Clone();
		CPMNCILKNFA = FAGMGGJEEDO.CPMNCILKNFA.Clone();
		JDNNOMHONOC = FAGMGGJEEDO.JDNNOMHONOC.Clone();
		GCEJEIPFMHN = FAGMGGJEEDO.GCEJEIPFMHN.Clone();
		PMKMBBIBCJE = FAGMGGJEEDO.PMKMBBIBCJE.Clone();
		AIJFJOEHGML = FAGMGGJEEDO.AIJFJOEHGML.Clone();
		POHHFNDGMHM = FAGMGGJEEDO.POHHFNDGMHM.Clone();
		IKJAKOONINC = FAGMGGJEEDO.IKJAKOONINC.Clone();
		PMADODPMIEA = FAGMGGJEEDO.PMADODPMIEA.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KEHBMNINLGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KEHBMNINLGN);
		}
		if (LOHPHPFCDDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LOHPHPFCDDD);
		}
		if (JPDDDFABMGH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JPDDDFABMGH);
		}
		GLKLLJOEHIH.WriteTo(PIDKCNDGKEF, CLOGCLHCHJH);
		HJGEJKPFCDF.WriteTo(PIDKCNDGKEF, CPJBGNGMOME);
		CPMNCILKNFA.WriteTo(PIDKCNDGKEF, DNHOKEIKLDI);
		JDNNOMHONOC.WriteTo(PIDKCNDGKEF, JKBMNJPDCEL);
		GCEJEIPFMHN.WriteTo(PIDKCNDGKEF, AINJOMCFFHC);
		PMKMBBIBCJE.WriteTo(PIDKCNDGKEF, OIFHADEGCHB);
		AIJFJOEHGML.WriteTo(PIDKCNDGKEF, NENAHAAINBI);
		POHHFNDGMHM.WriteTo(PIDKCNDGKEF, OHKABNAIPMG);
		IKJAKOONINC.WriteTo(PIDKCNDGKEF, EJFEDDLPKEP);
		PMADODPMIEA.WriteTo(PIDKCNDGKEF, FCOGCBKGOJJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BPDKAGECMHA);
	}

	[DebuggerNonUserCode]
	public BPDKAGECMHA Clone()
	{
		return new BPDKAGECMHA(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
