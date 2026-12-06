using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OOMDKHJHFEP : FNJFJGIKAEC, IMessage<OOMDKHJHFEP>, IMessage, IEquatable<OOMDKHJHFEP>, IDeepCloneable<OOMDKHJHFEP>
{
	private static readonly MessageParser<OOMDKHJHFEP> MMNJJHHIGGP = new MessageParser<OOMDKHJHFEP>(() => new OOMDKHJHFEP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int OOIFAPBNOOM = 3;

	private string NDIKABMEEII = "";

	public const int KMADLGIOJIP = 4;

	private string CELKOJEKMLH = "";

	public const int CEPAHKDBILA = 5;

	private string LLEHBJLGJIK = "";

	public const int IMLJAAMPDFJ = 6;

	private string CDAIMFABHHI = "";

	public const int AJPOCMFIKPJ = 7;

	private string ABCELPCGMDK = "";

	public const int FJKNBAFJHEH = 8;

	private string CONNGFOIOHE = "";

	public const int EOGCNFFKOLC = 9;

	private static readonly FieldCodec<uint> GKBOFHPJEDO = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> OCAHEEDDDDD = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<OOMDKHJHFEP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsStageLoadingReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string FLMHBINJDFC
	{
		get
		{
			return NDIKABMEEII;
		}
		set
		{
			NDIKABMEEII = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HCCIICMFPEE
	{
		get
		{
			return CELKOJEKMLH;
		}
		set
		{
			CELKOJEKMLH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NEHCFEIMCFA
	{
		get
		{
			return LLEHBJLGJIK;
		}
		set
		{
			LLEHBJLGJIK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BFLBHCCAHAC
	{
		get
		{
			return CDAIMFABHHI;
		}
		set
		{
			CDAIMFABHHI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IKIMGBNCKKN
	{
		get
		{
			return ABCELPCGMDK;
		}
		set
		{
			ABCELPCGMDK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BCKOHONOAIO
	{
		get
		{
			return CONNGFOIOHE;
		}
		set
		{
			CONNGFOIOHE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FJJLCOBANIH => OCAHEEDDDDD;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string CPKABDPOHGB => FLMHBINJDFC;

	public string NNIPEEPANGB => HCCIICMFPEE;

	public string MJLICIBCBNA => NEHCFEIMCFA;

	public string EACHHHEDOHE => BFLBHCCAHAC;

	public string KJKDKMHBMBN => IKIMGBNCKKN;

	public string IKIPCCHNOCN => BCKOHONOAIO;

	public RepeatedField<uint> HCMGDGKKGPC => FJJLCOBANIH;

	[DebuggerNonUserCode]
	public OOMDKHJHFEP Clone()
	{
		return new OOMDKHJHFEP(this);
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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (FLMHBINJDFC.Length != 0)
		{
			num ^= FLMHBINJDFC.GetHashCode();
		}
		if (HCCIICMFPEE.Length != 0)
		{
			num ^= HCCIICMFPEE.GetHashCode();
		}
		if (NEHCFEIMCFA.Length != 0)
		{
			num ^= NEHCFEIMCFA.GetHashCode();
		}
		if (BFLBHCCAHAC.Length != 0)
		{
			num ^= BFLBHCCAHAC.GetHashCode();
		}
		if (IKIMGBNCKKN.Length != 0)
		{
			num ^= IKIMGBNCKKN.GetHashCode();
		}
		if (BCKOHONOAIO.Length != 0)
		{
			num ^= BCKOHONOAIO.GetHashCode();
		}
		return num ^ OCAHEEDDDDD.GetHashCode();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OOMDKHJHFEP);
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
				FLMHBINJDFC = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				HCCIICMFPEE = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				NEHCFEIMCFA = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				BFLBHCCAHAC = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				IKIMGBNCKKN = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				BCKOHONOAIO = NJLELAOLJLP.ReadString();
				break;
			case 72u:
			case 74u:
				OCAHEEDDDDD.AddEntriesFrom(NJLELAOLJLP, GKBOFHPJEDO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OOMDKHJHFEP(OOMDKHJHFEP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		NDIKABMEEII = FAGMGGJEEDO.NDIKABMEEII;
		CELKOJEKMLH = FAGMGGJEEDO.CELKOJEKMLH;
		LLEHBJLGJIK = FAGMGGJEEDO.LLEHBJLGJIK;
		CDAIMFABHHI = FAGMGGJEEDO.CDAIMFABHHI;
		ABCELPCGMDK = FAGMGGJEEDO.ABCELPCGMDK;
		CONNGFOIOHE = FAGMGGJEEDO.CONNGFOIOHE;
		OCAHEEDDDDD = FAGMGGJEEDO.OCAHEEDDDDD.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(OOMDKHJHFEP FAGMGGJEEDO)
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
		if (FLMHBINJDFC != FAGMGGJEEDO.FLMHBINJDFC)
		{
			return false;
		}
		if (HCCIICMFPEE != FAGMGGJEEDO.HCCIICMFPEE)
		{
			return false;
		}
		if (NEHCFEIMCFA != FAGMGGJEEDO.NEHCFEIMCFA)
		{
			return false;
		}
		if (BFLBHCCAHAC != FAGMGGJEEDO.BFLBHCCAHAC)
		{
			return false;
		}
		if (IKIMGBNCKKN != FAGMGGJEEDO.IKIMGBNCKKN)
		{
			return false;
		}
		if (BCKOHONOAIO != FAGMGGJEEDO.BCKOHONOAIO)
		{
			return false;
		}
		if (!OCAHEEDDDDD.Equals(FAGMGGJEEDO.OCAHEEDDDDD))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OOMDKHJHFEP()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OOMDKHJHFEP FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.FLMHBINJDFC.Length != 0)
		{
			FLMHBINJDFC = FAGMGGJEEDO.FLMHBINJDFC;
		}
		if (FAGMGGJEEDO.HCCIICMFPEE.Length != 0)
		{
			HCCIICMFPEE = FAGMGGJEEDO.HCCIICMFPEE;
		}
		if (FAGMGGJEEDO.NEHCFEIMCFA.Length != 0)
		{
			NEHCFEIMCFA = FAGMGGJEEDO.NEHCFEIMCFA;
		}
		if (FAGMGGJEEDO.BFLBHCCAHAC.Length != 0)
		{
			BFLBHCCAHAC = FAGMGGJEEDO.BFLBHCCAHAC;
		}
		if (FAGMGGJEEDO.IKIMGBNCKKN.Length != 0)
		{
			IKIMGBNCKKN = FAGMGGJEEDO.IKIMGBNCKKN;
		}
		if (FAGMGGJEEDO.BCKOHONOAIO.Length != 0)
		{
			BCKOHONOAIO = FAGMGGJEEDO.BCKOHONOAIO;
		}
		OCAHEEDDDDD.Add(FAGMGGJEEDO.OCAHEEDDDDD);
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
		if (FLMHBINJDFC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(FLMHBINJDFC);
		}
		if (HCCIICMFPEE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(HCCIICMFPEE);
		}
		if (NEHCFEIMCFA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(NEHCFEIMCFA);
		}
		if (BFLBHCCAHAC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(BFLBHCCAHAC);
		}
		if (IKIMGBNCKKN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(IKIMGBNCKKN);
		}
		if (BCKOHONOAIO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(BCKOHONOAIO);
		}
		OCAHEEDDDDD.WriteTo(PIDKCNDGKEF, GKBOFHPJEDO);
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
		if (FLMHBINJDFC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FLMHBINJDFC);
		}
		if (HCCIICMFPEE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HCCIICMFPEE);
		}
		if (NEHCFEIMCFA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NEHCFEIMCFA);
		}
		if (BFLBHCCAHAC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BFLBHCCAHAC);
		}
		if (IKIMGBNCKKN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IKIMGBNCKKN);
		}
		if (BCKOHONOAIO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCKOHONOAIO);
		}
		return num + OCAHEEDDDDD.CalculateSize(GKBOFHPJEDO);
	}
}
