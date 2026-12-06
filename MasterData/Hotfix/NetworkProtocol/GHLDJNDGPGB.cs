using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GHLDJNDGPGB : IMessage<GHLDJNDGPGB>, IMessage, IEquatable<GHLDJNDGPGB>, IDeepCloneable<GHLDJNDGPGB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GHLDJNDGPGB> MMNJJHHIGGP = new MessageParser<GHLDJNDGPGB>(() => new GHLDJNDGPGB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FJHEECPKJNM = 1;

	private uint HDCIOLPDFHA;

	public const int CGGCFJMJHME = 2;

	private uint MHFLBMJHHJH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GHLDJNDGPGB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SupportTeamReflection.Descriptor.MessageTypes.get_Item(43);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NDHHHODGIKA
	{
		get
		{
			return HDCIOLPDFHA;
		}
		set
		{
			HDCIOLPDFHA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AIMDNAIKMHH
	{
		get
		{
			return MHFLBMJHHJH;
		}
		set
		{
			MHFLBMJHHJH = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 22086u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GHLDJNDGPGB(GHLDJNDGPGB FAGMGGJEEDO)
		: this()
	{
		HDCIOLPDFHA = FAGMGGJEEDO.HDCIOLPDFHA;
		MHFLBMJHHJH = FAGMGGJEEDO.MHFLBMJHHJH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GHLDJNDGPGB Clone()
	{
		return new GHLDJNDGPGB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NDHHHODGIKA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NDHHHODGIKA);
		}
		if (AIMDNAIKMHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AIMDNAIKMHH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GHLDJNDGPGB()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (NDHHHODGIKA != 0)
		{
			num ^= NDHHHODGIKA.GetHashCode();
		}
		if (AIMDNAIKMHH != 0)
		{
			num ^= AIMDNAIKMHH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NDHHHODGIKA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NDHHHODGIKA);
		}
		if (AIMDNAIKMHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AIMDNAIKMHH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				NDHHHODGIKA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				AIMDNAIKMHH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHLDJNDGPGB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GHLDJNDGPGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NDHHHODGIKA != FAGMGGJEEDO.NDHHHODGIKA)
		{
			return false;
		}
		if (AIMDNAIKMHH != FAGMGGJEEDO.AIMDNAIKMHH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GHLDJNDGPGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NDHHHODGIKA != 0)
			{
				NDHHHODGIKA = FAGMGGJEEDO.NDHHHODGIKA;
			}
			if (FAGMGGJEEDO.AIMDNAIKMHH != 0)
			{
				AIMDNAIKMHH = FAGMGGJEEDO.AIMDNAIKMHH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
