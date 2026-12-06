using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EKFEIILACBC : FNJFJGIKAEC, IMessage<EKFEIILACBC>, IMessage, IEquatable<EKFEIILACBC>, IDeepCloneable<EKFEIILACBC>
{
	private static readonly MessageParser<EKFEIILACBC> MMNJJHHIGGP = new MessageParser<EKFEIILACBC>(() => new EKFEIILACBC());

	public const int HFKIDKMCJMG = 1;

	private uint LIMACCIAOCK;

	public const int LJLEIFHOOJE = 2;

	private uint ICAEBIGDDCP;

	public const int KNPLGCJIAMO = 3;

	private uint FNBDIEJNGMI;

	public const int GCDPNIAGFDI = 4;

	private string OFPHJABODPE = "";

	public const int EKIKEFIKCAJ = 5;

	private static readonly FieldCodec<double> HHNCGFKLBBF = FieldCodec.ForDouble(42u);

	private readonly RepeatedField<double> GAFCECJMPLB = new RepeatedField<double>();

	public const int BGKOLIOFAJK = 6;

	private static readonly FieldCodec<double> MFKDFKPNECJ = FieldCodec.ForDouble(50u);

	private readonly RepeatedField<double> LFNJFGIMFHM = new RepeatedField<double>();

	public const int DOBONPOHPKE = 7;

	private long OLGEKMIJDJJ;

	public const int LJBIJJGOFLL = 8;

	private long OMAJABJDNOB;

	[DebuggerNonUserCode]
	public static MessageParser<EKFEIILACBC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyInterLimitedReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OOHGMMINDGJ
	{
		get
		{
			return LIMACCIAOCK;
		}
		set
		{
			LIMACCIAOCK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MBFMPGDLIKN
	{
		get
		{
			return ICAEBIGDDCP;
		}
		set
		{
			ICAEBIGDDCP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[DebuggerNonUserCode]
	public string BCOCAKLHABK
	{
		get
		{
			return OFPHJABODPE;
		}
		set
		{
			OFPHJABODPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> NHOIFJNFBBJ => GAFCECJMPLB;

	[DebuggerNonUserCode]
	public RepeatedField<double> MBBACMGANGM => LFNJFGIMFHM;

	[DebuggerNonUserCode]
	public long OLFFCCHBKAN
	{
		get
		{
			return OLGEKMIJDJJ;
		}
		set
		{
			OLGEKMIJDJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public long OLHCEDOOEKK
	{
		get
		{
			return OMAJABJDNOB;
		}
		set
		{
			OMAJABJDNOB = value;
		}
	}

	public uint LKAOHFHADIF => OOHGMMINDGJ;

	public uint JDPLBAMGNAN => MBFMPGDLIKN;

	public uint DFIEAENAOEP => IDCDOBMGOKG;

	public string DHFDLIIJLKP => BCOCAKLHABK;

	public RepeatedField<double> CIFGCLAPDHI => NHOIFJNFBBJ;

	public RepeatedField<double> LLKOLAIIBDB => MBBACMGANGM;

	public long ACFFDNHHDGH => OLFFCCHBKAN;

	public long GINCOJIAGKC => OLHCEDOOEKK;

	[DebuggerNonUserCode]
	public EKFEIILACBC()
	{
	}

	public override long GetID()
	{
		return OOHGMMINDGJ;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKFEIILACBC);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OOHGMMINDGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOHGMMINDGJ);
		}
		if (MBFMPGDLIKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBFMPGDLIKN);
		}
		if (IDCDOBMGOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCOCAKLHABK);
		}
		num += GAFCECJMPLB.CalculateSize(HHNCGFKLBBF);
		num += LFNJFGIMFHM.CalculateSize(MFKDFKPNECJ);
		if (OLFFCCHBKAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		if (OLHCEDOOEKK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLHCEDOOEKK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OOHGMMINDGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OOHGMMINDGJ);
		}
		if (MBFMPGDLIKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MBFMPGDLIKN);
		}
		if (IDCDOBMGOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BCOCAKLHABK);
		}
		GAFCECJMPLB.WriteTo(PIDKCNDGKEF, HHNCGFKLBBF);
		LFNJFGIMFHM.WriteTo(PIDKCNDGKEF, MFKDFKPNECJ);
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (OLHCEDOOEKK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt64(OLHCEDOOEKK);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EKFEIILACBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OOHGMMINDGJ != 0)
			{
				OOHGMMINDGJ = FAGMGGJEEDO.OOHGMMINDGJ;
			}
			if (FAGMGGJEEDO.MBFMPGDLIKN != 0)
			{
				MBFMPGDLIKN = FAGMGGJEEDO.MBFMPGDLIKN;
			}
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			if (FAGMGGJEEDO.BCOCAKLHABK.Length != 0)
			{
				BCOCAKLHABK = FAGMGGJEEDO.BCOCAKLHABK;
			}
			GAFCECJMPLB.Add(FAGMGGJEEDO.GAFCECJMPLB);
			LFNJFGIMFHM.Add(FAGMGGJEEDO.LFNJFGIMFHM);
			if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
			{
				OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
			}
			if (FAGMGGJEEDO.OLHCEDOOEKK != 0L)
			{
				OLHCEDOOEKK = FAGMGGJEEDO.OLHCEDOOEKK;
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
				OOHGMMINDGJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MBFMPGDLIKN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				BCOCAKLHABK = NJLELAOLJLP.ReadString();
				break;
			case 41u:
			case 42u:
				GAFCECJMPLB.AddEntriesFrom(NJLELAOLJLP, HHNCGFKLBBF);
				break;
			case 49u:
			case 50u:
				LFNJFGIMFHM.AddEntriesFrom(NJLELAOLJLP, MFKDFKPNECJ);
				break;
			case 56u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 64u:
				OLHCEDOOEKK = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EKFEIILACBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OOHGMMINDGJ != FAGMGGJEEDO.OOHGMMINDGJ)
		{
			return false;
		}
		if (MBFMPGDLIKN != FAGMGGJEEDO.MBFMPGDLIKN)
		{
			return false;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (BCOCAKLHABK != FAGMGGJEEDO.BCOCAKLHABK)
		{
			return false;
		}
		if (!GAFCECJMPLB.Equals(FAGMGGJEEDO.GAFCECJMPLB))
		{
			return false;
		}
		if (!LFNJFGIMFHM.Equals(FAGMGGJEEDO.LFNJFGIMFHM))
		{
			return false;
		}
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (OLHCEDOOEKK != FAGMGGJEEDO.OLHCEDOOEKK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EKFEIILACBC(EKFEIILACBC FAGMGGJEEDO)
		: this()
	{
		LIMACCIAOCK = FAGMGGJEEDO.LIMACCIAOCK;
		ICAEBIGDDCP = FAGMGGJEEDO.ICAEBIGDDCP;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		OFPHJABODPE = FAGMGGJEEDO.OFPHJABODPE;
		GAFCECJMPLB = FAGMGGJEEDO.GAFCECJMPLB.Clone();
		LFNJFGIMFHM = FAGMGGJEEDO.LFNJFGIMFHM.Clone();
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		OMAJABJDNOB = FAGMGGJEEDO.OMAJABJDNOB;
	}

	[DebuggerNonUserCode]
	public EKFEIILACBC Clone()
	{
		return new EKFEIILACBC(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OOHGMMINDGJ != 0)
		{
			num ^= OOHGMMINDGJ.GetHashCode();
		}
		if (MBFMPGDLIKN != 0)
		{
			num ^= MBFMPGDLIKN.GetHashCode();
		}
		if (IDCDOBMGOKG != 0)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num ^= BCOCAKLHABK.GetHashCode();
		}
		num ^= GAFCECJMPLB.GetHashCode();
		num ^= LFNJFGIMFHM.GetHashCode();
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (OLHCEDOOEKK != 0L)
		{
			num ^= OLHCEDOOEKK.GetHashCode();
		}
		return num;
	}
}
