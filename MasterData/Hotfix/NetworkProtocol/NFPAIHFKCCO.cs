using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NFPAIHFKCCO : IMessage<NFPAIHFKCCO>, IMessage, IEquatable<NFPAIHFKCCO>, IDeepCloneable<NFPAIHFKCCO>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class BMLIILCBEON
	{
		public enum JOJMEBNLOBC
		{
			[OriginalName("op_none")]
			None,
			[OriginalName("op_send")]
			Send
		}
	}

	private static readonly MessageParser<NFPAIHFKCCO> MMNJJHHIGGP = new MessageParser<NFPAIHFKCCO>(() => new NFPAIHFKCCO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JBAAHKGIONN = 1;

	private PLPEFHFMAJH KDJELEKCGPA;

	public const int AFAHGDDEMHD = 2;

	private BMLIILCBEON.JOJMEBNLOBC OHFEHAPNGJM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NFPAIHFKCCO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChannelMessageReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PLPEFHFMAJH KHBLDMLHILE
	{
		get
		{
			return KDJELEKCGPA;
		}
		set
		{
			KDJELEKCGPA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BMLIILCBEON.JOJMEBNLOBC JHOIKBGPPNG
	{
		get
		{
			return OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NFPAIHFKCCO()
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
	public int CalculateSize()
	{
		int num = 0;
		if (KDJELEKCGPA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KHBLDMLHILE);
		}
		if (JHOIKBGPPNG != BMLIILCBEON.JOJMEBNLOBC.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JHOIKBGPPNG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KDJELEKCGPA != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(KHBLDMLHILE);
		}
		if (JHOIKBGPPNG != BMLIILCBEON.JOJMEBNLOBC.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)JHOIKBGPPNG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NFPAIHFKCCO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KDJELEKCGPA != null)
		{
			num ^= KHBLDMLHILE.GetHashCode();
		}
		if (JHOIKBGPPNG != BMLIILCBEON.JOJMEBNLOBC.None)
		{
			num ^= JHOIKBGPPNG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NFPAIHFKCCO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KDJELEKCGPA != null)
		{
			if (KDJELEKCGPA == null)
			{
				KHBLDMLHILE = new PLPEFHFMAJH();
			}
			KHBLDMLHILE.MergeFrom(FAGMGGJEEDO.KHBLDMLHILE);
		}
		if (FAGMGGJEEDO.JHOIKBGPPNG != BMLIILCBEON.JOJMEBNLOBC.None)
		{
			JHOIKBGPPNG = FAGMGGJEEDO.JHOIKBGPPNG;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NFPAIHFKCCO(NFPAIHFKCCO FAGMGGJEEDO)
		: this()
	{
		KDJELEKCGPA = ((FAGMGGJEEDO.KDJELEKCGPA != null) ? FAGMGGJEEDO.KDJELEKCGPA.Clone() : null);
		OHFEHAPNGJM = FAGMGGJEEDO.OHFEHAPNGJM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NFPAIHFKCCO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(KHBLDMLHILE, FAGMGGJEEDO.KHBLDMLHILE))
		{
			return false;
		}
		if (JHOIKBGPPNG != FAGMGGJEEDO.JHOIKBGPPNG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NFPAIHFKCCO Clone()
	{
		return new NFPAIHFKCCO(this);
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
			case 10u:
				if (KDJELEKCGPA == null)
				{
					KHBLDMLHILE = new PLPEFHFMAJH();
				}
				NJLELAOLJLP.ReadMessage(KHBLDMLHILE);
				break;
			case 16u:
				JHOIKBGPPNG = (BMLIILCBEON.JOJMEBNLOBC)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
