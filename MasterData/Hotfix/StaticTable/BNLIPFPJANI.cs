using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BNLIPFPJANI : FNJFJGIKAEC, IMessage<BNLIPFPJANI>, IMessage, IEquatable<BNLIPFPJANI>, IDeepCloneable<BNLIPFPJANI>
{
	private static readonly MessageParser<BNLIPFPJANI> MMNJJHHIGGP = new MessageParser<BNLIPFPJANI>(() => new BNLIPFPJANI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BMDGIODGOHJ = 2;

	private static readonly FieldCodec<uint> PLIMPMLPMPG = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> PEJLFKCJLFB = new RepeatedField<uint>();

	public const int BCCCNNDHBPN = 3;

	private static readonly FieldCodec<uint> ECJMJEGEDKJ = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> GKHJLJCGEJG = new RepeatedField<uint>();

	public const int JDGNAHCIKDH = 4;

	private static readonly FieldCodec<uint> BONILOAAOPC = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> GPMFGEBBMIE = new RepeatedField<uint>();

	public const int AHICDACKGHJ = 5;

	private static readonly FieldCodec<uint> HINKIFOFLLB = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> OFEFOGGIKNI = new RepeatedField<uint>();

	public const int LMGFBKPENFB = 6;

	private static readonly FieldCodec<uint> KKHGENEHIHA = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> JJFAPLAPDJE = new RepeatedField<uint>();

	public const int IMEPNKFDPEB = 7;

	private uint PNPGJDAGKAL;

	public const int AMEEPINGPMP = 8;

	private uint CMJBDBBKAKJ;

	public const int MDPDHKCKCIM = 9;

	private bool AMAJFBPJCKB;

	[DebuggerNonUserCode]
	public static MessageParser<BNLIPFPJANI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzEthnicModeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> KFNKEALLJIK => PEJLFKCJLFB;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ICMPFBFOLNH => GKHJLJCGEJG;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ODFNLHLADIC => GPMFGEBBMIE;

	[DebuggerNonUserCode]
	public RepeatedField<uint> MJIKNOAJBJG => OFEFOGGIKNI;

	[DebuggerNonUserCode]
	public RepeatedField<uint> NCHOHCGGHAG => JJFAPLAPDJE;

	[DebuggerNonUserCode]
	public uint IPEHIPLOLAM
	{
		get
		{
			return PNPGJDAGKAL;
		}
		set
		{
			PNPGJDAGKAL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DIBHPHMBHMM
	{
		get
		{
			return CMJBDBBKAKJ;
		}
		set
		{
			CMJBDBBKAKJ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool NAPCNIAFKFH
	{
		get
		{
			return AMAJFBPJCKB;
		}
		set
		{
			AMAJFBPJCKB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> KMPLDKJIFEB => KFNKEALLJIK;

	public RepeatedField<uint> CANAPEBJCLG => ICMPFBFOLNH;

	public RepeatedField<uint> DLDOEMBLAMD => ODFNLHLADIC;

	public RepeatedField<uint> ECGHCMKBNAP => MJIKNOAJBJG;

	public RepeatedField<uint> HJLHHKPGCFD => NCHOHCGGHAG;

	public uint HGFDJICAFFG => IPEHIPLOLAM;

	public uint HIIFCEKBCJM => DIBHPHMBHMM;

	public bool PLGEBEDBPCK => NAPCNIAFKFH;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BNLIPFPJANI);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += PEJLFKCJLFB.CalculateSize(PLIMPMLPMPG);
		num += GKHJLJCGEJG.CalculateSize(ECJMJEGEDKJ);
		num += GPMFGEBBMIE.CalculateSize(BONILOAAOPC);
		num += OFEFOGGIKNI.CalculateSize(HINKIFOFLLB);
		num += JJFAPLAPDJE.CalculateSize(KKHGENEHIHA);
		if (IPEHIPLOLAM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPEHIPLOLAM);
		}
		if (DIBHPHMBHMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DIBHPHMBHMM);
		}
		if (NAPCNIAFKFH)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BNLIPFPJANI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			PEJLFKCJLFB.Add(FAGMGGJEEDO.PEJLFKCJLFB);
			GKHJLJCGEJG.Add(FAGMGGJEEDO.GKHJLJCGEJG);
			GPMFGEBBMIE.Add(FAGMGGJEEDO.GPMFGEBBMIE);
			OFEFOGGIKNI.Add(FAGMGGJEEDO.OFEFOGGIKNI);
			JJFAPLAPDJE.Add(FAGMGGJEEDO.JJFAPLAPDJE);
			if (FAGMGGJEEDO.IPEHIPLOLAM != 0)
			{
				IPEHIPLOLAM = FAGMGGJEEDO.IPEHIPLOLAM;
			}
			if (FAGMGGJEEDO.DIBHPHMBHMM != 0)
			{
				DIBHPHMBHMM = FAGMGGJEEDO.DIBHPHMBHMM;
			}
			if (FAGMGGJEEDO.NAPCNIAFKFH)
			{
				NAPCNIAFKFH = FAGMGGJEEDO.NAPCNIAFKFH;
			}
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				PEJLFKCJLFB.AddEntriesFrom(NJLELAOLJLP, PLIMPMLPMPG);
				break;
			case 24u:
			case 26u:
				GKHJLJCGEJG.AddEntriesFrom(NJLELAOLJLP, ECJMJEGEDKJ);
				break;
			case 32u:
			case 34u:
				GPMFGEBBMIE.AddEntriesFrom(NJLELAOLJLP, BONILOAAOPC);
				break;
			case 40u:
			case 42u:
				OFEFOGGIKNI.AddEntriesFrom(NJLELAOLJLP, HINKIFOFLLB);
				break;
			case 48u:
			case 50u:
				JJFAPLAPDJE.AddEntriesFrom(NJLELAOLJLP, KKHGENEHIHA);
				break;
			case 56u:
				IPEHIPLOLAM = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				DIBHPHMBHMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				NAPCNIAFKFH = NJLELAOLJLP.ReadBool();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		PEJLFKCJLFB.WriteTo(PIDKCNDGKEF, PLIMPMLPMPG);
		GKHJLJCGEJG.WriteTo(PIDKCNDGKEF, ECJMJEGEDKJ);
		GPMFGEBBMIE.WriteTo(PIDKCNDGKEF, BONILOAAOPC);
		OFEFOGGIKNI.WriteTo(PIDKCNDGKEF, HINKIFOFLLB);
		JJFAPLAPDJE.WriteTo(PIDKCNDGKEF, KKHGENEHIHA);
		if (IPEHIPLOLAM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IPEHIPLOLAM);
		}
		if (DIBHPHMBHMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(DIBHPHMBHMM);
		}
		if (NAPCNIAFKFH)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(NAPCNIAFKFH);
		}
	}

	[DebuggerNonUserCode]
	public BNLIPFPJANI()
	{
	}

	[DebuggerNonUserCode]
	public BNLIPFPJANI Clone()
	{
		return new BNLIPFPJANI(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= PEJLFKCJLFB.GetHashCode();
		num ^= GKHJLJCGEJG.GetHashCode();
		num ^= GPMFGEBBMIE.GetHashCode();
		num ^= OFEFOGGIKNI.GetHashCode();
		num ^= JJFAPLAPDJE.GetHashCode();
		if (IPEHIPLOLAM != 0)
		{
			num ^= IPEHIPLOLAM.GetHashCode();
		}
		if (DIBHPHMBHMM != 0)
		{
			num ^= DIBHPHMBHMM.GetHashCode();
		}
		if (NAPCNIAFKFH)
		{
			num ^= NAPCNIAFKFH.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public BNLIPFPJANI(BNLIPFPJANI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PEJLFKCJLFB = FAGMGGJEEDO.PEJLFKCJLFB.Clone();
		GKHJLJCGEJG = FAGMGGJEEDO.GKHJLJCGEJG.Clone();
		GPMFGEBBMIE = FAGMGGJEEDO.GPMFGEBBMIE.Clone();
		OFEFOGGIKNI = FAGMGGJEEDO.OFEFOGGIKNI.Clone();
		JJFAPLAPDJE = FAGMGGJEEDO.JJFAPLAPDJE.Clone();
		PNPGJDAGKAL = FAGMGGJEEDO.PNPGJDAGKAL;
		CMJBDBBKAKJ = FAGMGGJEEDO.CMJBDBBKAKJ;
		AMAJFBPJCKB = FAGMGGJEEDO.AMAJFBPJCKB;
	}

	[DebuggerNonUserCode]
	public bool Equals(BNLIPFPJANI FAGMGGJEEDO)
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
		if (!PEJLFKCJLFB.Equals(FAGMGGJEEDO.PEJLFKCJLFB))
		{
			return false;
		}
		if (!GKHJLJCGEJG.Equals(FAGMGGJEEDO.GKHJLJCGEJG))
		{
			return false;
		}
		if (!GPMFGEBBMIE.Equals(FAGMGGJEEDO.GPMFGEBBMIE))
		{
			return false;
		}
		if (!OFEFOGGIKNI.Equals(FAGMGGJEEDO.OFEFOGGIKNI))
		{
			return false;
		}
		if (!JJFAPLAPDJE.Equals(FAGMGGJEEDO.JJFAPLAPDJE))
		{
			return false;
		}
		if (IPEHIPLOLAM != FAGMGGJEEDO.IPEHIPLOLAM)
		{
			return false;
		}
		if (DIBHPHMBHMM != FAGMGGJEEDO.DIBHPHMBHMM)
		{
			return false;
		}
		if (NAPCNIAFKFH != FAGMGGJEEDO.NAPCNIAFKFH)
		{
			return false;
		}
		return true;
	}
}
