using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EPNHOJCKGEP : FNJFJGIKAEC, IMessage<EPNHOJCKGEP>, IMessage, IEquatable<EPNHOJCKGEP>, IDeepCloneable<EPNHOJCKGEP>
{
	private static readonly MessageParser<EPNHOJCKGEP> MMNJJHHIGGP = new MessageParser<EPNHOJCKGEP>(() => new EPNHOJCKGEP());

	public const int AHIIGKAKOEP = 1;

	private uint ICJFMKKBMCI;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int OOBJADOCAAI = 3;

	private string JEDENEJFLAL = "";

	public const int DCNILFMJKJN = 4;

	private string LBMHDAOMMEB = "";

	public const int HBGOFNHFGNK = 5;

	private string IJLNFFBALJC = "";

	public const int HPFBIKEJJCA = 6;

	private string PHACFNPOJAH = "";

	public const int ABFHNBDNKOE = 7;

	private string PIOJKCICPJO = "";

	[DebuggerNonUserCode]
	public static MessageParser<EPNHOJCKGEP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunWeaponTypeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JFDCJHCLCCB
	{
		get
		{
			return ICJFMKKBMCI;
		}
		set
		{
			ICJFMKKBMCI = value;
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
	public string FNNPJGIMHLK
	{
		get
		{
			return JEDENEJFLAL;
		}
		set
		{
			JEDENEJFLAL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string HKJMGEJBOEK
	{
		get
		{
			return PHACFNPOJAH;
		}
		set
		{
			PHACFNPOJAH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MJAGIOEBMNB
	{
		get
		{
			return PIOJKCICPJO;
		}
		set
		{
			PIOJKCICPJO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint LKKDKMMMOKM => JFDCJHCLCCB;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string DOBLPHAOLEE => FNNPJGIMHLK;

	public string JNKJGPLPKNN => CBKAMNBKFLA;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string NOBCMDINGBN => HKJMGEJBOEK;

	public string CJBAECPPIBK => MJAGIOEBMNB;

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
				JFDCJHCLCCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				FNNPJGIMHLK = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				CBKAMNBKFLA = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				HKJMGEJBOEK = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				MJAGIOEBMNB = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JFDCJHCLCCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFDCJHCLCCB);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (FNNPJGIMHLK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FNNPJGIMHLK);
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CBKAMNBKFLA);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (HKJMGEJBOEK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HKJMGEJBOEK);
		}
		if (MJAGIOEBMNB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MJAGIOEBMNB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public EPNHOJCKGEP Clone()
	{
		return new EPNHOJCKGEP(this);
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
		if (JFDCJHCLCCB != 0)
		{
			num ^= JFDCJHCLCCB.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (FNNPJGIMHLK.Length != 0)
		{
			num ^= FNNPJGIMHLK.GetHashCode();
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (HKJMGEJBOEK.Length != 0)
		{
			num ^= HKJMGEJBOEK.GetHashCode();
		}
		if (MJAGIOEBMNB.Length != 0)
		{
			num ^= MJAGIOEBMNB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public EPNHOJCKGEP()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JFDCJHCLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JFDCJHCLCCB);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (FNNPJGIMHLK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(FNNPJGIMHLK);
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(CBKAMNBKFLA);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (HKJMGEJBOEK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(HKJMGEJBOEK);
		}
		if (MJAGIOEBMNB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(MJAGIOEBMNB);
		}
	}

	[DebuggerNonUserCode]
	public EPNHOJCKGEP(EPNHOJCKGEP FAGMGGJEEDO)
		: this()
	{
		ICJFMKKBMCI = FAGMGGJEEDO.ICJFMKKBMCI;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		JEDENEJFLAL = FAGMGGJEEDO.JEDENEJFLAL;
		LBMHDAOMMEB = FAGMGGJEEDO.LBMHDAOMMEB;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		PHACFNPOJAH = FAGMGGJEEDO.PHACFNPOJAH;
		PIOJKCICPJO = FAGMGGJEEDO.PIOJKCICPJO;
	}

	public override long GetID()
	{
		return JFDCJHCLCCB;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPNHOJCKGEP);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EPNHOJCKGEP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JFDCJHCLCCB != 0)
		{
			JFDCJHCLCCB = FAGMGGJEEDO.JFDCJHCLCCB;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.FNNPJGIMHLK.Length != 0)
		{
			FNNPJGIMHLK = FAGMGGJEEDO.FNNPJGIMHLK;
		}
		if (FAGMGGJEEDO.CBKAMNBKFLA.Length != 0)
		{
			CBKAMNBKFLA = FAGMGGJEEDO.CBKAMNBKFLA;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.HKJMGEJBOEK.Length != 0)
		{
			HKJMGEJBOEK = FAGMGGJEEDO.HKJMGEJBOEK;
		}
		if (FAGMGGJEEDO.MJAGIOEBMNB.Length != 0)
		{
			MJAGIOEBMNB = FAGMGGJEEDO.MJAGIOEBMNB;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EPNHOJCKGEP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JFDCJHCLCCB != FAGMGGJEEDO.JFDCJHCLCCB)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (FNNPJGIMHLK != FAGMGGJEEDO.FNNPJGIMHLK)
		{
			return false;
		}
		if (CBKAMNBKFLA != FAGMGGJEEDO.CBKAMNBKFLA)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (HKJMGEJBOEK != FAGMGGJEEDO.HKJMGEJBOEK)
		{
			return false;
		}
		if (MJAGIOEBMNB != FAGMGGJEEDO.MJAGIOEBMNB)
		{
			return false;
		}
		return true;
	}
}
