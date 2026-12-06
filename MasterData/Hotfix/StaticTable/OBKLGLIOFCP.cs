using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OBKLGLIOFCP : FNJFJGIKAEC, IMessage<OBKLGLIOFCP>, IMessage, IEquatable<OBKLGLIOFCP>, IDeepCloneable<OBKLGLIOFCP>
{
	private static readonly MessageParser<OBKLGLIOFCP> MMNJJHHIGGP = new MessageParser<OBKLGLIOFCP>(() => new OBKLGLIOFCP());

	public const int JDFKAMGBOHC = 1;

	private uint KINJNDGLMJN;

	public const int LDMPLCGOBME = 2;

	private JPKBLHJDOAI OHMKBPPEJLH;

	public const int PCHLMNLGBKN = 3;

	private uint FNMMNCDKKPG;

	[DebuggerNonUserCode]
	public static MessageParser<OBKLGLIOFCP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeDropDescReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NEIPFNHOGOE
	{
		get
		{
			return KINJNDGLMJN;
		}
		set
		{
			KINJNDGLMJN = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NEGHKNBMFOD
	{
		get
		{
			return OHMKBPPEJLH;
		}
		set
		{
			OHMKBPPEJLH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MHMJKIFABPO
	{
		get
		{
			return FNMMNCDKKPG;
		}
		set
		{
			FNMMNCDKKPG = value;
		}
	}

	public uint IPCEOILOHLK => NEIPFNHOGOE;

	public JPKBLHJDOAI JMDNDOGAFAL => NEGHKNBMFOD;

	public uint CPNDIOJHFHB => MHMJKIFABPO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public OBKLGLIOFCP(OBKLGLIOFCP FAGMGGJEEDO)
		: this()
	{
		KINJNDGLMJN = FAGMGGJEEDO.KINJNDGLMJN;
		NEGHKNBMFOD = ((FAGMGGJEEDO.OHMKBPPEJLH != null) ? FAGMGGJEEDO.NEGHKNBMFOD.Clone() : null);
		FNMMNCDKKPG = FAGMGGJEEDO.FNMMNCDKKPG;
	}

	[DebuggerNonUserCode]
	public OBKLGLIOFCP Clone()
	{
		return new OBKLGLIOFCP(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NEIPFNHOGOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEIPFNHOGOE);
		}
		if (OHMKBPPEJLH != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(NEGHKNBMFOD);
		}
		if (MHMJKIFABPO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MHMJKIFABPO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NEIPFNHOGOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEIPFNHOGOE);
		}
		if (OHMKBPPEJLH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NEGHKNBMFOD);
		}
		if (MHMJKIFABPO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHMJKIFABPO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBKLGLIOFCP);
	}

	public override long GetID()
	{
		return NEIPFNHOGOE;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEIPFNHOGOE != 0)
		{
			num ^= NEIPFNHOGOE.GetHashCode();
		}
		if (OHMKBPPEJLH != null)
		{
			num ^= NEGHKNBMFOD.GetHashCode();
		}
		if (MHMJKIFABPO != 0)
		{
			num ^= MHMJKIFABPO.GetHashCode();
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
				NEIPFNHOGOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (OHMKBPPEJLH == null)
				{
					OHMKBPPEJLH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OHMKBPPEJLH);
				break;
			case 24u:
				MHMJKIFABPO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OBKLGLIOFCP()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OBKLGLIOFCP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NEIPFNHOGOE != 0)
		{
			NEIPFNHOGOE = FAGMGGJEEDO.NEIPFNHOGOE;
		}
		if (FAGMGGJEEDO.OHMKBPPEJLH != null)
		{
			if (OHMKBPPEJLH == null)
			{
				OHMKBPPEJLH = new JPKBLHJDOAI();
			}
			NEGHKNBMFOD.MergeFrom(FAGMGGJEEDO.NEGHKNBMFOD);
		}
		if (FAGMGGJEEDO.MHMJKIFABPO != 0)
		{
			MHMJKIFABPO = FAGMGGJEEDO.MHMJKIFABPO;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OBKLGLIOFCP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEIPFNHOGOE != FAGMGGJEEDO.NEIPFNHOGOE)
		{
			return false;
		}
		if (!object.Equals(NEGHKNBMFOD, FAGMGGJEEDO.NEGHKNBMFOD))
		{
			return false;
		}
		if (MHMJKIFABPO != FAGMGGJEEDO.MHMJKIFABPO)
		{
			return false;
		}
		return true;
	}
}
