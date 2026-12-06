using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DBHBEODLNHM : IMessage<DBHBEODLNHM>, IMessage, IEquatable<DBHBEODLNHM>, IDeepCloneable<DBHBEODLNHM>, IBufferMessage
{
	private static readonly MessageParser<DBHBEODLNHM> MMNJJHHIGGP = new MessageParser<DBHBEODLNHM>(() => new DBHBEODLNHM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CDMDIOLBCIF = 1;

	private uint BHGCLFCOJDO;

	public const int ADPDJHAPKEB = 2;

	private NJEDNGHNLKB OCFEFLMNFDH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DBHBEODLNHM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(28);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DMPHBCMIKDG
	{
		get
		{
			return BHGCLFCOJDO;
		}
		set
		{
			BHGCLFCOJDO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NJEDNGHNLKB BBIPLPPPFFN
	{
		get
		{
			return OCFEFLMNFDH;
		}
		set
		{
			OCFEFLMNFDH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DBHBEODLNHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.DMPHBCMIKDG != 0)
		{
			DMPHBCMIKDG = FAGMGGJEEDO.DMPHBCMIKDG;
		}
		if (FAGMGGJEEDO.OCFEFLMNFDH != null)
		{
			if (OCFEFLMNFDH == null)
			{
				BBIPLPPPFFN = new NJEDNGHNLKB();
			}
			BBIPLPPPFFN.MergeFrom(FAGMGGJEEDO.BBIPLPPPFFN);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DBHBEODLNHM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DBHBEODLNHM Clone()
	{
		return new DBHBEODLNHM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DBHBEODLNHM()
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
	public DBHBEODLNHM(DBHBEODLNHM FAGMGGJEEDO)
		: this()
	{
		BHGCLFCOJDO = FAGMGGJEEDO.BHGCLFCOJDO;
		OCFEFLMNFDH = ((FAGMGGJEEDO.OCFEFLMNFDH != null) ? FAGMGGJEEDO.OCFEFLMNFDH.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (DMPHBCMIKDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMPHBCMIKDG);
		}
		if (OCFEFLMNFDH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BBIPLPPPFFN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DBHBEODLNHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DMPHBCMIKDG != FAGMGGJEEDO.DMPHBCMIKDG)
		{
			return false;
		}
		if (!object.Equals(BBIPLPPPFFN, FAGMGGJEEDO.BBIPLPPPFFN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DMPHBCMIKDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DMPHBCMIKDG);
		}
		if (OCFEFLMNFDH != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BBIPLPPPFFN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				DMPHBCMIKDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (OCFEFLMNFDH == null)
				{
					BBIPLPPPFFN = new NJEDNGHNLKB();
				}
				NJLELAOLJLP.ReadMessage(BBIPLPPPFFN);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DMPHBCMIKDG != 0)
		{
			num ^= DMPHBCMIKDG.GetHashCode();
		}
		if (OCFEFLMNFDH != null)
		{
			num ^= BBIPLPPPFFN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
