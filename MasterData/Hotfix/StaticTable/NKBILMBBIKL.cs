using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NKBILMBBIKL : FNJFJGIKAEC, IMessage<NKBILMBBIKL>, IMessage, IEquatable<NKBILMBBIKL>, IDeepCloneable<NKBILMBBIKL>
{
	private static readonly MessageParser<NKBILMBBIKL> MMNJJHHIGGP = new MessageParser<NKBILMBBIKL>(() => new NKBILMBBIKL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FNODKMEILHA = 2;

	private uint NMCEODOLEKK;

	public const int HFNEDOLDPOE = 3;

	private uint JCJCNHJNLHA;

	public const int PALPHDKEMCL = 4;

	private uint EJNPCMKHCHF;

	public const int GGOECJMOCLC = 5;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int HBGOFNHFGNK = 6;

	private string IJLNFFBALJC = "";

	public const int LHFJMKNABAP = 7;

	private static readonly MapField<uint, uint>.Codec BCCMPIMPGHM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> MOLLDCCBAMP = new MapField<uint, uint>();

	public const int OJCGDDDGJAM = 8;

	private uint ENPDDEDBPFJ;

	public const int NJJKKGFHHHB = 9;

	private JPKBLHJDOAI IGLOPHALBEO;

	[DebuggerNonUserCode]
	public static MessageParser<NKBILMBBIKL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2EndingListReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JODEHDHNCBK
	{
		get
		{
			return NMCEODOLEKK;
		}
		set
		{
			NMCEODOLEKK = value;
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
	public uint MKAIGKDJBIP
	{
		get
		{
			return EJNPCMKHCHF;
		}
		set
		{
			EJNPCMKHCHF = value;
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
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> AHOHCDJACGG => MOLLDCCBAMP;

	[DebuggerNonUserCode]
	public uint COEDFHCGCDK
	{
		get
		{
			return ENPDDEDBPFJ;
		}
		set
		{
			ENPDDEDBPFJ = value;
		}
	}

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OCEIMFDPMDO => JODEHDHNCBK;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint PBEJLPDBFKO => MKAIGKDJBIP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string HJANMMINPGN => GPCAEFFCAME;

	public MapField<uint, uint> KGLGPCKECDN => AHOHCDJACGG;

	public uint BNKOJEHGBDD => COEDFHCGCDK;

	public JPKBLHJDOAI GIJJAKIBKHF => CBJDALBBPGD;

	[DebuggerNonUserCode]
	public NKBILMBBIKL Clone()
	{
		return new NKBILMBBIKL(this);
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
				JODEHDHNCBK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MKAIGKDJBIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 50u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				MOLLDCCBAMP.AddEntriesFrom(NJLELAOLJLP, BCCMPIMPGHM);
				break;
			case 64u:
				COEDFHCGCDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				if (IGLOPHALBEO == null)
				{
					IGLOPHALBEO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IGLOPHALBEO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKBILMBBIKL);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public NKBILMBBIKL(NKBILMBBIKL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NMCEODOLEKK = FAGMGGJEEDO.NMCEODOLEKK;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		EJNPCMKHCHF = FAGMGGJEEDO.EJNPCMKHCHF;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		MOLLDCCBAMP = FAGMGGJEEDO.MOLLDCCBAMP.Clone();
		ENPDDEDBPFJ = FAGMGGJEEDO.ENPDDEDBPFJ;
		CBJDALBBPGD = ((FAGMGGJEEDO.IGLOPHALBEO != null) ? FAGMGGJEEDO.CBJDALBBPGD.Clone() : null);
	}

	[DebuggerNonUserCode]
	public bool Equals(NKBILMBBIKL FAGMGGJEEDO)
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
		if (JODEHDHNCBK != FAGMGGJEEDO.JODEHDHNCBK)
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (MKAIGKDJBIP != FAGMGGJEEDO.MKAIGKDJBIP)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!AHOHCDJACGG.Equals(FAGMGGJEEDO.AHOHCDJACGG))
		{
			return false;
		}
		if (COEDFHCGCDK != FAGMGGJEEDO.COEDFHCGCDK)
		{
			return false;
		}
		if (!object.Equals(CBJDALBBPGD, FAGMGGJEEDO.CBJDALBBPGD))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NKBILMBBIKL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.JODEHDHNCBK != 0)
		{
			JODEHDHNCBK = FAGMGGJEEDO.JODEHDHNCBK;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.MKAIGKDJBIP != 0)
		{
			MKAIGKDJBIP = FAGMGGJEEDO.MKAIGKDJBIP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		MOLLDCCBAMP.Add(FAGMGGJEEDO.MOLLDCCBAMP);
		if (FAGMGGJEEDO.COEDFHCGCDK != 0)
		{
			COEDFHCGCDK = FAGMGGJEEDO.COEDFHCGCDK;
		}
		if (FAGMGGJEEDO.IGLOPHALBEO != null)
		{
			if (IGLOPHALBEO == null)
			{
				IGLOPHALBEO = new JPKBLHJDOAI();
			}
			CBJDALBBPGD.MergeFrom(FAGMGGJEEDO.CBJDALBBPGD);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JODEHDHNCBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JODEHDHNCBK);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (MKAIGKDJBIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MKAIGKDJBIP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		MOLLDCCBAMP.WriteTo(PIDKCNDGKEF, BCCMPIMPGHM);
		if (COEDFHCGCDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(COEDFHCGCDK);
		}
		if (IGLOPHALBEO != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(CBJDALBBPGD);
		}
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
		if (JODEHDHNCBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JODEHDHNCBK);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (MKAIGKDJBIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKAIGKDJBIP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		num += MOLLDCCBAMP.CalculateSize(BCCMPIMPGHM);
		if (COEDFHCGCDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(COEDFHCGCDK);
		}
		if (IGLOPHALBEO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBJDALBBPGD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JODEHDHNCBK != 0)
		{
			num ^= JODEHDHNCBK.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (MKAIGKDJBIP != 0)
		{
			num ^= MKAIGKDJBIP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		num ^= AHOHCDJACGG.GetHashCode();
		if (COEDFHCGCDK != 0)
		{
			num ^= COEDFHCGCDK.GetHashCode();
		}
		if (IGLOPHALBEO != null)
		{
			num ^= CBJDALBBPGD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NKBILMBBIKL()
	{
	}
}
