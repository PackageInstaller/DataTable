using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HIKNLPBGJDK : FNJFJGIKAEC, IMessage<HIKNLPBGJDK>, IMessage, IEquatable<HIKNLPBGJDK>, IDeepCloneable<HIKNLPBGJDK>
{
	private static readonly MessageParser<HIKNLPBGJDK> MMNJJHHIGGP = new MessageParser<HIKNLPBGJDK>(() => new HIKNLPBGJDK());

	public const int FDKHLMIMDFN = 1;

	private uint KNMOEHPGIFE;

	public const int PACIADLBCBM = 2;

	private string OKDKDACJGBO = "";

	public const int LECEJLHBCHD = 3;

	private uint OCNACFMCCIF;

	public const int GHJELFPJBPP = 4;

	private uint BOMFDFJOLKD;

	public const int BFDNDOHJLNG = 5;

	private uint IGFJJFHFDBP;

	public const int FBMELGGHDHA = 6;

	private static readonly FieldCodec<int> KGEPBICKNDB = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> FLFOEKPLICD = new RepeatedField<int>();

	public const int ILNCMDJFADJ = 7;

	private static readonly FieldCodec<uint> GPBENHNOPJE = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> KAMJIMGOKFD = new RepeatedField<uint>();

	public const int EOIEKLEGIMD = 8;

	private uint AJMPHGHEDKH;

	public const int PHANKOBDPID = 9;

	private string KLBIBMJONMI = "";

	public const int GHFPFPBBBJE = 10;

	private string KMIGBFKPGFP = "";

	[DebuggerNonUserCode]
	public static MessageParser<HIKNLPBGJDK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEnemyGroupConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public string LPLINKBBECM
	{
		get
		{
			return OKDKDACJGBO;
		}
		set
		{
			OKDKDACJGBO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CFOHFBMFMGN
	{
		get
		{
			return OCNACFMCCIF;
		}
		set
		{
			OCNACFMCCIF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GLGDAOBNAEJ
	{
		get
		{
			return BOMFDFJOLKD;
		}
		set
		{
			BOMFDFJOLKD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MNHMFCNMADL
	{
		get
		{
			return IGFJJFHFDBP;
		}
		set
		{
			IGFJJFHFDBP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> PLOJGEPEHHL => FLFOEKPLICD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> EPBFIPDOFAG => KAMJIMGOKFD;

	[DebuggerNonUserCode]
	public uint LEFOOGHOKBL
	{
		get
		{
			return AJMPHGHEDKH;
		}
		set
		{
			AJMPHGHEDKH = value;
		}
	}

	[DebuggerNonUserCode]
	public string PNJFNFMIEAA
	{
		get
		{
			return KLBIBMJONMI;
		}
		set
		{
			KLBIBMJONMI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IACDBJHPKJD
	{
		get
		{
			return KMIGBFKPGFP;
		}
		set
		{
			KMIGBFKPGFP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public string OAAMGAEOHMI => LPLINKBBECM;

	public uint FEJEPKJNFLG => CFOHFBMFMGN;

	public uint HPBOEDEIHDJ => GLGDAOBNAEJ;

	public uint NCHLILELFHM => MNHMFCNMADL;

	public RepeatedField<int> CCFNJIAIHMB => PLOJGEPEHHL;

	public RepeatedField<uint> DFFNFLAOLHP => EPBFIPDOFAG;

	public uint ODJDGAGAHHD => LEFOOGHOKBL;

	public string EJJAABKPMMN => PNJFNFMIEAA;

	public string BLABFIHAJIK => IACDBJHPKJD;

	[DebuggerNonUserCode]
	public void MergeFrom(HIKNLPBGJDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.LPLINKBBECM.Length != 0)
			{
				LPLINKBBECM = FAGMGGJEEDO.LPLINKBBECM;
			}
			if (FAGMGGJEEDO.CFOHFBMFMGN != 0)
			{
				CFOHFBMFMGN = FAGMGGJEEDO.CFOHFBMFMGN;
			}
			if (FAGMGGJEEDO.GLGDAOBNAEJ != 0)
			{
				GLGDAOBNAEJ = FAGMGGJEEDO.GLGDAOBNAEJ;
			}
			if (FAGMGGJEEDO.MNHMFCNMADL != 0)
			{
				MNHMFCNMADL = FAGMGGJEEDO.MNHMFCNMADL;
			}
			FLFOEKPLICD.Add(FAGMGGJEEDO.FLFOEKPLICD);
			KAMJIMGOKFD.Add(FAGMGGJEEDO.KAMJIMGOKFD);
			if (FAGMGGJEEDO.LEFOOGHOKBL != 0)
			{
				LEFOOGHOKBL = FAGMGGJEEDO.LEFOOGHOKBL;
			}
			if (FAGMGGJEEDO.PNJFNFMIEAA.Length != 0)
			{
				PNJFNFMIEAA = FAGMGGJEEDO.PNJFNFMIEAA;
			}
			if (FAGMGGJEEDO.IACDBJHPKJD.Length != 0)
			{
				IACDBJHPKJD = FAGMGGJEEDO.IACDBJHPKJD;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HIKNLPBGJDK);
	}

	[DebuggerNonUserCode]
	public HIKNLPBGJDK()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (LPLINKBBECM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(LPLINKBBECM);
		}
		if (CFOHFBMFMGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CFOHFBMFMGN);
		}
		if (GLGDAOBNAEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GLGDAOBNAEJ);
		}
		if (MNHMFCNMADL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MNHMFCNMADL);
		}
		FLFOEKPLICD.WriteTo(PIDKCNDGKEF, KGEPBICKNDB);
		KAMJIMGOKFD.WriteTo(PIDKCNDGKEF, GPBENHNOPJE);
		if (LEFOOGHOKBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(LEFOOGHOKBL);
		}
		if (PNJFNFMIEAA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(PNJFNFMIEAA);
		}
		if (IACDBJHPKJD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(IACDBJHPKJD);
		}
	}

	[DebuggerNonUserCode]
	public HIKNLPBGJDK(HIKNLPBGJDK FAGMGGJEEDO)
		: this()
	{
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		OKDKDACJGBO = FAGMGGJEEDO.OKDKDACJGBO;
		OCNACFMCCIF = FAGMGGJEEDO.OCNACFMCCIF;
		BOMFDFJOLKD = FAGMGGJEEDO.BOMFDFJOLKD;
		IGFJJFHFDBP = FAGMGGJEEDO.IGFJJFHFDBP;
		FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD.Clone();
		KAMJIMGOKFD = FAGMGGJEEDO.KAMJIMGOKFD.Clone();
		AJMPHGHEDKH = FAGMGGJEEDO.AJMPHGHEDKH;
		KLBIBMJONMI = FAGMGGJEEDO.KLBIBMJONMI;
		KMIGBFKPGFP = FAGMGGJEEDO.KMIGBFKPGFP;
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				LPLINKBBECM = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				CFOHFBMFMGN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GLGDAOBNAEJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MNHMFCNMADL = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				FLFOEKPLICD.AddEntriesFrom(NJLELAOLJLP, KGEPBICKNDB);
				break;
			case 56u:
			case 58u:
				KAMJIMGOKFD.AddEntriesFrom(NJLELAOLJLP, GPBENHNOPJE);
				break;
			case 64u:
				LEFOOGHOKBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				PNJFNFMIEAA = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				IACDBJHPKJD = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HIKNLPBGJDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (LPLINKBBECM != FAGMGGJEEDO.LPLINKBBECM)
		{
			return false;
		}
		if (CFOHFBMFMGN != FAGMGGJEEDO.CFOHFBMFMGN)
		{
			return false;
		}
		if (GLGDAOBNAEJ != FAGMGGJEEDO.GLGDAOBNAEJ)
		{
			return false;
		}
		if (MNHMFCNMADL != FAGMGGJEEDO.MNHMFCNMADL)
		{
			return false;
		}
		if (!FLFOEKPLICD.Equals(FAGMGGJEEDO.FLFOEKPLICD))
		{
			return false;
		}
		if (!KAMJIMGOKFD.Equals(FAGMGGJEEDO.KAMJIMGOKFD))
		{
			return false;
		}
		if (LEFOOGHOKBL != FAGMGGJEEDO.LEFOOGHOKBL)
		{
			return false;
		}
		if (PNJFNFMIEAA != FAGMGGJEEDO.PNJFNFMIEAA)
		{
			return false;
		}
		if (IACDBJHPKJD != FAGMGGJEEDO.IACDBJHPKJD)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return NIGNAOPNOIE;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (LPLINKBBECM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LPLINKBBECM);
		}
		if (CFOHFBMFMGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CFOHFBMFMGN);
		}
		if (GLGDAOBNAEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GLGDAOBNAEJ);
		}
		if (MNHMFCNMADL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MNHMFCNMADL);
		}
		num += FLFOEKPLICD.CalculateSize(KGEPBICKNDB);
		num += KAMJIMGOKFD.CalculateSize(GPBENHNOPJE);
		if (LEFOOGHOKBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LEFOOGHOKBL);
		}
		if (PNJFNFMIEAA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PNJFNFMIEAA);
		}
		if (IACDBJHPKJD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IACDBJHPKJD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (LPLINKBBECM.Length != 0)
		{
			num ^= LPLINKBBECM.GetHashCode();
		}
		if (CFOHFBMFMGN != 0)
		{
			num ^= CFOHFBMFMGN.GetHashCode();
		}
		if (GLGDAOBNAEJ != 0)
		{
			num ^= GLGDAOBNAEJ.GetHashCode();
		}
		if (MNHMFCNMADL != 0)
		{
			num ^= MNHMFCNMADL.GetHashCode();
		}
		num ^= FLFOEKPLICD.GetHashCode();
		num ^= KAMJIMGOKFD.GetHashCode();
		if (LEFOOGHOKBL != 0)
		{
			num ^= LEFOOGHOKBL.GetHashCode();
		}
		if (PNJFNFMIEAA.Length != 0)
		{
			num ^= PNJFNFMIEAA.GetHashCode();
		}
		if (IACDBJHPKJD.Length != 0)
		{
			num ^= IACDBJHPKJD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HIKNLPBGJDK Clone()
	{
		return new HIKNLPBGJDK(this);
	}
}
