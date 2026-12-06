using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OEBNOHPPILG : FNJFJGIKAEC, IMessage<OEBNOHPPILG>, IMessage, IEquatable<OEBNOHPPILG>, IDeepCloneable<OEBNOHPPILG>
{
	private static readonly MessageParser<OEBNOHPPILG> MMNJJHHIGGP = new MessageParser<OEBNOHPPILG>(() => new OEBNOHPPILG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MDEBBNPGAJJ = 2;

	private uint KLOAJHMENFF;

	public const int KADEALCILOG = 3;

	private uint DECEIHBIIIP;

	public const int MINENHPEAEA = 4;

	private uint CBJCEKMGAIJ;

	public const int GGOECJMOCLC = 5;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int BIDHOFEDPLE = 6;

	private JPKBLHJDOAI OFONOPCFBCJ;

	public const int HKIJJBNDHKO = 7;

	private string AFAGGBHAJIO = "";

	[DebuggerNonUserCode]
	public static MessageParser<OEBNOHPPILG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MNgameConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MIGCHIKPBIL
	{
		get
		{
			return KLOAJHMENFF;
		}
		set
		{
			KLOAJHMENFF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BMLEAEAAOPK
	{
		get
		{
			return DECEIHBIIIP;
		}
		set
		{
			DECEIHBIIIP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IDFIBFNELBG => MIGCHIKPBIL;

	public uint EJNGLLMEPID => BMLEAEAAOPK;

	public uint FCOKPLKDGLF => HADLJHNHFNC;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI JCCADHNHNNC => OMGEIDFHJIO;

	public string IPKGNOECFHL => AENOJIHDIHG;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MIGCHIKPBIL != 0)
		{
			num ^= MIGCHIKPBIL.GetHashCode();
		}
		if (BMLEAEAAOPK != 0)
		{
			num ^= BMLEAEAAOPK.GetHashCode();
		}
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (OFONOPCFBCJ != null)
		{
			num ^= OMGEIDFHJIO.GetHashCode();
		}
		if (AENOJIHDIHG.Length != 0)
		{
			num ^= AENOJIHDIHG.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MIGCHIKPBIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MIGCHIKPBIL);
		}
		if (BMLEAEAAOPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BMLEAEAAOPK);
		}
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (OFONOPCFBCJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(OMGEIDFHJIO);
		}
		if (AENOJIHDIHG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(AENOJIHDIHG);
		}
	}

	[DebuggerNonUserCode]
	public OEBNOHPPILG(OEBNOHPPILG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KLOAJHMENFF = FAGMGGJEEDO.KLOAJHMENFF;
		DECEIHBIIIP = FAGMGGJEEDO.DECEIHBIIIP;
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMGEIDFHJIO = ((FAGMGGJEEDO.OFONOPCFBCJ != null) ? FAGMGGJEEDO.OMGEIDFHJIO.Clone() : null);
		AFAGGBHAJIO = FAGMGGJEEDO.AFAGGBHAJIO;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MIGCHIKPBIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIGCHIKPBIL);
		}
		if (BMLEAEAAOPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMLEAEAAOPK);
		}
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (OFONOPCFBCJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMGEIDFHJIO);
		}
		if (AENOJIHDIHG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AENOJIHDIHG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OEBNOHPPILG Clone()
	{
		return new OEBNOHPPILG(this);
	}

	[DebuggerNonUserCode]
	public OEBNOHPPILG()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OEBNOHPPILG);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(OEBNOHPPILG FAGMGGJEEDO)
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
		if (MIGCHIKPBIL != FAGMGGJEEDO.MIGCHIKPBIL)
		{
			return false;
		}
		if (BMLEAEAAOPK != FAGMGGJEEDO.BMLEAEAAOPK)
		{
			return false;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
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
		return true;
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
				MIGCHIKPBIL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BMLEAEAAOPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 50u:
				if (OFONOPCFBCJ == null)
				{
					OFONOPCFBCJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OFONOPCFBCJ);
				break;
			case 58u:
				AENOJIHDIHG = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OEBNOHPPILG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MIGCHIKPBIL != 0)
		{
			MIGCHIKPBIL = FAGMGGJEEDO.MIGCHIKPBIL;
		}
		if (FAGMGGJEEDO.BMLEAEAAOPK != 0)
		{
			BMLEAEAAOPK = FAGMGGJEEDO.BMLEAEAAOPK;
		}
		if (FAGMGGJEEDO.HADLJHNHFNC != 0)
		{
			HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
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
	}
}
