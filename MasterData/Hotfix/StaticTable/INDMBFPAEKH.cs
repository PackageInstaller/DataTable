using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class INDMBFPAEKH : FNJFJGIKAEC, IMessage<INDMBFPAEKH>, IMessage, IEquatable<INDMBFPAEKH>, IDeepCloneable<INDMBFPAEKH>
{
	private static readonly MessageParser<INDMBFPAEKH> MMNJJHHIGGP = new MessageParser<INDMBFPAEKH>(() => new INDMBFPAEKH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EKIKEFIKCAJ = 2;

	private static readonly FieldCodec<double> HHNCGFKLBBF = FieldCodec.ForDouble(18u);

	private readonly RepeatedField<double> GAFCECJMPLB = new RepeatedField<double>();

	public const int BGKOLIOFAJK = 3;

	private static readonly FieldCodec<double> MFKDFKPNECJ = FieldCodec.ForDouble(26u);

	private readonly RepeatedField<double> LFNJFGIMFHM = new RepeatedField<double>();

	public const int KNPLGCJIAMO = 4;

	private uint FNBDIEJNGMI;

	public const int GCDPNIAGFDI = 5;

	private string OFPHJABODPE = "";

	public const int KIKFNFNMGKB = 6;

	private string JMFOEKLGFCI = "";

	public const int CHMJIJFGEOE = 7;

	private static readonly FieldCodec<double> NMAAMBGNBJH = FieldCodec.ForDouble(58u);

	private readonly RepeatedField<double> EKOOEFPAMGO = new RepeatedField<double>();

	public const int EPKDGACMBCO = 8;

	private static readonly FieldCodec<double> MGLJPDMBOHJ = FieldCodec.ForDouble(66u);

	private readonly RepeatedField<double> GPJCFCOCBBJ = new RepeatedField<double>();

	[DebuggerNonUserCode]
	public static MessageParser<INDMBFPAEKH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyLocationReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<double> NHOIFJNFBBJ => GAFCECJMPLB;

	[DebuggerNonUserCode]
	public RepeatedField<double> MBBACMGANGM => LFNJFGIMFHM;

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
	public string DFIBHFFIEDF
	{
		get
		{
			return JMFOEKLGFCI;
		}
		set
		{
			JMFOEKLGFCI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> POPECLGFDMG => EKOOEFPAMGO;

	[DebuggerNonUserCode]
	public RepeatedField<double> KLCOIPPMOGM => GPJCFCOCBBJ;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<double> CIFGCLAPDHI => NHOIFJNFBBJ;

	public RepeatedField<double> LLKOLAIIBDB => MBBACMGANGM;

	public uint DFIEAENAOEP => IDCDOBMGOKG;

	public string DHFDLIIJLKP => BCOCAKLHABK;

	public string HKPFCJPBJHF => DFIBHFFIEDF;

	public RepeatedField<double> AANMCCJCHEP => POPECLGFDMG;

	public RepeatedField<double> CDBNCCMKIHP => KLCOIPPMOGM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as INDMBFPAEKH);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public INDMBFPAEKH Clone()
	{
		return new INDMBFPAEKH(this);
	}

	[DebuggerNonUserCode]
	public INDMBFPAEKH()
	{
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
		num ^= GAFCECJMPLB.GetHashCode();
		num ^= LFNJFGIMFHM.GetHashCode();
		if (IDCDOBMGOKG != 0)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num ^= BCOCAKLHABK.GetHashCode();
		}
		if (DFIBHFFIEDF.Length != 0)
		{
			num ^= DFIBHFFIEDF.GetHashCode();
		}
		num ^= EKOOEFPAMGO.GetHashCode();
		return num ^ GPJCFCOCBBJ.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(INDMBFPAEKH FAGMGGJEEDO)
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
		if (!GAFCECJMPLB.Equals(FAGMGGJEEDO.GAFCECJMPLB))
		{
			return false;
		}
		if (!LFNJFGIMFHM.Equals(FAGMGGJEEDO.LFNJFGIMFHM))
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
		if (DFIBHFFIEDF != FAGMGGJEEDO.DFIBHFFIEDF)
		{
			return false;
		}
		if (!EKOOEFPAMGO.Equals(FAGMGGJEEDO.EKOOEFPAMGO))
		{
			return false;
		}
		if (!GPJCFCOCBBJ.Equals(FAGMGGJEEDO.GPJCFCOCBBJ))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public INDMBFPAEKH(INDMBFPAEKH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GAFCECJMPLB = FAGMGGJEEDO.GAFCECJMPLB.Clone();
		LFNJFGIMFHM = FAGMGGJEEDO.LFNJFGIMFHM.Clone();
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		OFPHJABODPE = FAGMGGJEEDO.OFPHJABODPE;
		JMFOEKLGFCI = FAGMGGJEEDO.JMFOEKLGFCI;
		EKOOEFPAMGO = FAGMGGJEEDO.EKOOEFPAMGO.Clone();
		GPJCFCOCBBJ = FAGMGGJEEDO.GPJCFCOCBBJ.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += GAFCECJMPLB.CalculateSize(HHNCGFKLBBF);
		num += LFNJFGIMFHM.CalculateSize(MFKDFKPNECJ);
		if (IDCDOBMGOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCOCAKLHABK);
		}
		if (DFIBHFFIEDF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DFIBHFFIEDF);
		}
		num += EKOOEFPAMGO.CalculateSize(NMAAMBGNBJH);
		return num + GPJCFCOCBBJ.CalculateSize(MGLJPDMBOHJ);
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
			case 17u:
			case 18u:
				GAFCECJMPLB.AddEntriesFrom(NJLELAOLJLP, HHNCGFKLBBF);
				break;
			case 25u:
			case 26u:
				LFNJFGIMFHM.AddEntriesFrom(NJLELAOLJLP, MFKDFKPNECJ);
				break;
			case 32u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				BCOCAKLHABK = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				DFIBHFFIEDF = NJLELAOLJLP.ReadString();
				break;
			case 57u:
			case 58u:
				EKOOEFPAMGO.AddEntriesFrom(NJLELAOLJLP, NMAAMBGNBJH);
				break;
			case 65u:
			case 66u:
				GPJCFCOCBBJ.AddEntriesFrom(NJLELAOLJLP, MGLJPDMBOHJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(INDMBFPAEKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			GAFCECJMPLB.Add(FAGMGGJEEDO.GAFCECJMPLB);
			LFNJFGIMFHM.Add(FAGMGGJEEDO.LFNJFGIMFHM);
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			if (FAGMGGJEEDO.BCOCAKLHABK.Length != 0)
			{
				BCOCAKLHABK = FAGMGGJEEDO.BCOCAKLHABK;
			}
			if (FAGMGGJEEDO.DFIBHFFIEDF.Length != 0)
			{
				DFIBHFFIEDF = FAGMGGJEEDO.DFIBHFFIEDF;
			}
			EKOOEFPAMGO.Add(FAGMGGJEEDO.EKOOEFPAMGO);
			GPJCFCOCBBJ.Add(FAGMGGJEEDO.GPJCFCOCBBJ);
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
		GAFCECJMPLB.WriteTo(PIDKCNDGKEF, HHNCGFKLBBF);
		LFNJFGIMFHM.WriteTo(PIDKCNDGKEF, MFKDFKPNECJ);
		if (IDCDOBMGOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BCOCAKLHABK);
		}
		if (DFIBHFFIEDF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(DFIBHFFIEDF);
		}
		EKOOEFPAMGO.WriteTo(PIDKCNDGKEF, NMAAMBGNBJH);
		GPJCFCOCBBJ.WriteTo(PIDKCNDGKEF, MGLJPDMBOHJ);
	}
}
