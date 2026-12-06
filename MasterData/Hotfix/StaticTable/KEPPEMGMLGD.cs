using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KEPPEMGMLGD : FNJFJGIKAEC, IMessage<KEPPEMGMLGD>, IMessage, IEquatable<KEPPEMGMLGD>, IDeepCloneable<KEPPEMGMLGD>
{
	private static readonly MessageParser<KEPPEMGMLGD> MMNJJHHIGGP = new MessageParser<KEPPEMGMLGD>(() => new KEPPEMGMLGD());

	public const int GBDHDCOKKAH = 1;

	private uint HCOJDKJBFPP;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int DDDIBKOKHKK = 3;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int HCLLKDMIALL = 4;

	private uint LGFKGBCOFNK;

	public const int OLJHEGNLGEM = 5;

	private uint FDCNDDNCBKI;

	public const int MBKDANLEPDK = 6;

	private uint GCMIOPOCHGH;

	public const int EAIKLBKJLLE = 7;

	private string EAGJJDFHFPG = "";

	public const int NJDEIOOJMFH = 8;

	private string PNPIOCLPHAB = "";

	public const int HHODOMAKNAJ = 9;

	private uint HHDKLGIKPBL;

	public const int ABBLFMFNCHI = 10;

	private static readonly FieldCodec<uint> DDGNJEHHKAC = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> JIOFHPPJMIB = new RepeatedField<uint>();

	public const int INANFGCDKMP = 11;

	private static readonly FieldCodec<uint> CBEODEDJLIA = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> HOPJPFCAPPA = new RepeatedField<uint>();

	public const int HMGBLFGHGCI = 12;

	private static readonly FieldCodec<uint> CEFCGIEMEMB = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> OPDBBPCOMGI = new RepeatedField<uint>();

	public const int LHFJMKNABAP = 13;

	private static readonly MapField<uint, uint>.Codec BCCMPIMPGHM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 106u);

	private readonly MapField<uint, uint> MOLLDCCBAMP = new MapField<uint, uint>();

	public const int DCJPACFAPEG = 14;

	private uint KLNGOMMGJDF;

	public const int KGDJANJBDPM = 15;

	private static readonly FieldCodec<uint> PHHPOJBDINO = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> OKCJCFMGGKO = new RepeatedField<uint>();

	public const int NOFOEPKFMJA = 16;

	private uint MDBPGFNKCEL;

	[DebuggerNonUserCode]
	public static MessageParser<KEPPEMGMLGD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2EventReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EGMMPPMFOHG
	{
		get
		{
			return HCOJDKJBFPP;
		}
		set
		{
			HCOJDKJBFPP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DCKHJEPAPOG
	{
		get
		{
			return LGFKGBCOFNK;
		}
		set
		{
			LGFKGBCOFNK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CDEBIGLCHNP
	{
		get
		{
			return FDCNDDNCBKI;
		}
		set
		{
			FDCNDDNCBKI = value;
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
	public string PCICKECMFJJ
	{
		get
		{
			return EAGJJDFHFPG;
		}
		set
		{
			EAGJJDFHFPG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BHCLGMLKKGF
	{
		get
		{
			return PNPIOCLPHAB;
		}
		set
		{
			PNPIOCLPHAB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JCBCJKCPEFG
	{
		get
		{
			return HHDKLGIKPBL;
		}
		set
		{
			HHDKLGIKPBL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KIMDBPKPFFB => JIOFHPPJMIB;

	[DebuggerNonUserCode]
	public RepeatedField<uint> NNJELAHPNIH => HOPJPFCAPPA;

	[DebuggerNonUserCode]
	public RepeatedField<uint> NDKDPJKFLHA => OPDBBPCOMGI;

	[DebuggerNonUserCode]
	public MapField<uint, uint> AHOHCDJACGG => MOLLDCCBAMP;

	[DebuggerNonUserCode]
	public uint PEGIOIFDICE
	{
		get
		{
			return KLNGOMMGJDF;
		}
		set
		{
			KLNGOMMGJDF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> APCFFMPEFMO => OKCJCFMGGKO;

	[DebuggerNonUserCode]
	public uint GJECPLIHAHA
	{
		get
		{
			return MDBPGFNKCEL;
		}
		set
		{
			MDBPGFNKCEL = value;
		}
	}

	public uint EAHLKOBOILN => EGMMPPMFOHG;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public uint BJCLDOAMCNB => DCKHJEPAPOG;

	public uint JAPGHBLFAKE => CDEBIGLCHNP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public string EKAPMBLAIIM => PCICKECMFJJ;

	public string OFCGONAHHGK => BHCLGMLKKGF;

	public uint DLLCNGAEAAN => JCBCJKCPEFG;

	public RepeatedField<uint> MOPKCINNNCE => KIMDBPKPFFB;

	public RepeatedField<uint> EGDBNFCGDDA => NNJELAHPNIH;

	public RepeatedField<uint> PDHLIFBICGM => NDKDPJKFLHA;

	public MapField<uint, uint> KGLGPCKECDN => AHOHCDJACGG;

	public uint PABLGKGCLAJ => PEGIOIFDICE;

	public RepeatedField<uint> ENNEGDCDJPB => APCFFMPEFMO;

	public uint KABFLAPDEPM => GJECPLIHAHA;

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
				EGMMPPMFOHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 32u:
				DCKHJEPAPOG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				CDEBIGLCHNP = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				PCICKECMFJJ = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				BHCLGMLKKGF = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				JCBCJKCPEFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
			case 82u:
				JIOFHPPJMIB.AddEntriesFrom(NJLELAOLJLP, DDGNJEHHKAC);
				break;
			case 88u:
			case 90u:
				HOPJPFCAPPA.AddEntriesFrom(NJLELAOLJLP, CBEODEDJLIA);
				break;
			case 96u:
			case 98u:
				OPDBBPCOMGI.AddEntriesFrom(NJLELAOLJLP, CEFCGIEMEMB);
				break;
			case 106u:
				MOLLDCCBAMP.AddEntriesFrom(NJLELAOLJLP, BCCMPIMPGHM);
				break;
			case 112u:
				PEGIOIFDICE = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
			case 122u:
				OKCJCFMGGKO.AddEntriesFrom(NJLELAOLJLP, PHHPOJBDINO);
				break;
			case 128u:
				GJECPLIHAHA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EGMMPPMFOHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EGMMPPMFOHG);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (DCKHJEPAPOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCKHJEPAPOG);
		}
		if (CDEBIGLCHNP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CDEBIGLCHNP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (PCICKECMFJJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PCICKECMFJJ);
		}
		if (BHCLGMLKKGF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BHCLGMLKKGF);
		}
		if (JCBCJKCPEFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JCBCJKCPEFG);
		}
		num += JIOFHPPJMIB.CalculateSize(DDGNJEHHKAC);
		num += HOPJPFCAPPA.CalculateSize(CBEODEDJLIA);
		num += OPDBBPCOMGI.CalculateSize(CEFCGIEMEMB);
		num += MOLLDCCBAMP.CalculateSize(BCCMPIMPGHM);
		if (PEGIOIFDICE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PEGIOIFDICE);
		}
		num += OKCJCFMGGKO.CalculateSize(PHHPOJBDINO);
		if (GJECPLIHAHA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GJECPLIHAHA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KEPPEMGMLGD);
	}

	[DebuggerNonUserCode]
	public KEPPEMGMLGD(KEPPEMGMLGD FAGMGGJEEDO)
		: this()
	{
		HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		LGFKGBCOFNK = FAGMGGJEEDO.LGFKGBCOFNK;
		FDCNDDNCBKI = FAGMGGJEEDO.FDCNDDNCBKI;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		EAGJJDFHFPG = FAGMGGJEEDO.EAGJJDFHFPG;
		PNPIOCLPHAB = FAGMGGJEEDO.PNPIOCLPHAB;
		HHDKLGIKPBL = FAGMGGJEEDO.HHDKLGIKPBL;
		JIOFHPPJMIB = FAGMGGJEEDO.JIOFHPPJMIB.Clone();
		HOPJPFCAPPA = FAGMGGJEEDO.HOPJPFCAPPA.Clone();
		OPDBBPCOMGI = FAGMGGJEEDO.OPDBBPCOMGI.Clone();
		MOLLDCCBAMP = FAGMGGJEEDO.MOLLDCCBAMP.Clone();
		KLNGOMMGJDF = FAGMGGJEEDO.KLNGOMMGJDF;
		OKCJCFMGGKO = FAGMGGJEEDO.OKCJCFMGGKO.Clone();
		MDBPGFNKCEL = FAGMGGJEEDO.MDBPGFNKCEL;
	}

	public override long GetID()
	{
		return EGMMPPMFOHG;
	}

	[DebuggerNonUserCode]
	public KEPPEMGMLGD()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EGMMPPMFOHG != 0)
		{
			num ^= EGMMPPMFOHG.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (DCKHJEPAPOG != 0)
		{
			num ^= DCKHJEPAPOG.GetHashCode();
		}
		if (CDEBIGLCHNP != 0)
		{
			num ^= CDEBIGLCHNP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (PCICKECMFJJ.Length != 0)
		{
			num ^= PCICKECMFJJ.GetHashCode();
		}
		if (BHCLGMLKKGF.Length != 0)
		{
			num ^= BHCLGMLKKGF.GetHashCode();
		}
		if (JCBCJKCPEFG != 0)
		{
			num ^= JCBCJKCPEFG.GetHashCode();
		}
		num ^= JIOFHPPJMIB.GetHashCode();
		num ^= HOPJPFCAPPA.GetHashCode();
		num ^= OPDBBPCOMGI.GetHashCode();
		num ^= AHOHCDJACGG.GetHashCode();
		if (PEGIOIFDICE != 0)
		{
			num ^= PEGIOIFDICE.GetHashCode();
		}
		num ^= OKCJCFMGGKO.GetHashCode();
		if (GJECPLIHAHA != 0)
		{
			num ^= GJECPLIHAHA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KEPPEMGMLGD Clone()
	{
		return new KEPPEMGMLGD(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(KEPPEMGMLGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EGMMPPMFOHG != FAGMGGJEEDO.EGMMPPMFOHG)
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (DCKHJEPAPOG != FAGMGGJEEDO.DCKHJEPAPOG)
		{
			return false;
		}
		if (CDEBIGLCHNP != FAGMGGJEEDO.CDEBIGLCHNP)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (PCICKECMFJJ != FAGMGGJEEDO.PCICKECMFJJ)
		{
			return false;
		}
		if (BHCLGMLKKGF != FAGMGGJEEDO.BHCLGMLKKGF)
		{
			return false;
		}
		if (JCBCJKCPEFG != FAGMGGJEEDO.JCBCJKCPEFG)
		{
			return false;
		}
		if (!JIOFHPPJMIB.Equals(FAGMGGJEEDO.JIOFHPPJMIB))
		{
			return false;
		}
		if (!HOPJPFCAPPA.Equals(FAGMGGJEEDO.HOPJPFCAPPA))
		{
			return false;
		}
		if (!OPDBBPCOMGI.Equals(FAGMGGJEEDO.OPDBBPCOMGI))
		{
			return false;
		}
		if (!AHOHCDJACGG.Equals(FAGMGGJEEDO.AHOHCDJACGG))
		{
			return false;
		}
		if (PEGIOIFDICE != FAGMGGJEEDO.PEGIOIFDICE)
		{
			return false;
		}
		if (!OKCJCFMGGKO.Equals(FAGMGGJEEDO.OKCJCFMGGKO))
		{
			return false;
		}
		if (GJECPLIHAHA != FAGMGGJEEDO.GJECPLIHAHA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EGMMPPMFOHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EGMMPPMFOHG);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (DCKHJEPAPOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DCKHJEPAPOG);
		}
		if (CDEBIGLCHNP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CDEBIGLCHNP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (PCICKECMFJJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(PCICKECMFJJ);
		}
		if (BHCLGMLKKGF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(BHCLGMLKKGF);
		}
		if (JCBCJKCPEFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(JCBCJKCPEFG);
		}
		JIOFHPPJMIB.WriteTo(PIDKCNDGKEF, DDGNJEHHKAC);
		HOPJPFCAPPA.WriteTo(PIDKCNDGKEF, CBEODEDJLIA);
		OPDBBPCOMGI.WriteTo(PIDKCNDGKEF, CEFCGIEMEMB);
		MOLLDCCBAMP.WriteTo(PIDKCNDGKEF, BCCMPIMPGHM);
		if (PEGIOIFDICE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(PEGIOIFDICE);
		}
		OKCJCFMGGKO.WriteTo(PIDKCNDGKEF, PHHPOJBDINO);
		if (GJECPLIHAHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(GJECPLIHAHA);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KEPPEMGMLGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EGMMPPMFOHG != 0)
		{
			EGMMPPMFOHG = FAGMGGJEEDO.EGMMPPMFOHG;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		if (FAGMGGJEEDO.DCKHJEPAPOG != 0)
		{
			DCKHJEPAPOG = FAGMGGJEEDO.DCKHJEPAPOG;
		}
		if (FAGMGGJEEDO.CDEBIGLCHNP != 0)
		{
			CDEBIGLCHNP = FAGMGGJEEDO.CDEBIGLCHNP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.PCICKECMFJJ.Length != 0)
		{
			PCICKECMFJJ = FAGMGGJEEDO.PCICKECMFJJ;
		}
		if (FAGMGGJEEDO.BHCLGMLKKGF.Length != 0)
		{
			BHCLGMLKKGF = FAGMGGJEEDO.BHCLGMLKKGF;
		}
		if (FAGMGGJEEDO.JCBCJKCPEFG != 0)
		{
			JCBCJKCPEFG = FAGMGGJEEDO.JCBCJKCPEFG;
		}
		JIOFHPPJMIB.Add(FAGMGGJEEDO.JIOFHPPJMIB);
		HOPJPFCAPPA.Add(FAGMGGJEEDO.HOPJPFCAPPA);
		OPDBBPCOMGI.Add(FAGMGGJEEDO.OPDBBPCOMGI);
		MOLLDCCBAMP.Add(FAGMGGJEEDO.MOLLDCCBAMP);
		if (FAGMGGJEEDO.PEGIOIFDICE != 0)
		{
			PEGIOIFDICE = FAGMGGJEEDO.PEGIOIFDICE;
		}
		OKCJCFMGGKO.Add(FAGMGGJEEDO.OKCJCFMGGKO);
		if (FAGMGGJEEDO.GJECPLIHAHA != 0)
		{
			GJECPLIHAHA = FAGMGGJEEDO.GJECPLIHAHA;
		}
	}
}
