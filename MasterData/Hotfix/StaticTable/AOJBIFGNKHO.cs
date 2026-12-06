using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AOJBIFGNKHO : FNJFJGIKAEC, IMessage<AOJBIFGNKHO>, IMessage, IEquatable<AOJBIFGNKHO>, IDeepCloneable<AOJBIFGNKHO>
{
	private static readonly MessageParser<AOJBIFGNKHO> MMNJJHHIGGP = new MessageParser<AOJBIFGNKHO>(() => new AOJBIFGNKHO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KPBPJHPFFKC = 2;

	private string PCOIBOBNIIG = "";

	public const int EALCNCDENGB = 3;

	private JPKBLHJDOAI HABPJOCKFPB;

	public const int MIEEFNFPBBG = 4;

	private uint DDDGHDHGIGD;

	[DebuggerNonUserCode]
	public static MessageParser<AOJBIFGNKHO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ServersConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string EADLOKBHADC
	{
		get
		{
			return PCOIBOBNIIG;
		}
		set
		{
			PCOIBOBNIIG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI EKKJMBCPKNB
	{
		get
		{
			return HABPJOCKFPB;
		}
		set
		{
			HABPJOCKFPB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FLDMMCPJJMB
	{
		get
		{
			return DDDGHDHGIGD;
		}
		set
		{
			DDDGHDHGIGD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string NLFKMDLLOLE => EADLOKBHADC;

	public JPKBLHJDOAI JAFFHKENIMD => EKKJMBCPKNB;

	public uint AEPJMKMOPBC => FLDMMCPJJMB;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AOJBIFGNKHO(AOJBIFGNKHO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PCOIBOBNIIG = FAGMGGJEEDO.PCOIBOBNIIG;
		EKKJMBCPKNB = ((FAGMGGJEEDO.HABPJOCKFPB != null) ? FAGMGGJEEDO.EKKJMBCPKNB.Clone() : null);
		DDDGHDHGIGD = FAGMGGJEEDO.DDDGHDHGIGD;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EADLOKBHADC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(EADLOKBHADC);
		}
		if (HABPJOCKFPB != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(EKKJMBCPKNB);
		}
		if (FLDMMCPJJMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FLDMMCPJJMB);
		}
	}

	[DebuggerNonUserCode]
	public AOJBIFGNKHO()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(AOJBIFGNKHO FAGMGGJEEDO)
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
		if (EADLOKBHADC != FAGMGGJEEDO.EADLOKBHADC)
		{
			return false;
		}
		if (!object.Equals(EKKJMBCPKNB, FAGMGGJEEDO.EKKJMBCPKNB))
		{
			return false;
		}
		if (FLDMMCPJJMB != FAGMGGJEEDO.FLDMMCPJJMB)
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
			case 18u:
				EADLOKBHADC = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				if (HABPJOCKFPB == null)
				{
					HABPJOCKFPB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HABPJOCKFPB);
				break;
			case 32u:
				FLDMMCPJJMB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (EADLOKBHADC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EADLOKBHADC);
		}
		if (HABPJOCKFPB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EKKJMBCPKNB);
		}
		if (FLDMMCPJJMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FLDMMCPJJMB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AOJBIFGNKHO Clone()
	{
		return new AOJBIFGNKHO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AOJBIFGNKHO);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (EADLOKBHADC.Length != 0)
		{
			num ^= EADLOKBHADC.GetHashCode();
		}
		if (HABPJOCKFPB != null)
		{
			num ^= EKKJMBCPKNB.GetHashCode();
		}
		if (FLDMMCPJJMB != 0)
		{
			num ^= FLDMMCPJJMB.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AOJBIFGNKHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.EADLOKBHADC.Length != 0)
		{
			EADLOKBHADC = FAGMGGJEEDO.EADLOKBHADC;
		}
		if (FAGMGGJEEDO.HABPJOCKFPB != null)
		{
			if (HABPJOCKFPB == null)
			{
				HABPJOCKFPB = new JPKBLHJDOAI();
			}
			EKKJMBCPKNB.MergeFrom(FAGMGGJEEDO.EKKJMBCPKNB);
		}
		if (FAGMGGJEEDO.FLDMMCPJJMB != 0)
		{
			FLDMMCPJJMB = FAGMGGJEEDO.FLDMMCPJJMB;
		}
	}
}
