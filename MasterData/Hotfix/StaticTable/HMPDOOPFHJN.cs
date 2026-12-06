using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HMPDOOPFHJN : FNJFJGIKAEC, IMessage<HMPDOOPFHJN>, IMessage, IEquatable<HMPDOOPFHJN>, IDeepCloneable<HMPDOOPFHJN>
{
	private static readonly MessageParser<HMPDOOPFHJN> MMNJJHHIGGP = new MessageParser<HMPDOOPFHJN>(() => new HMPDOOPFHJN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GCDPNIAGFDI = 2;

	private string OFPHJABODPE = "";

	public const int JCPFIHABGJF = 3;

	private uint EBCFFIJJPBG;

	public const int ELBGENJJEPD = 4;

	private uint KGGKEKNDCOD;

	public const int HKKKCBGPEBO = 5;

	private uint FEJJBALAEIF;

	public const int IPLDPCJGILB = 6;

	private uint OEFCGEPOKGL;

	public const int MKPAPACKILN = 7;

	private uint NJJJMMKLFCK;

	public const int CDGKNKEOMCL = 8;

	private uint OEFHACHMPGO;

	public const int CNIENCLALDL = 9;

	private static readonly FieldCodec<uint> NPOIGAKHBLA = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> NFLIBCHKOEM = new RepeatedField<uint>();

	public const int EPBOJCLDJOM = 10;

	private static readonly FieldCodec<uint> DPLDDEAABAA = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> LFLCKIJHACG = new RepeatedField<uint>();

	public const int LCCLBNMNGDF = 11;

	private uint IKKGHJOGPJP;

	public const int BMMFKFLCLNG = 12;

	private static readonly FieldCodec<uint> JEJMJNKFIFE = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> IFHDALHOPHL = new RepeatedField<uint>();

	public const int LEDBPIHGAPI = 13;

	private uint PDHNKHBKKJN;

	[DebuggerNonUserCode]
	public static MessageParser<HMPDOOPFHJN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovEffectConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BCOCAKLHABK
	{
		get
		{
			return OFPHJABODPE;
		}
		set
		{
			OFPHJABODPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CAFANKPNBGH
	{
		get
		{
			return KGGKEKNDCOD;
		}
		set
		{
			KGGKEKNDCOD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GMMDDKGEFAI
	{
		get
		{
			return FEJJBALAEIF;
		}
		set
		{
			FEJJBALAEIF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JHLJHNPAMBG
	{
		get
		{
			return OEFCGEPOKGL;
		}
		set
		{
			OEFCGEPOKGL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MMBJPNLJEAN
	{
		get
		{
			return NJJJMMKLFCK;
		}
		set
		{
			NJJJMMKLFCK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BAGKFHBKMDF
	{
		get
		{
			return OEFHACHMPGO;
		}
		set
		{
			OEFHACHMPGO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OJCMHBFMPAM => NFLIBCHKOEM;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ADFJIOPPCGK => LFLCKIJHACG;

	[DebuggerNonUserCode]
	public uint EMKAHBGLMBE
	{
		get
		{
			return IKKGHJOGPJP;
		}
		set
		{
			IKKGHJOGPJP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HBEBFLKGIMI => IFHDALHOPHL;

	[DebuggerNonUserCode]
	public uint LJICDMJIFHN
	{
		get
		{
			return PDHNKHBKKJN;
		}
		set
		{
			PDHNKHBKKJN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string DHFDLIIJLKP => BCOCAKLHABK;

	public uint PLBJLNMMDCI => FMGBEOFMIDM;

	public uint GKAGPDMMCAO => CAFANKPNBGH;

	public uint OFEAMDIDEMG => GMMDDKGEFAI;

	public uint IOEKMANINCB => JHLJHNPAMBG;

	public uint IIHOOPNILOB => MMBJPNLJEAN;

	public uint JEFNBMHEFID => BAGKFHBKMDF;

	public RepeatedField<uint> NLEPJEHDPIN => OJCMHBFMPAM;

	public RepeatedField<uint> MKEMAJFGGCH => ADFJIOPPCGK;

	public uint MJLIKAFJMOB => EMKAHBGLMBE;

	public RepeatedField<uint> HKKGPEEAAPH => HBEBFLKGIMI;

	public uint OCEEBDGLJGE => LJICDMJIFHN;

	[DebuggerNonUserCode]
	public HMPDOOPFHJN(HMPDOOPFHJN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OFPHJABODPE = FAGMGGJEEDO.OFPHJABODPE;
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		KGGKEKNDCOD = FAGMGGJEEDO.KGGKEKNDCOD;
		FEJJBALAEIF = FAGMGGJEEDO.FEJJBALAEIF;
		OEFCGEPOKGL = FAGMGGJEEDO.OEFCGEPOKGL;
		NJJJMMKLFCK = FAGMGGJEEDO.NJJJMMKLFCK;
		OEFHACHMPGO = FAGMGGJEEDO.OEFHACHMPGO;
		NFLIBCHKOEM = FAGMGGJEEDO.NFLIBCHKOEM.Clone();
		LFLCKIJHACG = FAGMGGJEEDO.LFLCKIJHACG.Clone();
		IKKGHJOGPJP = FAGMGGJEEDO.IKKGHJOGPJP;
		IFHDALHOPHL = FAGMGGJEEDO.IFHDALHOPHL.Clone();
		PDHNKHBKKJN = FAGMGGJEEDO.PDHNKHBKKJN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num ^= BCOCAKLHABK.GetHashCode();
		}
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		if (CAFANKPNBGH != 0)
		{
			num ^= CAFANKPNBGH.GetHashCode();
		}
		if (GMMDDKGEFAI != 0)
		{
			num ^= GMMDDKGEFAI.GetHashCode();
		}
		if (JHLJHNPAMBG != 0)
		{
			num ^= JHLJHNPAMBG.GetHashCode();
		}
		if (MMBJPNLJEAN != 0)
		{
			num ^= MMBJPNLJEAN.GetHashCode();
		}
		if (BAGKFHBKMDF != 0)
		{
			num ^= BAGKFHBKMDF.GetHashCode();
		}
		num ^= NFLIBCHKOEM.GetHashCode();
		num ^= LFLCKIJHACG.GetHashCode();
		if (EMKAHBGLMBE != 0)
		{
			num ^= EMKAHBGLMBE.GetHashCode();
		}
		num ^= IFHDALHOPHL.GetHashCode();
		if (LJICDMJIFHN != 0)
		{
			num ^= LJICDMJIFHN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HMPDOOPFHJN);
	}

	[DebuggerNonUserCode]
	public HMPDOOPFHJN Clone()
	{
		return new HMPDOOPFHJN(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HMPDOOPFHJN FAGMGGJEEDO)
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
		if (BCOCAKLHABK != FAGMGGJEEDO.BCOCAKLHABK)
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (CAFANKPNBGH != FAGMGGJEEDO.CAFANKPNBGH)
		{
			return false;
		}
		if (GMMDDKGEFAI != FAGMGGJEEDO.GMMDDKGEFAI)
		{
			return false;
		}
		if (JHLJHNPAMBG != FAGMGGJEEDO.JHLJHNPAMBG)
		{
			return false;
		}
		if (MMBJPNLJEAN != FAGMGGJEEDO.MMBJPNLJEAN)
		{
			return false;
		}
		if (BAGKFHBKMDF != FAGMGGJEEDO.BAGKFHBKMDF)
		{
			return false;
		}
		if (!NFLIBCHKOEM.Equals(FAGMGGJEEDO.NFLIBCHKOEM))
		{
			return false;
		}
		if (!LFLCKIJHACG.Equals(FAGMGGJEEDO.LFLCKIJHACG))
		{
			return false;
		}
		if (EMKAHBGLMBE != FAGMGGJEEDO.EMKAHBGLMBE)
		{
			return false;
		}
		if (!IFHDALHOPHL.Equals(FAGMGGJEEDO.IFHDALHOPHL))
		{
			return false;
		}
		if (LJICDMJIFHN != FAGMGGJEEDO.LJICDMJIFHN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public HMPDOOPFHJN()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HMPDOOPFHJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BCOCAKLHABK.Length != 0)
			{
				BCOCAKLHABK = FAGMGGJEEDO.BCOCAKLHABK;
			}
			if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
			{
				FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
			}
			if (FAGMGGJEEDO.CAFANKPNBGH != 0)
			{
				CAFANKPNBGH = FAGMGGJEEDO.CAFANKPNBGH;
			}
			if (FAGMGGJEEDO.GMMDDKGEFAI != 0)
			{
				GMMDDKGEFAI = FAGMGGJEEDO.GMMDDKGEFAI;
			}
			if (FAGMGGJEEDO.JHLJHNPAMBG != 0)
			{
				JHLJHNPAMBG = FAGMGGJEEDO.JHLJHNPAMBG;
			}
			if (FAGMGGJEEDO.MMBJPNLJEAN != 0)
			{
				MMBJPNLJEAN = FAGMGGJEEDO.MMBJPNLJEAN;
			}
			if (FAGMGGJEEDO.BAGKFHBKMDF != 0)
			{
				BAGKFHBKMDF = FAGMGGJEEDO.BAGKFHBKMDF;
			}
			NFLIBCHKOEM.Add(FAGMGGJEEDO.NFLIBCHKOEM);
			LFLCKIJHACG.Add(FAGMGGJEEDO.LFLCKIJHACG);
			if (FAGMGGJEEDO.EMKAHBGLMBE != 0)
			{
				EMKAHBGLMBE = FAGMGGJEEDO.EMKAHBGLMBE;
			}
			IFHDALHOPHL.Add(FAGMGGJEEDO.IFHDALHOPHL);
			if (FAGMGGJEEDO.LJICDMJIFHN != 0)
			{
				LJICDMJIFHN = FAGMGGJEEDO.LJICDMJIFHN;
			}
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				BCOCAKLHABK = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CAFANKPNBGH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GMMDDKGEFAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JHLJHNPAMBG = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				MMBJPNLJEAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				BAGKFHBKMDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
			case 74u:
				NFLIBCHKOEM.AddEntriesFrom(NJLELAOLJLP, NPOIGAKHBLA);
				break;
			case 80u:
			case 82u:
				LFLCKIJHACG.AddEntriesFrom(NJLELAOLJLP, DPLDDEAABAA);
				break;
			case 88u:
				EMKAHBGLMBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
			case 98u:
				IFHDALHOPHL.AddEntriesFrom(NJLELAOLJLP, JEJMJNKFIFE);
				break;
			case 104u:
				LJICDMJIFHN = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (BCOCAKLHABK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCOCAKLHABK);
		}
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		if (CAFANKPNBGH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CAFANKPNBGH);
		}
		if (GMMDDKGEFAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMMDDKGEFAI);
		}
		if (JHLJHNPAMBG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHLJHNPAMBG);
		}
		if (MMBJPNLJEAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMBJPNLJEAN);
		}
		if (BAGKFHBKMDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAGKFHBKMDF);
		}
		num += NFLIBCHKOEM.CalculateSize(NPOIGAKHBLA);
		num += LFLCKIJHACG.CalculateSize(DPLDDEAABAA);
		if (EMKAHBGLMBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMKAHBGLMBE);
		}
		num += IFHDALHOPHL.CalculateSize(JEJMJNKFIFE);
		if (LJICDMJIFHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJICDMJIFHN);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BCOCAKLHABK);
		}
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
		}
		if (CAFANKPNBGH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CAFANKPNBGH);
		}
		if (GMMDDKGEFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GMMDDKGEFAI);
		}
		if (JHLJHNPAMBG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JHLJHNPAMBG);
		}
		if (MMBJPNLJEAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MMBJPNLJEAN);
		}
		if (BAGKFHBKMDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BAGKFHBKMDF);
		}
		NFLIBCHKOEM.WriteTo(PIDKCNDGKEF, NPOIGAKHBLA);
		LFLCKIJHACG.WriteTo(PIDKCNDGKEF, DPLDDEAABAA);
		if (EMKAHBGLMBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(EMKAHBGLMBE);
		}
		IFHDALHOPHL.WriteTo(PIDKCNDGKEF, JEJMJNKFIFE);
		if (LJICDMJIFHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(LJICDMJIFHN);
		}
	}
}
