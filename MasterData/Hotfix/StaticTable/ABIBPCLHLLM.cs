using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ABIBPCLHLLM : FNJFJGIKAEC, IMessage<ABIBPCLHLLM>, IMessage, IEquatable<ABIBPCLHLLM>, IDeepCloneable<ABIBPCLHLLM>
{
	private static readonly MessageParser<ABIBPCLHLLM> MMNJJHHIGGP = new MessageParser<ABIBPCLHLLM>(() => new ABIBPCLHLLM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OFHLOBNJDHO = 2;

	private uint MHHIMBFDMNL;

	public const int DNJFCCEFLGO = 3;

	private string EMMHMAKDJEA = "";

	public const int BKCCGKKJEKI = 4;

	private string EJAAONIMMGD = "";

	public const int IKLJLDGEHJH = 5;

	private string MGFCPFKHBCJ = "";

	public const int GGOECJMOCLC = 6;

	private JPKBLHJDOAI BIEBIKNGKIC;

	[DebuggerNonUserCode]
	public static MessageParser<ABIBPCLHLLM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ElementPropValueReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ODALEGCFPDI
	{
		get
		{
			return MHHIMBFDMNL;
		}
		set
		{
			MHHIMBFDMNL = value;
		}
	}

	[DebuggerNonUserCode]
	public string CNKAPIOBDKI
	{
		get
		{
			return EMMHMAKDJEA;
		}
		set
		{
			EMMHMAKDJEA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JABMCMNENKH
	{
		get
		{
			return EJAAONIMMGD;
		}
		set
		{
			EJAAONIMMGD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GADDAHLBDPF
	{
		get
		{
			return MGFCPFKHBCJ;
		}
		set
		{
			MGFCPFKHBCJ = ProtoPreconditions.CheckNotNull(value, "value");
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CFHPEGJEHBP => ODALEGCFPDI;

	public string EOOJNLOIJMP => CNKAPIOBDKI;

	public string OANBEKAMNNA => JABMCMNENKH;

	public string NNEOJICAHPH => GADDAHLBDPF;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ODALEGCFPDI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ODALEGCFPDI);
		}
		if (CNKAPIOBDKI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CNKAPIOBDKI);
		}
		if (JABMCMNENKH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JABMCMNENKH);
		}
		if (GADDAHLBDPF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GADDAHLBDPF);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ABIBPCLHLLM()
	{
	}

	[DebuggerNonUserCode]
	public ABIBPCLHLLM(ABIBPCLHLLM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MHHIMBFDMNL = FAGMGGJEEDO.MHHIMBFDMNL;
		EMMHMAKDJEA = FAGMGGJEEDO.EMMHMAKDJEA;
		EJAAONIMMGD = FAGMGGJEEDO.EJAAONIMMGD;
		MGFCPFKHBCJ = FAGMGGJEEDO.MGFCPFKHBCJ;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ABIBPCLHLLM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.ODALEGCFPDI != 0)
		{
			ODALEGCFPDI = FAGMGGJEEDO.ODALEGCFPDI;
		}
		if (FAGMGGJEEDO.CNKAPIOBDKI.Length != 0)
		{
			CNKAPIOBDKI = FAGMGGJEEDO.CNKAPIOBDKI;
		}
		if (FAGMGGJEEDO.JABMCMNENKH.Length != 0)
		{
			JABMCMNENKH = FAGMGGJEEDO.JABMCMNENKH;
		}
		if (FAGMGGJEEDO.GADDAHLBDPF.Length != 0)
		{
			GADDAHLBDPF = FAGMGGJEEDO.GADDAHLBDPF;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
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
		if (ODALEGCFPDI != 0)
		{
			num ^= ODALEGCFPDI.GetHashCode();
		}
		if (CNKAPIOBDKI.Length != 0)
		{
			num ^= CNKAPIOBDKI.GetHashCode();
		}
		if (JABMCMNENKH.Length != 0)
		{
			num ^= JABMCMNENKH.GetHashCode();
		}
		if (GADDAHLBDPF.Length != 0)
		{
			num ^= GADDAHLBDPF.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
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
			case 16u:
				ODALEGCFPDI = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				CNKAPIOBDKI = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				JABMCMNENKH = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				GADDAHLBDPF = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public ABIBPCLHLLM Clone()
	{
		return new ABIBPCLHLLM(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ABIBPCLHLLM);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ODALEGCFPDI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ODALEGCFPDI);
		}
		if (CNKAPIOBDKI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(CNKAPIOBDKI);
		}
		if (JABMCMNENKH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(JABMCMNENKH);
		}
		if (GADDAHLBDPF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GADDAHLBDPF);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ABIBPCLHLLM FAGMGGJEEDO)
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
		if (ODALEGCFPDI != FAGMGGJEEDO.ODALEGCFPDI)
		{
			return false;
		}
		if (CNKAPIOBDKI != FAGMGGJEEDO.CNKAPIOBDKI)
		{
			return false;
		}
		if (JABMCMNENKH != FAGMGGJEEDO.JABMCMNENKH)
		{
			return false;
		}
		if (GADDAHLBDPF != FAGMGGJEEDO.GADDAHLBDPF)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		return true;
	}
}
