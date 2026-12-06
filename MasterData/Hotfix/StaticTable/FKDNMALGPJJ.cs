using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FKDNMALGPJJ : FNJFJGIKAEC, IMessage<FKDNMALGPJJ>, IMessage, IEquatable<FKDNMALGPJJ>, IDeepCloneable<FKDNMALGPJJ>
{
	private static readonly MessageParser<FKDNMALGPJJ> MMNJJHHIGGP = new MessageParser<FKDNMALGPJJ>(() => new FKDNMALGPJJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int LPDMKABEHLJ = 3;

	private uint PPEKMLDDNND;

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int CKKJNFPOIEF = 5;

	private uint DEMNKNDBLGH;

	public const int KLGAHKOFEPM = 6;

	private uint NHBLLLNIHPJ;

	public const int OOBIBKBABLB = 7;

	private string KIDKPOGECOD = "";

	public const int EOHEDGBLBHD = 8;

	private JPKBLHJDOAI EAHJFPAKIOH;

	public const int NIHNOCKBDPG = 9;

	private string JMBBMBOMCKB = "";

	public const int BFBIHFIENOI = 10;

	private string CHJGNBODHHD = "";

	public const int KDNDIOKOEIB = 11;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 90u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FKDNMALGPJJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CharacterAvgReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AMAINBNGKAK
	{
		get
		{
			return DEMNKNDBLGH;
		}
		set
		{
			DEMNKNDBLGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EIPOJCHHEAN
	{
		get
		{
			return NHBLLLNIHPJ;
		}
		set
		{
			NHBLLLNIHPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MELMINKECEM
	{
		get
		{
			return KIDKPOGECOD;
		}
		set
		{
			KIDKPOGECOD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ODABMLGKIBL
	{
		get
		{
			return EAHJFPAKIOH;
		}
		set
		{
			EAHJFPAKIOH = value;
		}
	}

	[DebuggerNonUserCode]
	public string MJCJGJMKAGE
	{
		get
		{
			return JMBBMBOMCKB;
		}
		set
		{
			JMBBMBOMCKB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LKAKPLBFIDE
	{
		get
		{
			return CHJGNBODHHD;
		}
		set
		{
			CHJGNBODHHD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint FJPEDDJOIPP => AMAINBNGKAK;

	public uint OAGMJOBOMEP => EIPOJCHHEAN;

	public string FOLBFGGBDAM => MELMINKECEM;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	public string JFBIPEDMBIJ => MJCJGJMKAGE;

	public string AHDHDOOHELF => LKAKPLBFIDE;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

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
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (AMAINBNGKAK != 0)
		{
			num ^= AMAINBNGKAK.GetHashCode();
		}
		if (EIPOJCHHEAN != 0)
		{
			num ^= EIPOJCHHEAN.GetHashCode();
		}
		if (MELMINKECEM.Length != 0)
		{
			num ^= MELMINKECEM.GetHashCode();
		}
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		if (MJCJGJMKAGE.Length != 0)
		{
			num ^= MJCJGJMKAGE.GetHashCode();
		}
		if (LKAKPLBFIDE.Length != 0)
		{
			num ^= LKAKPLBFIDE.GetHashCode();
		}
		return num ^ NLDIEBOKMDP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(FKDNMALGPJJ FAGMGGJEEDO)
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
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (AMAINBNGKAK != FAGMGGJEEDO.AMAINBNGKAK)
		{
			return false;
		}
		if (EIPOJCHHEAN != FAGMGGJEEDO.EIPOJCHHEAN)
		{
			return false;
		}
		if (MELMINKECEM != FAGMGGJEEDO.MELMINKECEM)
		{
			return false;
		}
		if (!object.Equals(ODABMLGKIBL, FAGMGGJEEDO.ODABMLGKIBL))
		{
			return false;
		}
		if (MJCJGJMKAGE != FAGMGGJEEDO.MJCJGJMKAGE)
		{
			return false;
		}
		if (LKAKPLBFIDE != FAGMGGJEEDO.LKAKPLBFIDE)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		return true;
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
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (AMAINBNGKAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(AMAINBNGKAK);
		}
		if (EIPOJCHHEAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(EIPOJCHHEAN);
		}
		if (MELMINKECEM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(MELMINKECEM);
		}
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
		if (MJCJGJMKAGE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(MJCJGJMKAGE);
		}
		if (LKAKPLBFIDE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(LKAKPLBFIDE);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
	}

	[DebuggerNonUserCode]
	public FKDNMALGPJJ()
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 40u:
				AMAINBNGKAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				EIPOJCHHEAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				MELMINKECEM = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			case 74u:
				MJCJGJMKAGE = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				LKAKPLBFIDE = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FKDNMALGPJJ);
	}

	[DebuggerNonUserCode]
	public FKDNMALGPJJ(FKDNMALGPJJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH;
		NHBLLLNIHPJ = FAGMGGJEEDO.NHBLLLNIHPJ;
		KIDKPOGECOD = FAGMGGJEEDO.KIDKPOGECOD;
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
		JMBBMBOMCKB = FAGMGGJEEDO.JMBBMBOMCKB;
		CHJGNBODHHD = FAGMGGJEEDO.CHJGNBODHHD;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FKDNMALGPJJ Clone()
	{
		return new FKDNMALGPJJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FKDNMALGPJJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.AMAINBNGKAK != 0)
		{
			AMAINBNGKAK = FAGMGGJEEDO.AMAINBNGKAK;
		}
		if (FAGMGGJEEDO.EIPOJCHHEAN != 0)
		{
			EIPOJCHHEAN = FAGMGGJEEDO.EIPOJCHHEAN;
		}
		if (FAGMGGJEEDO.MELMINKECEM.Length != 0)
		{
			MELMINKECEM = FAGMGGJEEDO.MELMINKECEM;
		}
		if (FAGMGGJEEDO.EAHJFPAKIOH != null)
		{
			if (EAHJFPAKIOH == null)
			{
				EAHJFPAKIOH = new JPKBLHJDOAI();
			}
			ODABMLGKIBL.MergeFrom(FAGMGGJEEDO.ODABMLGKIBL);
		}
		if (FAGMGGJEEDO.MJCJGJMKAGE.Length != 0)
		{
			MJCJGJMKAGE = FAGMGGJEEDO.MJCJGJMKAGE;
		}
		if (FAGMGGJEEDO.LKAKPLBFIDE.Length != 0)
		{
			LKAKPLBFIDE = FAGMGGJEEDO.LKAKPLBFIDE;
		}
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (AMAINBNGKAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMAINBNGKAK);
		}
		if (EIPOJCHHEAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIPOJCHHEAN);
		}
		if (MELMINKECEM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MELMINKECEM);
		}
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
		}
		if (MJCJGJMKAGE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MJCJGJMKAGE);
		}
		if (LKAKPLBFIDE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LKAKPLBFIDE);
		}
		return num + CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
	}
}
