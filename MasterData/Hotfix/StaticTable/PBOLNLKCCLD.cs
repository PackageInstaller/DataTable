using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PBOLNLKCCLD : FNJFJGIKAEC, IMessage<PBOLNLKCCLD>, IMessage, IEquatable<PBOLNLKCCLD>, IDeepCloneable<PBOLNLKCCLD>
{
	private static readonly MessageParser<PBOLNLKCCLD> MMNJJHHIGGP = new MessageParser<PBOLNLKCCLD>(() => new PBOLNLKCCLD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int HBGOFNHFGNK = 3;

	private string IJLNFFBALJC = "";

	public const int LKOGKOHIKOL = 4;

	private static readonly FieldCodec<uint> LAMGBLKFCIE = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> AAMBJCCDHAK = new RepeatedField<uint>();

	public const int FLNDKIAFNCM = 5;

	private static readonly FieldCodec<uint> KJCMHKMPNII = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> FOLDHIMKKMH = new RepeatedField<uint>();

	public const int JMLCFHBPCGI = 6;

	private uint BGCJMCIBHJF;

	public const int OODAGJDPEPM = 7;

	private JPKBLHJDOAI BGCPHKHAHPO;

	public const int LFKLKMEMHAN = 8;

	private uint DNOBHLNDHNE;

	public const int KIGBHHOHPJL = 9;

	private JPKBLHJDOAI CLEOHHLPJON;

	public const int PPMHFLFOJPN = 10;

	private static readonly FieldCodec<uint> MDFMLJPEGHF = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> DFJIFOBOGMJ = new RepeatedField<uint>();

	public const int JBEMCOCCNKG = 11;

	private string ODPLJGKMIHM = "";

	public const int AMHOCNIAOKP = 12;

	private bool AJELCFCNCGJ;

	[DebuggerNonUserCode]
	public static MessageParser<PBOLNLKCCLD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSeasonReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> AHAJGMLIJFK => AAMBJCCDHAK;

	[DebuggerNonUserCode]
	public RepeatedField<uint> LHMCDMCMIAC => FOLDHIMKKMH;

	[DebuggerNonUserCode]
	public uint ONEHMFIIOHE
	{
		get
		{
			return BGCJMCIBHJF;
		}
		set
		{
			BGCJMCIBHJF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HLGANBEGHLE
	{
		get
		{
			return BGCPHKHAHPO;
		}
		set
		{
			BGCPHKHAHPO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KAEGEOLMMDC
	{
		get
		{
			return DNOBHLNDHNE;
		}
		set
		{
			DNOBHLNDHNE = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DMDPDIDFGEK
	{
		get
		{
			return CLEOHHLPJON;
		}
		set
		{
			CLEOHHLPJON = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KIKIBJMLPFC => DFJIFOBOGMJ;

	[DebuggerNonUserCode]
	public string FLOLCJAFBBA
	{
		get
		{
			return ODPLJGKMIHM;
		}
		set
		{
			ODPLJGKMIHM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool FKBBGPBPFIJ
	{
		get
		{
			return AJELCFCNCGJ;
		}
		set
		{
			AJELCFCNCGJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string HJANMMINPGN => GPCAEFFCAME;

	public RepeatedField<uint> APOCEFEPLFD => AHAJGMLIJFK;

	public RepeatedField<uint> LAAJGLDLHJH => LHMCDMCMIAC;

	public uint GMKJOBAAHAK => ONEHMFIIOHE;

	public JPKBLHJDOAI GGJFMGLCCOA => HLGANBEGHLE;

	public uint DJBLGCAHPKB => KAEGEOLMMDC;

	public JPKBLHJDOAI FGPLHFEALFC => DMDPDIDFGEK;

	public RepeatedField<uint> BBALFDFFNJA => KIKIBJMLPFC;

	public string JHBBBDBMOLI => FLOLCJAFBBA;

	public bool NMJKHDNAIMD => FKBBGPBPFIJ;

	[DebuggerNonUserCode]
	public PBOLNLKCCLD()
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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		num ^= AAMBJCCDHAK.GetHashCode();
		num ^= FOLDHIMKKMH.GetHashCode();
		if (ONEHMFIIOHE != 0)
		{
			num ^= ONEHMFIIOHE.GetHashCode();
		}
		if (BGCPHKHAHPO != null)
		{
			num ^= HLGANBEGHLE.GetHashCode();
		}
		if (KAEGEOLMMDC != 0)
		{
			num ^= KAEGEOLMMDC.GetHashCode();
		}
		if (CLEOHHLPJON != null)
		{
			num ^= DMDPDIDFGEK.GetHashCode();
		}
		num ^= DFJIFOBOGMJ.GetHashCode();
		if (FLOLCJAFBBA.Length != 0)
		{
			num ^= FLOLCJAFBBA.GetHashCode();
		}
		if (FKBBGPBPFIJ)
		{
			num ^= FKBBGPBPFIJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PBOLNLKCCLD);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		AAMBJCCDHAK.WriteTo(PIDKCNDGKEF, LAMGBLKFCIE);
		FOLDHIMKKMH.WriteTo(PIDKCNDGKEF, KJCMHKMPNII);
		if (ONEHMFIIOHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(ONEHMFIIOHE);
		}
		if (BGCPHKHAHPO != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(HLGANBEGHLE);
		}
		if (KAEGEOLMMDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KAEGEOLMMDC);
		}
		if (CLEOHHLPJON != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(DMDPDIDFGEK);
		}
		DFJIFOBOGMJ.WriteTo(PIDKCNDGKEF, MDFMLJPEGHF);
		if (FLOLCJAFBBA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(FLOLCJAFBBA);
		}
		if (FKBBGPBPFIJ)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(FKBBGPBPFIJ);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PBOLNLKCCLD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		AAMBJCCDHAK.Add(FAGMGGJEEDO.AAMBJCCDHAK);
		FOLDHIMKKMH.Add(FAGMGGJEEDO.FOLDHIMKKMH);
		if (FAGMGGJEEDO.ONEHMFIIOHE != 0)
		{
			ONEHMFIIOHE = FAGMGGJEEDO.ONEHMFIIOHE;
		}
		if (FAGMGGJEEDO.BGCPHKHAHPO != null)
		{
			if (BGCPHKHAHPO == null)
			{
				BGCPHKHAHPO = new JPKBLHJDOAI();
			}
			HLGANBEGHLE.MergeFrom(FAGMGGJEEDO.HLGANBEGHLE);
		}
		if (FAGMGGJEEDO.KAEGEOLMMDC != 0)
		{
			KAEGEOLMMDC = FAGMGGJEEDO.KAEGEOLMMDC;
		}
		if (FAGMGGJEEDO.CLEOHHLPJON != null)
		{
			if (CLEOHHLPJON == null)
			{
				CLEOHHLPJON = new JPKBLHJDOAI();
			}
			DMDPDIDFGEK.MergeFrom(FAGMGGJEEDO.DMDPDIDFGEK);
		}
		DFJIFOBOGMJ.Add(FAGMGGJEEDO.DFJIFOBOGMJ);
		if (FAGMGGJEEDO.FLOLCJAFBBA.Length != 0)
		{
			FLOLCJAFBBA = FAGMGGJEEDO.FLOLCJAFBBA;
		}
		if (FAGMGGJEEDO.FKBBGPBPFIJ)
		{
			FKBBGPBPFIJ = FAGMGGJEEDO.FKBBGPBPFIJ;
		}
	}

	[DebuggerNonUserCode]
	public PBOLNLKCCLD(PBOLNLKCCLD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		AAMBJCCDHAK = FAGMGGJEEDO.AAMBJCCDHAK.Clone();
		FOLDHIMKKMH = FAGMGGJEEDO.FOLDHIMKKMH.Clone();
		BGCJMCIBHJF = FAGMGGJEEDO.BGCJMCIBHJF;
		HLGANBEGHLE = ((FAGMGGJEEDO.BGCPHKHAHPO != null) ? FAGMGGJEEDO.HLGANBEGHLE.Clone() : null);
		DNOBHLNDHNE = FAGMGGJEEDO.DNOBHLNDHNE;
		DMDPDIDFGEK = ((FAGMGGJEEDO.CLEOHHLPJON != null) ? FAGMGGJEEDO.DMDPDIDFGEK.Clone() : null);
		DFJIFOBOGMJ = FAGMGGJEEDO.DFJIFOBOGMJ.Clone();
		ODPLJGKMIHM = FAGMGGJEEDO.ODPLJGKMIHM;
		AJELCFCNCGJ = FAGMGGJEEDO.AJELCFCNCGJ;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PBOLNLKCCLD Clone()
	{
		return new PBOLNLKCCLD(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(PBOLNLKCCLD FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!AAMBJCCDHAK.Equals(FAGMGGJEEDO.AAMBJCCDHAK))
		{
			return false;
		}
		if (!FOLDHIMKKMH.Equals(FAGMGGJEEDO.FOLDHIMKKMH))
		{
			return false;
		}
		if (ONEHMFIIOHE != FAGMGGJEEDO.ONEHMFIIOHE)
		{
			return false;
		}
		if (!object.Equals(HLGANBEGHLE, FAGMGGJEEDO.HLGANBEGHLE))
		{
			return false;
		}
		if (KAEGEOLMMDC != FAGMGGJEEDO.KAEGEOLMMDC)
		{
			return false;
		}
		if (!object.Equals(DMDPDIDFGEK, FAGMGGJEEDO.DMDPDIDFGEK))
		{
			return false;
		}
		if (!DFJIFOBOGMJ.Equals(FAGMGGJEEDO.DFJIFOBOGMJ))
		{
			return false;
		}
		if (FLOLCJAFBBA != FAGMGGJEEDO.FLOLCJAFBBA)
		{
			return false;
		}
		if (FKBBGPBPFIJ != FAGMGGJEEDO.FKBBGPBPFIJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		num += AAMBJCCDHAK.CalculateSize(LAMGBLKFCIE);
		num += FOLDHIMKKMH.CalculateSize(KJCMHKMPNII);
		if (ONEHMFIIOHE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ONEHMFIIOHE);
		}
		if (BGCPHKHAHPO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HLGANBEGHLE);
		}
		if (KAEGEOLMMDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAEGEOLMMDC);
		}
		if (CLEOHHLPJON != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DMDPDIDFGEK);
		}
		num += DFJIFOBOGMJ.CalculateSize(MDFMLJPEGHF);
		if (FLOLCJAFBBA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FLOLCJAFBBA);
		}
		if (FKBBGPBPFIJ)
		{
			num += 2;
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 32u:
			case 34u:
				AAMBJCCDHAK.AddEntriesFrom(NJLELAOLJLP, LAMGBLKFCIE);
				break;
			case 40u:
			case 42u:
				FOLDHIMKKMH.AddEntriesFrom(NJLELAOLJLP, KJCMHKMPNII);
				break;
			case 48u:
				ONEHMFIIOHE = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (BGCPHKHAHPO == null)
				{
					BGCPHKHAHPO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BGCPHKHAHPO);
				break;
			case 64u:
				KAEGEOLMMDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				if (CLEOHHLPJON == null)
				{
					CLEOHHLPJON = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CLEOHHLPJON);
				break;
			case 80u:
			case 82u:
				DFJIFOBOGMJ.AddEntriesFrom(NJLELAOLJLP, MDFMLJPEGHF);
				break;
			case 90u:
				FLOLCJAFBBA = NJLELAOLJLP.ReadString();
				break;
			case 96u:
				FKBBGPBPFIJ = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}
}
