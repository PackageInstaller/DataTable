using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NPJFJLILBKG : FNJFJGIKAEC, IMessage<NPJFJLILBKG>, IMessage, IEquatable<NPJFJLILBKG>, IDeepCloneable<NPJFJLILBKG>
{
	private static readonly MessageParser<NPJFJLILBKG> MMNJJHHIGGP = new MessageParser<NPJFJLILBKG>(() => new NPJFJLILBKG());

	public const int GPLMEPJHHAM = 1;

	private uint LBIJEAFINPG;

	public const int IDALMJABKDN = 2;

	private JPKBLHJDOAI CMCFOMJIIFF;

	public const int JCDKLELMFCH = 3;

	private string MDHOMMPJPEI = "";

	public const int MKBPFAKFLCM = 4;

	private int KCHIPJNPKIH;

	public const int PDBPNFDKIBN = 5;

	private string DJMMDBCHKJF = "";

	public const int CCIGEGDNMDM = 6;

	private JPKBLHJDOAI OABEELFNFHO;

	public const int HNOOGMPJJDD = 7;

	private JPKBLHJDOAI OMCDNPCDELC;

	public const int GPIBEKJAAII = 8;

	private int IHDAKMHFECJ;

	public const int HCLLCIJPPEB = 9;

	private int FEPBNJDMOCP;

	public const int MHIJHLCKKEK = 10;

	private uint LMEDICLGFFA;

	[DebuggerNonUserCode]
	public static MessageParser<NPJFJLILBKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ButtgamePropReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint ICFCEIKGKAC
	{
		get
		{
			return LBIJEAFINPG;
		}
		set
		{
			LBIJEAFINPG = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MAGEJNCFCBP
	{
		get
		{
			return CMCFOMJIIFF;
		}
		set
		{
			CMCFOMJIIFF = value;
		}
	}

	[DebuggerNonUserCode]
	public string KHLFECBAFEG
	{
		get
		{
			return MDHOMMPJPEI;
		}
		set
		{
			MDHOMMPJPEI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int DGHMHIKILDK
	{
		get
		{
			return KCHIPJNPKIH;
		}
		set
		{
			KCHIPJNPKIH = value;
		}
	}

	[DebuggerNonUserCode]
	public string BGKLAAIABCK
	{
		get
		{
			return DJMMDBCHKJF;
		}
		set
		{
			DJMMDBCHKJF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CKNIKBGKEMN
	{
		get
		{
			return OABEELFNFHO;
		}
		set
		{
			OABEELFNFHO = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NIBMHGNPGDI
	{
		get
		{
			return OMCDNPCDELC;
		}
		set
		{
			OMCDNPCDELC = value;
		}
	}

	[DebuggerNonUserCode]
	public int APIGJNKPBLN
	{
		get
		{
			return IHDAKMHFECJ;
		}
		set
		{
			IHDAKMHFECJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CPPHIKJLDND
	{
		get
		{
			return FEPBNJDMOCP;
		}
		set
		{
			FEPBNJDMOCP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KJEMCECMHAM
	{
		get
		{
			return LMEDICLGFFA;
		}
		set
		{
			LMEDICLGFFA = value;
		}
	}

	public uint OPMIEPBIMDL => ICFCEIKGKAC;

	public JPKBLHJDOAI HCLKEEBNBEB => MAGEJNCFCBP;

	public string IDCPLKBJNPM => KHLFECBAFEG;

	public int CLPHJBMIPPD => DGHMHIKILDK;

	public string DEAJEALJDOF => BGKLAAIABCK;

	public JPKBLHJDOAI NGEEGEAGHFD => CKNIKBGKEMN;

	public JPKBLHJDOAI COHKAAKBGKI => NIBMHGNPGDI;

	public int FBNKEMMANKE => APIGJNKPBLN;

	public int GEEFDOPLJOH => CPPHIKJLDND;

	public uint MJMBLMAANAJ => KJEMCECMHAM;

	[DebuggerNonUserCode]
	public NPJFJLILBKG()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NPJFJLILBKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ICFCEIKGKAC != FAGMGGJEEDO.ICFCEIKGKAC)
		{
			return false;
		}
		if (!object.Equals(MAGEJNCFCBP, FAGMGGJEEDO.MAGEJNCFCBP))
		{
			return false;
		}
		if (KHLFECBAFEG != FAGMGGJEEDO.KHLFECBAFEG)
		{
			return false;
		}
		if (DGHMHIKILDK != FAGMGGJEEDO.DGHMHIKILDK)
		{
			return false;
		}
		if (BGKLAAIABCK != FAGMGGJEEDO.BGKLAAIABCK)
		{
			return false;
		}
		if (!object.Equals(CKNIKBGKEMN, FAGMGGJEEDO.CKNIKBGKEMN))
		{
			return false;
		}
		if (!object.Equals(NIBMHGNPGDI, FAGMGGJEEDO.NIBMHGNPGDI))
		{
			return false;
		}
		if (APIGJNKPBLN != FAGMGGJEEDO.APIGJNKPBLN)
		{
			return false;
		}
		if (CPPHIKJLDND != FAGMGGJEEDO.CPPHIKJLDND)
		{
			return false;
		}
		if (KJEMCECMHAM != FAGMGGJEEDO.KJEMCECMHAM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ICFCEIKGKAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICFCEIKGKAC);
		}
		if (CMCFOMJIIFF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MAGEJNCFCBP);
		}
		if (KHLFECBAFEG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KHLFECBAFEG);
		}
		if (DGHMHIKILDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DGHMHIKILDK);
		}
		if (BGKLAAIABCK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BGKLAAIABCK);
		}
		if (OABEELFNFHO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CKNIKBGKEMN);
		}
		if (OMCDNPCDELC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NIBMHGNPGDI);
		}
		if (APIGJNKPBLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(APIGJNKPBLN);
		}
		if (CPPHIKJLDND != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CPPHIKJLDND);
		}
		if (KJEMCECMHAM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJEMCECMHAM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ICFCEIKGKAC != 0)
		{
			num ^= ICFCEIKGKAC.GetHashCode();
		}
		if (CMCFOMJIIFF != null)
		{
			num ^= MAGEJNCFCBP.GetHashCode();
		}
		if (KHLFECBAFEG.Length != 0)
		{
			num ^= KHLFECBAFEG.GetHashCode();
		}
		if (DGHMHIKILDK != 0)
		{
			num ^= DGHMHIKILDK.GetHashCode();
		}
		if (BGKLAAIABCK.Length != 0)
		{
			num ^= BGKLAAIABCK.GetHashCode();
		}
		if (OABEELFNFHO != null)
		{
			num ^= CKNIKBGKEMN.GetHashCode();
		}
		if (OMCDNPCDELC != null)
		{
			num ^= NIBMHGNPGDI.GetHashCode();
		}
		if (APIGJNKPBLN != 0)
		{
			num ^= APIGJNKPBLN.GetHashCode();
		}
		if (CPPHIKJLDND != 0)
		{
			num ^= CPPHIKJLDND.GetHashCode();
		}
		if (KJEMCECMHAM != 0)
		{
			num ^= KJEMCECMHAM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NPJFJLILBKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.ICFCEIKGKAC != 0)
		{
			ICFCEIKGKAC = FAGMGGJEEDO.ICFCEIKGKAC;
		}
		if (FAGMGGJEEDO.CMCFOMJIIFF != null)
		{
			if (CMCFOMJIIFF == null)
			{
				CMCFOMJIIFF = new JPKBLHJDOAI();
			}
			MAGEJNCFCBP.MergeFrom(FAGMGGJEEDO.MAGEJNCFCBP);
		}
		if (FAGMGGJEEDO.KHLFECBAFEG.Length != 0)
		{
			KHLFECBAFEG = FAGMGGJEEDO.KHLFECBAFEG;
		}
		if (FAGMGGJEEDO.DGHMHIKILDK != 0)
		{
			DGHMHIKILDK = FAGMGGJEEDO.DGHMHIKILDK;
		}
		if (FAGMGGJEEDO.BGKLAAIABCK.Length != 0)
		{
			BGKLAAIABCK = FAGMGGJEEDO.BGKLAAIABCK;
		}
		if (FAGMGGJEEDO.OABEELFNFHO != null)
		{
			if (OABEELFNFHO == null)
			{
				OABEELFNFHO = new JPKBLHJDOAI();
			}
			CKNIKBGKEMN.MergeFrom(FAGMGGJEEDO.CKNIKBGKEMN);
		}
		if (FAGMGGJEEDO.OMCDNPCDELC != null)
		{
			if (OMCDNPCDELC == null)
			{
				OMCDNPCDELC = new JPKBLHJDOAI();
			}
			NIBMHGNPGDI.MergeFrom(FAGMGGJEEDO.NIBMHGNPGDI);
		}
		if (FAGMGGJEEDO.APIGJNKPBLN != 0)
		{
			APIGJNKPBLN = FAGMGGJEEDO.APIGJNKPBLN;
		}
		if (FAGMGGJEEDO.CPPHIKJLDND != 0)
		{
			CPPHIKJLDND = FAGMGGJEEDO.CPPHIKJLDND;
		}
		if (FAGMGGJEEDO.KJEMCECMHAM != 0)
		{
			KJEMCECMHAM = FAGMGGJEEDO.KJEMCECMHAM;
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
				ICFCEIKGKAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (CMCFOMJIIFF == null)
				{
					CMCFOMJIIFF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CMCFOMJIIFF);
				break;
			case 26u:
				KHLFECBAFEG = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				DGHMHIKILDK = NJLELAOLJLP.ReadInt32();
				break;
			case 42u:
				BGKLAAIABCK = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (OABEELFNFHO == null)
				{
					OABEELFNFHO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OABEELFNFHO);
				break;
			case 58u:
				if (OMCDNPCDELC == null)
				{
					OMCDNPCDELC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OMCDNPCDELC);
				break;
			case 64u:
				APIGJNKPBLN = NJLELAOLJLP.ReadInt32();
				break;
			case 72u:
				CPPHIKJLDND = NJLELAOLJLP.ReadInt32();
				break;
			case 80u:
				KJEMCECMHAM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public NPJFJLILBKG Clone()
	{
		return new NPJFJLILBKG(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NPJFJLILBKG);
	}

	[DebuggerNonUserCode]
	public NPJFJLILBKG(NPJFJLILBKG FAGMGGJEEDO)
		: this()
	{
		LBIJEAFINPG = FAGMGGJEEDO.LBIJEAFINPG;
		MAGEJNCFCBP = ((FAGMGGJEEDO.CMCFOMJIIFF != null) ? FAGMGGJEEDO.MAGEJNCFCBP.Clone() : null);
		MDHOMMPJPEI = FAGMGGJEEDO.MDHOMMPJPEI;
		KCHIPJNPKIH = FAGMGGJEEDO.KCHIPJNPKIH;
		DJMMDBCHKJF = FAGMGGJEEDO.DJMMDBCHKJF;
		CKNIKBGKEMN = ((FAGMGGJEEDO.OABEELFNFHO != null) ? FAGMGGJEEDO.CKNIKBGKEMN.Clone() : null);
		NIBMHGNPGDI = ((FAGMGGJEEDO.OMCDNPCDELC != null) ? FAGMGGJEEDO.NIBMHGNPGDI.Clone() : null);
		IHDAKMHFECJ = FAGMGGJEEDO.IHDAKMHFECJ;
		FEPBNJDMOCP = FAGMGGJEEDO.FEPBNJDMOCP;
		LMEDICLGFFA = FAGMGGJEEDO.LMEDICLGFFA;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (ICFCEIKGKAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ICFCEIKGKAC);
		}
		if (CMCFOMJIIFF != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MAGEJNCFCBP);
		}
		if (KHLFECBAFEG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(KHLFECBAFEG);
		}
		if (DGHMHIKILDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(DGHMHIKILDK);
		}
		if (BGKLAAIABCK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BGKLAAIABCK);
		}
		if (OABEELFNFHO != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(CKNIKBGKEMN);
		}
		if (OMCDNPCDELC != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(NIBMHGNPGDI);
		}
		if (APIGJNKPBLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(APIGJNKPBLN);
		}
		if (CPPHIKJLDND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(CPPHIKJLDND);
		}
		if (KJEMCECMHAM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(KJEMCECMHAM);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return ICFCEIKGKAC;
	}
}
