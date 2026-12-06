using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GCAMDDBFMEA : IMessage<GCAMDDBFMEA>, IMessage, IEquatable<GCAMDDBFMEA>, IDeepCloneable<GCAMDDBFMEA>, IBufferMessage
{
	private static readonly MessageParser<GCAMDDBFMEA> MMNJJHHIGGP = new MessageParser<GCAMDDBFMEA>(() => new GCAMDDBFMEA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JCFPCDNHBNF = 2;

	private long FPBBNPDAMLI;

	public const int ABMGFBMCKHJ = 3;

	private uint BEKJLMBEMCP;

	public const int ENKMOCDLFKC = 4;

	private uint LFBCEIEGNOB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GCAMDDBFMEA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NoticeReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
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
	[GeneratedCode("protoc", null)]
	public long JGBOPJGLHIM
	{
		get
		{
			return FPBBNPDAMLI;
		}
		set
		{
			FPBBNPDAMLI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NBJEHICDHHH
	{
		get
		{
			return BEKJLMBEMCP;
		}
		set
		{
			BEKJLMBEMCP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KIJOOEOGJEA
	{
		get
		{
			return LFBCEIEGNOB;
		}
		set
		{
			LFBCEIEGNOB = value;
		}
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
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JGBOPJGLHIM = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				NBJEHICDHHH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KIJOOEOGJEA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCAMDDBFMEA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GCAMDDBFMEA FAGMGGJEEDO)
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
		if (JGBOPJGLHIM != FAGMGGJEEDO.JGBOPJGLHIM)
		{
			return false;
		}
		if (NBJEHICDHHH != FAGMGGJEEDO.NBJEHICDHHH)
		{
			return false;
		}
		if (KIJOOEOGJEA != FAGMGGJEEDO.KIJOOEOGJEA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JGBOPJGLHIM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JGBOPJGLHIM);
		}
		if (NBJEHICDHHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NBJEHICDHHH);
		}
		if (KIJOOEOGJEA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KIJOOEOGJEA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GCAMDDBFMEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JGBOPJGLHIM != 0L)
			{
				JGBOPJGLHIM = FAGMGGJEEDO.JGBOPJGLHIM;
			}
			if (FAGMGGJEEDO.NBJEHICDHHH != 0)
			{
				NBJEHICDHHH = FAGMGGJEEDO.NBJEHICDHHH;
			}
			if (FAGMGGJEEDO.KIJOOEOGJEA != 0)
			{
				KIJOOEOGJEA = FAGMGGJEEDO.KIJOOEOGJEA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GCAMDDBFMEA(GCAMDDBFMEA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FPBBNPDAMLI = FAGMGGJEEDO.FPBBNPDAMLI;
		BEKJLMBEMCP = FAGMGGJEEDO.BEKJLMBEMCP;
		LFBCEIEGNOB = FAGMGGJEEDO.LFBCEIEGNOB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GCAMDDBFMEA()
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GCAMDDBFMEA Clone()
	{
		return new GCAMDDBFMEA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JGBOPJGLHIM != 0L)
		{
			num ^= JGBOPJGLHIM.GetHashCode();
		}
		if (NBJEHICDHHH != 0)
		{
			num ^= NBJEHICDHHH.GetHashCode();
		}
		if (KIJOOEOGJEA != 0)
		{
			num ^= KIJOOEOGJEA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JGBOPJGLHIM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(JGBOPJGLHIM);
		}
		if (NBJEHICDHHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NBJEHICDHHH);
		}
		if (KIJOOEOGJEA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KIJOOEOGJEA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
