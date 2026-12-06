using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DLCIJELKEBM : FNJFJGIKAEC, IMessage<DLCIJELKEBM>, IMessage, IEquatable<DLCIJELKEBM>, IDeepCloneable<DLCIJELKEBM>
{
	private static readonly MessageParser<DLCIJELKEBM> MMNJJHHIGGP = new MessageParser<DLCIJELKEBM>(() => new DLCIJELKEBM());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int MMCABONCJLH = 2;

	private uint LCFNDCBLCGL;

	public const int PCBDGBFMMNA = 3;

	private string NMMLKALPPDO = "";

	public const int KHJLDEGMBPK = 4;

	private string NONADLJIBJH = "";

	[DebuggerNonUserCode]
	public static MessageParser<DLCIJELKEBM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessSelectTargetReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int BJHIGAPDGBP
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
	public uint GPKFJNBHPEA
	{
		get
		{
			return LCFNDCBLCGL;
		}
		set
		{
			LCFNDCBLCGL = value;
		}
	}

	[DebuggerNonUserCode]
	public string MLOGMAKDOEA
	{
		get
		{
			return NMMLKALPPDO;
		}
		set
		{
			NMMLKALPPDO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NIBPJNFAFLJ => GPKFJNBHPEA;

	public string BBIDFCCAKMM => MLOGMAKDOEA;

	public string HDLBLNMJEIF => IEHIOEDNFAH;

	[DebuggerNonUserCode]
	public bool Equals(DLCIJELKEBM FAGMGGJEEDO)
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
		if (GPKFJNBHPEA != FAGMGGJEEDO.GPKFJNBHPEA)
		{
			return false;
		}
		if (MLOGMAKDOEA != FAGMGGJEEDO.MLOGMAKDOEA)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DLCIJELKEBM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GPKFJNBHPEA != 0)
			{
				GPKFJNBHPEA = FAGMGGJEEDO.GPKFJNBHPEA;
			}
			if (FAGMGGJEEDO.MLOGMAKDOEA.Length != 0)
			{
				MLOGMAKDOEA = FAGMGGJEEDO.MLOGMAKDOEA;
			}
			if (FAGMGGJEEDO.IEHIOEDNFAH.Length != 0)
			{
				IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
			}
		}
	}

	[DebuggerNonUserCode]
	public DLCIJELKEBM()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GPKFJNBHPEA != 0)
		{
			num ^= GPKFJNBHPEA.GetHashCode();
		}
		if (MLOGMAKDOEA.Length != 0)
		{
			num ^= MLOGMAKDOEA.GetHashCode();
		}
		if (IEHIOEDNFAH.Length != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DLCIJELKEBM Clone()
	{
		return new DLCIJELKEBM(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHIGAPDGBP);
		}
		if (GPKFJNBHPEA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPKFJNBHPEA);
		}
		if (MLOGMAKDOEA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MLOGMAKDOEA);
		}
		if (IEHIOEDNFAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IEHIOEDNFAH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BJHIGAPDGBP);
		}
		if (GPKFJNBHPEA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GPKFJNBHPEA);
		}
		if (MLOGMAKDOEA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MLOGMAKDOEA);
		}
		if (IEHIOEDNFAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(IEHIOEDNFAH);
		}
	}

	[DebuggerNonUserCode]
	public DLCIJELKEBM(DLCIJELKEBM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LCFNDCBLCGL = FAGMGGJEEDO.LCFNDCBLCGL;
		NMMLKALPPDO = FAGMGGJEEDO.NMMLKALPPDO;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DLCIJELKEBM);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				GPKFJNBHPEA = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				MLOGMAKDOEA = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
