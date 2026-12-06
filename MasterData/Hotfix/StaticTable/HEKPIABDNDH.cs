using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HEKPIABDNDH : FNJFJGIKAEC, IMessage<HEKPIABDNDH>, IMessage, IEquatable<HEKPIABDNDH>, IDeepCloneable<HEKPIABDNDH>
{
	private static readonly MessageParser<HEKPIABDNDH> MMNJJHHIGGP = new MessageParser<HEKPIABDNDH>(() => new HEKPIABDNDH());

	public const int CAGBDCFIJBJ = 1;

	private uint HEJFCIHMCHG;

	public const int NFOEPJJFJCH = 2;

	private string FHGFEBPCHNJ = "";

	public const int LHJHACECOLI = 3;

	private string LHHAJFIJJEM = "";

	public const int DPGGMCMKKCH = 4;

	private string DIFOKLMLOEI = "";

	public const int KKJHBHBHHGC = 5;

	private string EJANLFAKBLK = "";

	public const int MFEIMPBPFDG = 6;

	private string DANNGMOMDMH = "";

	public const int LDGJPAKHECC = 7;

	private uint FGNBOJNBGLJ;

	public const int JCNLAJELEIA = 8;

	private uint GAOGFOMMBDA;

	[DebuggerNonUserCode]
	public static MessageParser<HEKPIABDNDH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalCardTaskReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FJBHLDKGPEO
	{
		get
		{
			return HEJFCIHMCHG;
		}
		set
		{
			HEJFCIHMCHG = value;
		}
	}

	[DebuggerNonUserCode]
	public string JFOIFGNFLPH
	{
		get
		{
			return FHGFEBPCHNJ;
		}
		set
		{
			FHGFEBPCHNJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MCBCOCPFDOG
	{
		get
		{
			return LHHAJFIJJEM;
		}
		set
		{
			LHHAJFIJJEM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BIBJLNGDNIL
	{
		get
		{
			return DIFOKLMLOEI;
		}
		set
		{
			DIFOKLMLOEI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OBMPCABEPHF
	{
		get
		{
			return EJANLFAKBLK;
		}
		set
		{
			EJANLFAKBLK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CGGDBKDMMPF
	{
		get
		{
			return DANNGMOMDMH;
		}
		set
		{
			DANNGMOMDMH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint KKLPKMCDJMK
	{
		get
		{
			return FGNBOJNBGLJ;
		}
		set
		{
			FGNBOJNBGLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ODFNNDKHJOC
	{
		get
		{
			return GAOGFOMMBDA;
		}
		set
		{
			GAOGFOMMBDA = value;
		}
	}

	public uint KOBNLBNFJHA => FJBHLDKGPEO;

	public string FHJMHENOOOG => JFOIFGNFLPH;

	public string PNPJOMIPCBD => MCBCOCPFDOG;

	public string EDHDIJHOCDP => BIBJLNGDNIL;

	public string LCHEENAAGGA => OBMPCABEPHF;

	public string HOLIGFLIEDK => CGGDBKDMMPF;

	public uint PHLKLGBGDHH => KKLPKMCDJMK;

	public uint AJKJLCIDBCL => ODFNNDKHJOC;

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
				FJBHLDKGPEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				JFOIFGNFLPH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				MCBCOCPFDOG = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				BIBJLNGDNIL = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				OBMPCABEPHF = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				CGGDBKDMMPF = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				KKLPKMCDJMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				ODFNNDKHJOC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FJBHLDKGPEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FJBHLDKGPEO);
		}
		if (JFOIFGNFLPH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(JFOIFGNFLPH);
		}
		if (MCBCOCPFDOG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MCBCOCPFDOG);
		}
		if (BIBJLNGDNIL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BIBJLNGDNIL);
		}
		if (OBMPCABEPHF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(OBMPCABEPHF);
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(CGGDBKDMMPF);
		}
		if (KKLPKMCDJMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KKLPKMCDJMK);
		}
		if (ODFNNDKHJOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(ODFNNDKHJOC);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HEKPIABDNDH);
	}

	[DebuggerNonUserCode]
	public HEKPIABDNDH(HEKPIABDNDH FAGMGGJEEDO)
		: this()
	{
		HEJFCIHMCHG = FAGMGGJEEDO.HEJFCIHMCHG;
		FHGFEBPCHNJ = FAGMGGJEEDO.FHGFEBPCHNJ;
		LHHAJFIJJEM = FAGMGGJEEDO.LHHAJFIJJEM;
		DIFOKLMLOEI = FAGMGGJEEDO.DIFOKLMLOEI;
		EJANLFAKBLK = FAGMGGJEEDO.EJANLFAKBLK;
		DANNGMOMDMH = FAGMGGJEEDO.DANNGMOMDMH;
		FGNBOJNBGLJ = FAGMGGJEEDO.FGNBOJNBGLJ;
		GAOGFOMMBDA = FAGMGGJEEDO.GAOGFOMMBDA;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(HEKPIABDNDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FJBHLDKGPEO != FAGMGGJEEDO.FJBHLDKGPEO)
		{
			return false;
		}
		if (JFOIFGNFLPH != FAGMGGJEEDO.JFOIFGNFLPH)
		{
			return false;
		}
		if (MCBCOCPFDOG != FAGMGGJEEDO.MCBCOCPFDOG)
		{
			return false;
		}
		if (BIBJLNGDNIL != FAGMGGJEEDO.BIBJLNGDNIL)
		{
			return false;
		}
		if (OBMPCABEPHF != FAGMGGJEEDO.OBMPCABEPHF)
		{
			return false;
		}
		if (CGGDBKDMMPF != FAGMGGJEEDO.CGGDBKDMMPF)
		{
			return false;
		}
		if (KKLPKMCDJMK != FAGMGGJEEDO.KKLPKMCDJMK)
		{
			return false;
		}
		if (ODFNNDKHJOC != FAGMGGJEEDO.ODFNNDKHJOC)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return FJBHLDKGPEO;
	}

	[DebuggerNonUserCode]
	public HEKPIABDNDH Clone()
	{
		return new HEKPIABDNDH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HEKPIABDNDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FJBHLDKGPEO != 0)
			{
				FJBHLDKGPEO = FAGMGGJEEDO.FJBHLDKGPEO;
			}
			if (FAGMGGJEEDO.JFOIFGNFLPH.Length != 0)
			{
				JFOIFGNFLPH = FAGMGGJEEDO.JFOIFGNFLPH;
			}
			if (FAGMGGJEEDO.MCBCOCPFDOG.Length != 0)
			{
				MCBCOCPFDOG = FAGMGGJEEDO.MCBCOCPFDOG;
			}
			if (FAGMGGJEEDO.BIBJLNGDNIL.Length != 0)
			{
				BIBJLNGDNIL = FAGMGGJEEDO.BIBJLNGDNIL;
			}
			if (FAGMGGJEEDO.OBMPCABEPHF.Length != 0)
			{
				OBMPCABEPHF = FAGMGGJEEDO.OBMPCABEPHF;
			}
			if (FAGMGGJEEDO.CGGDBKDMMPF.Length != 0)
			{
				CGGDBKDMMPF = FAGMGGJEEDO.CGGDBKDMMPF;
			}
			if (FAGMGGJEEDO.KKLPKMCDJMK != 0)
			{
				KKLPKMCDJMK = FAGMGGJEEDO.KKLPKMCDJMK;
			}
			if (FAGMGGJEEDO.ODFNNDKHJOC != 0)
			{
				ODFNNDKHJOC = FAGMGGJEEDO.ODFNNDKHJOC;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FJBHLDKGPEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJBHLDKGPEO);
		}
		if (JFOIFGNFLPH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JFOIFGNFLPH);
		}
		if (MCBCOCPFDOG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MCBCOCPFDOG);
		}
		if (BIBJLNGDNIL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BIBJLNGDNIL);
		}
		if (OBMPCABEPHF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OBMPCABEPHF);
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CGGDBKDMMPF);
		}
		if (KKLPKMCDJMK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKLPKMCDJMK);
		}
		if (ODFNNDKHJOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ODFNNDKHJOC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HEKPIABDNDH()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FJBHLDKGPEO != 0)
		{
			num ^= FJBHLDKGPEO.GetHashCode();
		}
		if (JFOIFGNFLPH.Length != 0)
		{
			num ^= JFOIFGNFLPH.GetHashCode();
		}
		if (MCBCOCPFDOG.Length != 0)
		{
			num ^= MCBCOCPFDOG.GetHashCode();
		}
		if (BIBJLNGDNIL.Length != 0)
		{
			num ^= BIBJLNGDNIL.GetHashCode();
		}
		if (OBMPCABEPHF.Length != 0)
		{
			num ^= OBMPCABEPHF.GetHashCode();
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			num ^= CGGDBKDMMPF.GetHashCode();
		}
		if (KKLPKMCDJMK != 0)
		{
			num ^= KKLPKMCDJMK.GetHashCode();
		}
		if (ODFNNDKHJOC != 0)
		{
			num ^= ODFNNDKHJOC.GetHashCode();
		}
		return num;
	}
}
