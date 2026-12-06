using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GIGHHLGHCEA : FNJFJGIKAEC, IMessage<GIGHHLGHCEA>, IMessage, IEquatable<GIGHHLGHCEA>, IDeepCloneable<GIGHHLGHCEA>
{
	private static readonly MessageParser<GIGHHLGHCEA> MMNJJHHIGGP = new MessageParser<GIGHHLGHCEA>(() => new GIGHHLGHCEA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BCHPAKBNELK = 2;

	private JPKBLHJDOAI NMOILDJEMNP;

	public const int EMHKNCELIGF = 3;

	private string GKCCNNGIHCC = "";

	public const int MMLNKPFEMIB = 4;

	private string BFCPFIBBKPN = "";

	public const int EALEKADJJCI = 5;

	private static readonly FieldCodec<uint> HDODMPGKMBD = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> HKIFMBMEOBL = new RepeatedField<uint>();

	public const int FKIDENFKMNC = 6;

	private uint NJKGJNKEGNE;

	public const int HDFDGPAPLAB = 7;

	private static readonly FieldCodec<uint> MPPLGPLHAOC = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> DCPLEEOGDOO = new RepeatedField<uint>();

	public const int COGNANIGNDB = 8;

	private string EJDJIPNHJEG = "";

	public const int BHAIIFJGMOI = 9;

	private JPKBLHJDOAI CGMNLPFBLGE;

	public const int PDCKALFOFBB = 10;

	private static readonly MapField<uint, uint>.Codec EFCPKPDKOFN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 82u);

	private readonly MapField<uint, uint> BKKMLHOEOIJ = new MapField<uint, uint>();

	public const int KPINONDIGOJ = 11;

	private static readonly FieldCodec<uint> GNDFEJOLHDC = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> FIFMAOABHIJ = new RepeatedField<uint>();

	public const int EMEGLJGEIJN = 12;

	private uint MHKDPAPLIDI;

	[DebuggerNonUserCode]
	public static MessageParser<GIGHHLGHCEA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatTutorialChapterReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI JJDHDCMAPJF
	{
		get
		{
			return NMOILDJEMNP;
		}
		set
		{
			NMOILDJEMNP = value;
		}
	}

	[DebuggerNonUserCode]
	public string IMIFDNGKAHP
	{
		get
		{
			return GKCCNNGIHCC;
		}
		set
		{
			GKCCNNGIHCC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KKMIFNHONCA
	{
		get
		{
			return BFCPFIBBKPN;
		}
		set
		{
			BFCPFIBBKPN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PGBJFHGOOLP => HKIFMBMEOBL;

	[DebuggerNonUserCode]
	public uint CKGFHCJLJAD
	{
		get
		{
			return NJKGJNKEGNE;
		}
		set
		{
			NJKGJNKEGNE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PFJOAKBEFJI => DCPLEEOGDOO;

	[DebuggerNonUserCode]
	public string HCHBJPNFOKN
	{
		get
		{
			return EJDJIPNHJEG;
		}
		set
		{
			EJDJIPNHJEG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DBMCDGBPOOL
	{
		get
		{
			return CGMNLPFBLGE;
		}
		set
		{
			CGMNLPFBLGE = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> AFMEPJCNMBN => BKKMLHOEOIJ;

	[DebuggerNonUserCode]
	public RepeatedField<uint> IJGICHFFAEH => FIFMAOABHIJ;

	[DebuggerNonUserCode]
	public uint CDDHKLFMIPN
	{
		get
		{
			return MHKDPAPLIDI;
		}
		set
		{
			MHKDPAPLIDI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI DEJGCKAIFHD => JJDHDCMAPJF;

	public string KOONJFLHNMK => IMIFDNGKAHP;

	public string KFKPIIOHKGC => KKMIFNHONCA;

	public RepeatedField<uint> KEEMMIHOOND => PGBJFHGOOLP;

	public uint DIEMJAOEPEN => CKGFHCJLJAD;

	public RepeatedField<uint> CEMDOIADFDA => PFJOAKBEFJI;

	public string IAAOCHAOIDE => HCHBJPNFOKN;

	public JPKBLHJDOAI KLKMGAGIJKB => DBMCDGBPOOL;

	public MapField<uint, uint> IOPGMMMFOBC => AFMEPJCNMBN;

	public RepeatedField<uint> AHEHOMEIAAF => IJGICHFFAEH;

	public uint CCFNHMPLDLO => CDDHKLFMIPN;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NMOILDJEMNP != null)
		{
			num ^= JJDHDCMAPJF.GetHashCode();
		}
		if (IMIFDNGKAHP.Length != 0)
		{
			num ^= IMIFDNGKAHP.GetHashCode();
		}
		if (KKMIFNHONCA.Length != 0)
		{
			num ^= KKMIFNHONCA.GetHashCode();
		}
		num ^= HKIFMBMEOBL.GetHashCode();
		if (CKGFHCJLJAD != 0)
		{
			num ^= CKGFHCJLJAD.GetHashCode();
		}
		num ^= DCPLEEOGDOO.GetHashCode();
		if (HCHBJPNFOKN.Length != 0)
		{
			num ^= HCHBJPNFOKN.GetHashCode();
		}
		if (CGMNLPFBLGE != null)
		{
			num ^= DBMCDGBPOOL.GetHashCode();
		}
		num ^= AFMEPJCNMBN.GetHashCode();
		num ^= FIFMAOABHIJ.GetHashCode();
		if (CDDHKLFMIPN != 0)
		{
			num ^= CDDHKLFMIPN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(GIGHHLGHCEA FAGMGGJEEDO)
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
		if (!object.Equals(JJDHDCMAPJF, FAGMGGJEEDO.JJDHDCMAPJF))
		{
			return false;
		}
		if (IMIFDNGKAHP != FAGMGGJEEDO.IMIFDNGKAHP)
		{
			return false;
		}
		if (KKMIFNHONCA != FAGMGGJEEDO.KKMIFNHONCA)
		{
			return false;
		}
		if (!HKIFMBMEOBL.Equals(FAGMGGJEEDO.HKIFMBMEOBL))
		{
			return false;
		}
		if (CKGFHCJLJAD != FAGMGGJEEDO.CKGFHCJLJAD)
		{
			return false;
		}
		if (!DCPLEEOGDOO.Equals(FAGMGGJEEDO.DCPLEEOGDOO))
		{
			return false;
		}
		if (HCHBJPNFOKN != FAGMGGJEEDO.HCHBJPNFOKN)
		{
			return false;
		}
		if (!object.Equals(DBMCDGBPOOL, FAGMGGJEEDO.DBMCDGBPOOL))
		{
			return false;
		}
		if (!AFMEPJCNMBN.Equals(FAGMGGJEEDO.AFMEPJCNMBN))
		{
			return false;
		}
		if (!FIFMAOABHIJ.Equals(FAGMGGJEEDO.FIFMAOABHIJ))
		{
			return false;
		}
		if (CDDHKLFMIPN != FAGMGGJEEDO.CDDHKLFMIPN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public GIGHHLGHCEA()
	{
	}

	[DebuggerNonUserCode]
	public GIGHHLGHCEA(GIGHHLGHCEA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JJDHDCMAPJF = ((FAGMGGJEEDO.NMOILDJEMNP != null) ? FAGMGGJEEDO.JJDHDCMAPJF.Clone() : null);
		GKCCNNGIHCC = FAGMGGJEEDO.GKCCNNGIHCC;
		BFCPFIBBKPN = FAGMGGJEEDO.BFCPFIBBKPN;
		HKIFMBMEOBL = FAGMGGJEEDO.HKIFMBMEOBL.Clone();
		NJKGJNKEGNE = FAGMGGJEEDO.NJKGJNKEGNE;
		DCPLEEOGDOO = FAGMGGJEEDO.DCPLEEOGDOO.Clone();
		EJDJIPNHJEG = FAGMGGJEEDO.EJDJIPNHJEG;
		DBMCDGBPOOL = ((FAGMGGJEEDO.CGMNLPFBLGE != null) ? FAGMGGJEEDO.DBMCDGBPOOL.Clone() : null);
		BKKMLHOEOIJ = FAGMGGJEEDO.BKKMLHOEOIJ.Clone();
		FIFMAOABHIJ = FAGMGGJEEDO.FIFMAOABHIJ.Clone();
		MHKDPAPLIDI = FAGMGGJEEDO.MHKDPAPLIDI;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NMOILDJEMNP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(JJDHDCMAPJF);
		}
		if (IMIFDNGKAHP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(IMIFDNGKAHP);
		}
		if (KKMIFNHONCA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(KKMIFNHONCA);
		}
		HKIFMBMEOBL.WriteTo(PIDKCNDGKEF, HDODMPGKMBD);
		if (CKGFHCJLJAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CKGFHCJLJAD);
		}
		DCPLEEOGDOO.WriteTo(PIDKCNDGKEF, MPPLGPLHAOC);
		if (HCHBJPNFOKN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(HCHBJPNFOKN);
		}
		if (CGMNLPFBLGE != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(DBMCDGBPOOL);
		}
		BKKMLHOEOIJ.WriteTo(PIDKCNDGKEF, EFCPKPDKOFN);
		FIFMAOABHIJ.WriteTo(PIDKCNDGKEF, GNDFEJOLHDC);
		if (CDDHKLFMIPN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(CDDHKLFMIPN);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GIGHHLGHCEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NMOILDJEMNP != null)
		{
			if (NMOILDJEMNP == null)
			{
				NMOILDJEMNP = new JPKBLHJDOAI();
			}
			JJDHDCMAPJF.MergeFrom(FAGMGGJEEDO.JJDHDCMAPJF);
		}
		if (FAGMGGJEEDO.IMIFDNGKAHP.Length != 0)
		{
			IMIFDNGKAHP = FAGMGGJEEDO.IMIFDNGKAHP;
		}
		if (FAGMGGJEEDO.KKMIFNHONCA.Length != 0)
		{
			KKMIFNHONCA = FAGMGGJEEDO.KKMIFNHONCA;
		}
		HKIFMBMEOBL.Add(FAGMGGJEEDO.HKIFMBMEOBL);
		if (FAGMGGJEEDO.CKGFHCJLJAD != 0)
		{
			CKGFHCJLJAD = FAGMGGJEEDO.CKGFHCJLJAD;
		}
		DCPLEEOGDOO.Add(FAGMGGJEEDO.DCPLEEOGDOO);
		if (FAGMGGJEEDO.HCHBJPNFOKN.Length != 0)
		{
			HCHBJPNFOKN = FAGMGGJEEDO.HCHBJPNFOKN;
		}
		if (FAGMGGJEEDO.CGMNLPFBLGE != null)
		{
			if (CGMNLPFBLGE == null)
			{
				CGMNLPFBLGE = new JPKBLHJDOAI();
			}
			DBMCDGBPOOL.MergeFrom(FAGMGGJEEDO.DBMCDGBPOOL);
		}
		BKKMLHOEOIJ.Add(FAGMGGJEEDO.BKKMLHOEOIJ);
		FIFMAOABHIJ.Add(FAGMGGJEEDO.FIFMAOABHIJ);
		if (FAGMGGJEEDO.CDDHKLFMIPN != 0)
		{
			CDDHKLFMIPN = FAGMGGJEEDO.CDDHKLFMIPN;
		}
	}

	[DebuggerNonUserCode]
	public GIGHHLGHCEA Clone()
	{
		return new GIGHHLGHCEA(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GIGHHLGHCEA);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NMOILDJEMNP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JJDHDCMAPJF);
		}
		if (IMIFDNGKAHP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IMIFDNGKAHP);
		}
		if (KKMIFNHONCA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KKMIFNHONCA);
		}
		num += HKIFMBMEOBL.CalculateSize(HDODMPGKMBD);
		if (CKGFHCJLJAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CKGFHCJLJAD);
		}
		num += DCPLEEOGDOO.CalculateSize(MPPLGPLHAOC);
		if (HCHBJPNFOKN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HCHBJPNFOKN);
		}
		if (CGMNLPFBLGE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DBMCDGBPOOL);
		}
		num += BKKMLHOEOIJ.CalculateSize(EFCPKPDKOFN);
		num += FIFMAOABHIJ.CalculateSize(GNDFEJOLHDC);
		if (CDDHKLFMIPN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CDDHKLFMIPN);
		}
		return num;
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
				if (NMOILDJEMNP == null)
				{
					NMOILDJEMNP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NMOILDJEMNP);
				break;
			case 26u:
				IMIFDNGKAHP = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				KKMIFNHONCA = NJLELAOLJLP.ReadString();
				break;
			case 40u:
			case 42u:
				HKIFMBMEOBL.AddEntriesFrom(NJLELAOLJLP, HDODMPGKMBD);
				break;
			case 48u:
				CKGFHCJLJAD = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				DCPLEEOGDOO.AddEntriesFrom(NJLELAOLJLP, MPPLGPLHAOC);
				break;
			case 66u:
				HCHBJPNFOKN = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				if (CGMNLPFBLGE == null)
				{
					CGMNLPFBLGE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CGMNLPFBLGE);
				break;
			case 82u:
				BKKMLHOEOIJ.AddEntriesFrom(NJLELAOLJLP, EFCPKPDKOFN);
				break;
			case 88u:
			case 90u:
				FIFMAOABHIJ.AddEntriesFrom(NJLELAOLJLP, GNDFEJOLHDC);
				break;
			case 96u:
				CDDHKLFMIPN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
