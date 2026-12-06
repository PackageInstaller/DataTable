using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IDOBABLBILM : FNJFJGIKAEC, IMessage<IDOBABLBILM>, IMessage, IEquatable<IDOBABLBILM>, IDeepCloneable<IDOBABLBILM>
{
	private static readonly MessageParser<IDOBABLBILM> MMNJJHHIGGP = new MessageParser<IDOBABLBILM>(() => new IDOBABLBILM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GFGGCOFOEFD = 2;

	private uint LECBPAAJMLB;

	public const int COFKAKMLFGO = 3;

	private uint PBJMDGGFMAC;

	public const int JLLHKIMAEHP = 4;

	private uint IAGEEKEFDOM;

	public const int FDELAJOIECE = 5;

	private static readonly FieldCodec<uint> KDCOOFEEAGK = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> BFPNPOCNICF = new RepeatedField<uint>();

	public const int FEADKHBDDJP = 6;

	private JPKBLHJDOAI HJHFAGGOCBL;

	public const int PEBAGPOPJML = 7;

	private JPKBLHJDOAI EMPCALKHLHI;

	public const int HDPPOFCLGCJ = 8;

	private JPKBLHJDOAI HDAJCJHCDGD;

	public const int KDNDIOKOEIB = 9;

	private static readonly FieldCodec<uint> ODAHKIECKLP = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> CCBJIGCMCBH = new RepeatedField<uint>();

	public const int EGPMJIECIOF = 10;

	private static readonly MapField<uint, uint>.Codec KGGIPLDCONP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 82u);

	private readonly MapField<uint, uint> EMNGOANFCNN = new MapField<uint, uint>();

	public const int IIKELDLOOFM = 11;

	private static readonly FieldCodec<uint> NHAOMPPICKB = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> IHHBEMMENOH = new RepeatedField<uint>();

	public const int NJJKKGFHHHB = 12;

	private JPKBLHJDOAI IGLOPHALBEO;

	public const int NIENLOCAKDI = 13;

	private static readonly FieldCodec<uint> NDJNPDOKELB = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> HHCFKFIIPCL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IDOBABLBILM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSystemExploreReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JPBCIDJEJIH
	{
		get
		{
			return LECBPAAJMLB;
		}
		set
		{
			LECBPAAJMLB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PPKCPCNMHNA
	{
		get
		{
			return PBJMDGGFMAC;
		}
		set
		{
			PBJMDGGFMAC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IGCLOCCBIIE
	{
		get
		{
			return IAGEEKEFDOM;
		}
		set
		{
			IAGEEKEFDOM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FFAHJOPCPBL => BFPNPOCNICF;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI EJGDODGHHJA
	{
		get
		{
			return HJHFAGGOCBL;
		}
		set
		{
			HJHFAGGOCBL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI AKFEGPNJHHK
	{
		get
		{
			return EMPCALKHLHI;
		}
		set
		{
			EMPCALKHLHI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JHLBIPIBOFE
	{
		get
		{
			return HDAJCJHCDGD;
		}
		set
		{
			HDAJCJHCDGD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public MapField<uint, uint> DCKOBNKKBMK => EMNGOANFCNN;

	[DebuggerNonUserCode]
	public RepeatedField<uint> IDHNKHMOEHN => IHHBEMMENOH;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CBJDALBBPGD
	{
		get
		{
			return IGLOPHALBEO;
		}
		set
		{
			IGLOPHALBEO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HFPOANJEDIB => HHCFKFIIPCL;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KBCJCGAFNKB => JPBCIDJEJIH;

	public uint JLBPPCKLMMJ => PPKCPCNMHNA;

	public uint CEJFBIBPCAE => IGCLOCCBIIE;

	public RepeatedField<uint> PGBOJOIBNEE => FFAHJOPCPBL;

	public JPKBLHJDOAI HKANKBLKPNF => EJGDODGHHJA;

	public JPKBLHJDOAI JDLOOLOGCEB => AKFEGPNJHHK;

	public JPKBLHJDOAI ADOKCJBPFJO => JHLBIPIBOFE;

	public RepeatedField<uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public MapField<uint, uint> HJABEMGELHJ => DCKOBNKKBMK;

	public RepeatedField<uint> AKJFLNJEBCF => IDHNKHMOEHN;

	public JPKBLHJDOAI GIJJAKIBKHF => CBJDALBBPGD;

	public RepeatedField<uint> PMFMDMBAMLB => HFPOANJEDIB;

	[DebuggerNonUserCode]
	public IDOBABLBILM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(IDOBABLBILM FAGMGGJEEDO)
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
		if (JPBCIDJEJIH != FAGMGGJEEDO.JPBCIDJEJIH)
		{
			return false;
		}
		if (PPKCPCNMHNA != FAGMGGJEEDO.PPKCPCNMHNA)
		{
			return false;
		}
		if (IGCLOCCBIIE != FAGMGGJEEDO.IGCLOCCBIIE)
		{
			return false;
		}
		if (!BFPNPOCNICF.Equals(FAGMGGJEEDO.BFPNPOCNICF))
		{
			return false;
		}
		if (!object.Equals(EJGDODGHHJA, FAGMGGJEEDO.EJGDODGHHJA))
		{
			return false;
		}
		if (!object.Equals(AKFEGPNJHHK, FAGMGGJEEDO.AKFEGPNJHHK))
		{
			return false;
		}
		if (!object.Equals(JHLBIPIBOFE, FAGMGGJEEDO.JHLBIPIBOFE))
		{
			return false;
		}
		if (!CCBJIGCMCBH.Equals(FAGMGGJEEDO.CCBJIGCMCBH))
		{
			return false;
		}
		if (!DCKOBNKKBMK.Equals(FAGMGGJEEDO.DCKOBNKKBMK))
		{
			return false;
		}
		if (!IHHBEMMENOH.Equals(FAGMGGJEEDO.IHHBEMMENOH))
		{
			return false;
		}
		if (!object.Equals(CBJDALBBPGD, FAGMGGJEEDO.CBJDALBBPGD))
		{
			return false;
		}
		if (!HHCFKFIIPCL.Equals(FAGMGGJEEDO.HHCFKFIIPCL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public IDOBABLBILM Clone()
	{
		return new IDOBABLBILM(this);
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
				JPBCIDJEJIH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PPKCPCNMHNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IGCLOCCBIIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				BFPNPOCNICF.AddEntriesFrom(NJLELAOLJLP, KDCOOFEEAGK);
				break;
			case 50u:
				if (HJHFAGGOCBL == null)
				{
					HJHFAGGOCBL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HJHFAGGOCBL);
				break;
			case 58u:
				if (EMPCALKHLHI == null)
				{
					EMPCALKHLHI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EMPCALKHLHI);
				break;
			case 66u:
				if (HDAJCJHCDGD == null)
				{
					HDAJCJHCDGD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HDAJCJHCDGD);
				break;
			case 72u:
			case 74u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, ODAHKIECKLP);
				break;
			case 82u:
				EMNGOANFCNN.AddEntriesFrom(NJLELAOLJLP, KGGIPLDCONP);
				break;
			case 88u:
			case 90u:
				IHHBEMMENOH.AddEntriesFrom(NJLELAOLJLP, NHAOMPPICKB);
				break;
			case 98u:
				if (IGLOPHALBEO == null)
				{
					IGLOPHALBEO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IGLOPHALBEO);
				break;
			case 104u:
			case 106u:
				HHCFKFIIPCL.AddEntriesFrom(NJLELAOLJLP, NDJNPDOKELB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JPBCIDJEJIH != 0)
		{
			num ^= JPBCIDJEJIH.GetHashCode();
		}
		if (PPKCPCNMHNA != 0)
		{
			num ^= PPKCPCNMHNA.GetHashCode();
		}
		if (IGCLOCCBIIE != 0)
		{
			num ^= IGCLOCCBIIE.GetHashCode();
		}
		num ^= BFPNPOCNICF.GetHashCode();
		if (HJHFAGGOCBL != null)
		{
			num ^= EJGDODGHHJA.GetHashCode();
		}
		if (EMPCALKHLHI != null)
		{
			num ^= AKFEGPNJHHK.GetHashCode();
		}
		if (HDAJCJHCDGD != null)
		{
			num ^= JHLBIPIBOFE.GetHashCode();
		}
		num ^= CCBJIGCMCBH.GetHashCode();
		num ^= DCKOBNKKBMK.GetHashCode();
		num ^= IHHBEMMENOH.GetHashCode();
		if (IGLOPHALBEO != null)
		{
			num ^= CBJDALBBPGD.GetHashCode();
		}
		return num ^ HHCFKFIIPCL.GetHashCode();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDOBABLBILM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IDOBABLBILM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.JPBCIDJEJIH != 0)
		{
			JPBCIDJEJIH = FAGMGGJEEDO.JPBCIDJEJIH;
		}
		if (FAGMGGJEEDO.PPKCPCNMHNA != 0)
		{
			PPKCPCNMHNA = FAGMGGJEEDO.PPKCPCNMHNA;
		}
		if (FAGMGGJEEDO.IGCLOCCBIIE != 0)
		{
			IGCLOCCBIIE = FAGMGGJEEDO.IGCLOCCBIIE;
		}
		BFPNPOCNICF.Add(FAGMGGJEEDO.BFPNPOCNICF);
		if (FAGMGGJEEDO.HJHFAGGOCBL != null)
		{
			if (HJHFAGGOCBL == null)
			{
				HJHFAGGOCBL = new JPKBLHJDOAI();
			}
			EJGDODGHHJA.MergeFrom(FAGMGGJEEDO.EJGDODGHHJA);
		}
		if (FAGMGGJEEDO.EMPCALKHLHI != null)
		{
			if (EMPCALKHLHI == null)
			{
				EMPCALKHLHI = new JPKBLHJDOAI();
			}
			AKFEGPNJHHK.MergeFrom(FAGMGGJEEDO.AKFEGPNJHHK);
		}
		if (FAGMGGJEEDO.HDAJCJHCDGD != null)
		{
			if (HDAJCJHCDGD == null)
			{
				HDAJCJHCDGD = new JPKBLHJDOAI();
			}
			JHLBIPIBOFE.MergeFrom(FAGMGGJEEDO.JHLBIPIBOFE);
		}
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		EMNGOANFCNN.Add(FAGMGGJEEDO.EMNGOANFCNN);
		IHHBEMMENOH.Add(FAGMGGJEEDO.IHHBEMMENOH);
		if (FAGMGGJEEDO.IGLOPHALBEO != null)
		{
			if (IGLOPHALBEO == null)
			{
				IGLOPHALBEO = new JPKBLHJDOAI();
			}
			CBJDALBBPGD.MergeFrom(FAGMGGJEEDO.CBJDALBBPGD);
		}
		HHCFKFIIPCL.Add(FAGMGGJEEDO.HHCFKFIIPCL);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JPBCIDJEJIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JPBCIDJEJIH);
		}
		if (PPKCPCNMHNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PPKCPCNMHNA);
		}
		if (IGCLOCCBIIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IGCLOCCBIIE);
		}
		BFPNPOCNICF.WriteTo(PIDKCNDGKEF, KDCOOFEEAGK);
		if (HJHFAGGOCBL != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(EJGDODGHHJA);
		}
		if (EMPCALKHLHI != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(AKFEGPNJHHK);
		}
		if (HDAJCJHCDGD != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(JHLBIPIBOFE);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, ODAHKIECKLP);
		EMNGOANFCNN.WriteTo(PIDKCNDGKEF, KGGIPLDCONP);
		IHHBEMMENOH.WriteTo(PIDKCNDGKEF, NHAOMPPICKB);
		if (IGLOPHALBEO != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(CBJDALBBPGD);
		}
		HHCFKFIIPCL.WriteTo(PIDKCNDGKEF, NDJNPDOKELB);
	}

	[DebuggerNonUserCode]
	public IDOBABLBILM(IDOBABLBILM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LECBPAAJMLB = FAGMGGJEEDO.LECBPAAJMLB;
		PBJMDGGFMAC = FAGMGGJEEDO.PBJMDGGFMAC;
		IAGEEKEFDOM = FAGMGGJEEDO.IAGEEKEFDOM;
		BFPNPOCNICF = FAGMGGJEEDO.BFPNPOCNICF.Clone();
		EJGDODGHHJA = ((FAGMGGJEEDO.HJHFAGGOCBL != null) ? FAGMGGJEEDO.EJGDODGHHJA.Clone() : null);
		AKFEGPNJHHK = ((FAGMGGJEEDO.EMPCALKHLHI != null) ? FAGMGGJEEDO.AKFEGPNJHHK.Clone() : null);
		JHLBIPIBOFE = ((FAGMGGJEEDO.HDAJCJHCDGD != null) ? FAGMGGJEEDO.JHLBIPIBOFE.Clone() : null);
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		EMNGOANFCNN = FAGMGGJEEDO.EMNGOANFCNN.Clone();
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH.Clone();
		CBJDALBBPGD = ((FAGMGGJEEDO.IGLOPHALBEO != null) ? FAGMGGJEEDO.CBJDALBBPGD.Clone() : null);
		HHCFKFIIPCL = FAGMGGJEEDO.HHCFKFIIPCL.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JPBCIDJEJIH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPBCIDJEJIH);
		}
		if (PPKCPCNMHNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPKCPCNMHNA);
		}
		if (IGCLOCCBIIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGCLOCCBIIE);
		}
		num += BFPNPOCNICF.CalculateSize(KDCOOFEEAGK);
		if (HJHFAGGOCBL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EJGDODGHHJA);
		}
		if (EMPCALKHLHI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AKFEGPNJHHK);
		}
		if (HDAJCJHCDGD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JHLBIPIBOFE);
		}
		num += CCBJIGCMCBH.CalculateSize(ODAHKIECKLP);
		num += EMNGOANFCNN.CalculateSize(KGGIPLDCONP);
		num += IHHBEMMENOH.CalculateSize(NHAOMPPICKB);
		if (IGLOPHALBEO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBJDALBBPGD);
		}
		return num + HHCFKFIIPCL.CalculateSize(NDJNPDOKELB);
	}
}
