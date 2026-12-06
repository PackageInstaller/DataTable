using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JHODECBDOIH : FNJFJGIKAEC, IMessage<JHODECBDOIH>, IMessage, IEquatable<JHODECBDOIH>, IDeepCloneable<JHODECBDOIH>
{
	private static readonly MessageParser<JHODECBDOIH> MMNJJHHIGGP = new MessageParser<JHODECBDOIH>(() => new JHODECBDOIH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HEJDNPFJAJD = 2;

	private JHCFGJPMEPJ OMGJGEFHFGD;

	public const int ADPNKPMOJBA = 3;

	private uint NCMPPBGHBLJ;

	[DebuggerNonUserCode]
	public static MessageParser<JHODECBDOIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomExamineRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JHCFGJPMEPJ BAAFFGEDLBK
	{
		get
		{
			return OMGJGEFHFGD;
		}
		set
		{
			OMGJGEFHFGD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KEAADGMADJC
	{
		get
		{
			return NCMPPBGHBLJ;
		}
		set
		{
			NCMPPBGHBLJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JHCFGJPMEPJ EMPMEEGDDMO => BAAFFGEDLBK;

	public uint LEEOJJADBJO => KEAADGMADJC;

	[DebuggerNonUserCode]
	public bool Equals(JHODECBDOIH FAGMGGJEEDO)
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
		if (!object.Equals(BAAFFGEDLBK, FAGMGGJEEDO.BAAFFGEDLBK))
		{
			return false;
		}
		if (KEAADGMADJC != FAGMGGJEEDO.KEAADGMADJC)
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
		if (OMGJGEFHFGD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BAAFFGEDLBK);
		}
		if (KEAADGMADJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEAADGMADJC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JHODECBDOIH(JHODECBDOIH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BAAFFGEDLBK = ((FAGMGGJEEDO.OMGJGEFHFGD != null) ? FAGMGGJEEDO.BAAFFGEDLBK.Clone() : null);
		NCMPPBGHBLJ = FAGMGGJEEDO.NCMPPBGHBLJ;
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
				if (OMGJGEFHFGD == null)
				{
					OMGJGEFHFGD = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(OMGJGEFHFGD);
				break;
			case 24u:
				KEAADGMADJC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JHODECBDOIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OMGJGEFHFGD != null)
		{
			if (OMGJGEFHFGD == null)
			{
				OMGJGEFHFGD = new JHCFGJPMEPJ();
			}
			BAAFFGEDLBK.MergeFrom(FAGMGGJEEDO.BAAFFGEDLBK);
		}
		if (FAGMGGJEEDO.KEAADGMADJC != 0)
		{
			KEAADGMADJC = FAGMGGJEEDO.KEAADGMADJC;
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OMGJGEFHFGD != null)
		{
			num ^= BAAFFGEDLBK.GetHashCode();
		}
		if (KEAADGMADJC != 0)
		{
			num ^= KEAADGMADJC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JHODECBDOIH Clone()
	{
		return new JHODECBDOIH(this);
	}

	[DebuggerNonUserCode]
	public JHODECBDOIH()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JHODECBDOIH);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OMGJGEFHFGD != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BAAFFGEDLBK);
		}
		if (KEAADGMADJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KEAADGMADJC);
		}
	}
}
