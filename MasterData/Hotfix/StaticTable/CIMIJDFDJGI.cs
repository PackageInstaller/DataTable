using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CIMIJDFDJGI : FNJFJGIKAEC, IMessage<CIMIJDFDJGI>, IMessage, IEquatable<CIMIJDFDJGI>, IDeepCloneable<CIMIJDFDJGI>
{
	private static readonly MessageParser<CIMIJDFDJGI> MMNJJHHIGGP = new MessageParser<CIMIJDFDJGI>(() => new CIMIJDFDJGI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KMOMEHKMLLM = 2;

	private JPKBLHJDOAI LONLPBHGEGL;

	[DebuggerNonUserCode]
	public static MessageParser<CIMIJDFDJGI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDarkovBadgeFilterReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI DBHNGFBALDP
	{
		get
		{
			return LONLPBHGEGL;
		}
		set
		{
			LONLPBHGEGL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI CBEPJNFNONI => DBHNGFBALDP;

	[DebuggerNonUserCode]
	public CIMIJDFDJGI()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CIMIJDFDJGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.LONLPBHGEGL != null)
		{
			if (LONLPBHGEGL == null)
			{
				LONLPBHGEGL = new JPKBLHJDOAI();
			}
			DBHNGFBALDP.MergeFrom(FAGMGGJEEDO.DBHNGFBALDP);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public CIMIJDFDJGI(CIMIJDFDJGI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DBHNGFBALDP = ((FAGMGGJEEDO.LONLPBHGEGL != null) ? FAGMGGJEEDO.DBHNGFBALDP.Clone() : null);
	}

	[DebuggerNonUserCode]
	public CIMIJDFDJGI Clone()
	{
		return new CIMIJDFDJGI(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(CIMIJDFDJGI FAGMGGJEEDO)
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
		if (!object.Equals(DBHNGFBALDP, FAGMGGJEEDO.DBHNGFBALDP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LONLPBHGEGL != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DBHNGFBALDP);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CIMIJDFDJGI);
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
				if (LONLPBHGEGL == null)
				{
					LONLPBHGEGL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LONLPBHGEGL);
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LONLPBHGEGL != null)
		{
			num ^= DBHNGFBALDP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LONLPBHGEGL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DBHNGFBALDP);
		}
		return num;
	}
}
