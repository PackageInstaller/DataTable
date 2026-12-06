using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HDEJDLHBBAI : FNJFJGIKAEC, IMessage<HDEJDLHBBAI>, IMessage, IEquatable<HDEJDLHBBAI>, IDeepCloneable<HDEJDLHBBAI>
{
	private static readonly MessageParser<HDEJDLHBBAI> MMNJJHHIGGP = new MessageParser<HDEJDLHBBAI>(() => new HDEJDLHBBAI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MIEBABELOLP = 2;

	private JPKBLHJDOAI PKFGLLHOABE;

	public const int HLEOEJDIBAJ = 3;

	private JPKBLHJDOAI FGIJPIFOFHC;

	public const int EMHNLJMLCAD = 4;

	private uint HGAPACCMMAA;

	public const int FHOCHBLECEC = 5;

	private string GFMOPLOKCDM = "";

	public const int LGPGDMBPELH = 6;

	private string PLBCPGOJNGO = "";

	public const int KECHJONOEND = 7;

	private static readonly MapField<uint, uint>.Codec HILKBIDHMAO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> EGBPDHINIII = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HDEJDLHBBAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventDispatchListReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI AFLDMCBPHEA
	{
		get
		{
			return PKFGLLHOABE;
		}
		set
		{
			PKFGLLHOABE = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NGJMFFLCAHF
	{
		get
		{
			return FGIJPIFOFHC;
		}
		set
		{
			FGIJPIFOFHC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DCHHBJBFKKI
	{
		get
		{
			return HGAPACCMMAA;
		}
		set
		{
			HGAPACCMMAA = value;
		}
	}

	[DebuggerNonUserCode]
	public string KMHJAMPPJBD
	{
		get
		{
			return GFMOPLOKCDM;
		}
		set
		{
			GFMOPLOKCDM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BAONDAMPMED
	{
		get
		{
			return PLBCPGOJNGO;
		}
		set
		{
			PLBCPGOJNGO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> IDNMGOFOANN => EGBPDHINIII;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI KAJOOPAHFKE => AFLDMCBPHEA;

	public JPKBLHJDOAI CMJOGKEALJF => NGJMFFLCAHF;

	public uint OPGPHDGENIP => DCHHBJBFKKI;

	public string MKJOGEMMELC => KMHJAMPPJBD;

	public string HMGBJKGIKJM => BAONDAMPMED;

	public MapField<uint, uint> MLJPPGGOMCA => IDNMGOFOANN;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HDEJDLHBBAI);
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
		if (PKFGLLHOABE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AFLDMCBPHEA);
		}
		if (FGIJPIFOFHC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NGJMFFLCAHF);
		}
		if (DCHHBJBFKKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCHHBJBFKKI);
		}
		if (KMHJAMPPJBD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KMHJAMPPJBD);
		}
		if (BAONDAMPMED.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BAONDAMPMED);
		}
		return num + EGBPDHINIII.CalculateSize(HILKBIDHMAO);
	}

	[DebuggerNonUserCode]
	public HDEJDLHBBAI Clone()
	{
		return new HDEJDLHBBAI(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PKFGLLHOABE != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(AFLDMCBPHEA);
		}
		if (FGIJPIFOFHC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(NGJMFFLCAHF);
		}
		if (DCHHBJBFKKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DCHHBJBFKKI);
		}
		if (KMHJAMPPJBD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(KMHJAMPPJBD);
		}
		if (BAONDAMPMED.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(BAONDAMPMED);
		}
		EGBPDHINIII.WriteTo(PIDKCNDGKEF, HILKBIDHMAO);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HDEJDLHBBAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.PKFGLLHOABE != null)
		{
			if (PKFGLLHOABE == null)
			{
				PKFGLLHOABE = new JPKBLHJDOAI();
			}
			AFLDMCBPHEA.MergeFrom(FAGMGGJEEDO.AFLDMCBPHEA);
		}
		if (FAGMGGJEEDO.FGIJPIFOFHC != null)
		{
			if (FGIJPIFOFHC == null)
			{
				FGIJPIFOFHC = new JPKBLHJDOAI();
			}
			NGJMFFLCAHF.MergeFrom(FAGMGGJEEDO.NGJMFFLCAHF);
		}
		if (FAGMGGJEEDO.DCHHBJBFKKI != 0)
		{
			DCHHBJBFKKI = FAGMGGJEEDO.DCHHBJBFKKI;
		}
		if (FAGMGGJEEDO.KMHJAMPPJBD.Length != 0)
		{
			KMHJAMPPJBD = FAGMGGJEEDO.KMHJAMPPJBD;
		}
		if (FAGMGGJEEDO.BAONDAMPMED.Length != 0)
		{
			BAONDAMPMED = FAGMGGJEEDO.BAONDAMPMED;
		}
		EGBPDHINIII.Add(FAGMGGJEEDO.EGBPDHINIII);
	}

	[DebuggerNonUserCode]
	public bool Equals(HDEJDLHBBAI FAGMGGJEEDO)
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
		if (!object.Equals(AFLDMCBPHEA, FAGMGGJEEDO.AFLDMCBPHEA))
		{
			return false;
		}
		if (!object.Equals(NGJMFFLCAHF, FAGMGGJEEDO.NGJMFFLCAHF))
		{
			return false;
		}
		if (DCHHBJBFKKI != FAGMGGJEEDO.DCHHBJBFKKI)
		{
			return false;
		}
		if (KMHJAMPPJBD != FAGMGGJEEDO.KMHJAMPPJBD)
		{
			return false;
		}
		if (BAONDAMPMED != FAGMGGJEEDO.BAONDAMPMED)
		{
			return false;
		}
		if (!IDNMGOFOANN.Equals(FAGMGGJEEDO.IDNMGOFOANN))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public HDEJDLHBBAI(HDEJDLHBBAI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AFLDMCBPHEA = ((FAGMGGJEEDO.PKFGLLHOABE != null) ? FAGMGGJEEDO.AFLDMCBPHEA.Clone() : null);
		NGJMFFLCAHF = ((FAGMGGJEEDO.FGIJPIFOFHC != null) ? FAGMGGJEEDO.NGJMFFLCAHF.Clone() : null);
		HGAPACCMMAA = FAGMGGJEEDO.HGAPACCMMAA;
		GFMOPLOKCDM = FAGMGGJEEDO.GFMOPLOKCDM;
		PLBCPGOJNGO = FAGMGGJEEDO.PLBCPGOJNGO;
		EGBPDHINIII = FAGMGGJEEDO.EGBPDHINIII.Clone();
	}

	[DebuggerNonUserCode]
	public HDEJDLHBBAI()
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
			case 18u:
				if (PKFGLLHOABE == null)
				{
					PKFGLLHOABE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PKFGLLHOABE);
				break;
			case 26u:
				if (FGIJPIFOFHC == null)
				{
					FGIJPIFOFHC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FGIJPIFOFHC);
				break;
			case 32u:
				DCHHBJBFKKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				KMHJAMPPJBD = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				BAONDAMPMED = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				EGBPDHINIII.AddEntriesFrom(NJLELAOLJLP, HILKBIDHMAO);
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
		if (PKFGLLHOABE != null)
		{
			num ^= AFLDMCBPHEA.GetHashCode();
		}
		if (FGIJPIFOFHC != null)
		{
			num ^= NGJMFFLCAHF.GetHashCode();
		}
		if (DCHHBJBFKKI != 0)
		{
			num ^= DCHHBJBFKKI.GetHashCode();
		}
		if (KMHJAMPPJBD.Length != 0)
		{
			num ^= KMHJAMPPJBD.GetHashCode();
		}
		if (BAONDAMPMED.Length != 0)
		{
			num ^= BAONDAMPMED.GetHashCode();
		}
		return num ^ IDNMGOFOANN.GetHashCode();
	}
}
