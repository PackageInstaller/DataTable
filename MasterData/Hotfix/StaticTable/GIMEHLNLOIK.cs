using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GIMEHLNLOIK : FNJFJGIKAEC, IMessage<GIMEHLNLOIK>, IMessage, IEquatable<GIMEHLNLOIK>, IDeepCloneable<GIMEHLNLOIK>
{
	private static readonly MessageParser<GIMEHLNLOIK> MMNJJHHIGGP = new MessageParser<GIMEHLNLOIK>(() => new GIMEHLNLOIK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int KHJLDEGMBPK = 3;

	private uint NONADLJIBJH;

	public const int DDDIBKOKHKK = 4;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int LNKMEFAJMGG = 5;

	private uint CFECHJBPPKP;

	public const int EOHEDGBLBHD = 6;

	private JPKBLHJDOAI EAHJFPAKIOH;

	public const int EHNCHFHHLOA = 7;

	private JPKBLHJDOAI CNIPJGDNKCI;

	public const int MBKDANLEPDK = 8;

	private string GCMIOPOCHGH = "";

	public const int MKCBLPAPDKH = 9;

	private static readonly MapField<uint, uint>.Codec GOMMLEBOGAB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> IBKPNBOMGFP = new MapField<uint, uint>();

	public const int KDNDIOKOEIB = 10;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 82u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int LKMFBFFEDAK = 11;

	private uint JIBLHLBHOCC;

	public const int ADPNKPMOJBA = 12;

	private uint NCMPPBGHBLJ;

	[DebuggerNonUserCode]
	public static MessageParser<GIMEHLNLOIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InformationDetailCsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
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
	public uint IHHDDDEGOLG
	{
		get
		{
			return CFECHJBPPKP;
		}
		set
		{
			CFECHJBPPKP = value;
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
	public JPKBLHJDOAI PKODEHJJAIN
	{
		get
		{
			return CNIPJGDNKCI;
		}
		set
		{
			CNIPJGDNKCI = value;
		}
	}

	[DebuggerNonUserCode]
	public string NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> DENJMOOEJNL => IBKPNBOMGFP;

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KEAADGMADJC
	{
		get
		{
			return NCMPPBGHBLJ;
		}
		set
		{
			NCMPPBGHBLJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public uint IGEOHDDMPBF => IHHDDDEGOLG;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	public JPKBLHJDOAI LOLMNEAPMIO => PKODEHJJAIN;

	public string PAPJDGEPNMB => NLCEOGLCJCH;

	public MapField<uint, uint> GOHLAPNFOGC => DENJMOOEJNL;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint LEEOJJADBJO => KEAADGMADJC;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (IHHDDDEGOLG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IHHDDDEGOLG);
		}
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
		if (CNIPJGDNKCI != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(PKODEHJJAIN);
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(NLCEOGLCJCH);
		}
		IBKPNBOMGFP.WriteTo(PIDKCNDGKEF, GOMMLEBOGAB);
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (KEAADGMADJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(KEAADGMADJC);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 40u:
				IHHDDDEGOLG = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			case 58u:
				if (CNIPJGDNKCI == null)
				{
					CNIPJGDNKCI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CNIPJGDNKCI);
				break;
			case 66u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				IBKPNBOMGFP.AddEntriesFrom(NJLELAOLJLP, GOMMLEBOGAB);
				break;
			case 82u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 88u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				KEAADGMADJC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GIMEHLNLOIK()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (IHHDDDEGOLG != 0)
		{
			num ^= IHHDDDEGOLG.GetHashCode();
		}
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		if (CNIPJGDNKCI != null)
		{
			num ^= PKODEHJJAIN.GetHashCode();
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= DENJMOOEJNL.GetHashCode();
		num ^= NLDIEBOKMDP.GetHashCode();
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (KEAADGMADJC != 0)
		{
			num ^= KEAADGMADJC.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public GIMEHLNLOIK(GIMEHLNLOIK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		CFECHJBPPKP = FAGMGGJEEDO.CFECHJBPPKP;
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
		PKODEHJJAIN = ((FAGMGGJEEDO.CNIPJGDNKCI != null) ? FAGMGGJEEDO.PKODEHJJAIN.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		IBKPNBOMGFP = FAGMGGJEEDO.IBKPNBOMGFP.Clone();
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		NCMPPBGHBLJ = FAGMGGJEEDO.NCMPPBGHBLJ;
	}

	[DebuggerNonUserCode]
	public GIMEHLNLOIK Clone()
	{
		return new GIMEHLNLOIK(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GIMEHLNLOIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		if (FAGMGGJEEDO.IHHDDDEGOLG != 0)
		{
			IHHDDDEGOLG = FAGMGGJEEDO.IHHDDDEGOLG;
		}
		if (FAGMGGJEEDO.EAHJFPAKIOH != null)
		{
			if (EAHJFPAKIOH == null)
			{
				EAHJFPAKIOH = new JPKBLHJDOAI();
			}
			ODABMLGKIBL.MergeFrom(FAGMGGJEEDO.ODABMLGKIBL);
		}
		if (FAGMGGJEEDO.CNIPJGDNKCI != null)
		{
			if (CNIPJGDNKCI == null)
			{
				CNIPJGDNKCI = new JPKBLHJDOAI();
			}
			PKODEHJJAIN.MergeFrom(FAGMGGJEEDO.PKODEHJJAIN);
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH.Length != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		IBKPNBOMGFP.Add(FAGMGGJEEDO.IBKPNBOMGFP);
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		if (FAGMGGJEEDO.KEAADGMADJC != 0)
		{
			KEAADGMADJC = FAGMGGJEEDO.KEAADGMADJC;
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (IHHDDDEGOLG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHHDDDEGOLG);
		}
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
		}
		if (CNIPJGDNKCI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PKODEHJJAIN);
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NLCEOGLCJCH);
		}
		num += IBKPNBOMGFP.CalculateSize(GOMMLEBOGAB);
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (KEAADGMADJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEAADGMADJC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GIMEHLNLOIK);
	}

	[DebuggerNonUserCode]
	public bool Equals(GIMEHLNLOIK FAGMGGJEEDO)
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
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (IHHDDDEGOLG != FAGMGGJEEDO.IHHDDDEGOLG)
		{
			return false;
		}
		if (!object.Equals(ODABMLGKIBL, FAGMGGJEEDO.ODABMLGKIBL))
		{
			return false;
		}
		if (!object.Equals(PKODEHJJAIN, FAGMGGJEEDO.PKODEHJJAIN))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!DENJMOOEJNL.Equals(FAGMGGJEEDO.DENJMOOEJNL))
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (KEAADGMADJC != FAGMGGJEEDO.KEAADGMADJC)
		{
			return false;
		}
		return true;
	}
}
