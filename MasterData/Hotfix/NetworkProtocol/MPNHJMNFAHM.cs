using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MPNHJMNFAHM : IMessage<MPNHJMNFAHM>, IMessage, IEquatable<MPNHJMNFAHM>, IDeepCloneable<MPNHJMNFAHM>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class BBIAGMADCNB
	{
		public enum MAFOAABCPDG
		{
			[OriginalName("Unknown")]
			Unknown,
			[OriginalName("Teleport")]
			Teleport,
			[OriginalName("Unstuck")]
			Unstuck,
			[OriginalName("Pullback")]
			Pullback,
			[OriginalName("UpDownElevator")]
			UpDownElevator,
			[OriginalName("TeleportElevator")]
			TeleportElevator,
			[OriginalName("TeleportHook")]
			TeleportHook
		}
	}

	private static readonly MessageParser<MPNHJMNFAHM> MMNJJHHIGGP = new MessageParser<MPNHJMNFAHM>(() => new MPNHJMNFAHM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NCINFPFKICI = 1;

	private BNDOBNBJFBP JIOBJNKOKNA;

	public const int HOACFIIJANL = 2;

	private BBIAGMADCNB.MAFOAABCPDG IFDIDKAAOJG;

	public const int EADPNDDKOHG = 3;

	private uint CIBLGMJFGOJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MPNHJMNFAHM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BNDOBNBJFBP BMPKMJAHGJB
	{
		get
		{
			return JIOBJNKOKNA;
		}
		set
		{
			JIOBJNKOKNA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BBIAGMADCNB.MAFOAABCPDG MAAHNFPPCKM
	{
		get
		{
			return IFDIDKAAOJG;
		}
		set
		{
			IFDIDKAAOJG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ALHOPKBCBDP
	{
		get
		{
			return CIBLGMJFGOJ;
		}
		set
		{
			CIBLGMJFGOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JIOBJNKOKNA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BMPKMJAHGJB);
		}
		if (MAAHNFPPCKM != BBIAGMADCNB.MAFOAABCPDG.Unknown)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MAAHNFPPCKM);
		}
		if (ALHOPKBCBDP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ALHOPKBCBDP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MPNHJMNFAHM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MPNHJMNFAHM Clone()
	{
		return new MPNHJMNFAHM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JIOBJNKOKNA != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(BMPKMJAHGJB);
		}
		if (MAAHNFPPCKM != BBIAGMADCNB.MAFOAABCPDG.Unknown)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)MAAHNFPPCKM);
		}
		if (ALHOPKBCBDP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ALHOPKBCBDP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MPNHJMNFAHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JIOBJNKOKNA != null)
		{
			if (JIOBJNKOKNA == null)
			{
				BMPKMJAHGJB = new BNDOBNBJFBP();
			}
			BMPKMJAHGJB.MergeFrom(FAGMGGJEEDO.BMPKMJAHGJB);
		}
		if (FAGMGGJEEDO.MAAHNFPPCKM != BBIAGMADCNB.MAFOAABCPDG.Unknown)
		{
			MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
		}
		if (FAGMGGJEEDO.ALHOPKBCBDP != 0)
		{
			ALHOPKBCBDP = FAGMGGJEEDO.ALHOPKBCBDP;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MPNHJMNFAHM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MPNHJMNFAHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(BMPKMJAHGJB, FAGMGGJEEDO.BMPKMJAHGJB))
		{
			return false;
		}
		if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
		{
			return false;
		}
		if (ALHOPKBCBDP != FAGMGGJEEDO.ALHOPKBCBDP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 10u:
				if (JIOBJNKOKNA == null)
				{
					BMPKMJAHGJB = new BNDOBNBJFBP();
				}
				NJLELAOLJLP.ReadMessage(BMPKMJAHGJB);
				break;
			case 16u:
				MAAHNFPPCKM = (BBIAGMADCNB.MAFOAABCPDG)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				ALHOPKBCBDP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JIOBJNKOKNA != null)
		{
			num ^= BMPKMJAHGJB.GetHashCode();
		}
		if (MAAHNFPPCKM != BBIAGMADCNB.MAFOAABCPDG.Unknown)
		{
			num ^= MAAHNFPPCKM.GetHashCode();
		}
		if (ALHOPKBCBDP != 0)
		{
			num ^= ALHOPKBCBDP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MPNHJMNFAHM(MPNHJMNFAHM FAGMGGJEEDO)
		: this()
	{
		JIOBJNKOKNA = ((FAGMGGJEEDO.JIOBJNKOKNA != null) ? FAGMGGJEEDO.JIOBJNKOKNA.Clone() : null);
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		CIBLGMJFGOJ = FAGMGGJEEDO.CIBLGMJFGOJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
