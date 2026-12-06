using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DHJCOAFLONE : FNJFJGIKAEC, IMessage<DHJCOAFLONE>, IMessage, IEquatable<DHJCOAFLONE>, IDeepCloneable<DHJCOAFLONE>
{
	private static readonly MessageParser<DHJCOAFLONE> MMNJJHHIGGP = new MessageParser<DHJCOAFLONE>(() => new DHJCOAFLONE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int DLGLBLBPFNP = 3;

	private int HLOHLCDGMDN;

	public const int BADHNPBLCED = 4;

	private uint LJCIAGCAIDH;

	public const int HCDHFIPNIAM = 5;

	private bool GDFKIPEIHNH;

	public const int GJJCKNMFEFA = 6;

	private static readonly FieldCodec<uint> CNIICBBNNKM = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> OHLPMINHKBA = new RepeatedField<uint>();

	public const int JHNFLJGMLJN = 7;

	private static readonly FieldCodec<uint> COFJKPPEBCD = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> OCCELBOOKHD = new RepeatedField<uint>();

	public const int IIMCGKFPPBE = 8;

	private static readonly FieldCodec<uint> AKGFDJOHLFK = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> AOIADCKECLD = new RepeatedField<uint>();

	public const int HGDPAEDOMCG = 9;

	private static readonly FieldCodec<uint> OMOENGCFOMH = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> NPLJLMHKGDE = new RepeatedField<uint>();

	public const int JAHLBLODFLG = 10;

	private uint ECFANGCNBOH;

	[DebuggerNonUserCode]
	public static MessageParser<DHJCOAFLONE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovWeatherDurationReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KCLNHFELMPA
	{
		get
		{
			return LJCIAGCAIDH;
		}
		set
		{
			LJCIAGCAIDH = value;
		}
	}

	[DebuggerNonUserCode]
	public bool DPLHANJFICF
	{
		get
		{
			return GDFKIPEIHNH;
		}
		set
		{
			GDFKIPEIHNH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> LNJABOBLHFN => OHLPMINHKBA;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FHGFCABIMMN => OCCELBOOKHD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> GELHDHBHPED => AOIADCKECLD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> OIHOGHDOJED => NPLJLMHKGDE;

	[DebuggerNonUserCode]
	public uint BFJKJLELHHF
	{
		get
		{
			return ECFANGCNBOH;
		}
		set
		{
			ECFANGCNBOH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public int CNIAKPFKFJF => MMDABBJGEAC;

	public uint OBMOLPPDAGM => KCLNHFELMPA;

	public bool PAJMDGAJNCH => DPLHANJFICF;

	public RepeatedField<uint> OPGFANJEGIF => LNJABOBLHFN;

	public RepeatedField<uint> MKLGCENPBKL => FHGFCABIMMN;

	public RepeatedField<uint> HJJGFLPGGFG => GELHDHBHPED;

	public RepeatedField<uint> HKBKMKOIBMD => OIHOGHDOJED;

	public uint DIFIILMDPME => BFJKJLELHHF;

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
				MMDABBJGEAC = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				KCLNHFELMPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DPLHANJFICF = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
			case 50u:
				OHLPMINHKBA.AddEntriesFrom(NJLELAOLJLP, CNIICBBNNKM);
				break;
			case 56u:
			case 58u:
				OCCELBOOKHD.AddEntriesFrom(NJLELAOLJLP, COFJKPPEBCD);
				break;
			case 64u:
			case 66u:
				AOIADCKECLD.AddEntriesFrom(NJLELAOLJLP, AKGFDJOHLFK);
				break;
			case 72u:
			case 74u:
				NPLJLMHKGDE.AddEntriesFrom(NJLELAOLJLP, OMOENGCFOMH);
				break;
			case 80u:
				BFJKJLELHHF = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(MMDABBJGEAC);
		}
		if (KCLNHFELMPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KCLNHFELMPA);
		}
		if (DPLHANJFICF)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(DPLHANJFICF);
		}
		OHLPMINHKBA.WriteTo(PIDKCNDGKEF, CNIICBBNNKM);
		OCCELBOOKHD.WriteTo(PIDKCNDGKEF, COFJKPPEBCD);
		AOIADCKECLD.WriteTo(PIDKCNDGKEF, AKGFDJOHLFK);
		NPLJLMHKGDE.WriteTo(PIDKCNDGKEF, OMOENGCFOMH);
		if (BFJKJLELHHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(BFJKJLELHHF);
		}
	}

	[DebuggerNonUserCode]
	public DHJCOAFLONE(DHJCOAFLONE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		LJCIAGCAIDH = FAGMGGJEEDO.LJCIAGCAIDH;
		GDFKIPEIHNH = FAGMGGJEEDO.GDFKIPEIHNH;
		OHLPMINHKBA = FAGMGGJEEDO.OHLPMINHKBA.Clone();
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD.Clone();
		AOIADCKECLD = FAGMGGJEEDO.AOIADCKECLD.Clone();
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE.Clone();
		ECFANGCNBOH = FAGMGGJEEDO.ECFANGCNBOH;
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
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		if (KCLNHFELMPA != 0)
		{
			num ^= KCLNHFELMPA.GetHashCode();
		}
		if (DPLHANJFICF)
		{
			num ^= DPLHANJFICF.GetHashCode();
		}
		num ^= OHLPMINHKBA.GetHashCode();
		num ^= OCCELBOOKHD.GetHashCode();
		num ^= AOIADCKECLD.GetHashCode();
		num ^= NPLJLMHKGDE.GetHashCode();
		if (BFJKJLELHHF != 0)
		{
			num ^= BFJKJLELHHF.GetHashCode();
		}
		return num;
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
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MMDABBJGEAC);
		}
		if (KCLNHFELMPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KCLNHFELMPA);
		}
		if (DPLHANJFICF)
		{
			num += 2;
		}
		num += OHLPMINHKBA.CalculateSize(CNIICBBNNKM);
		num += OCCELBOOKHD.CalculateSize(COFJKPPEBCD);
		num += AOIADCKECLD.CalculateSize(AKGFDJOHLFK);
		num += NPLJLMHKGDE.CalculateSize(OMOENGCFOMH);
		if (BFJKJLELHHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BFJKJLELHHF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(DHJCOAFLONE FAGMGGJEEDO)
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
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		if (KCLNHFELMPA != FAGMGGJEEDO.KCLNHFELMPA)
		{
			return false;
		}
		if (DPLHANJFICF != FAGMGGJEEDO.DPLHANJFICF)
		{
			return false;
		}
		if (!OHLPMINHKBA.Equals(FAGMGGJEEDO.OHLPMINHKBA))
		{
			return false;
		}
		if (!OCCELBOOKHD.Equals(FAGMGGJEEDO.OCCELBOOKHD))
		{
			return false;
		}
		if (!AOIADCKECLD.Equals(FAGMGGJEEDO.AOIADCKECLD))
		{
			return false;
		}
		if (!NPLJLMHKGDE.Equals(FAGMGGJEEDO.NPLJLMHKGDE))
		{
			return false;
		}
		if (BFJKJLELHHF != FAGMGGJEEDO.BFJKJLELHHF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DHJCOAFLONE FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.MMDABBJGEAC != 0)
			{
				MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
			}
			if (FAGMGGJEEDO.KCLNHFELMPA != 0)
			{
				KCLNHFELMPA = FAGMGGJEEDO.KCLNHFELMPA;
			}
			if (FAGMGGJEEDO.DPLHANJFICF)
			{
				DPLHANJFICF = FAGMGGJEEDO.DPLHANJFICF;
			}
			OHLPMINHKBA.Add(FAGMGGJEEDO.OHLPMINHKBA);
			OCCELBOOKHD.Add(FAGMGGJEEDO.OCCELBOOKHD);
			AOIADCKECLD.Add(FAGMGGJEEDO.AOIADCKECLD);
			NPLJLMHKGDE.Add(FAGMGGJEEDO.NPLJLMHKGDE);
			if (FAGMGGJEEDO.BFJKJLELHHF != 0)
			{
				BFJKJLELHHF = FAGMGGJEEDO.BFJKJLELHHF;
			}
		}
	}

	[DebuggerNonUserCode]
	public DHJCOAFLONE()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public DHJCOAFLONE Clone()
	{
		return new DHJCOAFLONE(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHJCOAFLONE);
	}
}
