using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JNFMDMPPKID : FNJFJGIKAEC, IMessage<JNFMDMPPKID>, IMessage, IEquatable<JNFMDMPPKID>, IDeepCloneable<JNFMDMPPKID>
{
	private static readonly MessageParser<JNFMDMPPKID> MMNJJHHIGGP = new MessageParser<JNFMDMPPKID>(() => new JNFMDMPPKID());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FGHBIEJGPAL = 2;

	private JPKBLHJDOAI PNAEENDMOFE;

	public const int IIEGANDHCJD = 3;

	private JPKBLHJDOAI DIMFGAGPPMD;

	[DebuggerNonUserCode]
	public static MessageParser<JNFMDMPPKID> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Avg3DContentReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI NGKDJOAJPGD
	{
		get
		{
			return PNAEENDMOFE;
		}
		set
		{
			PNAEENDMOFE = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI IEDPPDDCBBP
	{
		get
		{
			return DIMFGAGPPMD;
		}
		set
		{
			DIMFGAGPPMD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI FCMKJABEDAA => NGKDJOAJPGD;

	public JPKBLHJDOAI GACIOBIDCLC => IEDPPDDCBBP;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PNAEENDMOFE != null)
		{
			num ^= NGKDJOAJPGD.GetHashCode();
		}
		if (DIMFGAGPPMD != null)
		{
			num ^= IEDPPDDCBBP.GetHashCode();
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
		if (PNAEENDMOFE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NGKDJOAJPGD);
		}
		if (DIMFGAGPPMD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IEDPPDDCBBP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JNFMDMPPKID);
	}

	[DebuggerNonUserCode]
	public bool Equals(JNFMDMPPKID FAGMGGJEEDO)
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
		if (!object.Equals(NGKDJOAJPGD, FAGMGGJEEDO.NGKDJOAJPGD))
		{
			return false;
		}
		if (!object.Equals(IEDPPDDCBBP, FAGMGGJEEDO.IEDPPDDCBBP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public JNFMDMPPKID(JNFMDMPPKID FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NGKDJOAJPGD = ((FAGMGGJEEDO.PNAEENDMOFE != null) ? FAGMGGJEEDO.NGKDJOAJPGD.Clone() : null);
		IEDPPDDCBBP = ((FAGMGGJEEDO.DIMFGAGPPMD != null) ? FAGMGGJEEDO.IEDPPDDCBBP.Clone() : null);
	}

	[DebuggerNonUserCode]
	public JNFMDMPPKID Clone()
	{
		return new JNFMDMPPKID(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JNFMDMPPKID FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.PNAEENDMOFE != null)
		{
			if (PNAEENDMOFE == null)
			{
				PNAEENDMOFE = new JPKBLHJDOAI();
			}
			NGKDJOAJPGD.MergeFrom(FAGMGGJEEDO.NGKDJOAJPGD);
		}
		if (FAGMGGJEEDO.DIMFGAGPPMD != null)
		{
			if (DIMFGAGPPMD == null)
			{
				DIMFGAGPPMD = new JPKBLHJDOAI();
			}
			IEDPPDDCBBP.MergeFrom(FAGMGGJEEDO.IEDPPDDCBBP);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				if (PNAEENDMOFE == null)
				{
					PNAEENDMOFE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PNAEENDMOFE);
				break;
			case 26u:
				if (DIMFGAGPPMD == null)
				{
					DIMFGAGPPMD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DIMFGAGPPMD);
				break;
			}
		}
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
		if (PNAEENDMOFE != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(NGKDJOAJPGD);
		}
		if (DIMFGAGPPMD != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(IEDPPDDCBBP);
		}
	}

	[DebuggerNonUserCode]
	public JNFMDMPPKID()
	{
	}
}
