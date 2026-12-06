using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LJBODGMCKPM : FNJFJGIKAEC, IMessage<LJBODGMCKPM>, IMessage, IEquatable<LJBODGMCKPM>, IDeepCloneable<LJBODGMCKPM>
{
	private static readonly MessageParser<LJBODGMCKPM> MMNJJHHIGGP = new MessageParser<LJBODGMCKPM>(() => new LJBODGMCKPM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DDDIBKOKHKK = 2;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int EOHEDGBLBHD = 3;

	private JPKBLHJDOAI EAHJFPAKIOH;

	public const int MBKDANLEPDK = 4;

	private string GCMIOPOCHGH = "";

	public const int MKCBLPAPDKH = 5;

	private static readonly MapField<uint, uint>.Codec GOMMLEBOGAB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> IBKPNBOMGFP = new MapField<uint, uint>();

	public const int KDNDIOKOEIB = 6;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int EHNCHFHHLOA = 7;

	private JPKBLHJDOAI CNIPJGDNKCI;

	[DebuggerNonUserCode]
	public static MessageParser<LJBODGMCKPM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InformationDetailReflection.Descriptor.MessageTypes.get_Item(0);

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	public string PAPJDGEPNMB => NLCEOGLCJCH;

	public MapField<uint, uint> GOHLAPNFOGC => DENJMOOEJNL;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public JPKBLHJDOAI LOLMNEAPMIO => PKODEHJJAIN;

	[DebuggerNonUserCode]
	public LJBODGMCKPM(LJBODGMCKPM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		IBKPNBOMGFP = FAGMGGJEEDO.IBKPNBOMGFP.Clone();
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		PKODEHJJAIN = ((FAGMGGJEEDO.CNIPJGDNKCI != null) ? FAGMGGJEEDO.PKODEHJJAIN.Clone() : null);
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
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 26u:
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			case 34u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				IBKPNBOMGFP.AddEntriesFrom(NJLELAOLJLP, GOMMLEBOGAB);
				break;
			case 50u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 58u:
				if (CNIPJGDNKCI == null)
				{
					CNIPJGDNKCI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CNIPJGDNKCI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LJBODGMCKPM FAGMGGJEEDO)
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
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (!object.Equals(ODABMLGKIBL, FAGMGGJEEDO.ODABMLGKIBL))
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
		if (!object.Equals(PKODEHJJAIN, FAGMGGJEEDO.PKODEHJJAIN))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LJBODGMCKPM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		if (FAGMGGJEEDO.EAHJFPAKIOH != null)
		{
			if (EAHJFPAKIOH == null)
			{
				EAHJFPAKIOH = new JPKBLHJDOAI();
			}
			ODABMLGKIBL.MergeFrom(FAGMGGJEEDO.ODABMLGKIBL);
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH.Length != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		IBKPNBOMGFP.Add(FAGMGGJEEDO.IBKPNBOMGFP);
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		if (FAGMGGJEEDO.CNIPJGDNKCI != null)
		{
			if (CNIPJGDNKCI == null)
			{
				CNIPJGDNKCI = new JPKBLHJDOAI();
			}
			PKODEHJJAIN.MergeFrom(FAGMGGJEEDO.PKODEHJJAIN);
		}
	}

	[DebuggerNonUserCode]
	public LJBODGMCKPM()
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
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= DENJMOOEJNL.GetHashCode();
		num ^= NLDIEBOKMDP.GetHashCode();
		if (CNIPJGDNKCI != null)
		{
			num ^= PKODEHJJAIN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LJBODGMCKPM Clone()
	{
		return new LJBODGMCKPM(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJBODGMCKPM);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NLCEOGLCJCH);
		}
		num += IBKPNBOMGFP.CalculateSize(GOMMLEBOGAB);
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (CNIPJGDNKCI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PKODEHJJAIN);
		}
		return num;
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
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(NLCEOGLCJCH);
		}
		IBKPNBOMGFP.WriteTo(PIDKCNDGKEF, GOMMLEBOGAB);
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (CNIPJGDNKCI != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(PKODEHJJAIN);
		}
	}
}
