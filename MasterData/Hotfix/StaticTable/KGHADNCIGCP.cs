using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KGHADNCIGCP : FNJFJGIKAEC, IMessage<KGHADNCIGCP>, IMessage, IEquatable<KGHADNCIGCP>, IDeepCloneable<KGHADNCIGCP>
{
	private static readonly MessageParser<KGHADNCIGCP> MMNJJHHIGGP = new MessageParser<KGHADNCIGCP>(() => new KGHADNCIGCP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int MJKOOOBKBDP = 3;

	private string KCBCLDAGKAK = "";

	public const int ANJLKHABGBH = 4;

	private string JNMBEJEDLFI = "";

	public const int KKNGHPDOJJP = 5;

	private static readonly MapField<uint, uint>.Codec HNKHDGABOIM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> HFCHPDOGCFG = new MapField<uint, uint>();

	public const int JCPFIHABGJF = 6;

	private uint EBCFFIJJPBG;

	[DebuggerNonUserCode]
	public static MessageParser<KGHADNCIGCP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimTaskIndexReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OMLLJCNKKPE
	{
		get
		{
			return JNMBEJEDLFI;
		}
		set
		{
			JNMBEJEDLFI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> IEDCOHHHLFK => HFCHPDOGCFG;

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string CKDEHPPKOEB => OMIBMHHMEMM;

	public string FDIOICKPNDD => OMLLJCNKKPE;

	public MapField<uint, uint> GBHHJDCNCLH => IEDCOHHHLFK;

	public uint PLBJLNMMDCI => FMGBEOFMIDM;

	[DebuggerNonUserCode]
	public KGHADNCIGCP Clone()
	{
		return new KGHADNCIGCP(this);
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
		if (OMIBMHHMEMM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OMIBMHHMEMM);
		}
		if (OMLLJCNKKPE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(OMLLJCNKKPE);
		}
		HFCHPDOGCFG.WriteTo(PIDKCNDGKEF, HNKHDGABOIM);
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (OMIBMHHMEMM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OMIBMHHMEMM);
		}
		if (OMLLJCNKKPE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OMLLJCNKKPE);
		}
		num += HFCHPDOGCFG.CalculateSize(HNKHDGABOIM);
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KGHADNCIGCP FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.OMIBMHHMEMM.Length != 0)
			{
				OMIBMHHMEMM = FAGMGGJEEDO.OMIBMHHMEMM;
			}
			if (FAGMGGJEEDO.OMLLJCNKKPE.Length != 0)
			{
				OMLLJCNKKPE = FAGMGGJEEDO.OMLLJCNKKPE;
			}
			HFCHPDOGCFG.Add(FAGMGGJEEDO.HFCHPDOGCFG);
			if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
			{
				FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		if (OMIBMHHMEMM.Length != 0)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (OMLLJCNKKPE.Length != 0)
		{
			num ^= OMLLJCNKKPE.GetHashCode();
		}
		num ^= IEDCOHHHLFK.GetHashCode();
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KGHADNCIGCP()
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
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				OMIBMHHMEMM = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				OMLLJCNKKPE = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				HFCHPDOGCFG.AddEntriesFrom(NJLELAOLJLP, HNKHDGABOIM);
				break;
			case 48u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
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
	public bool Equals(KGHADNCIGCP FAGMGGJEEDO)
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
		if (OMIBMHHMEMM != FAGMGGJEEDO.OMIBMHHMEMM)
		{
			return false;
		}
		if (OMLLJCNKKPE != FAGMGGJEEDO.OMLLJCNKKPE)
		{
			return false;
		}
		if (!IEDCOHHHLFK.Equals(FAGMGGJEEDO.IEDCOHHHLFK))
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KGHADNCIGCP);
	}

	[DebuggerNonUserCode]
	public KGHADNCIGCP(KGHADNCIGCP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		KCBCLDAGKAK = FAGMGGJEEDO.KCBCLDAGKAK;
		JNMBEJEDLFI = FAGMGGJEEDO.JNMBEJEDLFI;
		HFCHPDOGCFG = FAGMGGJEEDO.HFCHPDOGCFG.Clone();
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
	}
}
