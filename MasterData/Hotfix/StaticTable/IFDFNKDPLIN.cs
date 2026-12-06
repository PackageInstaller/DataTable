using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IFDFNKDPLIN : FNJFJGIKAEC, IMessage<IFDFNKDPLIN>, IMessage, IEquatable<IFDFNKDPLIN>, IDeepCloneable<IFDFNKDPLIN>, OCKHJIPBLAO
{
	private static readonly MessageParser<IFDFNKDPLIN> MMNJJHHIGGP = new MessageParser<IFDFNKDPLIN>(() => new IFDFNKDPLIN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int LPDFCFHIOLA = 3;

	private uint CBDOJBGGODE;

	public const int AKHKEHGPHOI = 4;

	private uint AMLBKGNHFEK;

	public const int FLEIHAOKPMM = 5;

	private static readonly FieldCodec<uint> LAFMFDAEEPA = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> NDOLOFMMEGD = new RepeatedField<uint>();

	public const int PCPKMAFBCJE = 6;

	private static readonly FieldCodec<uint> MPOFBEBEIGP = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> EGHABHFJLKC = new RepeatedField<uint>();

	public const int IIECHDKAOPM = 7;

	private static readonly FieldCodec<uint> HCOHCELINAP = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> FBKCNNBEGAM = new RepeatedField<uint>();

	public const int APBOLEOPGMF = 8;

	private static readonly FieldCodec<uint> KNNIBKPAEMG = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> LOGEPOBCLIK = new RepeatedField<uint>();

	public const int EHEMOEGPELK = 9;

	private static readonly FieldCodec<uint> MDBDNABKPBE = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> COPJECLIHCL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IFDFNKDPLIN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeeklyBStoryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IJJACDKMDBB
	{
		get
		{
			return CBDOJBGGODE;
		}
		set
		{
			CBDOJBGGODE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BGFDAEPILFP
	{
		get
		{
			return AMLBKGNHFEK;
		}
		set
		{
			AMLBKGNHFEK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DAJBNJAJBGA => NDOLOFMMEGD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> BIHAGFFPNMK => EGHABHFJLKC;

	[DebuggerNonUserCode]
	public RepeatedField<uint> HJFEPMPHKHO => FBKCNNBEGAM;

	[DebuggerNonUserCode]
	public RepeatedField<uint> GBHOOLMELCG => LOGEPOBCLIK;

	[DebuggerNonUserCode]
	public RepeatedField<uint> BKMHBCPNIAC => COPJECLIHCL;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint HMHGIMCBKPD => IJJACDKMDBB;

	public uint GKHDCEDMCNH => BGFDAEPILFP;

	public RepeatedField<uint> NLNPFOMKLPJ => DAJBNJAJBGA;

	public RepeatedField<uint> ILNNEEMOCDB => BIHAGFFPNMK;

	public RepeatedField<uint> JMNKMHBFMDF => HJFEPMPHKHO;

	public RepeatedField<uint> CBENDBFGKOF => GBHOOLMELCG;

	public RepeatedField<uint> BNODIDIBCKO => BKMHBCPNIAC;

	[DebuggerNonUserCode]
	public void MergeFrom(IFDFNKDPLIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.IJJACDKMDBB != 0)
			{
				IJJACDKMDBB = FAGMGGJEEDO.IJJACDKMDBB;
			}
			if (FAGMGGJEEDO.BGFDAEPILFP != 0)
			{
				BGFDAEPILFP = FAGMGGJEEDO.BGFDAEPILFP;
			}
			NDOLOFMMEGD.Add(FAGMGGJEEDO.NDOLOFMMEGD);
			EGHABHFJLKC.Add(FAGMGGJEEDO.EGHABHFJLKC);
			FBKCNNBEGAM.Add(FAGMGGJEEDO.FBKCNNBEGAM);
			LOGEPOBCLIK.Add(FAGMGGJEEDO.LOGEPOBCLIK);
			COPJECLIHCL.Add(FAGMGGJEEDO.COPJECLIHCL);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public void Init()
	{
		foreach (uint item in BIHAGFFPNMK)
		{
			LKPKEOCIFAI.IADHNGBIGPJ(item);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (IJJACDKMDBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IJJACDKMDBB);
		}
		if (BGFDAEPILFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BGFDAEPILFP);
		}
		NDOLOFMMEGD.WriteTo(PIDKCNDGKEF, LAFMFDAEEPA);
		EGHABHFJLKC.WriteTo(PIDKCNDGKEF, MPOFBEBEIGP);
		FBKCNNBEGAM.WriteTo(PIDKCNDGKEF, HCOHCELINAP);
		LOGEPOBCLIK.WriteTo(PIDKCNDGKEF, KNNIBKPAEMG);
		COPJECLIHCL.WriteTo(PIDKCNDGKEF, MDBDNABKPBE);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IFDFNKDPLIN);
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IJJACDKMDBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BGFDAEPILFP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				NDOLOFMMEGD.AddEntriesFrom(NJLELAOLJLP, LAFMFDAEEPA);
				break;
			case 48u:
			case 50u:
				EGHABHFJLKC.AddEntriesFrom(NJLELAOLJLP, MPOFBEBEIGP);
				break;
			case 56u:
			case 58u:
				FBKCNNBEGAM.AddEntriesFrom(NJLELAOLJLP, HCOHCELINAP);
				break;
			case 64u:
			case 66u:
				LOGEPOBCLIK.AddEntriesFrom(NJLELAOLJLP, KNNIBKPAEMG);
				break;
			case 72u:
			case 74u:
				COPJECLIHCL.AddEntriesFrom(NJLELAOLJLP, MDBDNABKPBE);
				break;
			}
		}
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
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (IJJACDKMDBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IJJACDKMDBB);
		}
		if (BGFDAEPILFP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BGFDAEPILFP);
		}
		num += NDOLOFMMEGD.CalculateSize(LAFMFDAEEPA);
		num += EGHABHFJLKC.CalculateSize(MPOFBEBEIGP);
		num += FBKCNNBEGAM.CalculateSize(HCOHCELINAP);
		num += LOGEPOBCLIK.CalculateSize(KNNIBKPAEMG);
		return num + COPJECLIHCL.CalculateSize(MDBDNABKPBE);
	}

	[DebuggerNonUserCode]
	public IFDFNKDPLIN(IFDFNKDPLIN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		CBDOJBGGODE = FAGMGGJEEDO.CBDOJBGGODE;
		AMLBKGNHFEK = FAGMGGJEEDO.AMLBKGNHFEK;
		NDOLOFMMEGD = FAGMGGJEEDO.NDOLOFMMEGD.Clone();
		EGHABHFJLKC = FAGMGGJEEDO.EGHABHFJLKC.Clone();
		FBKCNNBEGAM = FAGMGGJEEDO.FBKCNNBEGAM.Clone();
		LOGEPOBCLIK = FAGMGGJEEDO.LOGEPOBCLIK.Clone();
		COPJECLIHCL = FAGMGGJEEDO.COPJECLIHCL.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(IFDFNKDPLIN FAGMGGJEEDO)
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
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (IJJACDKMDBB != FAGMGGJEEDO.IJJACDKMDBB)
		{
			return false;
		}
		if (BGFDAEPILFP != FAGMGGJEEDO.BGFDAEPILFP)
		{
			return false;
		}
		if (!NDOLOFMMEGD.Equals(FAGMGGJEEDO.NDOLOFMMEGD))
		{
			return false;
		}
		if (!EGHABHFJLKC.Equals(FAGMGGJEEDO.EGHABHFJLKC))
		{
			return false;
		}
		if (!FBKCNNBEGAM.Equals(FAGMGGJEEDO.FBKCNNBEGAM))
		{
			return false;
		}
		if (!LOGEPOBCLIK.Equals(FAGMGGJEEDO.LOGEPOBCLIK))
		{
			return false;
		}
		if (!COPJECLIHCL.Equals(FAGMGGJEEDO.COPJECLIHCL))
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
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (IJJACDKMDBB != 0)
		{
			num ^= IJJACDKMDBB.GetHashCode();
		}
		if (BGFDAEPILFP != 0)
		{
			num ^= BGFDAEPILFP.GetHashCode();
		}
		num ^= NDOLOFMMEGD.GetHashCode();
		num ^= EGHABHFJLKC.GetHashCode();
		num ^= FBKCNNBEGAM.GetHashCode();
		num ^= LOGEPOBCLIK.GetHashCode();
		return num ^ COPJECLIHCL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public IFDFNKDPLIN Clone()
	{
		return new IFDFNKDPLIN(this);
	}

	[DebuggerNonUserCode]
	public IFDFNKDPLIN()
	{
	}
}
