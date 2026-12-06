using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IMDCFPIGEAC : FNJFJGIKAEC, IMessage<IMDCFPIGEAC>, IMessage, IEquatable<IMDCFPIGEAC>, IDeepCloneable<IMDCFPIGEAC>
{
	private static readonly MessageParser<IMDCFPIGEAC> MMNJJHHIGGP = new MessageParser<IMDCFPIGEAC>(() => new IMDCFPIGEAC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NEFNFDJALIN = 2;

	private string KJPNKEBDNPE = "";

	public const int LNAIPGOBHOE = 3;

	private static readonly FieldCodec<double> MEHLKCDKAJI = FieldCodec.ForDouble(26u);

	private readonly RepeatedField<double> GMEMGHPKDOP = new RepeatedField<double>();

	public const int FKAJKKHNHOD = 4;

	private double HCKBOPDMKMG;

	public const int GNALOHCIALO = 5;

	private uint PMBGFEFFNDC;

	public const int ABAMBNDOBHL = 6;

	private uint BOEDKKIILOH;

	public const int HMPGDECNNFB = 7;

	private static readonly FieldCodec<uint> FKDOLEGDHLL = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> HNODBMDGCHG = new RepeatedField<uint>();

	public const int DNLDMDPFIBA = 8;

	private static readonly FieldCodec<double> HIEMABFABPP = FieldCodec.ForDouble(66u);

	private readonly RepeatedField<double> FLJHLPELGIH = new RepeatedField<double>();

	public const int OJBDNNEJMDM = 9;

	private static readonly FieldCodec<double> LPHNNCIGJCD = FieldCodec.ForDouble(74u);

	private readonly RepeatedField<double> AMNKBNKNKHK = new RepeatedField<double>();

	[DebuggerNonUserCode]
	public static MessageParser<IMDCFPIGEAC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneMinimapV2Reflection.Descriptor.MessageTypes.get_Item(0);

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
	public string IENFAKKIPEM
	{
		get
		{
			return KJPNKEBDNPE;
		}
		set
		{
			KJPNKEBDNPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> CNLILAKOMCF => GMEMGHPKDOP;

	[DebuggerNonUserCode]
	public double KIHDCPCCFOI
	{
		get
		{
			return HCKBOPDMKMG;
		}
		set
		{
			HCKBOPDMKMG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HAAJCKEPIAD
	{
		get
		{
			return PMBGFEFFNDC;
		}
		set
		{
			PMBGFEFFNDC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BOBDKEFOGLB
	{
		get
		{
			return BOEDKKIILOH;
		}
		set
		{
			BOEDKKIILOH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CMGDENHKPKH => HNODBMDGCHG;

	[DebuggerNonUserCode]
	public RepeatedField<double> FIAKIGJCLNO => FLJHLPELGIH;

	[DebuggerNonUserCode]
	public RepeatedField<double> FNKAMCKIJAK => AMNKBNKNKHK;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string GMMOMGEMNBG => IENFAKKIPEM;

	public RepeatedField<double> JFOMHBJGELL => CNLILAKOMCF;

	public double PCEJOHANMFK => KIHDCPCCFOI;

	public uint JJHGBODIBLI => HAAJCKEPIAD;

	public uint IIGEIGCBLLE => BOBDKEFOGLB;

	public RepeatedField<uint> LMGDAIEOGDO => CMGDENHKPKH;

	public RepeatedField<double> LGLMNCCPMIG => FIAKIGJCLNO;

	public RepeatedField<double> JMJNLJAMHBJ => FNKAMCKIJAK;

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
				IENFAKKIPEM = NJLELAOLJLP.ReadString();
				break;
			case 25u:
			case 26u:
				GMEMGHPKDOP.AddEntriesFrom(NJLELAOLJLP, MEHLKCDKAJI);
				break;
			case 33u:
				KIHDCPCCFOI = NJLELAOLJLP.ReadDouble();
				break;
			case 40u:
				HAAJCKEPIAD = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BOBDKEFOGLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				HNODBMDGCHG.AddEntriesFrom(NJLELAOLJLP, FKDOLEGDHLL);
				break;
			case 65u:
			case 66u:
				FLJHLPELGIH.AddEntriesFrom(NJLELAOLJLP, HIEMABFABPP);
				break;
			case 73u:
			case 74u:
				AMNKBNKNKHK.AddEntriesFrom(NJLELAOLJLP, LPHNNCIGJCD);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IMDCFPIGEAC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IENFAKKIPEM.Length != 0)
			{
				IENFAKKIPEM = FAGMGGJEEDO.IENFAKKIPEM;
			}
			GMEMGHPKDOP.Add(FAGMGGJEEDO.GMEMGHPKDOP);
			if (FAGMGGJEEDO.KIHDCPCCFOI != 0.0)
			{
				KIHDCPCCFOI = FAGMGGJEEDO.KIHDCPCCFOI;
			}
			if (FAGMGGJEEDO.HAAJCKEPIAD != 0)
			{
				HAAJCKEPIAD = FAGMGGJEEDO.HAAJCKEPIAD;
			}
			if (FAGMGGJEEDO.BOBDKEFOGLB != 0)
			{
				BOBDKEFOGLB = FAGMGGJEEDO.BOBDKEFOGLB;
			}
			HNODBMDGCHG.Add(FAGMGGJEEDO.HNODBMDGCHG);
			FLJHLPELGIH.Add(FAGMGGJEEDO.FLJHLPELGIH);
			AMNKBNKNKHK.Add(FAGMGGJEEDO.AMNKBNKNKHK);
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
		if (IENFAKKIPEM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IENFAKKIPEM);
		}
		num += GMEMGHPKDOP.CalculateSize(MEHLKCDKAJI);
		if (KIHDCPCCFOI != 0.0)
		{
			num += 9;
		}
		if (HAAJCKEPIAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HAAJCKEPIAD);
		}
		if (BOBDKEFOGLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOBDKEFOGLB);
		}
		num += HNODBMDGCHG.CalculateSize(FKDOLEGDHLL);
		num += FLJHLPELGIH.CalculateSize(HIEMABFABPP);
		return num + AMNKBNKNKHK.CalculateSize(LPHNNCIGJCD);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IMDCFPIGEAC Clone()
	{
		return new IMDCFPIGEAC(this);
	}

	[DebuggerNonUserCode]
	public IMDCFPIGEAC()
	{
	}

	[DebuggerNonUserCode]
	public IMDCFPIGEAC(IMDCFPIGEAC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KJPNKEBDNPE = FAGMGGJEEDO.KJPNKEBDNPE;
		GMEMGHPKDOP = FAGMGGJEEDO.GMEMGHPKDOP.Clone();
		HCKBOPDMKMG = FAGMGGJEEDO.HCKBOPDMKMG;
		PMBGFEFFNDC = FAGMGGJEEDO.PMBGFEFFNDC;
		BOEDKKIILOH = FAGMGGJEEDO.BOEDKKIILOH;
		HNODBMDGCHG = FAGMGGJEEDO.HNODBMDGCHG.Clone();
		FLJHLPELGIH = FAGMGGJEEDO.FLJHLPELGIH.Clone();
		AMNKBNKNKHK = FAGMGGJEEDO.AMNKBNKNKHK.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IENFAKKIPEM.Length != 0)
		{
			num ^= IENFAKKIPEM.GetHashCode();
		}
		num ^= GMEMGHPKDOP.GetHashCode();
		if (KIHDCPCCFOI != 0.0)
		{
			num ^= KIHDCPCCFOI.GetHashCode();
		}
		if (HAAJCKEPIAD != 0)
		{
			num ^= HAAJCKEPIAD.GetHashCode();
		}
		if (BOBDKEFOGLB != 0)
		{
			num ^= BOBDKEFOGLB.GetHashCode();
		}
		num ^= HNODBMDGCHG.GetHashCode();
		num ^= FLJHLPELGIH.GetHashCode();
		return num ^ AMNKBNKNKHK.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IMDCFPIGEAC);
	}

	[DebuggerNonUserCode]
	public bool Equals(IMDCFPIGEAC FAGMGGJEEDO)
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
		if (IENFAKKIPEM != FAGMGGJEEDO.IENFAKKIPEM)
		{
			return false;
		}
		if (!GMEMGHPKDOP.Equals(FAGMGGJEEDO.GMEMGHPKDOP))
		{
			return false;
		}
		if (KIHDCPCCFOI != FAGMGGJEEDO.KIHDCPCCFOI)
		{
			return false;
		}
		if (HAAJCKEPIAD != FAGMGGJEEDO.HAAJCKEPIAD)
		{
			return false;
		}
		if (BOBDKEFOGLB != FAGMGGJEEDO.BOBDKEFOGLB)
		{
			return false;
		}
		if (!HNODBMDGCHG.Equals(FAGMGGJEEDO.HNODBMDGCHG))
		{
			return false;
		}
		if (!FLJHLPELGIH.Equals(FAGMGGJEEDO.FLJHLPELGIH))
		{
			return false;
		}
		if (!AMNKBNKNKHK.Equals(FAGMGGJEEDO.AMNKBNKNKHK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IENFAKKIPEM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(IENFAKKIPEM);
		}
		GMEMGHPKDOP.WriteTo(PIDKCNDGKEF, MEHLKCDKAJI);
		if (KIHDCPCCFOI != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(KIHDCPCCFOI);
		}
		if (HAAJCKEPIAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HAAJCKEPIAD);
		}
		if (BOBDKEFOGLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BOBDKEFOGLB);
		}
		HNODBMDGCHG.WriteTo(PIDKCNDGKEF, FKDOLEGDHLL);
		FLJHLPELGIH.WriteTo(PIDKCNDGKEF, HIEMABFABPP);
		AMNKBNKNKHK.WriteTo(PIDKCNDGKEF, LPHNNCIGJCD);
	}
}
