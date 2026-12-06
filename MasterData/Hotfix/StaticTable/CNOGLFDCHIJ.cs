using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CNOGLFDCHIJ : FNJFJGIKAEC, IMessage<CNOGLFDCHIJ>, IMessage, IEquatable<CNOGLFDCHIJ>, IDeepCloneable<CNOGLFDCHIJ>
{
	private static readonly MessageParser<CNOGLFDCHIJ> MMNJJHHIGGP = new MessageParser<CNOGLFDCHIJ>(() => new CNOGLFDCHIJ());

	public const int JFCJNGHFEIH = 1;

	private uint HACMNCHHEEC;

	public const int BGJINIHOLAH = 2;

	private uint LMAPOFNBLNM;

	public const int OBIJNEEFBCA = 3;

	private long JOOMKMPGJND;

	public const int BEABFHOHALO = 4;

	private string OFGGOKNHJPG = "";

	public const int COOCALLNAJN = 5;

	private static readonly FieldCodec<uint> POOBKHIHFEF = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> DBNEBOAKDFD = new RepeatedField<uint>();

	public const int FHFGOABJEFO = 6;

	private uint JFEGDAACCEK;

	[DebuggerNonUserCode]
	public static MessageParser<CNOGLFDCHIJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsDifficultyReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MJHJPAEOLMP
	{
		get
		{
			return HACMNCHHEEC;
		}
		set
		{
			HACMNCHHEEC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DHACAOLMDJO
	{
		get
		{
			return LMAPOFNBLNM;
		}
		set
		{
			LMAPOFNBLNM = value;
		}
	}

	[DebuggerNonUserCode]
	public long EAFGFACGJOP
	{
		get
		{
			return JOOMKMPGJND;
		}
		set
		{
			JOOMKMPGJND = value;
		}
	}

	[DebuggerNonUserCode]
	public string OKHCHJEIJDH
	{
		get
		{
			return OFGGOKNHJPG;
		}
		set
		{
			OFGGOKNHJPG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DLOMCPNPKPL => DBNEBOAKDFD;

	[DebuggerNonUserCode]
	public uint JCLDKNJPPPF
	{
		get
		{
			return JFEGDAACCEK;
		}
		set
		{
			JFEGDAACCEK = value;
		}
	}

	public uint PJJHLCENELN => MJHJPAEOLMP;

	public uint GAAMDLMPNJA => DHACAOLMDJO;

	public long AONOBFFFPFK => EAFGFACGJOP;

	public string KEMDNDCFJPE => OKHCHJEIJDH;

	public RepeatedField<uint> GHBEIHIBKEA => DLOMCPNPKPL;

	public uint BONOJOPIGDO => JCLDKNJPPPF;

	[DebuggerNonUserCode]
	public CNOGLFDCHIJ(CNOGLFDCHIJ FAGMGGJEEDO)
		: this()
	{
		HACMNCHHEEC = FAGMGGJEEDO.HACMNCHHEEC;
		LMAPOFNBLNM = FAGMGGJEEDO.LMAPOFNBLNM;
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
		OFGGOKNHJPG = FAGMGGJEEDO.OFGGOKNHJPG;
		DBNEBOAKDFD = FAGMGGJEEDO.DBNEBOAKDFD.Clone();
		JFEGDAACCEK = FAGMGGJEEDO.JFEGDAACCEK;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CNOGLFDCHIJ);
	}

	public override long GetID()
	{
		return MJHJPAEOLMP;
	}

	[DebuggerNonUserCode]
	public CNOGLFDCHIJ Clone()
	{
		return new CNOGLFDCHIJ(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MJHJPAEOLMP != 0)
		{
			num ^= MJHJPAEOLMP.GetHashCode();
		}
		if (DHACAOLMDJO != 0)
		{
			num ^= DHACAOLMDJO.GetHashCode();
		}
		if (EAFGFACGJOP != 0L)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		if (OKHCHJEIJDH.Length != 0)
		{
			num ^= OKHCHJEIJDH.GetHashCode();
		}
		num ^= DBNEBOAKDFD.GetHashCode();
		if (JCLDKNJPPPF != 0)
		{
			num ^= JCLDKNJPPPF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(CNOGLFDCHIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MJHJPAEOLMP != FAGMGGJEEDO.MJHJPAEOLMP)
		{
			return false;
		}
		if (DHACAOLMDJO != FAGMGGJEEDO.DHACAOLMDJO)
		{
			return false;
		}
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		if (OKHCHJEIJDH != FAGMGGJEEDO.OKHCHJEIJDH)
		{
			return false;
		}
		if (!DBNEBOAKDFD.Equals(FAGMGGJEEDO.DBNEBOAKDFD))
		{
			return false;
		}
		if (JCLDKNJPPPF != FAGMGGJEEDO.JCLDKNJPPPF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public CNOGLFDCHIJ()
	{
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
				MJHJPAEOLMP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DHACAOLMDJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EAFGFACGJOP = NJLELAOLJLP.ReadInt64();
				break;
			case 34u:
				OKHCHJEIJDH = NJLELAOLJLP.ReadString();
				break;
			case 40u:
			case 42u:
				DBNEBOAKDFD.AddEntriesFrom(NJLELAOLJLP, POOBKHIHFEF);
				break;
			case 48u:
				JCLDKNJPPPF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CNOGLFDCHIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MJHJPAEOLMP != 0)
			{
				MJHJPAEOLMP = FAGMGGJEEDO.MJHJPAEOLMP;
			}
			if (FAGMGGJEEDO.DHACAOLMDJO != 0)
			{
				DHACAOLMDJO = FAGMGGJEEDO.DHACAOLMDJO;
			}
			if (FAGMGGJEEDO.EAFGFACGJOP != 0L)
			{
				EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
			}
			if (FAGMGGJEEDO.OKHCHJEIJDH.Length != 0)
			{
				OKHCHJEIJDH = FAGMGGJEEDO.OKHCHJEIJDH;
			}
			DBNEBOAKDFD.Add(FAGMGGJEEDO.DBNEBOAKDFD);
			if (FAGMGGJEEDO.JCLDKNJPPPF != 0)
			{
				JCLDKNJPPPF = FAGMGGJEEDO.JCLDKNJPPPF;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MJHJPAEOLMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJHJPAEOLMP);
		}
		if (DHACAOLMDJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHACAOLMDJO);
		}
		if (EAFGFACGJOP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EAFGFACGJOP);
		}
		if (OKHCHJEIJDH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OKHCHJEIJDH);
		}
		num += DBNEBOAKDFD.CalculateSize(POOBKHIHFEF);
		if (JCLDKNJPPPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JCLDKNJPPPF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MJHJPAEOLMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MJHJPAEOLMP);
		}
		if (DHACAOLMDJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DHACAOLMDJO);
		}
		if (EAFGFACGJOP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(EAFGFACGJOP);
		}
		if (OKHCHJEIJDH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(OKHCHJEIJDH);
		}
		DBNEBOAKDFD.WriteTo(PIDKCNDGKEF, POOBKHIHFEF);
		if (JCLDKNJPPPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JCLDKNJPPPF);
		}
	}
}
