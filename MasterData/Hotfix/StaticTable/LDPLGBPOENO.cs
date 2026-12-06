using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LDPLGBPOENO : FNJFJGIKAEC, IMessage<LDPLGBPOENO>, IMessage, IEquatable<LDPLGBPOENO>, IDeepCloneable<LDPLGBPOENO>
{
	private static readonly MessageParser<LDPLGBPOENO> MMNJJHHIGGP = new MessageParser<LDPLGBPOENO>(() => new LDPLGBPOENO());

	public const int GPLMEPJHHAM = 1;

	private uint LBIJEAFINPG;

	public const int JCDKLELMFCH = 2;

	private string MDHOMMPJPEI = "";

	public const int IDALMJABKDN = 3;

	private JPKBLHJDOAI CMCFOMJIIFF;

	public const int CCIGEGDNMDM = 4;

	private JPKBLHJDOAI OABEELFNFHO;

	public const int HNOOGMPJJDD = 5;

	private JPKBLHJDOAI OMCDNPCDELC;

	public const int JOGMAPECBPI = 6;

	private static readonly FieldCodec<uint> KEMOKCKNNLN = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> ADILGLJIKOL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LDPLGBPOENO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FitnessgameItemReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> MCIGDBDIPKC => ADILGLJIKOL;

	public uint OPMIEPBIMDL => ICFCEIKGKAC;

	public string IDCPLKBJNPM => KHLFECBAFEG;

	public JPKBLHJDOAI HCLKEEBNBEB => MAGEJNCFCBP;

	public JPKBLHJDOAI NGEEGEAGHFD => CKNIKBGKEMN;

	public JPKBLHJDOAI COHKAAKBGKI => NIBMHGNPGDI;

	public RepeatedField<uint> CHLOOJCBMLD => MCIGDBDIPKC;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LDPLGBPOENO);
	}

	[DebuggerNonUserCode]
	public bool Equals(LDPLGBPOENO FAGMGGJEEDO)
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
		if (KHLFECBAFEG != FAGMGGJEEDO.KHLFECBAFEG)
		{
			return false;
		}
		if (!object.Equals(MAGEJNCFCBP, FAGMGGJEEDO.MAGEJNCFCBP))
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
		if (!ADILGLJIKOL.Equals(FAGMGGJEEDO.ADILGLJIKOL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LDPLGBPOENO()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ICFCEIKGKAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICFCEIKGKAC);
		}
		if (KHLFECBAFEG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KHLFECBAFEG);
		}
		if (CMCFOMJIIFF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MAGEJNCFCBP);
		}
		if (OABEELFNFHO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CKNIKBGKEMN);
		}
		if (OMCDNPCDELC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NIBMHGNPGDI);
		}
		return num + ADILGLJIKOL.CalculateSize(KEMOKCKNNLN);
	}

	public override long GetID()
	{
		return ICFCEIKGKAC;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (ICFCEIKGKAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ICFCEIKGKAC);
		}
		if (KHLFECBAFEG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(KHLFECBAFEG);
		}
		if (CMCFOMJIIFF != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MAGEJNCFCBP);
		}
		if (OABEELFNFHO != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(CKNIKBGKEMN);
		}
		if (OMCDNPCDELC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(NIBMHGNPGDI);
		}
		ADILGLJIKOL.WriteTo(PIDKCNDGKEF, KEMOKCKNNLN);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ICFCEIKGKAC != 0)
		{
			num ^= ICFCEIKGKAC.GetHashCode();
		}
		if (KHLFECBAFEG.Length != 0)
		{
			num ^= KHLFECBAFEG.GetHashCode();
		}
		if (CMCFOMJIIFF != null)
		{
			num ^= MAGEJNCFCBP.GetHashCode();
		}
		if (OABEELFNFHO != null)
		{
			num ^= CKNIKBGKEMN.GetHashCode();
		}
		if (OMCDNPCDELC != null)
		{
			num ^= NIBMHGNPGDI.GetHashCode();
		}
		return num ^ ADILGLJIKOL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public LDPLGBPOENO Clone()
	{
		return new LDPLGBPOENO(this);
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
				KHLFECBAFEG = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				if (CMCFOMJIIFF == null)
				{
					CMCFOMJIIFF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CMCFOMJIIFF);
				break;
			case 34u:
				if (OABEELFNFHO == null)
				{
					OABEELFNFHO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OABEELFNFHO);
				break;
			case 42u:
				if (OMCDNPCDELC == null)
				{
					OMCDNPCDELC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OMCDNPCDELC);
				break;
			case 48u:
			case 50u:
				ADILGLJIKOL.AddEntriesFrom(NJLELAOLJLP, KEMOKCKNNLN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LDPLGBPOENO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.ICFCEIKGKAC != 0)
		{
			ICFCEIKGKAC = FAGMGGJEEDO.ICFCEIKGKAC;
		}
		if (FAGMGGJEEDO.KHLFECBAFEG.Length != 0)
		{
			KHLFECBAFEG = FAGMGGJEEDO.KHLFECBAFEG;
		}
		if (FAGMGGJEEDO.CMCFOMJIIFF != null)
		{
			if (CMCFOMJIIFF == null)
			{
				CMCFOMJIIFF = new JPKBLHJDOAI();
			}
			MAGEJNCFCBP.MergeFrom(FAGMGGJEEDO.MAGEJNCFCBP);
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
		ADILGLJIKOL.Add(FAGMGGJEEDO.ADILGLJIKOL);
	}

	[DebuggerNonUserCode]
	public LDPLGBPOENO(LDPLGBPOENO FAGMGGJEEDO)
		: this()
	{
		LBIJEAFINPG = FAGMGGJEEDO.LBIJEAFINPG;
		MDHOMMPJPEI = FAGMGGJEEDO.MDHOMMPJPEI;
		MAGEJNCFCBP = ((FAGMGGJEEDO.CMCFOMJIIFF != null) ? FAGMGGJEEDO.MAGEJNCFCBP.Clone() : null);
		CKNIKBGKEMN = ((FAGMGGJEEDO.OABEELFNFHO != null) ? FAGMGGJEEDO.CKNIKBGKEMN.Clone() : null);
		NIBMHGNPGDI = ((FAGMGGJEEDO.OMCDNPCDELC != null) ? FAGMGGJEEDO.NIBMHGNPGDI.Clone() : null);
		ADILGLJIKOL = FAGMGGJEEDO.ADILGLJIKOL.Clone();
	}
}
