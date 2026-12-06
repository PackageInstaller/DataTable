using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HNOFFIFIPPD : FNJFJGIKAEC, IMessage<HNOFFIFIPPD>, IMessage, IEquatable<HNOFFIFIPPD>, IDeepCloneable<HNOFFIFIPPD>
{
	private static readonly MessageParser<HNOFFIFIPPD> MMNJJHHIGGP = new MessageParser<HNOFFIFIPPD>(() => new HNOFFIFIPPD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 3;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int KDHNMEAAAAD = 4;

	private string LMAJIOFDFPE = "";

	public const int IDIDKILMFCF = 5;

	private uint CIOBBLNDBPC;

	public const int MJDLDFDHPIH = 6;

	private uint CFJHABODOAB;

	public const int CAPHDJOGNOL = 7;

	private uint IAEBHEDPMEB;

	public const int LKLGFFBMGNN = 8;

	private uint BLBHJKJBAKM;

	[DebuggerNonUserCode]
	public static MessageParser<HNOFFIFIPPD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovProjectileConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
		}
	}

	[DebuggerNonUserCode]
	public string BJPHPFFLPPA
	{
		get
		{
			return LMAJIOFDFPE;
		}
		set
		{
			LMAJIOFDFPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NGAJACOOIKO
	{
		get
		{
			return CIOBBLNDBPC;
		}
		set
		{
			CIOBBLNDBPC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KMMMFMOACEH
	{
		get
		{
			return CFJHABODOAB;
		}
		set
		{
			CFJHABODOAB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PKCIBOMEANH
	{
		get
		{
			return IAEBHEDPMEB;
		}
		set
		{
			IAEBHEDPMEB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AMOOGBFOCCJ
	{
		get
		{
			return BLBHJKJBAKM;
		}
		set
		{
			BLBHJKJBAKM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public string JOKHGFMKLHL => BJPHPFFLPPA;

	public uint DOMBHOFCJJN => NGAJACOOIKO;

	public uint BIOHBMHOOOC => KMMMFMOACEH;

	public uint GMKPBCPJMOO => PKCIBOMEANH;

	public uint PAICNDDONKG => AMOOGBFOCCJ;

	[DebuggerNonUserCode]
	public void MergeFrom(HNOFFIFIPPD FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.BJPHPFFLPPA.Length != 0)
		{
			BJPHPFFLPPA = FAGMGGJEEDO.BJPHPFFLPPA;
		}
		if (FAGMGGJEEDO.NGAJACOOIKO != 0)
		{
			NGAJACOOIKO = FAGMGGJEEDO.NGAJACOOIKO;
		}
		if (FAGMGGJEEDO.KMMMFMOACEH != 0)
		{
			KMMMFMOACEH = FAGMGGJEEDO.KMMMFMOACEH;
		}
		if (FAGMGGJEEDO.PKCIBOMEANH != 0)
		{
			PKCIBOMEANH = FAGMGGJEEDO.PKCIBOMEANH;
		}
		if (FAGMGGJEEDO.AMOOGBFOCCJ != 0)
		{
			AMOOGBFOCCJ = FAGMGGJEEDO.AMOOGBFOCCJ;
		}
	}

	[DebuggerNonUserCode]
	public HNOFFIFIPPD()
	{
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
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (BJPHPFFLPPA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BJPHPFFLPPA);
		}
		if (NGAJACOOIKO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NGAJACOOIKO);
		}
		if (KMMMFMOACEH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KMMMFMOACEH);
		}
		if (PKCIBOMEANH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PKCIBOMEANH);
		}
		if (AMOOGBFOCCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(AMOOGBFOCCJ);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HNOFFIFIPPD);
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
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (BJPHPFFLPPA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BJPHPFFLPPA);
		}
		if (NGAJACOOIKO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGAJACOOIKO);
		}
		if (KMMMFMOACEH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMMMFMOACEH);
		}
		if (PKCIBOMEANH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PKCIBOMEANH);
		}
		if (AMOOGBFOCCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMOOGBFOCCJ);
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
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 34u:
				BJPHPFFLPPA = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				NGAJACOOIKO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				KMMMFMOACEH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				PKCIBOMEANH = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				AMOOGBFOCCJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public HNOFFIFIPPD Clone()
	{
		return new HNOFFIFIPPD(this);
	}

	[DebuggerNonUserCode]
	public HNOFFIFIPPD(HNOFFIFIPPD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		LMAJIOFDFPE = FAGMGGJEEDO.LMAJIOFDFPE;
		CIOBBLNDBPC = FAGMGGJEEDO.CIOBBLNDBPC;
		CFJHABODOAB = FAGMGGJEEDO.CFJHABODOAB;
		IAEBHEDPMEB = FAGMGGJEEDO.IAEBHEDPMEB;
		BLBHJKJBAKM = FAGMGGJEEDO.BLBHJKJBAKM;
	}

	[DebuggerNonUserCode]
	public bool Equals(HNOFFIFIPPD FAGMGGJEEDO)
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
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (BJPHPFFLPPA != FAGMGGJEEDO.BJPHPFFLPPA)
		{
			return false;
		}
		if (NGAJACOOIKO != FAGMGGJEEDO.NGAJACOOIKO)
		{
			return false;
		}
		if (KMMMFMOACEH != FAGMGGJEEDO.KMMMFMOACEH)
		{
			return false;
		}
		if (PKCIBOMEANH != FAGMGGJEEDO.PKCIBOMEANH)
		{
			return false;
		}
		if (AMOOGBFOCCJ != FAGMGGJEEDO.AMOOGBFOCCJ)
		{
			return false;
		}
		return true;
	}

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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (BJPHPFFLPPA.Length != 0)
		{
			num ^= BJPHPFFLPPA.GetHashCode();
		}
		if (NGAJACOOIKO != 0)
		{
			num ^= NGAJACOOIKO.GetHashCode();
		}
		if (KMMMFMOACEH != 0)
		{
			num ^= KMMMFMOACEH.GetHashCode();
		}
		if (PKCIBOMEANH != 0)
		{
			num ^= PKCIBOMEANH.GetHashCode();
		}
		if (AMOOGBFOCCJ != 0)
		{
			num ^= AMOOGBFOCCJ.GetHashCode();
		}
		return num;
	}
}
