using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MFNFLIEADHP : FNJFJGIKAEC, IMessage<MFNFLIEADHP>, IMessage, IEquatable<MFNFLIEADHP>, IDeepCloneable<MFNFLIEADHP>
{
	private static readonly MessageParser<MFNFLIEADHP> MMNJJHHIGGP = new MessageParser<MFNFLIEADHP>(() => new MFNFLIEADHP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DACPKBFJEJK = 2;

	private uint BFPKBMJMIMO;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int GBDCGMFJEJF = 4;

	private static readonly MapField<uint, uint>.Codec BJMNJNKILEG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> PJEMODPOJJH = new MapField<uint, uint>();

	public const int ELICIPJJPKH = 5;

	private static readonly MapField<uint, uint>.Codec JHGPDCEIKMI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> BKBIJBFNFNH = new MapField<uint, uint>();

	public const int DHHMDDNGCAM = 6;

	private string OADLCHDECBL = "";

	public const int HGCKIJGBKJG = 7;

	private string KJAGFBLPAPG = "";

	public const int NBBDLPHGEKP = 8;

	private JPKBLHJDOAI LHAAPEOIEFA;

	public const int FLOEFPEHIMH = 9;

	private static readonly MapField<uint, uint>.Codec NEPNEEJIPEI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> NDHBIPOJEFD = new MapField<uint, uint>();

	public const int GLHBNDHOCJD = 10;

	private static readonly MapField<uint, uint>.Codec JGBLMJHFKOB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 82u);

	private readonly MapField<uint, uint> DJNAJMDIDDK = new MapField<uint, uint>();

	public const int EJOEKOHHIHL = 11;

	private static readonly MapField<uint, uint>.Codec KOLHCBMIPGP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 90u);

	private readonly MapField<uint, uint> MCGAPOEFHCD = new MapField<uint, uint>();

	public const int FIODBEFMLJI = 12;

	private static readonly MapField<uint, uint>.Codec FHGFJKJOFMJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 98u);

	private readonly MapField<uint, uint> OKGEBKEPODF = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MFNFLIEADHP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityModuleReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JOFKANPGNHN
	{
		get
		{
			return BFPKBMJMIMO;
		}
		set
		{
			BFPKBMJMIMO = value;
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
	public MapField<uint, uint> JFGMAJNDNND => PJEMODPOJJH;

	[DebuggerNonUserCode]
	public MapField<uint, uint> OPCEENKLEDF => BKBIJBFNFNH;

	[DebuggerNonUserCode]
	public string KMEHEFEEAKJ
	{
		get
		{
			return OADLCHDECBL;
		}
		set
		{
			OADLCHDECBL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PKFNGOOAPDH
	{
		get
		{
			return KJAGFBLPAPG;
		}
		set
		{
			KJAGFBLPAPG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MCNOLDCKABI
	{
		get
		{
			return LHAAPEOIEFA;
		}
		set
		{
			LHAAPEOIEFA = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> HOAHKDGMLBE => NDHBIPOJEFD;

	[DebuggerNonUserCode]
	public MapField<uint, uint> BFPEBBPGAEB => DJNAJMDIDDK;

	[DebuggerNonUserCode]
	public MapField<uint, uint> LAJKIBKAOPH => MCGAPOEFHCD;

	[DebuggerNonUserCode]
	public MapField<uint, uint> OPPDEHPCOEF => OKGEBKEPODF;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BHOIKAIOJIH => JOFKANPGNHN;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public MapField<uint, uint> IHKPHLFBMKJ => JFGMAJNDNND;

	public MapField<uint, uint> FOECNJHJBFG => OPCEENKLEDF;

	public string GKJAGEJNDCJ => KMEHEFEEAKJ;

	public string KKIIGMECEFD => PKFNGOOAPDH;

	public JPKBLHJDOAI MIIIIGLPHEA => MCNOLDCKABI;

	public MapField<uint, uint> CBLNPKPJJLD => HOAHKDGMLBE;

	public MapField<uint, uint> HOADMGEFGNP => BFPEBBPGAEB;

	public MapField<uint, uint> ADMDOAHIKJH => LAJKIBKAOPH;

	public MapField<uint, uint> CMPFLCGJGOL => OPPDEHPCOEF;

	[DebuggerNonUserCode]
	public MFNFLIEADHP(MFNFLIEADHP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BFPKBMJMIMO = FAGMGGJEEDO.BFPKBMJMIMO;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		PJEMODPOJJH = FAGMGGJEEDO.PJEMODPOJJH.Clone();
		BKBIJBFNFNH = FAGMGGJEEDO.BKBIJBFNFNH.Clone();
		OADLCHDECBL = FAGMGGJEEDO.OADLCHDECBL;
		KJAGFBLPAPG = FAGMGGJEEDO.KJAGFBLPAPG;
		MCNOLDCKABI = ((FAGMGGJEEDO.LHAAPEOIEFA != null) ? FAGMGGJEEDO.MCNOLDCKABI.Clone() : null);
		NDHBIPOJEFD = FAGMGGJEEDO.NDHBIPOJEFD.Clone();
		DJNAJMDIDDK = FAGMGGJEEDO.DJNAJMDIDDK.Clone();
		MCGAPOEFHCD = FAGMGGJEEDO.MCGAPOEFHCD.Clone();
		OKGEBKEPODF = FAGMGGJEEDO.OKGEBKEPODF.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MFNFLIEADHP);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JOFKANPGNHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOFKANPGNHN);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += PJEMODPOJJH.CalculateSize(BJMNJNKILEG);
		num += BKBIJBFNFNH.CalculateSize(JHGPDCEIKMI);
		if (KMEHEFEEAKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KMEHEFEEAKJ);
		}
		if (PKFNGOOAPDH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PKFNGOOAPDH);
		}
		if (LHAAPEOIEFA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MCNOLDCKABI);
		}
		num += NDHBIPOJEFD.CalculateSize(NEPNEEJIPEI);
		num += DJNAJMDIDDK.CalculateSize(JGBLMJHFKOB);
		num += MCGAPOEFHCD.CalculateSize(KOLHCBMIPGP);
		return num + OKGEBKEPODF.CalculateSize(FHGFJKJOFMJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JOFKANPGNHN != 0)
		{
			num ^= JOFKANPGNHN.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= JFGMAJNDNND.GetHashCode();
		num ^= OPCEENKLEDF.GetHashCode();
		if (KMEHEFEEAKJ.Length != 0)
		{
			num ^= KMEHEFEEAKJ.GetHashCode();
		}
		if (PKFNGOOAPDH.Length != 0)
		{
			num ^= PKFNGOOAPDH.GetHashCode();
		}
		if (LHAAPEOIEFA != null)
		{
			num ^= MCNOLDCKABI.GetHashCode();
		}
		num ^= HOAHKDGMLBE.GetHashCode();
		num ^= BFPEBBPGAEB.GetHashCode();
		num ^= LAJKIBKAOPH.GetHashCode();
		return num ^ OPPDEHPCOEF.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JOFKANPGNHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JOFKANPGNHN);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		PJEMODPOJJH.WriteTo(PIDKCNDGKEF, BJMNJNKILEG);
		BKBIJBFNFNH.WriteTo(PIDKCNDGKEF, JHGPDCEIKMI);
		if (KMEHEFEEAKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(KMEHEFEEAKJ);
		}
		if (PKFNGOOAPDH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(PKFNGOOAPDH);
		}
		if (LHAAPEOIEFA != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(MCNOLDCKABI);
		}
		NDHBIPOJEFD.WriteTo(PIDKCNDGKEF, NEPNEEJIPEI);
		DJNAJMDIDDK.WriteTo(PIDKCNDGKEF, JGBLMJHFKOB);
		MCGAPOEFHCD.WriteTo(PIDKCNDGKEF, KOLHCBMIPGP);
		OKGEBKEPODF.WriteTo(PIDKCNDGKEF, FHGFJKJOFMJ);
	}

	[DebuggerNonUserCode]
	public MFNFLIEADHP Clone()
	{
		return new MFNFLIEADHP(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				JOFKANPGNHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				PJEMODPOJJH.AddEntriesFrom(NJLELAOLJLP, BJMNJNKILEG);
				break;
			case 42u:
				BKBIJBFNFNH.AddEntriesFrom(NJLELAOLJLP, JHGPDCEIKMI);
				break;
			case 50u:
				KMEHEFEEAKJ = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				PKFNGOOAPDH = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				if (LHAAPEOIEFA == null)
				{
					LHAAPEOIEFA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LHAAPEOIEFA);
				break;
			case 74u:
				NDHBIPOJEFD.AddEntriesFrom(NJLELAOLJLP, NEPNEEJIPEI);
				break;
			case 82u:
				DJNAJMDIDDK.AddEntriesFrom(NJLELAOLJLP, JGBLMJHFKOB);
				break;
			case 90u:
				MCGAPOEFHCD.AddEntriesFrom(NJLELAOLJLP, KOLHCBMIPGP);
				break;
			case 98u:
				OKGEBKEPODF.AddEntriesFrom(NJLELAOLJLP, FHGFJKJOFMJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MFNFLIEADHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.JOFKANPGNHN != 0)
		{
			JOFKANPGNHN = FAGMGGJEEDO.JOFKANPGNHN;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		PJEMODPOJJH.Add(FAGMGGJEEDO.PJEMODPOJJH);
		BKBIJBFNFNH.Add(FAGMGGJEEDO.BKBIJBFNFNH);
		if (FAGMGGJEEDO.KMEHEFEEAKJ.Length != 0)
		{
			KMEHEFEEAKJ = FAGMGGJEEDO.KMEHEFEEAKJ;
		}
		if (FAGMGGJEEDO.PKFNGOOAPDH.Length != 0)
		{
			PKFNGOOAPDH = FAGMGGJEEDO.PKFNGOOAPDH;
		}
		if (FAGMGGJEEDO.LHAAPEOIEFA != null)
		{
			if (LHAAPEOIEFA == null)
			{
				LHAAPEOIEFA = new JPKBLHJDOAI();
			}
			MCNOLDCKABI.MergeFrom(FAGMGGJEEDO.MCNOLDCKABI);
		}
		NDHBIPOJEFD.Add(FAGMGGJEEDO.NDHBIPOJEFD);
		DJNAJMDIDDK.Add(FAGMGGJEEDO.DJNAJMDIDDK);
		MCGAPOEFHCD.Add(FAGMGGJEEDO.MCGAPOEFHCD);
		OKGEBKEPODF.Add(FAGMGGJEEDO.OKGEBKEPODF);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MFNFLIEADHP()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MFNFLIEADHP FAGMGGJEEDO)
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
		if (JOFKANPGNHN != FAGMGGJEEDO.JOFKANPGNHN)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!JFGMAJNDNND.Equals(FAGMGGJEEDO.JFGMAJNDNND))
		{
			return false;
		}
		if (!OPCEENKLEDF.Equals(FAGMGGJEEDO.OPCEENKLEDF))
		{
			return false;
		}
		if (KMEHEFEEAKJ != FAGMGGJEEDO.KMEHEFEEAKJ)
		{
			return false;
		}
		if (PKFNGOOAPDH != FAGMGGJEEDO.PKFNGOOAPDH)
		{
			return false;
		}
		if (!object.Equals(MCNOLDCKABI, FAGMGGJEEDO.MCNOLDCKABI))
		{
			return false;
		}
		if (!HOAHKDGMLBE.Equals(FAGMGGJEEDO.HOAHKDGMLBE))
		{
			return false;
		}
		if (!BFPEBBPGAEB.Equals(FAGMGGJEEDO.BFPEBBPGAEB))
		{
			return false;
		}
		if (!LAJKIBKAOPH.Equals(FAGMGGJEEDO.LAJKIBKAOPH))
		{
			return false;
		}
		if (!OPPDEHPCOEF.Equals(FAGMGGJEEDO.OPPDEHPCOEF))
		{
			return false;
		}
		return true;
	}
}
