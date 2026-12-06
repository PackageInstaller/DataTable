using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GADLNJPAECK : FNJFJGIKAEC, IMessage<GADLNJPAECK>, IMessage, IEquatable<GADLNJPAECK>, IDeepCloneable<GADLNJPAECK>
{
	private static readonly MessageParser<GADLNJPAECK> MMNJJHHIGGP = new MessageParser<GADLNJPAECK>(() => new GADLNJPAECK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int FMFIDFHDOAN = 3;

	private int NPAFDHNAPHD;

	public const int PMLBGMDDCPN = 4;

	private int ONDJNDGNFGA;

	public const int KNONCEBJJLC = 5;

	private int HHDMDJAEICL;

	public const int BMHBBIAJGEM = 6;

	private double FOEJFDAIAOJ;

	public const int NLHAHHNNEHC = 7;

	private int NGEMJKKBIIE;

	public const int AMLKMLGKEOC = 8;

	private int ILPJOGHBJFB;

	public const int FJOJMLDOAPM = 9;

	private static readonly FieldCodec<int> PKIDGFLKPBH = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> BFPHLJPFIHO = new RepeatedField<int>();

	public const int NJMEFEGHLKP = 10;

	private static readonly FieldCodec<int> KIBLIMCAEDI = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> LHPEONJJOKN = new RepeatedField<int>();

	public const int FLHIONPMFFP = 11;

	private int BEELFKHBLOK;

	public const int DKEGACGGLPC = 12;

	private int LIHOHFDHKKK;

	public const int PJGIFFEEICG = 13;

	private int GNMFHIMOONA;

	[DebuggerNonUserCode]
	public static MessageParser<GADLNJPAECK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GraphicsOptionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int JBLHJCCEKBL
	{
		get
		{
			return NPAFDHNAPHD;
		}
		set
		{
			NPAFDHNAPHD = value;
		}
	}

	[DebuggerNonUserCode]
	public int JHCGONNPDPD
	{
		get
		{
			return ONDJNDGNFGA;
		}
		set
		{
			ONDJNDGNFGA = value;
		}
	}

	[DebuggerNonUserCode]
	public int BDNFOGLAMJK
	{
		get
		{
			return HHDMDJAEICL;
		}
		set
		{
			HHDMDJAEICL = value;
		}
	}

	[DebuggerNonUserCode]
	public double OAHMCBLDENG
	{
		get
		{
			return FOEJFDAIAOJ;
		}
		set
		{
			FOEJFDAIAOJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int IDKOPJCCJAI
	{
		get
		{
			return NGEMJKKBIIE;
		}
		set
		{
			NGEMJKKBIIE = value;
		}
	}

	[DebuggerNonUserCode]
	public int CEBCELPPEFO
	{
		get
		{
			return ILPJOGHBJFB;
		}
		set
		{
			ILPJOGHBJFB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EHMDIDANIGG => BFPHLJPFIHO;

	[DebuggerNonUserCode]
	public RepeatedField<int> LDAFCIMNACD => LHPEONJJOKN;

	[DebuggerNonUserCode]
	public int CFEHECBOCKN
	{
		get
		{
			return BEELFKHBLOK;
		}
		set
		{
			BEELFKHBLOK = value;
		}
	}

	[DebuggerNonUserCode]
	public int ALAGKAGKKDN
	{
		get
		{
			return LIHOHFDHKKK;
		}
		set
		{
			LIHOHFDHKKK = value;
		}
	}

	[DebuggerNonUserCode]
	public int MJKFJPBMLKF
	{
		get
		{
			return GNMFHIMOONA;
		}
		set
		{
			GNMFHIMOONA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public int ELOELKJKIAI => JBLHJCCEKBL;

	public int CLHEFKBGOCN => JHCGONNPDPD;

	public int GHKHCCOKIDJ => BDNFOGLAMJK;

	public double DMFMHOMGOCN => OAHMCBLDENG;

	public int KMPGHNBJEKG => IDKOPJCCJAI;

	public int AMGNGLHJDCI => CEBCELPPEFO;

	public RepeatedField<int> NGIIIJKBPKB => EHMDIDANIGG;

	public RepeatedField<int> MMHKMDBJHLK => LDAFCIMNACD;

	public int EPKCNIJPNOG => CFEHECBOCKN;

	public int JPDPPELEEBB => ALAGKAGKKDN;

	public int FOPEALIPLBF => MJKFJPBMLKF;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GADLNJPAECK(GADLNJPAECK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		NPAFDHNAPHD = FAGMGGJEEDO.NPAFDHNAPHD;
		ONDJNDGNFGA = FAGMGGJEEDO.ONDJNDGNFGA;
		HHDMDJAEICL = FAGMGGJEEDO.HHDMDJAEICL;
		FOEJFDAIAOJ = FAGMGGJEEDO.FOEJFDAIAOJ;
		NGEMJKKBIIE = FAGMGGJEEDO.NGEMJKKBIIE;
		ILPJOGHBJFB = FAGMGGJEEDO.ILPJOGHBJFB;
		BFPHLJPFIHO = FAGMGGJEEDO.BFPHLJPFIHO.Clone();
		LHPEONJJOKN = FAGMGGJEEDO.LHPEONJJOKN.Clone();
		BEELFKHBLOK = FAGMGGJEEDO.BEELFKHBLOK;
		LIHOHFDHKKK = FAGMGGJEEDO.LIHOHFDHKKK;
		GNMFHIMOONA = FAGMGGJEEDO.GNMFHIMOONA;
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
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				JBLHJCCEKBL = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				JHCGONNPDPD = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				BDNFOGLAMJK = NJLELAOLJLP.ReadInt32();
				break;
			case 49u:
				OAHMCBLDENG = NJLELAOLJLP.ReadDouble();
				break;
			case 56u:
				IDKOPJCCJAI = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				CEBCELPPEFO = NJLELAOLJLP.ReadInt32();
				break;
			case 72u:
			case 74u:
				BFPHLJPFIHO.AddEntriesFrom(NJLELAOLJLP, PKIDGFLKPBH);
				break;
			case 80u:
			case 82u:
				LHPEONJJOKN.AddEntriesFrom(NJLELAOLJLP, KIBLIMCAEDI);
				break;
			case 88u:
				CFEHECBOCKN = NJLELAOLJLP.ReadInt32();
				break;
			case 96u:
				ALAGKAGKKDN = NJLELAOLJLP.ReadInt32();
				break;
			case 104u:
				MJKFJPBMLKF = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GADLNJPAECK);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (JBLHJCCEKBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JBLHJCCEKBL);
		}
		if (JHCGONNPDPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JHCGONNPDPD);
		}
		if (BDNFOGLAMJK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BDNFOGLAMJK);
		}
		if (OAHMCBLDENG != 0.0)
		{
			num += 9;
		}
		if (IDKOPJCCJAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IDKOPJCCJAI);
		}
		if (CEBCELPPEFO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CEBCELPPEFO);
		}
		num += BFPHLJPFIHO.CalculateSize(PKIDGFLKPBH);
		num += LHPEONJJOKN.CalculateSize(KIBLIMCAEDI);
		if (CFEHECBOCKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CFEHECBOCKN);
		}
		if (ALAGKAGKKDN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ALAGKAGKKDN);
		}
		if (MJKFJPBMLKF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MJKFJPBMLKF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GADLNJPAECK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.JBLHJCCEKBL != 0)
			{
				JBLHJCCEKBL = FAGMGGJEEDO.JBLHJCCEKBL;
			}
			if (FAGMGGJEEDO.JHCGONNPDPD != 0)
			{
				JHCGONNPDPD = FAGMGGJEEDO.JHCGONNPDPD;
			}
			if (FAGMGGJEEDO.BDNFOGLAMJK != 0)
			{
				BDNFOGLAMJK = FAGMGGJEEDO.BDNFOGLAMJK;
			}
			if (FAGMGGJEEDO.OAHMCBLDENG != 0.0)
			{
				OAHMCBLDENG = FAGMGGJEEDO.OAHMCBLDENG;
			}
			if (FAGMGGJEEDO.IDKOPJCCJAI != 0)
			{
				IDKOPJCCJAI = FAGMGGJEEDO.IDKOPJCCJAI;
			}
			if (FAGMGGJEEDO.CEBCELPPEFO != 0)
			{
				CEBCELPPEFO = FAGMGGJEEDO.CEBCELPPEFO;
			}
			BFPHLJPFIHO.Add(FAGMGGJEEDO.BFPHLJPFIHO);
			LHPEONJJOKN.Add(FAGMGGJEEDO.LHPEONJJOKN);
			if (FAGMGGJEEDO.CFEHECBOCKN != 0)
			{
				CFEHECBOCKN = FAGMGGJEEDO.CFEHECBOCKN;
			}
			if (FAGMGGJEEDO.ALAGKAGKKDN != 0)
			{
				ALAGKAGKKDN = FAGMGGJEEDO.ALAGKAGKKDN;
			}
			if (FAGMGGJEEDO.MJKFJPBMLKF != 0)
			{
				MJKFJPBMLKF = FAGMGGJEEDO.MJKFJPBMLKF;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GADLNJPAECK FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (JBLHJCCEKBL != FAGMGGJEEDO.JBLHJCCEKBL)
		{
			return false;
		}
		if (JHCGONNPDPD != FAGMGGJEEDO.JHCGONNPDPD)
		{
			return false;
		}
		if (BDNFOGLAMJK != FAGMGGJEEDO.BDNFOGLAMJK)
		{
			return false;
		}
		if (OAHMCBLDENG != FAGMGGJEEDO.OAHMCBLDENG)
		{
			return false;
		}
		if (IDKOPJCCJAI != FAGMGGJEEDO.IDKOPJCCJAI)
		{
			return false;
		}
		if (CEBCELPPEFO != FAGMGGJEEDO.CEBCELPPEFO)
		{
			return false;
		}
		if (!BFPHLJPFIHO.Equals(FAGMGGJEEDO.BFPHLJPFIHO))
		{
			return false;
		}
		if (!LHPEONJJOKN.Equals(FAGMGGJEEDO.LHPEONJJOKN))
		{
			return false;
		}
		if (CFEHECBOCKN != FAGMGGJEEDO.CFEHECBOCKN)
		{
			return false;
		}
		if (ALAGKAGKKDN != FAGMGGJEEDO.ALAGKAGKKDN)
		{
			return false;
		}
		if (MJKFJPBMLKF != FAGMGGJEEDO.MJKFJPBMLKF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (JBLHJCCEKBL != 0)
		{
			num ^= JBLHJCCEKBL.GetHashCode();
		}
		if (JHCGONNPDPD != 0)
		{
			num ^= JHCGONNPDPD.GetHashCode();
		}
		if (BDNFOGLAMJK != 0)
		{
			num ^= BDNFOGLAMJK.GetHashCode();
		}
		if (OAHMCBLDENG != 0.0)
		{
			num ^= OAHMCBLDENG.GetHashCode();
		}
		if (IDKOPJCCJAI != 0)
		{
			num ^= IDKOPJCCJAI.GetHashCode();
		}
		if (CEBCELPPEFO != 0)
		{
			num ^= CEBCELPPEFO.GetHashCode();
		}
		num ^= BFPHLJPFIHO.GetHashCode();
		num ^= LHPEONJJOKN.GetHashCode();
		if (CFEHECBOCKN != 0)
		{
			num ^= CFEHECBOCKN.GetHashCode();
		}
		if (ALAGKAGKKDN != 0)
		{
			num ^= ALAGKAGKKDN.GetHashCode();
		}
		if (MJKFJPBMLKF != 0)
		{
			num ^= MJKFJPBMLKF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GADLNJPAECK Clone()
	{
		return new GADLNJPAECK(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (JBLHJCCEKBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(JBLHJCCEKBL);
		}
		if (JHCGONNPDPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(JHCGONNPDPD);
		}
		if (BDNFOGLAMJK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(BDNFOGLAMJK);
		}
		if (OAHMCBLDENG != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(49);
			PIDKCNDGKEF.WriteDouble(OAHMCBLDENG);
		}
		if (IDKOPJCCJAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(IDKOPJCCJAI);
		}
		if (CEBCELPPEFO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(CEBCELPPEFO);
		}
		BFPHLJPFIHO.WriteTo(PIDKCNDGKEF, PKIDGFLKPBH);
		LHPEONJJOKN.WriteTo(PIDKCNDGKEF, KIBLIMCAEDI);
		if (CFEHECBOCKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(CFEHECBOCKN);
		}
		if (ALAGKAGKKDN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt32(ALAGKAGKKDN);
		}
		if (MJKFJPBMLKF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteInt32(MJKFJPBMLKF);
		}
	}

	[DebuggerNonUserCode]
	public GADLNJPAECK()
	{
	}
}
