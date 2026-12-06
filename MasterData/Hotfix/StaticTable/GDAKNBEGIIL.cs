using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GDAKNBEGIIL : FNJFJGIKAEC, IMessage<GDAKNBEGIIL>, IMessage, IEquatable<GDAKNBEGIIL>, IDeepCloneable<GDAKNBEGIIL>, OCKHJIPBLAO
{
	public class KILALBLNHHH
	{
		public int PLBJLNMMDCI;

		public int APJEAGOCGHJ;

		public KILALBLNHHH(string MLLLHMMFCLJ)
		{
			string[] array = MLLLHMMFCLJ.Split(':');
			if (array.Length == 2)
			{
				if (int.TryParse(array[0], out var result))
				{
					PLBJLNMMDCI = result;
				}
				if (int.TryParse(array[1], out var result2))
				{
					APJEAGOCGHJ = result2;
				}
			}
			else
			{
				NKPCJIMOOLG.HCACLDKOOCC("格式错误！" + MLLLHMMFCLJ);
			}
		}
	}

	private static readonly MessageParser<GDAKNBEGIIL> MMNJJHHIGGP = new MessageParser<GDAKNBEGIIL>(() => new GDAKNBEGIIL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ICFDKHOLIBM = 2;

	private string CNLBDALHJAO = "";

	public const int LHBEIFIFBAH = 3;

	private string EMMIAMFJIKJ = "";

	public const int NLIMBNOKAEK = 4;

	private string HMJIBCGABEG = "";

	public const int LCOGJEAHJFI = 5;

	private string HDPJOJCBGCD = "";

	public const int PNEFMJNGPKJ = 6;

	private string JNBMPHKBAOG = "";

	public const int JKCMPOCJFIH = 7;

	private string OLKIKONKNOA = "";

	public const int HCCFADKBDED = 8;

	private string EPMDEBPCNAG = "";

	public const int MJIEOBCEJFO = 9;

	private string FJIAIIFHCAC = "";

	public KILALBLNHHH JEHNCGKBONB;

	public KILALBLNHHH KCDKGCDHCHI;

	public KILALBLNHHH HOLNFAIIBEC;

	public KILALBLNHHH ECAHBINPCLD;

	public KILALBLNHHH OABLANPNOIJ;

	public KILALBLNHHH MBDEJMAIFKA;

	public KILALBLNHHH BIAJIOFJNEM;

	public KILALBLNHHH MDOJHPHNHPM;

	[DebuggerNonUserCode]
	public static MessageParser<GDAKNBEGIIL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightPointReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string NDMIGPENCHB
	{
		get
		{
			return CNLBDALHJAO;
		}
		set
		{
			CNLBDALHJAO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NIJJLBALAKL
	{
		get
		{
			return EMMIAMFJIKJ;
		}
		set
		{
			EMMIAMFJIKJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CEEDJCFJJCC
	{
		get
		{
			return HMJIBCGABEG;
		}
		set
		{
			HMJIBCGABEG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ENDIONDHMEN
	{
		get
		{
			return HDPJOJCBGCD;
		}
		set
		{
			HDPJOJCBGCD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LPGLAPJHGJG
	{
		get
		{
			return JNBMPHKBAOG;
		}
		set
		{
			JNBMPHKBAOG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MHNCIOJOCGB
	{
		get
		{
			return OLKIKONKNOA;
		}
		set
		{
			OLKIKONKNOA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AFNHGBLHNLA
	{
		get
		{
			return EPMDEBPCNAG;
		}
		set
		{
			EPMDEBPCNAG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MGNFIDHDFKF
	{
		get
		{
			return FJIAIIFHCAC;
		}
		set
		{
			FJIAIIFHCAC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string KLMBLKNDDIN => NDMIGPENCHB;

	public string IJNDDOMMPHP => NIJJLBALAKL;

	public string GEOLBMBBAJN => CEEDJCFJJCC;

	public string KILIDDICGDM => ENDIONDHMEN;

	public string NIAEJIAJKCP => LPGLAPJHGJG;

	public string HMFINMPCPMJ => MHNCIOJOCGB;

	public string EENNIBHICGD => AFNHGBLHNLA;

	public string GOFGAPLELDN => MGNFIDHDFKF;

	[DebuggerNonUserCode]
	public GDAKNBEGIIL(GDAKNBEGIIL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CNLBDALHJAO = FAGMGGJEEDO.CNLBDALHJAO;
		EMMIAMFJIKJ = FAGMGGJEEDO.EMMIAMFJIKJ;
		HMJIBCGABEG = FAGMGGJEEDO.HMJIBCGABEG;
		HDPJOJCBGCD = FAGMGGJEEDO.HDPJOJCBGCD;
		JNBMPHKBAOG = FAGMGGJEEDO.JNBMPHKBAOG;
		OLKIKONKNOA = FAGMGGJEEDO.OLKIKONKNOA;
		EPMDEBPCNAG = FAGMGGJEEDO.EPMDEBPCNAG;
		FJIAIIFHCAC = FAGMGGJEEDO.FJIAIIFHCAC;
	}

	[DebuggerNonUserCode]
	public GDAKNBEGIIL()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NDMIGPENCHB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(NDMIGPENCHB);
		}
		if (NIJJLBALAKL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NIJJLBALAKL);
		}
		if (CEEDJCFJJCC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(CEEDJCFJJCC);
		}
		if (ENDIONDHMEN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(ENDIONDHMEN);
		}
		if (LPGLAPJHGJG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(LPGLAPJHGJG);
		}
		if (MHNCIOJOCGB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(MHNCIOJOCGB);
		}
		if (AFNHGBLHNLA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(AFNHGBLHNLA);
		}
		if (MGNFIDHDFKF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(MGNFIDHDFKF);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GDAKNBEGIIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NDMIGPENCHB.Length != 0)
			{
				NDMIGPENCHB = FAGMGGJEEDO.NDMIGPENCHB;
			}
			if (FAGMGGJEEDO.NIJJLBALAKL.Length != 0)
			{
				NIJJLBALAKL = FAGMGGJEEDO.NIJJLBALAKL;
			}
			if (FAGMGGJEEDO.CEEDJCFJJCC.Length != 0)
			{
				CEEDJCFJJCC = FAGMGGJEEDO.CEEDJCFJJCC;
			}
			if (FAGMGGJEEDO.ENDIONDHMEN.Length != 0)
			{
				ENDIONDHMEN = FAGMGGJEEDO.ENDIONDHMEN;
			}
			if (FAGMGGJEEDO.LPGLAPJHGJG.Length != 0)
			{
				LPGLAPJHGJG = FAGMGGJEEDO.LPGLAPJHGJG;
			}
			if (FAGMGGJEEDO.MHNCIOJOCGB.Length != 0)
			{
				MHNCIOJOCGB = FAGMGGJEEDO.MHNCIOJOCGB;
			}
			if (FAGMGGJEEDO.AFNHGBLHNLA.Length != 0)
			{
				AFNHGBLHNLA = FAGMGGJEEDO.AFNHGBLHNLA;
			}
			if (FAGMGGJEEDO.MGNFIDHDFKF.Length != 0)
			{
				MGNFIDHDFKF = FAGMGGJEEDO.MGNFIDHDFKF;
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
		if (NDMIGPENCHB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NDMIGPENCHB);
		}
		if (NIJJLBALAKL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NIJJLBALAKL);
		}
		if (CEEDJCFJJCC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CEEDJCFJJCC);
		}
		if (ENDIONDHMEN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ENDIONDHMEN);
		}
		if (LPGLAPJHGJG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LPGLAPJHGJG);
		}
		if (MHNCIOJOCGB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MHNCIOJOCGB);
		}
		if (AFNHGBLHNLA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AFNHGBLHNLA);
		}
		if (MGNFIDHDFKF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MGNFIDHDFKF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(GDAKNBEGIIL FAGMGGJEEDO)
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
		if (NDMIGPENCHB != FAGMGGJEEDO.NDMIGPENCHB)
		{
			return false;
		}
		if (NIJJLBALAKL != FAGMGGJEEDO.NIJJLBALAKL)
		{
			return false;
		}
		if (CEEDJCFJJCC != FAGMGGJEEDO.CEEDJCFJJCC)
		{
			return false;
		}
		if (ENDIONDHMEN != FAGMGGJEEDO.ENDIONDHMEN)
		{
			return false;
		}
		if (LPGLAPJHGJG != FAGMGGJEEDO.LPGLAPJHGJG)
		{
			return false;
		}
		if (MHNCIOJOCGB != FAGMGGJEEDO.MHNCIOJOCGB)
		{
			return false;
		}
		if (AFNHGBLHNLA != FAGMGGJEEDO.AFNHGBLHNLA)
		{
			return false;
		}
		if (MGNFIDHDFKF != FAGMGGJEEDO.MGNFIDHDFKF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GDAKNBEGIIL);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public GDAKNBEGIIL Clone()
	{
		return new GDAKNBEGIIL(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NDMIGPENCHB.Length != 0)
		{
			num ^= NDMIGPENCHB.GetHashCode();
		}
		if (NIJJLBALAKL.Length != 0)
		{
			num ^= NIJJLBALAKL.GetHashCode();
		}
		if (CEEDJCFJJCC.Length != 0)
		{
			num ^= CEEDJCFJJCC.GetHashCode();
		}
		if (ENDIONDHMEN.Length != 0)
		{
			num ^= ENDIONDHMEN.GetHashCode();
		}
		if (LPGLAPJHGJG.Length != 0)
		{
			num ^= LPGLAPJHGJG.GetHashCode();
		}
		if (MHNCIOJOCGB.Length != 0)
		{
			num ^= MHNCIOJOCGB.GetHashCode();
		}
		if (AFNHGBLHNLA.Length != 0)
		{
			num ^= AFNHGBLHNLA.GetHashCode();
		}
		if (MGNFIDHDFKF.Length != 0)
		{
			num ^= MGNFIDHDFKF.GetHashCode();
		}
		return num;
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
				NDMIGPENCHB = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				NIJJLBALAKL = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				CEEDJCFJJCC = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				ENDIONDHMEN = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				LPGLAPJHGJG = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				MHNCIOJOCGB = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				AFNHGBLHNLA = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				MGNFIDHDFKF = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public void Init()
	{
		JEHNCGKBONB = new KILALBLNHHH(KLMBLKNDDIN);
		KCDKGCDHCHI = new KILALBLNHHH(IJNDDOMMPHP);
		HOLNFAIIBEC = new KILALBLNHHH(GEOLBMBBAJN);
		ECAHBINPCLD = new KILALBLNHHH(KILIDDICGDM);
		OABLANPNOIJ = new KILALBLNHHH(NIAEJIAJKCP);
		MBDEJMAIFKA = new KILALBLNHHH(HMFINMPCPMJ);
		BIAJIOFJNEM = new KILALBLNHHH(EENNIBHICGD);
		MDOJHPHNHPM = new KILALBLNHHH(GOFGAPLELDN);
	}
}
