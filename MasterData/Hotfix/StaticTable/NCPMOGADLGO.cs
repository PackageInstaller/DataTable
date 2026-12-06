using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NCPMOGADLGO : FNJFJGIKAEC, IMessage<NCPMOGADLGO>, IMessage, IEquatable<NCPMOGADLGO>, IDeepCloneable<NCPMOGADLGO>
{
	private static readonly MessageParser<NCPMOGADLGO> MMNJJHHIGGP = new MessageParser<NCPMOGADLGO>(() => new NCPMOGADLGO());

	public const int IDIHFJJPANK = 1;

	private uint GJJNNHLOBNP;

	public const int NALGLKDHAEA = 2;

	private double MAEOBNDILCD;

	public const int HLICEBKNCOH = 3;

	private double LMCFPIIEOEP;

	public const int JCFPCDNHBNF = 4;

	private string FPBBNPDAMLI = "";

	public const int LJBIJJGOFLL = 5;

	private string OMAJABJDNOB = "";

	public const int LJCPFGBNHHI = 6;

	private uint LINDMONFEGJ;

	public const int OMOLNFACENM = 7;

	private uint COMGMAHMJPG;

	[DebuggerNonUserCode]
	public static MessageParser<NCPMOGADLGO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AntiindulgedReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PAHKHMFNGOB
	{
		get
		{
			return GJJNNHLOBNP;
		}
		set
		{
			GJJNNHLOBNP = value;
		}
	}

	[DebuggerNonUserCode]
	public double DJHGBBMBOEG
	{
		get
		{
			return MAEOBNDILCD;
		}
		set
		{
			MAEOBNDILCD = value;
		}
	}

	[DebuggerNonUserCode]
	public double KOHECBJFLGK
	{
		get
		{
			return LMCFPIIEOEP;
		}
		set
		{
			LMCFPIIEOEP = value;
		}
	}

	[DebuggerNonUserCode]
	public string JGBOPJGLHIM
	{
		get
		{
			return FPBBNPDAMLI;
		}
		set
		{
			FPBBNPDAMLI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OLHCEDOOEKK
	{
		get
		{
			return OMAJABJDNOB;
		}
		set
		{
			OMAJABJDNOB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GKMPCIDLBJH
	{
		get
		{
			return LINDMONFEGJ;
		}
		set
		{
			LINDMONFEGJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ENKDOEEHBJB
	{
		get
		{
			return COMGMAHMJPG;
		}
		set
		{
			COMGMAHMJPG = value;
		}
	}

	public uint LGDMOBJGENG => PAHKHMFNGOB;

	public double KOEGKOKADOI => DJHGBBMBOEG;

	public double EGFGHGBPOEC => KOHECBJFLGK;

	public string BPEAEGBPKJH => JGBOPJGLHIM;

	public string GINCOJIAGKC => OLHCEDOOEKK;

	public uint KIKBIFPNBOL => GKMPCIDLBJH;

	public uint COMJFBHGEGK => ENKDOEEHBJB;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PAHKHMFNGOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PAHKHMFNGOB);
		}
		if (DJHGBBMBOEG != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(17);
			PIDKCNDGKEF.WriteDouble(DJHGBBMBOEG);
		}
		if (KOHECBJFLGK != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(25);
			PIDKCNDGKEF.WriteDouble(KOHECBJFLGK);
		}
		if (JGBOPJGLHIM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(JGBOPJGLHIM);
		}
		if (OLHCEDOOEKK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(OLHCEDOOEKK);
		}
		if (GKMPCIDLBJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GKMPCIDLBJH);
		}
		if (ENKDOEEHBJB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(ENKDOEEHBJB);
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
				PAHKHMFNGOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 17u:
				DJHGBBMBOEG = NJLELAOLJLP.ReadDouble();
				break;
			case 25u:
				KOHECBJFLGK = NJLELAOLJLP.ReadDouble();
				break;
			case 34u:
				JGBOPJGLHIM = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				OLHCEDOOEKK = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				GKMPCIDLBJH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				ENKDOEEHBJB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCPMOGADLGO);
	}

	[DebuggerNonUserCode]
	public NCPMOGADLGO()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PAHKHMFNGOB != 0)
		{
			num ^= PAHKHMFNGOB.GetHashCode();
		}
		if (DJHGBBMBOEG != 0.0)
		{
			num ^= DJHGBBMBOEG.GetHashCode();
		}
		if (KOHECBJFLGK != 0.0)
		{
			num ^= KOHECBJFLGK.GetHashCode();
		}
		if (JGBOPJGLHIM.Length != 0)
		{
			num ^= JGBOPJGLHIM.GetHashCode();
		}
		if (OLHCEDOOEKK.Length != 0)
		{
			num ^= OLHCEDOOEKK.GetHashCode();
		}
		if (GKMPCIDLBJH != 0)
		{
			num ^= GKMPCIDLBJH.GetHashCode();
		}
		if (ENKDOEEHBJB != 0)
		{
			num ^= ENKDOEEHBJB.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return PAHKHMFNGOB;
	}

	[DebuggerNonUserCode]
	public bool Equals(NCPMOGADLGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PAHKHMFNGOB != FAGMGGJEEDO.PAHKHMFNGOB)
		{
			return false;
		}
		if (DJHGBBMBOEG != FAGMGGJEEDO.DJHGBBMBOEG)
		{
			return false;
		}
		if (KOHECBJFLGK != FAGMGGJEEDO.KOHECBJFLGK)
		{
			return false;
		}
		if (JGBOPJGLHIM != FAGMGGJEEDO.JGBOPJGLHIM)
		{
			return false;
		}
		if (OLHCEDOOEKK != FAGMGGJEEDO.OLHCEDOOEKK)
		{
			return false;
		}
		if (GKMPCIDLBJH != FAGMGGJEEDO.GKMPCIDLBJH)
		{
			return false;
		}
		if (ENKDOEEHBJB != FAGMGGJEEDO.ENKDOEEHBJB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public NCPMOGADLGO(NCPMOGADLGO FAGMGGJEEDO)
		: this()
	{
		GJJNNHLOBNP = FAGMGGJEEDO.GJJNNHLOBNP;
		MAEOBNDILCD = FAGMGGJEEDO.MAEOBNDILCD;
		LMCFPIIEOEP = FAGMGGJEEDO.LMCFPIIEOEP;
		FPBBNPDAMLI = FAGMGGJEEDO.FPBBNPDAMLI;
		OMAJABJDNOB = FAGMGGJEEDO.OMAJABJDNOB;
		LINDMONFEGJ = FAGMGGJEEDO.LINDMONFEGJ;
		COMGMAHMJPG = FAGMGGJEEDO.COMGMAHMJPG;
	}

	[DebuggerNonUserCode]
	public NCPMOGADLGO Clone()
	{
		return new NCPMOGADLGO(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PAHKHMFNGOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PAHKHMFNGOB);
		}
		if (DJHGBBMBOEG != 0.0)
		{
			num += 9;
		}
		if (KOHECBJFLGK != 0.0)
		{
			num += 9;
		}
		if (JGBOPJGLHIM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JGBOPJGLHIM);
		}
		if (OLHCEDOOEKK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OLHCEDOOEKK);
		}
		if (GKMPCIDLBJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKMPCIDLBJH);
		}
		if (ENKDOEEHBJB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ENKDOEEHBJB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NCPMOGADLGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PAHKHMFNGOB != 0)
			{
				PAHKHMFNGOB = FAGMGGJEEDO.PAHKHMFNGOB;
			}
			if (FAGMGGJEEDO.DJHGBBMBOEG != 0.0)
			{
				DJHGBBMBOEG = FAGMGGJEEDO.DJHGBBMBOEG;
			}
			if (FAGMGGJEEDO.KOHECBJFLGK != 0.0)
			{
				KOHECBJFLGK = FAGMGGJEEDO.KOHECBJFLGK;
			}
			if (FAGMGGJEEDO.JGBOPJGLHIM.Length != 0)
			{
				JGBOPJGLHIM = FAGMGGJEEDO.JGBOPJGLHIM;
			}
			if (FAGMGGJEEDO.OLHCEDOOEKK.Length != 0)
			{
				OLHCEDOOEKK = FAGMGGJEEDO.OLHCEDOOEKK;
			}
			if (FAGMGGJEEDO.GKMPCIDLBJH != 0)
			{
				GKMPCIDLBJH = FAGMGGJEEDO.GKMPCIDLBJH;
			}
			if (FAGMGGJEEDO.ENKDOEEHBJB != 0)
			{
				ENKDOEEHBJB = FAGMGGJEEDO.ENKDOEEHBJB;
			}
		}
	}
}
