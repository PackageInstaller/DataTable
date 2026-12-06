using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FFMPPACFNIL : FNJFJGIKAEC, IMessage<FFMPPACFNIL>, IMessage, IEquatable<FFMPPACFNIL>, IDeepCloneable<FFMPPACFNIL>
{
	private static readonly MessageParser<FFMPPACFNIL> MMNJJHHIGGP = new MessageParser<FFMPPACFNIL>(() => new FFMPPACFNIL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LLOFOFEMJGK = 2;

	private uint CANGHGPKEPC;

	public const int OFHLGFBCOEN = 3;

	private uint FKKAMCGOCHD;

	public const int DAPEFGPHENL = 4;

	private uint CNHGDMPNHAH;

	[DebuggerNonUserCode]
	public static MessageParser<FFMPPACFNIL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsRecoverReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint AAEKONDKLLI
	{
		get
		{
			return CANGHGPKEPC;
		}
		set
		{
			CANGHGPKEPC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LCGKCLFGIBA
	{
		get
		{
			return FKKAMCGOCHD;
		}
		set
		{
			FKKAMCGOCHD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GJFCJGGJDFM
	{
		get
		{
			return CNHGDMPNHAH;
		}
		set
		{
			CNHGDMPNHAH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OOEAGNIJKMA => AAEKONDKLLI;

	public uint NMLGCEJMIKH => LCGKCLFGIBA;

	public uint GKAOIJPACNM => GJFCJGGJDFM;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (AAEKONDKLLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AAEKONDKLLI);
		}
		if (LCGKCLFGIBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LCGKCLFGIBA);
		}
		if (GJFCJGGJDFM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GJFCJGGJDFM);
		}
		return num;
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
	public FFMPPACFNIL(FFMPPACFNIL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CANGHGPKEPC = FAGMGGJEEDO.CANGHGPKEPC;
		FKKAMCGOCHD = FAGMGGJEEDO.FKKAMCGOCHD;
		CNHGDMPNHAH = FAGMGGJEEDO.CNHGDMPNHAH;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AAEKONDKLLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AAEKONDKLLI);
		}
		if (LCGKCLFGIBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LCGKCLFGIBA);
		}
		if (GJFCJGGJDFM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GJFCJGGJDFM);
		}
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
				AAEKONDKLLI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LCGKCLFGIBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GJFCJGGJDFM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FFMPPACFNIL Clone()
	{
		return new FFMPPACFNIL(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (AAEKONDKLLI != 0)
		{
			num ^= AAEKONDKLLI.GetHashCode();
		}
		if (LCGKCLFGIBA != 0)
		{
			num ^= LCGKCLFGIBA.GetHashCode();
		}
		if (GJFCJGGJDFM != 0)
		{
			num ^= GJFCJGGJDFM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(FFMPPACFNIL FAGMGGJEEDO)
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
		if (AAEKONDKLLI != FAGMGGJEEDO.AAEKONDKLLI)
		{
			return false;
		}
		if (LCGKCLFGIBA != FAGMGGJEEDO.LCGKCLFGIBA)
		{
			return false;
		}
		if (GJFCJGGJDFM != FAGMGGJEEDO.GJFCJGGJDFM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FFMPPACFNIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.AAEKONDKLLI != 0)
			{
				AAEKONDKLLI = FAGMGGJEEDO.AAEKONDKLLI;
			}
			if (FAGMGGJEEDO.LCGKCLFGIBA != 0)
			{
				LCGKCLFGIBA = FAGMGGJEEDO.LCGKCLFGIBA;
			}
			if (FAGMGGJEEDO.GJFCJGGJDFM != 0)
			{
				GJFCJGGJDFM = FAGMGGJEEDO.GJFCJGGJDFM;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FFMPPACFNIL);
	}

	[DebuggerNonUserCode]
	public FFMPPACFNIL()
	{
	}
}
