using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DJEJPMEINFJ : FNJFJGIKAEC, IMessage<DJEJPMEINFJ>, IMessage, IEquatable<DJEJPMEINFJ>, IDeepCloneable<DJEJPMEINFJ>
{
	private static readonly MessageParser<DJEJPMEINFJ> MMNJJHHIGGP = new MessageParser<DJEJPMEINFJ>(() => new DJEJPMEINFJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LNKMEFAJMGG = 2;

	private uint CFECHJBPPKP;

	public const int HMDGJFBLPDG = 3;

	private uint IPNAPIEHLCE;

	public const int HKKKCBGPEBO = 4;

	private uint FEJJBALAEIF;

	public const int HGDPAEDOMCG = 5;

	private int NPLJLMHKGDE;

	public const int MMCAFNFFEAN = 6;

	private static readonly FieldCodec<uint> IPDBICJGJFO = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> KIGGLGPHOLI = new RepeatedField<uint>();

	public const int HDDDFBCMGOF = 7;

	private static readonly MapField<int, uint>.Codec PEGEEOLBIIM = new MapField<int, uint>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<int, uint> JCFDJCHGMHK = new MapField<int, uint>();

	public const int JONKMAAPILM = 8;

	private LNDKIBFEJHL ICCDDENJGBM;

	public const int GFCJGMEDFDL = 9;

	private static readonly FieldCodec<uint> MPKNOAJGDED = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> FHPMHHPPCIE = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DJEJPMEINFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MessageInformationReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IHHDDDEGOLG
	{
		get
		{
			return CFECHJBPPKP;
		}
		set
		{
			CFECHJBPPKP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BKLOHHIFKKK
	{
		get
		{
			return IPNAPIEHLCE;
		}
		set
		{
			IPNAPIEHLCE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GMMDDKGEFAI
	{
		get
		{
			return FEJJBALAEIF;
		}
		set
		{
			FEJJBALAEIF = value;
		}
	}

	[DebuggerNonUserCode]
	public int OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DJIHCGBIPBG => KIGGLGPHOLI;

	[DebuggerNonUserCode]
	public MapField<int, uint> HFHIMKMNJLH => JCFDJCHGMHK;

	[DebuggerNonUserCode]
	public LNDKIBFEJHL EALBJNHIAOH
	{
		get
		{
			return ICCDDENJGBM;
		}
		set
		{
			ICCDDENJGBM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OGBILKGJHHM => FHPMHHPPCIE;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IGEOHDDMPBF => IHHDDDEGOLG;

	public uint GFIFCAJFFGM => BKLOHHIFKKK;

	public uint OFEAMDIDEMG => GMMDDKGEFAI;

	public int HKBKMKOIBMD => OIHOGHDOJED;

	public RepeatedField<uint> MNMCLGFBBGL => DJIHCGBIPBG;

	public MapField<int, uint> GIILNKHIBBA => HFHIMKMNJLH;

	public LNDKIBFEJHL JMFJHJOAPEI => EALBJNHIAOH;

	public RepeatedField<uint> PGFKLPEPMMC => OGBILKGJHHM;

	[DebuggerNonUserCode]
	public DJEJPMEINFJ(DJEJPMEINFJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CFECHJBPPKP = FAGMGGJEEDO.CFECHJBPPKP;
		IPNAPIEHLCE = FAGMGGJEEDO.IPNAPIEHLCE;
		FEJJBALAEIF = FAGMGGJEEDO.FEJJBALAEIF;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		KIGGLGPHOLI = FAGMGGJEEDO.KIGGLGPHOLI.Clone();
		JCFDJCHGMHK = FAGMGGJEEDO.JCFDJCHGMHK.Clone();
		ICCDDENJGBM = FAGMGGJEEDO.ICCDDENJGBM;
		FHPMHHPPCIE = FAGMGGJEEDO.FHPMHHPPCIE.Clone();
	}

	[DebuggerNonUserCode]
	public DJEJPMEINFJ Clone()
	{
		return new DJEJPMEINFJ(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IHHDDDEGOLG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHHDDDEGOLG);
		}
		if (BKLOHHIFKKK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BKLOHHIFKKK);
		}
		if (GMMDDKGEFAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMMDDKGEFAI);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OIHOGHDOJED);
		}
		num += KIGGLGPHOLI.CalculateSize(IPDBICJGJFO);
		num += JCFDJCHGMHK.CalculateSize(PEGEEOLBIIM);
		if (EALBJNHIAOH != LNDKIBFEJHL.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EALBJNHIAOH);
		}
		return num + FHPMHHPPCIE.CalculateSize(MPKNOAJGDED);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DJEJPMEINFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IHHDDDEGOLG != 0)
			{
				IHHDDDEGOLG = FAGMGGJEEDO.IHHDDDEGOLG;
			}
			if (FAGMGGJEEDO.BKLOHHIFKKK != 0)
			{
				BKLOHHIFKKK = FAGMGGJEEDO.BKLOHHIFKKK;
			}
			if (FAGMGGJEEDO.GMMDDKGEFAI != 0)
			{
				GMMDDKGEFAI = FAGMGGJEEDO.GMMDDKGEFAI;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
			KIGGLGPHOLI.Add(FAGMGGJEEDO.KIGGLGPHOLI);
			JCFDJCHGMHK.Add(FAGMGGJEEDO.JCFDJCHGMHK);
			if (FAGMGGJEEDO.EALBJNHIAOH != LNDKIBFEJHL.None)
			{
				EALBJNHIAOH = FAGMGGJEEDO.EALBJNHIAOH;
			}
			FHPMHHPPCIE.Add(FAGMGGJEEDO.FHPMHHPPCIE);
		}
	}

	[DebuggerNonUserCode]
	public DJEJPMEINFJ()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IHHDDDEGOLG != 0)
		{
			num ^= IHHDDDEGOLG.GetHashCode();
		}
		if (BKLOHHIFKKK != 0)
		{
			num ^= BKLOHHIFKKK.GetHashCode();
		}
		if (GMMDDKGEFAI != 0)
		{
			num ^= GMMDDKGEFAI.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		num ^= KIGGLGPHOLI.GetHashCode();
		num ^= HFHIMKMNJLH.GetHashCode();
		if (EALBJNHIAOH != LNDKIBFEJHL.None)
		{
			num ^= EALBJNHIAOH.GetHashCode();
		}
		return num ^ FHPMHHPPCIE.GetHashCode();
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
				IHHDDDEGOLG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BKLOHHIFKKK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GMMDDKGEFAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OIHOGHDOJED = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
			case 50u:
				KIGGLGPHOLI.AddEntriesFrom(NJLELAOLJLP, IPDBICJGJFO);
				break;
			case 58u:
				JCFDJCHGMHK.AddEntriesFrom(NJLELAOLJLP, PEGEEOLBIIM);
				break;
			case 64u:
				ICCDDENJGBM = (LNDKIBFEJHL)NJLELAOLJLP.ReadEnum();
				break;
			case 72u:
			case 74u:
				FHPMHHPPCIE.AddEntriesFrom(NJLELAOLJLP, MPKNOAJGDED);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DJEJPMEINFJ FAGMGGJEEDO)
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
		if (IHHDDDEGOLG != FAGMGGJEEDO.IHHDDDEGOLG)
		{
			return false;
		}
		if (BKLOHHIFKKK != FAGMGGJEEDO.BKLOHHIFKKK)
		{
			return false;
		}
		if (GMMDDKGEFAI != FAGMGGJEEDO.GMMDDKGEFAI)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (!KIGGLGPHOLI.Equals(FAGMGGJEEDO.KIGGLGPHOLI))
		{
			return false;
		}
		if (!HFHIMKMNJLH.Equals(FAGMGGJEEDO.HFHIMKMNJLH))
		{
			return false;
		}
		if (EALBJNHIAOH != FAGMGGJEEDO.EALBJNHIAOH)
		{
			return false;
		}
		if (!FHPMHHPPCIE.Equals(FAGMGGJEEDO.FHPMHHPPCIE))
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
		if (IHHDDDEGOLG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IHHDDDEGOLG);
		}
		if (BKLOHHIFKKK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BKLOHHIFKKK);
		}
		if (GMMDDKGEFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GMMDDKGEFAI);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(OIHOGHDOJED);
		}
		KIGGLGPHOLI.WriteTo(PIDKCNDGKEF, IPDBICJGJFO);
		JCFDJCHGMHK.WriteTo(PIDKCNDGKEF, PEGEEOLBIIM);
		if (EALBJNHIAOH != LNDKIBFEJHL.None)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteEnum((int)EALBJNHIAOH);
		}
		FHPMHHPPCIE.WriteTo(PIDKCNDGKEF, MPKNOAJGDED);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DJEJPMEINFJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
