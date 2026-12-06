using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NIDBHLGEDKB : FNJFJGIKAEC, IMessage<NIDBHLGEDKB>, IMessage, IEquatable<NIDBHLGEDKB>, IDeepCloneable<NIDBHLGEDKB>
{
	private static readonly MessageParser<NIDBHLGEDKB> MMNJJHHIGGP = new MessageParser<NIDBHLGEDKB>(() => new NIDBHLGEDKB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NKJLCLAFJMB = 2;

	private JPKBLHJDOAI IKECKNMOMCF;

	public const int IDKGIGEDGGC = 3;

	private uint BIEBDKLDPFJ;

	public const int OELKNNNLKJP = 4;

	private uint CPCLOEKBLBN;

	public const int MCHHJJGKEHL = 5;

	private static readonly MapField<uint, uint>.Codec PABFHJAJCNO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> DDCHGJGFFNH = new MapField<uint, uint>();

	public const int HKNPGKHDKNC = 6;

	private JPKBLHJDOAI NKLBNNOOPIM;

	public const int MDEBBNPGAJJ = 7;

	private uint KLOAJHMENFF;

	public const int EBPKCGOHPKD = 8;

	private uint ADIGBNCLOPB;

	public const int MDKONPBCPOO = 9;

	private string CBOHPNKBBHF = "";

	public const int APBFBIICFGE = 10;

	private JPKBLHJDOAI MJJEGGANIML;

	[DebuggerNonUserCode]
	public static MessageParser<NIDBHLGEDKB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityGachaConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI KHMILGGGDLF
	{
		get
		{
			return IKECKNMOMCF;
		}
		set
		{
			IKECKNMOMCF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ACKPIEGPPAK
	{
		get
		{
			return BIEBDKLDPFJ;
		}
		set
		{
			BIEBDKLDPFJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JDKDEFMKLFG
	{
		get
		{
			return CPCLOEKBLBN;
		}
		set
		{
			CPCLOEKBLBN = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NJKLJCOODIF => DDCHGJGFFNH;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CBIBBPEKKAF
	{
		get
		{
			return NKLBNNOOPIM;
		}
		set
		{
			NKLBNNOOPIM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MIGCHIKPBIL
	{
		get
		{
			return KLOAJHMENFF;
		}
		set
		{
			KLOAJHMENFF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	public string GANAIEKFPNG
	{
		get
		{
			return CBOHPNKBBHF;
		}
		set
		{
			CBOHPNKBBHF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DDNKGPBFJEC
	{
		get
		{
			return MJJEGGANIML;
		}
		set
		{
			MJJEGGANIML = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI KHPIPKEKHGN => KHMILGGGDLF;

	public uint EJOJMEEPJJK => ACKPIEGPPAK;

	public uint GEPNNAOBBAL => JDKDEFMKLFG;

	public MapField<uint, uint> LKPPMMNJHDP => NJKLJCOODIF;

	public JPKBLHJDOAI JBCFPGCDHDD => CBIBBPEKKAF;

	public uint IDFIBFNELBG => MIGCHIKPBIL;

	public uint JCBIJCJMMHJ => PFINJNBFBFG;

	public string IBPBGPBLEBK => GANAIEKFPNG;

	public JPKBLHJDOAI DIPIAGHFJDD => DDNKGPBFJEC;

	[DebuggerNonUserCode]
	public void MergeFrom(NIDBHLGEDKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IKECKNMOMCF != null)
		{
			if (IKECKNMOMCF == null)
			{
				IKECKNMOMCF = new JPKBLHJDOAI();
			}
			KHMILGGGDLF.MergeFrom(FAGMGGJEEDO.KHMILGGGDLF);
		}
		if (FAGMGGJEEDO.ACKPIEGPPAK != 0)
		{
			ACKPIEGPPAK = FAGMGGJEEDO.ACKPIEGPPAK;
		}
		if (FAGMGGJEEDO.JDKDEFMKLFG != 0)
		{
			JDKDEFMKLFG = FAGMGGJEEDO.JDKDEFMKLFG;
		}
		DDCHGJGFFNH.Add(FAGMGGJEEDO.DDCHGJGFFNH);
		if (FAGMGGJEEDO.NKLBNNOOPIM != null)
		{
			if (NKLBNNOOPIM == null)
			{
				NKLBNNOOPIM = new JPKBLHJDOAI();
			}
			CBIBBPEKKAF.MergeFrom(FAGMGGJEEDO.CBIBBPEKKAF);
		}
		if (FAGMGGJEEDO.MIGCHIKPBIL != 0)
		{
			MIGCHIKPBIL = FAGMGGJEEDO.MIGCHIKPBIL;
		}
		if (FAGMGGJEEDO.PFINJNBFBFG != 0)
		{
			PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
		}
		if (FAGMGGJEEDO.GANAIEKFPNG.Length != 0)
		{
			GANAIEKFPNG = FAGMGGJEEDO.GANAIEKFPNG;
		}
		if (FAGMGGJEEDO.MJJEGGANIML != null)
		{
			if (MJJEGGANIML == null)
			{
				MJJEGGANIML = new JPKBLHJDOAI();
			}
			DDNKGPBFJEC.MergeFrom(FAGMGGJEEDO.DDNKGPBFJEC);
		}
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
		if (IKECKNMOMCF != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(KHMILGGGDLF);
		}
		if (ACKPIEGPPAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ACKPIEGPPAK);
		}
		if (JDKDEFMKLFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JDKDEFMKLFG);
		}
		DDCHGJGFFNH.WriteTo(PIDKCNDGKEF, PABFHJAJCNO);
		if (NKLBNNOOPIM != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(CBIBBPEKKAF);
		}
		if (MIGCHIKPBIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MIGCHIKPBIL);
		}
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (GANAIEKFPNG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(GANAIEKFPNG);
		}
		if (MJJEGGANIML != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(DDNKGPBFJEC);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIDBHLGEDKB);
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
				if (IKECKNMOMCF == null)
				{
					IKECKNMOMCF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IKECKNMOMCF);
				break;
			case 24u:
				ACKPIEGPPAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JDKDEFMKLFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				DDCHGJGFFNH.AddEntriesFrom(NJLELAOLJLP, PABFHJAJCNO);
				break;
			case 50u:
				if (NKLBNNOOPIM == null)
				{
					NKLBNNOOPIM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NKLBNNOOPIM);
				break;
			case 56u:
				MIGCHIKPBIL = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				GANAIEKFPNG = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				if (MJJEGGANIML == null)
				{
					MJJEGGANIML = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MJJEGGANIML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NIDBHLGEDKB FAGMGGJEEDO)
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
		if (!object.Equals(KHMILGGGDLF, FAGMGGJEEDO.KHMILGGGDLF))
		{
			return false;
		}
		if (ACKPIEGPPAK != FAGMGGJEEDO.ACKPIEGPPAK)
		{
			return false;
		}
		if (JDKDEFMKLFG != FAGMGGJEEDO.JDKDEFMKLFG)
		{
			return false;
		}
		if (!NJKLJCOODIF.Equals(FAGMGGJEEDO.NJKLJCOODIF))
		{
			return false;
		}
		if (!object.Equals(CBIBBPEKKAF, FAGMGGJEEDO.CBIBBPEKKAF))
		{
			return false;
		}
		if (MIGCHIKPBIL != FAGMGGJEEDO.MIGCHIKPBIL)
		{
			return false;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (GANAIEKFPNG != FAGMGGJEEDO.GANAIEKFPNG)
		{
			return false;
		}
		if (!object.Equals(DDNKGPBFJEC, FAGMGGJEEDO.DDNKGPBFJEC))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public NIDBHLGEDKB(NIDBHLGEDKB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KHMILGGGDLF = ((FAGMGGJEEDO.IKECKNMOMCF != null) ? FAGMGGJEEDO.KHMILGGGDLF.Clone() : null);
		BIEBDKLDPFJ = FAGMGGJEEDO.BIEBDKLDPFJ;
		CPCLOEKBLBN = FAGMGGJEEDO.CPCLOEKBLBN;
		DDCHGJGFFNH = FAGMGGJEEDO.DDCHGJGFFNH.Clone();
		CBIBBPEKKAF = ((FAGMGGJEEDO.NKLBNNOOPIM != null) ? FAGMGGJEEDO.CBIBBPEKKAF.Clone() : null);
		KLOAJHMENFF = FAGMGGJEEDO.KLOAJHMENFF;
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		CBOHPNKBBHF = FAGMGGJEEDO.CBOHPNKBBHF;
		DDNKGPBFJEC = ((FAGMGGJEEDO.MJJEGGANIML != null) ? FAGMGGJEEDO.DDNKGPBFJEC.Clone() : null);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IKECKNMOMCF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KHMILGGGDLF);
		}
		if (ACKPIEGPPAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACKPIEGPPAK);
		}
		if (JDKDEFMKLFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JDKDEFMKLFG);
		}
		num += DDCHGJGFFNH.CalculateSize(PABFHJAJCNO);
		if (NKLBNNOOPIM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBIBBPEKKAF);
		}
		if (MIGCHIKPBIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIGCHIKPBIL);
		}
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (GANAIEKFPNG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GANAIEKFPNG);
		}
		if (MJJEGGANIML != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DDNKGPBFJEC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NIDBHLGEDKB Clone()
	{
		return new NIDBHLGEDKB(this);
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
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IKECKNMOMCF != null)
		{
			num ^= KHMILGGGDLF.GetHashCode();
		}
		if (ACKPIEGPPAK != 0)
		{
			num ^= ACKPIEGPPAK.GetHashCode();
		}
		if (JDKDEFMKLFG != 0)
		{
			num ^= JDKDEFMKLFG.GetHashCode();
		}
		num ^= NJKLJCOODIF.GetHashCode();
		if (NKLBNNOOPIM != null)
		{
			num ^= CBIBBPEKKAF.GetHashCode();
		}
		if (MIGCHIKPBIL != 0)
		{
			num ^= MIGCHIKPBIL.GetHashCode();
		}
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (GANAIEKFPNG.Length != 0)
		{
			num ^= GANAIEKFPNG.GetHashCode();
		}
		if (MJJEGGANIML != null)
		{
			num ^= DDNKGPBFJEC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NIDBHLGEDKB()
	{
	}
}
