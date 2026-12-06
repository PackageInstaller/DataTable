using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NJEACMNLNFB : FNJFJGIKAEC, IMessage<NJEACMNLNFB>, IMessage, IEquatable<NJEACMNLNFB>, IDeepCloneable<NJEACMNLNFB>
{
	private static readonly MessageParser<NJEACMNLNFB> MMNJJHHIGGP = new MessageParser<NJEACMNLNFB>(() => new NJEACMNLNFB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int IICKFJMAJPL = 3;

	private string LBCLLGCEHPF = "";

	public const int OOBJADOCAAI = 4;

	private JPKBLHJDOAI JEDENEJFLAL;

	public const int DCNILFMJKJN = 5;

	private JPKBLHJDOAI LBMHDAOMMEB;

	public const int HBGOFNHFGNK = 6;

	private string IJLNFFBALJC = "";

	public const int JCPLGAKLELJ = 7;

	private JPKBLHJDOAI HOCNBGKKFFC;

	[DebuggerNonUserCode]
	public static MessageParser<NJEACMNLNFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunDutyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string IIGFHPBHOCL
	{
		get
		{
			return LBCLLGCEHPF;
		}
		set
		{
			LBCLLGCEHPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FNNPJGIMHLK
	{
		get
		{
			return JEDENEJFLAL;
		}
		set
		{
			JEDENEJFLAL = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = value;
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
	public JPKBLHJDOAI FOHHDNHLINC
	{
		get
		{
			return HOCNBGKKFFC;
		}
		set
		{
			HOCNBGKKFFC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string KDOFGHLOOCC => IIGFHPBHOCL;

	public JPKBLHJDOAI DOBLPHAOLEE => FNNPJGIMHLK;

	public JPKBLHJDOAI JNKJGPLPKNN => CBKAMNBKFLA;

	public string HJANMMINPGN => GPCAEFFCAME;

	public JPKBLHJDOAI AKKOBOCKJLJ => FOHHDNHLINC;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num ^= IIGFHPBHOCL.GetHashCode();
		}
		if (JEDENEJFLAL != null)
		{
			num ^= FNNPJGIMHLK.GetHashCode();
		}
		if (LBMHDAOMMEB != null)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (HOCNBGKKFFC != null)
		{
			num ^= FOHHDNHLINC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(IIGFHPBHOCL);
		}
		if (JEDENEJFLAL != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(FNNPJGIMHLK);
		}
		if (LBMHDAOMMEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(CBKAMNBKFLA);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (HOCNBGKKFFC != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(FOHHDNHLINC);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NJEACMNLNFB);
	}

	[DebuggerNonUserCode]
	public NJEACMNLNFB()
	{
	}

	[DebuggerNonUserCode]
	public NJEACMNLNFB(NJEACMNLNFB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LBCLLGCEHPF = FAGMGGJEEDO.LBCLLGCEHPF;
		FNNPJGIMHLK = ((FAGMGGJEEDO.JEDENEJFLAL != null) ? FAGMGGJEEDO.FNNPJGIMHLK.Clone() : null);
		CBKAMNBKFLA = ((FAGMGGJEEDO.LBMHDAOMMEB != null) ? FAGMGGJEEDO.CBKAMNBKFLA.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		FOHHDNHLINC = ((FAGMGGJEEDO.HOCNBGKKFFC != null) ? FAGMGGJEEDO.FOHHDNHLINC.Clone() : null);
	}

	[DebuggerNonUserCode]
	public bool Equals(NJEACMNLNFB FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (IIGFHPBHOCL != FAGMGGJEEDO.IIGFHPBHOCL)
		{
			return false;
		}
		if (!object.Equals(FNNPJGIMHLK, FAGMGGJEEDO.FNNPJGIMHLK))
		{
			return false;
		}
		if (!object.Equals(CBKAMNBKFLA, FAGMGGJEEDO.CBKAMNBKFLA))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!object.Equals(FOHHDNHLINC, FAGMGGJEEDO.FOHHDNHLINC))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				IIGFHPBHOCL = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				if (JEDENEJFLAL == null)
				{
					JEDENEJFLAL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JEDENEJFLAL);
				break;
			case 42u:
				if (LBMHDAOMMEB == null)
				{
					LBMHDAOMMEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LBMHDAOMMEB);
				break;
			case 50u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				if (HOCNBGKKFFC == null)
				{
					HOCNBGKKFFC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HOCNBGKKFFC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NJEACMNLNFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.IIGFHPBHOCL.Length != 0)
		{
			IIGFHPBHOCL = FAGMGGJEEDO.IIGFHPBHOCL;
		}
		if (FAGMGGJEEDO.JEDENEJFLAL != null)
		{
			if (JEDENEJFLAL == null)
			{
				JEDENEJFLAL = new JPKBLHJDOAI();
			}
			FNNPJGIMHLK.MergeFrom(FAGMGGJEEDO.FNNPJGIMHLK);
		}
		if (FAGMGGJEEDO.LBMHDAOMMEB != null)
		{
			if (LBMHDAOMMEB == null)
			{
				LBMHDAOMMEB = new JPKBLHJDOAI();
			}
			CBKAMNBKFLA.MergeFrom(FAGMGGJEEDO.CBKAMNBKFLA);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.HOCNBGKKFFC != null)
		{
			if (HOCNBGKKFFC == null)
			{
				HOCNBGKKFFC = new JPKBLHJDOAI();
			}
			FOHHDNHLINC.MergeFrom(FAGMGGJEEDO.FOHHDNHLINC);
		}
	}

	[DebuggerNonUserCode]
	public NJEACMNLNFB Clone()
	{
		return new NJEACMNLNFB(this);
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IIGFHPBHOCL);
		}
		if (JEDENEJFLAL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FNNPJGIMHLK);
		}
		if (LBMHDAOMMEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBKAMNBKFLA);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (HOCNBGKKFFC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FOHHDNHLINC);
		}
		return num;
	}
}
