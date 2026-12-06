using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KGCDGHEALGI : FNJFJGIKAEC, IMessage<KGCDGHEALGI>, IMessage, IEquatable<KGCDGHEALGI>, IDeepCloneable<KGCDGHEALGI>
{
	private static readonly MessageParser<KGCDGHEALGI> MMNJJHHIGGP = new MessageParser<KGCDGHEALGI>(() => new KGCDGHEALGI());

	public const int EIOEEPJIAOI = 1;

	private uint HPLLEPEKMHB;

	public const int OEBECDEMOHO = 2;

	private JPKBLHJDOAI HIEKANEAKDD;

	public const int EDBEAMBLPHP = 3;

	private string JEFDLOLDKGP = "";

	public const int LBHOIKPCIMG = 4;

	private string OEEFBCJLICJ = "";

	public const int CJNAAJNBDDD = 5;

	private uint NIIEPDKCAGH;

	public const int IJOHHPAKNAH = 6;

	private uint CIDOELBLMKE;

	public const int IDOMFJAEKEJ = 7;

	private uint FLGIAJCMGGK;

	public const int POCDBLOAHNN = 8;

	private uint MMCMBMEAOMF;

	[DebuggerNonUserCode]
	public static MessageParser<KGCDGHEALGI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InfrastructureSystemReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint DMIOBCMDCGG
	{
		get
		{
			return HPLLEPEKMHB;
		}
		set
		{
			HPLLEPEKMHB = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KKOEHKINBAI
	{
		get
		{
			return HIEKANEAKDD;
		}
		set
		{
			HIEKANEAKDD = value;
		}
	}

	[DebuggerNonUserCode]
	public string OENBIMDCJNH
	{
		get
		{
			return JEFDLOLDKGP;
		}
		set
		{
			JEFDLOLDKGP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NAKFAGCFHAK
	{
		get
		{
			return OEEFBCJLICJ;
		}
		set
		{
			OEEFBCJLICJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JIIEFKICIIB
	{
		get
		{
			return NIIEPDKCAGH;
		}
		set
		{
			NIIEPDKCAGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JDENBCGBGMD
	{
		get
		{
			return CIDOELBLMKE;
		}
		set
		{
			CIDOELBLMKE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ICBLDAHKEAP
	{
		get
		{
			return FLGIAJCMGGK;
		}
		set
		{
			FLGIAJCMGGK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FEDAGNGOLGG
	{
		get
		{
			return MMCMBMEAOMF;
		}
		set
		{
			MMCMBMEAOMF = value;
		}
	}

	public uint OLCNJFPODKG => DMIOBCMDCGG;

	public JPKBLHJDOAI LPBFGEOKOHK => KKOEHKINBAI;

	public string AIJEKLCCMAE => OENBIMDCJNH;

	public string GPMGIGHBOID => NAKFAGCFHAK;

	public uint FIFDALEFCLO => JIIEFKICIIB;

	public uint LCMCHJLEIDE => JDENBCGBGMD;

	public uint IJCIFKFGFHD => ICBLDAHKEAP;

	public uint BDMNAAGCMOO => FEDAGNGOLGG;

	[DebuggerNonUserCode]
	public KGCDGHEALGI(KGCDGHEALGI FAGMGGJEEDO)
		: this()
	{
		HPLLEPEKMHB = FAGMGGJEEDO.HPLLEPEKMHB;
		KKOEHKINBAI = ((FAGMGGJEEDO.HIEKANEAKDD != null) ? FAGMGGJEEDO.KKOEHKINBAI.Clone() : null);
		JEFDLOLDKGP = FAGMGGJEEDO.JEFDLOLDKGP;
		OEEFBCJLICJ = FAGMGGJEEDO.OEEFBCJLICJ;
		NIIEPDKCAGH = FAGMGGJEEDO.NIIEPDKCAGH;
		CIDOELBLMKE = FAGMGGJEEDO.CIDOELBLMKE;
		FLGIAJCMGGK = FAGMGGJEEDO.FLGIAJCMGGK;
		MMCMBMEAOMF = FAGMGGJEEDO.MMCMBMEAOMF;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KGCDGHEALGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.DMIOBCMDCGG != 0)
		{
			DMIOBCMDCGG = FAGMGGJEEDO.DMIOBCMDCGG;
		}
		if (FAGMGGJEEDO.HIEKANEAKDD != null)
		{
			if (HIEKANEAKDD == null)
			{
				HIEKANEAKDD = new JPKBLHJDOAI();
			}
			KKOEHKINBAI.MergeFrom(FAGMGGJEEDO.KKOEHKINBAI);
		}
		if (FAGMGGJEEDO.OENBIMDCJNH.Length != 0)
		{
			OENBIMDCJNH = FAGMGGJEEDO.OENBIMDCJNH;
		}
		if (FAGMGGJEEDO.NAKFAGCFHAK.Length != 0)
		{
			NAKFAGCFHAK = FAGMGGJEEDO.NAKFAGCFHAK;
		}
		if (FAGMGGJEEDO.JIIEFKICIIB != 0)
		{
			JIIEFKICIIB = FAGMGGJEEDO.JIIEFKICIIB;
		}
		if (FAGMGGJEEDO.JDENBCGBGMD != 0)
		{
			JDENBCGBGMD = FAGMGGJEEDO.JDENBCGBGMD;
		}
		if (FAGMGGJEEDO.ICBLDAHKEAP != 0)
		{
			ICBLDAHKEAP = FAGMGGJEEDO.ICBLDAHKEAP;
		}
		if (FAGMGGJEEDO.FEDAGNGOLGG != 0)
		{
			FEDAGNGOLGG = FAGMGGJEEDO.FEDAGNGOLGG;
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (DMIOBCMDCGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DMIOBCMDCGG);
		}
		if (HIEKANEAKDD != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(KKOEHKINBAI);
		}
		if (OENBIMDCJNH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OENBIMDCJNH);
		}
		if (NAKFAGCFHAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(NAKFAGCFHAK);
		}
		if (JIIEFKICIIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JIIEFKICIIB);
		}
		if (JDENBCGBGMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JDENBCGBGMD);
		}
		if (ICBLDAHKEAP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(ICBLDAHKEAP);
		}
		if (FEDAGNGOLGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(FEDAGNGOLGG);
		}
	}

	[DebuggerNonUserCode]
	public KGCDGHEALGI()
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
				DMIOBCMDCGG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (HIEKANEAKDD == null)
				{
					HIEKANEAKDD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HIEKANEAKDD);
				break;
			case 26u:
				OENBIMDCJNH = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				NAKFAGCFHAK = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				JIIEFKICIIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JDENBCGBGMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				ICBLDAHKEAP = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				FEDAGNGOLGG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KGCDGHEALGI);
	}

	[DebuggerNonUserCode]
	public bool Equals(KGCDGHEALGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DMIOBCMDCGG != FAGMGGJEEDO.DMIOBCMDCGG)
		{
			return false;
		}
		if (!object.Equals(KKOEHKINBAI, FAGMGGJEEDO.KKOEHKINBAI))
		{
			return false;
		}
		if (OENBIMDCJNH != FAGMGGJEEDO.OENBIMDCJNH)
		{
			return false;
		}
		if (NAKFAGCFHAK != FAGMGGJEEDO.NAKFAGCFHAK)
		{
			return false;
		}
		if (JIIEFKICIIB != FAGMGGJEEDO.JIIEFKICIIB)
		{
			return false;
		}
		if (JDENBCGBGMD != FAGMGGJEEDO.JDENBCGBGMD)
		{
			return false;
		}
		if (ICBLDAHKEAP != FAGMGGJEEDO.ICBLDAHKEAP)
		{
			return false;
		}
		if (FEDAGNGOLGG != FAGMGGJEEDO.FEDAGNGOLGG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KGCDGHEALGI Clone()
	{
		return new KGCDGHEALGI(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DMIOBCMDCGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMIOBCMDCGG);
		}
		if (HIEKANEAKDD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KKOEHKINBAI);
		}
		if (OENBIMDCJNH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OENBIMDCJNH);
		}
		if (NAKFAGCFHAK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NAKFAGCFHAK);
		}
		if (JIIEFKICIIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIIEFKICIIB);
		}
		if (JDENBCGBGMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JDENBCGBGMD);
		}
		if (ICBLDAHKEAP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICBLDAHKEAP);
		}
		if (FEDAGNGOLGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEDAGNGOLGG);
		}
		return num;
	}

	public override long GetID()
	{
		return DMIOBCMDCGG;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DMIOBCMDCGG != 0)
		{
			num ^= DMIOBCMDCGG.GetHashCode();
		}
		if (HIEKANEAKDD != null)
		{
			num ^= KKOEHKINBAI.GetHashCode();
		}
		if (OENBIMDCJNH.Length != 0)
		{
			num ^= OENBIMDCJNH.GetHashCode();
		}
		if (NAKFAGCFHAK.Length != 0)
		{
			num ^= NAKFAGCFHAK.GetHashCode();
		}
		if (JIIEFKICIIB != 0)
		{
			num ^= JIIEFKICIIB.GetHashCode();
		}
		if (JDENBCGBGMD != 0)
		{
			num ^= JDENBCGBGMD.GetHashCode();
		}
		if (ICBLDAHKEAP != 0)
		{
			num ^= ICBLDAHKEAP.GetHashCode();
		}
		if (FEDAGNGOLGG != 0)
		{
			num ^= FEDAGNGOLGG.GetHashCode();
		}
		return num;
	}
}
