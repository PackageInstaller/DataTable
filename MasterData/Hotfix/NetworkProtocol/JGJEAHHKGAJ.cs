using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JGJEAHHKGAJ : IMessage<JGJEAHHKGAJ>, IMessage, IEquatable<JGJEAHHKGAJ>, IDeepCloneable<JGJEAHHKGAJ>, IBufferMessage
{
	private static readonly MessageParser<JGJEAHHKGAJ> MMNJJHHIGGP = new MessageParser<JGJEAHHKGAJ>(() => new JGJEAHHKGAJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int PEIDPKFMIFN = 2;

	private uint PBPEKFJFPPA;

	public const int PHEILKMGKEH = 3;

	private static readonly FieldCodec<uint> LMNPIBHAMAA = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> ILFGCIOHKBD = new RepeatedField<uint>();

	public const int OLMLNIBGLCE = 4;

	private static readonly MapField<uint, uint>.Codec DNODOHGDKCL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

	private readonly MapField<uint, uint> LMMHHBOOLHO = new MapField<uint, uint>();

	public const int PMGPFOBPPBJ = 5;

	private static readonly MapField<uint, uint>.Codec FHGLPCFLHDI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> CDKOIPEOELP = new MapField<uint, uint>();

	public const int JCIJKBLMMGL = 6;

	private static readonly MapField<uint, uint>.Codec PGMLCNFNGKB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> OGNPJEEMFBD = new MapField<uint, uint>();

	public const int MKADDIHHGGG = 7;

	private static readonly MapField<uint, LIANPEFAGGO>.Codec EIFNHEBNAFC = new MapField<uint, LIANPEFAGGO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, LIANPEFAGGO.IDHIIDONIOL), 58u);

	private readonly MapField<uint, LIANPEFAGGO> PNOPNGAEJOL = new MapField<uint, LIANPEFAGGO>();

	public const int AACMHBKCNPM = 8;

	private static readonly MapField<uint, uint>.Codec GMNOLDLCCGN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 66u);

	private readonly MapField<uint, uint> IIIKIBNAAOF = new MapField<uint, uint>();

	public const int HDCPPKMHPMN = 9;

	private static readonly MapField<uint, uint>.Codec EIECIIKJKON = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 74u);

	private readonly MapField<uint, uint> EIGGGBAGFNO = new MapField<uint, uint>();

	public const int ELBPIBKJJAH = 10;

	private uint LAEBPEIEEKC;

	public const int BALDLIGBICA = 11;

	private bool LFKCBHOLNGF;

	public const int ECAFDNFEFNN = 12;

	private static readonly MapField<uint, uint>.Codec JKHPAGELPOF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 98u);

	private readonly MapField<uint, uint> NKJPJMPEPBF = new MapField<uint, uint>();

	public const int GDPHJHFHHBJ = 13;

	private static readonly FieldCodec<uint> MBGBACEJACG = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> LDAMBHFJLGM = new RepeatedField<uint>();

	public const int HHJCFHPNNAI = 14;

	private static readonly MapField<uint, JHDIIKMDBDH>.Codec APIMBAMBAGG = new MapField<uint, JHDIIKMDBDH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JHDIIKMDBDH.IDHIIDONIOL), 114u);

	private readonly MapField<uint, JHDIIKMDBDH> NJHIAOMGEPF = new MapField<uint, JHDIIKMDBDH>();

	public const int JNPDDEFJEKF = 15;

	private static readonly MapField<uint, uint>.Codec ECLAFELBPLH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 122u);

	private readonly MapField<uint, uint> DAFAKNOFJHG = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JGJEAHHKGAJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LMCKFHOGJDO
	{
		get
		{
			return JFNCNLLOBAA;
		}
		set
		{
			JFNCNLLOBAA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ANJCNFKHFHD
	{
		get
		{
			return PBPEKFJFPPA;
		}
		set
		{
			PBPEKFJFPPA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> AFMOKIICPDK => ILFGCIOHKBD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> EIDGGLBKLJP => LMMHHBOOLHO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> HEGCDOHBGGG => CDKOIPEOELP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> NMPHNHCMPMK => OGNPJEEMFBD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, LIANPEFAGGO> DDODAANHDBB => PNOPNGAEJOL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> NEJLHJBCNNK => IIIKIBNAAOF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> OIEPBJJNDNF => EIGGGBAGFNO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FKIOOCKKJKG
	{
		get
		{
			return LAEBPEIEEKC;
		}
		set
		{
			LAEBPEIEEKC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OPHCEJEOMDP
	{
		get
		{
			return LFKCBHOLNGF;
		}
		set
		{
			LFKCBHOLNGF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> PEEBNBLJMNH => NKJPJMPEPBF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> OFBCHIDLLEI => LDAMBHFJLGM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JHDIIKMDBDH> AJLDGBIEKIH => NJHIAOMGEPF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> GHDKFMFCMNG => DAFAKNOFJHG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				ANJCNFKHFHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				ILFGCIOHKBD.AddEntriesFrom(ref NJLELAOLJLP, LMNPIBHAMAA);
				break;
			case 34u:
				LMMHHBOOLHO.AddEntriesFrom(ref NJLELAOLJLP, DNODOHGDKCL);
				break;
			case 42u:
				CDKOIPEOELP.AddEntriesFrom(ref NJLELAOLJLP, FHGLPCFLHDI);
				break;
			case 50u:
				OGNPJEEMFBD.AddEntriesFrom(ref NJLELAOLJLP, PGMLCNFNGKB);
				break;
			case 58u:
				PNOPNGAEJOL.AddEntriesFrom(ref NJLELAOLJLP, EIFNHEBNAFC);
				break;
			case 66u:
				IIIKIBNAAOF.AddEntriesFrom(ref NJLELAOLJLP, GMNOLDLCCGN);
				break;
			case 74u:
				EIGGGBAGFNO.AddEntriesFrom(ref NJLELAOLJLP, EIECIIKJKON);
				break;
			case 80u:
				FKIOOCKKJKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				OPHCEJEOMDP = NJLELAOLJLP.ReadBool();
				break;
			case 98u:
				NKJPJMPEPBF.AddEntriesFrom(ref NJLELAOLJLP, JKHPAGELPOF);
				break;
			case 104u:
			case 106u:
				LDAMBHFJLGM.AddEntriesFrom(ref NJLELAOLJLP, MBGBACEJACG);
				break;
			case 114u:
				NJHIAOMGEPF.AddEntriesFrom(ref NJLELAOLJLP, APIMBAMBAGG);
				break;
			case 122u:
				DAFAKNOFJHG.AddEntriesFrom(ref NJLELAOLJLP, ECLAFELBPLH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGJEAHHKGAJ()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JGJEAHHKGAJ Clone()
	{
		return new JGJEAHHKGAJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JGJEAHHKGAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
			{
				LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
			}
			if (FAGMGGJEEDO.ANJCNFKHFHD != 0)
			{
				ANJCNFKHFHD = FAGMGGJEEDO.ANJCNFKHFHD;
			}
			ILFGCIOHKBD.Add(FAGMGGJEEDO.ILFGCIOHKBD);
			LMMHHBOOLHO.Add(FAGMGGJEEDO.LMMHHBOOLHO);
			CDKOIPEOELP.Add(FAGMGGJEEDO.CDKOIPEOELP);
			OGNPJEEMFBD.Add(FAGMGGJEEDO.OGNPJEEMFBD);
			PNOPNGAEJOL.Add(FAGMGGJEEDO.PNOPNGAEJOL);
			IIIKIBNAAOF.Add(FAGMGGJEEDO.IIIKIBNAAOF);
			EIGGGBAGFNO.Add(FAGMGGJEEDO.EIGGGBAGFNO);
			if (FAGMGGJEEDO.FKIOOCKKJKG != 0)
			{
				FKIOOCKKJKG = FAGMGGJEEDO.FKIOOCKKJKG;
			}
			if (FAGMGGJEEDO.OPHCEJEOMDP)
			{
				OPHCEJEOMDP = FAGMGGJEEDO.OPHCEJEOMDP;
			}
			NKJPJMPEPBF.Add(FAGMGGJEEDO.NKJPJMPEPBF);
			LDAMBHFJLGM.Add(FAGMGGJEEDO.LDAMBHFJLGM);
			NJHIAOMGEPF.Add(FAGMGGJEEDO.NJHIAOMGEPF);
			DAFAKNOFJHG.Add(FAGMGGJEEDO.DAFAKNOFJHG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		if (ANJCNFKHFHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ANJCNFKHFHD);
		}
		num += ILFGCIOHKBD.CalculateSize(LMNPIBHAMAA);
		num += LMMHHBOOLHO.CalculateSize(DNODOHGDKCL);
		num += CDKOIPEOELP.CalculateSize(FHGLPCFLHDI);
		num += OGNPJEEMFBD.CalculateSize(PGMLCNFNGKB);
		num += PNOPNGAEJOL.CalculateSize(EIFNHEBNAFC);
		num += IIIKIBNAAOF.CalculateSize(GMNOLDLCCGN);
		num += EIGGGBAGFNO.CalculateSize(EIECIIKJKON);
		if (FKIOOCKKJKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKIOOCKKJKG);
		}
		if (OPHCEJEOMDP)
		{
			num += 2;
		}
		num += NKJPJMPEPBF.CalculateSize(JKHPAGELPOF);
		num += LDAMBHFJLGM.CalculateSize(MBGBACEJACG);
		num += NJHIAOMGEPF.CalculateSize(APIMBAMBAGG);
		num += DAFAKNOFJHG.CalculateSize(ECLAFELBPLH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGJEAHHKGAJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JGJEAHHKGAJ(JGJEAHHKGAJ FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		PBPEKFJFPPA = FAGMGGJEEDO.PBPEKFJFPPA;
		ILFGCIOHKBD = FAGMGGJEEDO.ILFGCIOHKBD.Clone();
		LMMHHBOOLHO = FAGMGGJEEDO.LMMHHBOOLHO.Clone();
		CDKOIPEOELP = FAGMGGJEEDO.CDKOIPEOELP.Clone();
		OGNPJEEMFBD = FAGMGGJEEDO.OGNPJEEMFBD.Clone();
		PNOPNGAEJOL = FAGMGGJEEDO.PNOPNGAEJOL.Clone();
		IIIKIBNAAOF = FAGMGGJEEDO.IIIKIBNAAOF.Clone();
		EIGGGBAGFNO = FAGMGGJEEDO.EIGGGBAGFNO.Clone();
		LAEBPEIEEKC = FAGMGGJEEDO.LAEBPEIEEKC;
		LFKCBHOLNGF = FAGMGGJEEDO.LFKCBHOLNGF;
		NKJPJMPEPBF = FAGMGGJEEDO.NKJPJMPEPBF.Clone();
		LDAMBHFJLGM = FAGMGGJEEDO.LDAMBHFJLGM.Clone();
		NJHIAOMGEPF = FAGMGGJEEDO.NJHIAOMGEPF.Clone();
		DAFAKNOFJHG = FAGMGGJEEDO.DAFAKNOFJHG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		if (ANJCNFKHFHD != 0)
		{
			num ^= ANJCNFKHFHD.GetHashCode();
		}
		num ^= ILFGCIOHKBD.GetHashCode();
		num ^= EIDGGLBKLJP.GetHashCode();
		num ^= HEGCDOHBGGG.GetHashCode();
		num ^= NMPHNHCMPMK.GetHashCode();
		num ^= DDODAANHDBB.GetHashCode();
		num ^= NEJLHJBCNNK.GetHashCode();
		num ^= OIEPBJJNDNF.GetHashCode();
		if (FKIOOCKKJKG != 0)
		{
			num ^= FKIOOCKKJKG.GetHashCode();
		}
		if (OPHCEJEOMDP)
		{
			num ^= OPHCEJEOMDP.GetHashCode();
		}
		num ^= PEEBNBLJMNH.GetHashCode();
		num ^= LDAMBHFJLGM.GetHashCode();
		num ^= AJLDGBIEKIH.GetHashCode();
		num ^= GHDKFMFCMNG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		if (ANJCNFKHFHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ANJCNFKHFHD);
		}
		ILFGCIOHKBD.WriteTo(ref PIDKCNDGKEF, LMNPIBHAMAA);
		LMMHHBOOLHO.WriteTo(ref PIDKCNDGKEF, DNODOHGDKCL);
		CDKOIPEOELP.WriteTo(ref PIDKCNDGKEF, FHGLPCFLHDI);
		OGNPJEEMFBD.WriteTo(ref PIDKCNDGKEF, PGMLCNFNGKB);
		PNOPNGAEJOL.WriteTo(ref PIDKCNDGKEF, EIFNHEBNAFC);
		IIIKIBNAAOF.WriteTo(ref PIDKCNDGKEF, GMNOLDLCCGN);
		EIGGGBAGFNO.WriteTo(ref PIDKCNDGKEF, EIECIIKJKON);
		if (FKIOOCKKJKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(FKIOOCKKJKG);
		}
		if (OPHCEJEOMDP)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteBool(OPHCEJEOMDP);
		}
		NKJPJMPEPBF.WriteTo(ref PIDKCNDGKEF, JKHPAGELPOF);
		LDAMBHFJLGM.WriteTo(ref PIDKCNDGKEF, MBGBACEJACG);
		NJHIAOMGEPF.WriteTo(ref PIDKCNDGKEF, APIMBAMBAGG);
		DAFAKNOFJHG.WriteTo(ref PIDKCNDGKEF, ECLAFELBPLH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JGJEAHHKGAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
		{
			return false;
		}
		if (ANJCNFKHFHD != FAGMGGJEEDO.ANJCNFKHFHD)
		{
			return false;
		}
		if (!ILFGCIOHKBD.Equals(FAGMGGJEEDO.ILFGCIOHKBD))
		{
			return false;
		}
		if (!EIDGGLBKLJP.Equals(FAGMGGJEEDO.EIDGGLBKLJP))
		{
			return false;
		}
		if (!HEGCDOHBGGG.Equals(FAGMGGJEEDO.HEGCDOHBGGG))
		{
			return false;
		}
		if (!NMPHNHCMPMK.Equals(FAGMGGJEEDO.NMPHNHCMPMK))
		{
			return false;
		}
		if (!DDODAANHDBB.Equals(FAGMGGJEEDO.DDODAANHDBB))
		{
			return false;
		}
		if (!NEJLHJBCNNK.Equals(FAGMGGJEEDO.NEJLHJBCNNK))
		{
			return false;
		}
		if (!OIEPBJJNDNF.Equals(FAGMGGJEEDO.OIEPBJJNDNF))
		{
			return false;
		}
		if (FKIOOCKKJKG != FAGMGGJEEDO.FKIOOCKKJKG)
		{
			return false;
		}
		if (OPHCEJEOMDP != FAGMGGJEEDO.OPHCEJEOMDP)
		{
			return false;
		}
		if (!PEEBNBLJMNH.Equals(FAGMGGJEEDO.PEEBNBLJMNH))
		{
			return false;
		}
		if (!LDAMBHFJLGM.Equals(FAGMGGJEEDO.LDAMBHFJLGM))
		{
			return false;
		}
		if (!AJLDGBIEKIH.Equals(FAGMGGJEEDO.AJLDGBIEKIH))
		{
			return false;
		}
		if (!GHDKFMFCMNG.Equals(FAGMGGJEEDO.GHDKFMFCMNG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
