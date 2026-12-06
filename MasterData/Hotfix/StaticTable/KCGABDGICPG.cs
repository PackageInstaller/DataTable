using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KCGABDGICPG : FNJFJGIKAEC, IMessage<KCGABDGICPG>, IMessage, IEquatable<KCGABDGICPG>, IDeepCloneable<KCGABDGICPG>
{
	private static readonly MessageParser<KCGABDGICPG> MMNJJHHIGGP = new MessageParser<KCGABDGICPG>(() => new KCGABDGICPG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KJFICHANCMH = 2;

	private uint DODGOPBEKPL;

	public const int EBPKCGOHPKD = 3;

	private uint ADIGBNCLOPB;

	public const int OIANKBDLLCL = 4;

	private uint JLMPPBMADFN;

	public const int GGOECJMOCLC = 5;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int DMNFHJKCEGF = 6;

	private JPKBLHJDOAI HMAFNJHKACN;

	public const int BIDHOFEDPLE = 7;

	private JPKBLHJDOAI OFONOPCFBCJ;

	public const int HKIJJBNDHKO = 8;

	private string AFAGGBHAJIO = "";

	public const int LDIPDEENIAG = 9;

	private string KGBBKOHNGMF = "";

	public const int PLKHOLENKPH = 10;

	private JPKBLHJDOAI CMHAJLCLCCM;

	public const int HKKKCBGPEBO = 11;

	private uint FEJJBALAEIF;

	[DebuggerNonUserCode]
	public static MessageParser<KCGABDGICPG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityEntranceReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FFLDLHLGKPA
	{
		get
		{
			return DODGOPBEKPL;
		}
		set
		{
			DODGOPBEKPL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEGKINDEIKK
	{
		get
		{
			return JLMPPBMADFN;
		}
		set
		{
			JLMPPBMADFN = value;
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
	public JPKBLHJDOAI KHKMFCGNLPP
	{
		get
		{
			return HMAFNJHKACN;
		}
		set
		{
			HMAFNJHKACN = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OMGEIDFHJIO
	{
		get
		{
			return OFONOPCFBCJ;
		}
		set
		{
			OFONOPCFBCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string AENOJIHDIHG
	{
		get
		{
			return AFAGGBHAJIO;
		}
		set
		{
			AFAGGBHAJIO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KEGHJDNAMKI
	{
		get
		{
			return KGBBKOHNGMF;
		}
		set
		{
			KGBBKOHNGMF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JONBLLCFHAP
	{
		get
		{
			return CMHAJLCLCCM;
		}
		set
		{
			CMHAJLCLCCM = value;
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FNFIJGALEAC => FFLDLHLGKPA;

	public uint JCBIJCJMMHJ => PFINJNBFBFG;

	public uint ADDDNOBGJDJ => IEGKINDEIKK;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CLMEOFDNOGP => KHKMFCGNLPP;

	public JPKBLHJDOAI JCCADHNHNNC => OMGEIDFHJIO;

	public string IPKGNOECFHL => AENOJIHDIHG;

	public string DFDMCFCONIB => KEGHJDNAMKI;

	public JPKBLHJDOAI IMDKAHOPCPC => JONBLLCFHAP;

	public uint OFEAMDIDEMG => GMMDDKGEFAI;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FFLDLHLGKPA != 0)
		{
			num ^= FFLDLHLGKPA.GetHashCode();
		}
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (IEGKINDEIKK != 0)
		{
			num ^= IEGKINDEIKK.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (HMAFNJHKACN != null)
		{
			num ^= KHKMFCGNLPP.GetHashCode();
		}
		if (OFONOPCFBCJ != null)
		{
			num ^= OMGEIDFHJIO.GetHashCode();
		}
		if (AENOJIHDIHG.Length != 0)
		{
			num ^= AENOJIHDIHG.GetHashCode();
		}
		if (KEGHJDNAMKI.Length != 0)
		{
			num ^= KEGHJDNAMKI.GetHashCode();
		}
		if (CMHAJLCLCCM != null)
		{
			num ^= JONBLLCFHAP.GetHashCode();
		}
		if (GMMDDKGEFAI != 0)
		{
			num ^= GMMDDKGEFAI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KCGABDGICPG Clone()
	{
		return new KCGABDGICPG(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(KCGABDGICPG FAGMGGJEEDO)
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
		if (FFLDLHLGKPA != FAGMGGJEEDO.FFLDLHLGKPA)
		{
			return false;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (IEGKINDEIKK != FAGMGGJEEDO.IEGKINDEIKK)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(KHKMFCGNLPP, FAGMGGJEEDO.KHKMFCGNLPP))
		{
			return false;
		}
		if (!object.Equals(OMGEIDFHJIO, FAGMGGJEEDO.OMGEIDFHJIO))
		{
			return false;
		}
		if (AENOJIHDIHG != FAGMGGJEEDO.AENOJIHDIHG)
		{
			return false;
		}
		if (KEGHJDNAMKI != FAGMGGJEEDO.KEGHJDNAMKI)
		{
			return false;
		}
		if (!object.Equals(JONBLLCFHAP, FAGMGGJEEDO.JONBLLCFHAP))
		{
			return false;
		}
		if (GMMDDKGEFAI != FAGMGGJEEDO.GMMDDKGEFAI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KCGABDGICPG);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (FFLDLHLGKPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FFLDLHLGKPA);
		}
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (IEGKINDEIKK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IEGKINDEIKK);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (HMAFNJHKACN != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(KHKMFCGNLPP);
		}
		if (OFONOPCFBCJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(OMGEIDFHJIO);
		}
		if (AENOJIHDIHG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(AENOJIHDIHG);
		}
		if (KEGHJDNAMKI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(KEGHJDNAMKI);
		}
		if (CMHAJLCLCCM != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(JONBLLCFHAP);
		}
		if (GMMDDKGEFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(GMMDDKGEFAI);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KCGABDGICPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.FFLDLHLGKPA != 0)
		{
			FFLDLHLGKPA = FAGMGGJEEDO.FFLDLHLGKPA;
		}
		if (FAGMGGJEEDO.PFINJNBFBFG != 0)
		{
			PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
		}
		if (FAGMGGJEEDO.IEGKINDEIKK != 0)
		{
			IEGKINDEIKK = FAGMGGJEEDO.IEGKINDEIKK;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.HMAFNJHKACN != null)
		{
			if (HMAFNJHKACN == null)
			{
				HMAFNJHKACN = new JPKBLHJDOAI();
			}
			KHKMFCGNLPP.MergeFrom(FAGMGGJEEDO.KHKMFCGNLPP);
		}
		if (FAGMGGJEEDO.OFONOPCFBCJ != null)
		{
			if (OFONOPCFBCJ == null)
			{
				OFONOPCFBCJ = new JPKBLHJDOAI();
			}
			OMGEIDFHJIO.MergeFrom(FAGMGGJEEDO.OMGEIDFHJIO);
		}
		if (FAGMGGJEEDO.AENOJIHDIHG.Length != 0)
		{
			AENOJIHDIHG = FAGMGGJEEDO.AENOJIHDIHG;
		}
		if (FAGMGGJEEDO.KEGHJDNAMKI.Length != 0)
		{
			KEGHJDNAMKI = FAGMGGJEEDO.KEGHJDNAMKI;
		}
		if (FAGMGGJEEDO.CMHAJLCLCCM != null)
		{
			if (CMHAJLCLCCM == null)
			{
				CMHAJLCLCCM = new JPKBLHJDOAI();
			}
			JONBLLCFHAP.MergeFrom(FAGMGGJEEDO.JONBLLCFHAP);
		}
		if (FAGMGGJEEDO.GMMDDKGEFAI != 0)
		{
			GMMDDKGEFAI = FAGMGGJEEDO.GMMDDKGEFAI;
		}
	}

	[DebuggerNonUserCode]
	public KCGABDGICPG(KCGABDGICPG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DODGOPBEKPL = FAGMGGJEEDO.DODGOPBEKPL;
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		JLMPPBMADFN = FAGMGGJEEDO.JLMPPBMADFN;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		KHKMFCGNLPP = ((FAGMGGJEEDO.HMAFNJHKACN != null) ? FAGMGGJEEDO.KHKMFCGNLPP.Clone() : null);
		OMGEIDFHJIO = ((FAGMGGJEEDO.OFONOPCFBCJ != null) ? FAGMGGJEEDO.OMGEIDFHJIO.Clone() : null);
		AFAGGBHAJIO = FAGMGGJEEDO.AFAGGBHAJIO;
		KGBBKOHNGMF = FAGMGGJEEDO.KGBBKOHNGMF;
		JONBLLCFHAP = ((FAGMGGJEEDO.CMHAJLCLCCM != null) ? FAGMGGJEEDO.JONBLLCFHAP.Clone() : null);
		FEJJBALAEIF = FAGMGGJEEDO.FEJJBALAEIF;
	}

	[DebuggerNonUserCode]
	public KCGABDGICPG()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FFLDLHLGKPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFLDLHLGKPA);
		}
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (IEGKINDEIKK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEGKINDEIKK);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (HMAFNJHKACN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KHKMFCGNLPP);
		}
		if (OFONOPCFBCJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMGEIDFHJIO);
		}
		if (AENOJIHDIHG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AENOJIHDIHG);
		}
		if (KEGHJDNAMKI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KEGHJDNAMKI);
		}
		if (CMHAJLCLCCM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JONBLLCFHAP);
		}
		if (GMMDDKGEFAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMMDDKGEFAI);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FFLDLHLGKPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IEGKINDEIKK = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 50u:
				if (HMAFNJHKACN == null)
				{
					HMAFNJHKACN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HMAFNJHKACN);
				break;
			case 58u:
				if (OFONOPCFBCJ == null)
				{
					OFONOPCFBCJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OFONOPCFBCJ);
				break;
			case 66u:
				AENOJIHDIHG = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				KEGHJDNAMKI = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				if (CMHAJLCLCCM == null)
				{
					CMHAJLCLCCM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CMHAJLCLCCM);
				break;
			case 88u:
				GMMDDKGEFAI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
