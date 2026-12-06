using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IBIABCEBMNP : IMessage<IBIABCEBMNP>, IMessage, IEquatable<IBIABCEBMNP>, IDeepCloneable<IBIABCEBMNP>, IBufferMessage
{
	private static readonly MessageParser<IBIABCEBMNP> MMNJJHHIGGP = new MessageParser<IBIABCEBMNP>(() => new IBIABCEBMNP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MAMNEIALNKB = 2;

	private uint ILCDGPONEOM;

	public const int ABMDICMGCOI = 3;

	private ulong MIHNGLDMDBD;

	public const int DOBONPOHPKE = 4;

	private long OLGEKMIJDJJ;

	public const int LJBIJJGOFLL = 5;

	private long OMAJABJDNOB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IBIABCEBMNP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ChatReflection.Descriptor.MessageTypes.get_Item(7);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GMMNKMFODDK
	{
		get
		{
			return ILCDGPONEOM;
		}
		set
		{
			ILCDGPONEOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong MFJLEDDOPPL
	{
		get
		{
			return MIHNGLDMDBD;
		}
		set
		{
			MIHNGLDMDBD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long OLFFCCHBKAN
	{
		get
		{
			return OLGEKMIJDJJ;
		}
		set
		{
			OLGEKMIJDJJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OLHCEDOOEKK
	{
		get
		{
			return OMAJABJDNOB;
		}
		set
		{
			OMAJABJDNOB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GMMNKMFODDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMMNKMFODDK);
		}
		if (MFJLEDDOPPL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MFJLEDDOPPL);
		}
		if (OLFFCCHBKAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		if (OLHCEDOOEKK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLHCEDOOEKK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IBIABCEBMNP()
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
		if (GMMNKMFODDK != 0)
		{
			num ^= GMMNKMFODDK.GetHashCode();
		}
		if (MFJLEDDOPPL != 0L)
		{
			num ^= MFJLEDDOPPL.GetHashCode();
		}
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (OLHCEDOOEKK != 0L)
		{
			num ^= OLHCEDOOEKK.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IBIABCEBMNP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GMMNKMFODDK != FAGMGGJEEDO.GMMNKMFODDK)
		{
			return false;
		}
		if (MFJLEDDOPPL != FAGMGGJEEDO.MFJLEDDOPPL)
		{
			return false;
		}
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (OLHCEDOOEKK != FAGMGGJEEDO.OLHCEDOOEKK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IBIABCEBMNP(IBIABCEBMNP FAGMGGJEEDO)
		: this()
	{
		ILCDGPONEOM = FAGMGGJEEDO.ILCDGPONEOM;
		MIHNGLDMDBD = FAGMGGJEEDO.MIHNGLDMDBD;
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		OMAJABJDNOB = FAGMGGJEEDO.OMAJABJDNOB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
			case 16u:
				GMMNKMFODDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MFJLEDDOPPL = NJLELAOLJLP.ReadUInt64();
				break;
			case 32u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				OLHCEDOOEKK = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IBIABCEBMNP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GMMNKMFODDK != 0)
			{
				GMMNKMFODDK = FAGMGGJEEDO.GMMNKMFODDK;
			}
			if (FAGMGGJEEDO.MFJLEDDOPPL != 0L)
			{
				MFJLEDDOPPL = FAGMGGJEEDO.MFJLEDDOPPL;
			}
			if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
			{
				OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
			}
			if (FAGMGGJEEDO.OLHCEDOOEKK != 0L)
			{
				OLHCEDOOEKK = FAGMGGJEEDO.OLHCEDOOEKK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IBIABCEBMNP Clone()
	{
		return new IBIABCEBMNP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBIABCEBMNP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GMMNKMFODDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GMMNKMFODDK);
		}
		if (MFJLEDDOPPL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(MFJLEDDOPPL);
		}
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (OLHCEDOOEKK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(OLHCEDOOEKK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
