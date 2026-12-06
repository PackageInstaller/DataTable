using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BDFCAFEJNNF : FNJFJGIKAEC, IMessage<BDFCAFEJNNF>, IMessage, IEquatable<BDFCAFEJNNF>, IDeepCloneable<BDFCAFEJNNF>
{
	private static readonly MessageParser<BDFCAFEJNNF> MMNJJHHIGGP = new MessageParser<BDFCAFEJNNF>(() => new BDFCAFEJNNF());

	public const int OEHOIPAKFDO = 1;

	private uint HHMHEAEIJNC;

	public const int CNMAEMDDJLM = 2;

	private JPKBLHJDOAI MGPLHLFHOFA;

	public const int KLJFLGFCDBG = 3;

	private string JANLGAEAKPP = "";

	public const int CINMGMOFIPM = 4;

	private string FCJGFADBFNG = "";

	public const int PNFCLNOFEFE = 5;

	private uint LCIIEOMKFBK;

	public const int KOKDELKPCPH = 6;

	private static readonly FieldCodec<uint> OMGCDONEGJC = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> FMGABIGFDCE = new RepeatedField<uint>();

	public const int JJIINJBMMIG = 7;

	private static readonly FieldCodec<double> PNKJCFEDNKF = FieldCodec.ForDouble(58u);

	private readonly RepeatedField<double> KABADDEFOEH = new RepeatedField<double>();

	public const int FFADALLOPFH = 8;

	private static readonly FieldCodec<double> FDHMKMJCNNG = FieldCodec.ForDouble(66u);

	private readonly RepeatedField<double> BFKIJFPFLLB = new RepeatedField<double>();

	public const int HBJHICNKPAP = 9;

	private uint AGEOPKODAAG;

	[DebuggerNonUserCode]
	public static MessageParser<BDFCAFEJNNF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyComboReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KNBIGFFGJJF
	{
		get
		{
			return HHMHEAEIJNC;
		}
		set
		{
			HHMHEAEIJNC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HKAPEMHMCAO
	{
		get
		{
			return MGPLHLFHOFA;
		}
		set
		{
			MGPLHLFHOFA = value;
		}
	}

	[DebuggerNonUserCode]
	public string CCFPEOMPCCJ
	{
		get
		{
			return JANLGAEAKPP;
		}
		set
		{
			JANLGAEAKPP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LCEBOMFHBDC
	{
		get
		{
			return FCJGFADBFNG;
		}
		set
		{
			FCJGFADBFNG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EIOGAFCGGAF
	{
		get
		{
			return LCIIEOMKFBK;
		}
		set
		{
			LCIIEOMKFBK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HGDCIDANMCL => FMGABIGFDCE;

	[DebuggerNonUserCode]
	public RepeatedField<double> NFKDCJBKGPI => KABADDEFOEH;

	[DebuggerNonUserCode]
	public RepeatedField<double> FKDFJLILEJC => BFKIJFPFLLB;

	[DebuggerNonUserCode]
	public uint DLJBHKHHFLG
	{
		get
		{
			return AGEOPKODAAG;
		}
		set
		{
			AGEOPKODAAG = value;
		}
	}

	public uint MEENMNCCEFJ => KNBIGFFGJJF;

	public JPKBLHJDOAI CCHMABBEFBC => HKAPEMHMCAO;

	public string DEAEOLBINHK => CCFPEOMPCCJ;

	public string FHBHDMJNKAF => LCEBOMFHBDC;

	public uint PKIOIDKPECP => EIOGAFCGGAF;

	public RepeatedField<uint> ONFNKGIOIAH => HGDCIDANMCL;

	public RepeatedField<double> NBGEMHEBIJO => NFKDCJBKGPI;

	public RepeatedField<double> AFIFDOPFHNK => FKDFJLILEJC;

	public uint DPFBBPLKOGF => DLJBHKHHFLG;

	[DebuggerNonUserCode]
	public bool Equals(BDFCAFEJNNF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KNBIGFFGJJF != FAGMGGJEEDO.KNBIGFFGJJF)
		{
			return false;
		}
		if (!object.Equals(HKAPEMHMCAO, FAGMGGJEEDO.HKAPEMHMCAO))
		{
			return false;
		}
		if (CCFPEOMPCCJ != FAGMGGJEEDO.CCFPEOMPCCJ)
		{
			return false;
		}
		if (LCEBOMFHBDC != FAGMGGJEEDO.LCEBOMFHBDC)
		{
			return false;
		}
		if (EIOGAFCGGAF != FAGMGGJEEDO.EIOGAFCGGAF)
		{
			return false;
		}
		if (!FMGABIGFDCE.Equals(FAGMGGJEEDO.FMGABIGFDCE))
		{
			return false;
		}
		if (!KABADDEFOEH.Equals(FAGMGGJEEDO.KABADDEFOEH))
		{
			return false;
		}
		if (!BFKIJFPFLLB.Equals(FAGMGGJEEDO.BFKIJFPFLLB))
		{
			return false;
		}
		if (DLJBHKHHFLG != FAGMGGJEEDO.DLJBHKHHFLG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KNBIGFFGJJF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNBIGFFGJJF);
		}
		if (MGPLHLFHOFA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HKAPEMHMCAO);
		}
		if (CCFPEOMPCCJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CCFPEOMPCCJ);
		}
		if (LCEBOMFHBDC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LCEBOMFHBDC);
		}
		if (EIOGAFCGGAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIOGAFCGGAF);
		}
		num += FMGABIGFDCE.CalculateSize(OMGCDONEGJC);
		num += KABADDEFOEH.CalculateSize(PNKJCFEDNKF);
		num += BFKIJFPFLLB.CalculateSize(FDHMKMJCNNG);
		if (DLJBHKHHFLG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLJBHKHHFLG);
		}
		return num;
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
				KNBIGFFGJJF = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (MGPLHLFHOFA == null)
				{
					MGPLHLFHOFA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MGPLHLFHOFA);
				break;
			case 26u:
				CCFPEOMPCCJ = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				LCEBOMFHBDC = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				EIOGAFCGGAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				FMGABIGFDCE.AddEntriesFrom(NJLELAOLJLP, OMGCDONEGJC);
				break;
			case 57u:
			case 58u:
				KABADDEFOEH.AddEntriesFrom(NJLELAOLJLP, PNKJCFEDNKF);
				break;
			case 65u:
			case 66u:
				BFKIJFPFLLB.AddEntriesFrom(NJLELAOLJLP, FDHMKMJCNNG);
				break;
			case 72u:
				DLJBHKHHFLG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KNBIGFFGJJF != 0)
		{
			num ^= KNBIGFFGJJF.GetHashCode();
		}
		if (MGPLHLFHOFA != null)
		{
			num ^= HKAPEMHMCAO.GetHashCode();
		}
		if (CCFPEOMPCCJ.Length != 0)
		{
			num ^= CCFPEOMPCCJ.GetHashCode();
		}
		if (LCEBOMFHBDC.Length != 0)
		{
			num ^= LCEBOMFHBDC.GetHashCode();
		}
		if (EIOGAFCGGAF != 0)
		{
			num ^= EIOGAFCGGAF.GetHashCode();
		}
		num ^= FMGABIGFDCE.GetHashCode();
		num ^= KABADDEFOEH.GetHashCode();
		num ^= BFKIJFPFLLB.GetHashCode();
		if (DLJBHKHHFLG != 0)
		{
			num ^= DLJBHKHHFLG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BDFCAFEJNNF()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return KNBIGFFGJJF;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BDFCAFEJNNF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KNBIGFFGJJF != 0)
		{
			KNBIGFFGJJF = FAGMGGJEEDO.KNBIGFFGJJF;
		}
		if (FAGMGGJEEDO.MGPLHLFHOFA != null)
		{
			if (MGPLHLFHOFA == null)
			{
				MGPLHLFHOFA = new JPKBLHJDOAI();
			}
			HKAPEMHMCAO.MergeFrom(FAGMGGJEEDO.HKAPEMHMCAO);
		}
		if (FAGMGGJEEDO.CCFPEOMPCCJ.Length != 0)
		{
			CCFPEOMPCCJ = FAGMGGJEEDO.CCFPEOMPCCJ;
		}
		if (FAGMGGJEEDO.LCEBOMFHBDC.Length != 0)
		{
			LCEBOMFHBDC = FAGMGGJEEDO.LCEBOMFHBDC;
		}
		if (FAGMGGJEEDO.EIOGAFCGGAF != 0)
		{
			EIOGAFCGGAF = FAGMGGJEEDO.EIOGAFCGGAF;
		}
		FMGABIGFDCE.Add(FAGMGGJEEDO.FMGABIGFDCE);
		KABADDEFOEH.Add(FAGMGGJEEDO.KABADDEFOEH);
		BFKIJFPFLLB.Add(FAGMGGJEEDO.BFKIJFPFLLB);
		if (FAGMGGJEEDO.DLJBHKHHFLG != 0)
		{
			DLJBHKHHFLG = FAGMGGJEEDO.DLJBHKHHFLG;
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KNBIGFFGJJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KNBIGFFGJJF);
		}
		if (MGPLHLFHOFA != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(HKAPEMHMCAO);
		}
		if (CCFPEOMPCCJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(CCFPEOMPCCJ);
		}
		if (LCEBOMFHBDC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(LCEBOMFHBDC);
		}
		if (EIOGAFCGGAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(EIOGAFCGGAF);
		}
		FMGABIGFDCE.WriteTo(PIDKCNDGKEF, OMGCDONEGJC);
		KABADDEFOEH.WriteTo(PIDKCNDGKEF, PNKJCFEDNKF);
		BFKIJFPFLLB.WriteTo(PIDKCNDGKEF, FDHMKMJCNNG);
		if (DLJBHKHHFLG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(DLJBHKHHFLG);
		}
	}

	[DebuggerNonUserCode]
	public BDFCAFEJNNF Clone()
	{
		return new BDFCAFEJNNF(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BDFCAFEJNNF);
	}

	[DebuggerNonUserCode]
	public BDFCAFEJNNF(BDFCAFEJNNF FAGMGGJEEDO)
		: this()
	{
		HHMHEAEIJNC = FAGMGGJEEDO.HHMHEAEIJNC;
		HKAPEMHMCAO = ((FAGMGGJEEDO.MGPLHLFHOFA != null) ? FAGMGGJEEDO.HKAPEMHMCAO.Clone() : null);
		JANLGAEAKPP = FAGMGGJEEDO.JANLGAEAKPP;
		FCJGFADBFNG = FAGMGGJEEDO.FCJGFADBFNG;
		LCIIEOMKFBK = FAGMGGJEEDO.LCIIEOMKFBK;
		FMGABIGFDCE = FAGMGGJEEDO.FMGABIGFDCE.Clone();
		KABADDEFOEH = FAGMGGJEEDO.KABADDEFOEH.Clone();
		BFKIJFPFLLB = FAGMGGJEEDO.BFKIJFPFLLB.Clone();
		AGEOPKODAAG = FAGMGGJEEDO.AGEOPKODAAG;
	}
}
