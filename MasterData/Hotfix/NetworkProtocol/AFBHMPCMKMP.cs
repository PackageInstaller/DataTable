using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AFBHMPCMKMP : IMessage<AFBHMPCMKMP>, IMessage, IEquatable<AFBHMPCMKMP>, IDeepCloneable<AFBHMPCMKMP>, IBufferMessage
{
	private static readonly MessageParser<AFBHMPCMKMP> MMNJJHHIGGP = new MessageParser<AFBHMPCMKMP>(() => new AFBHMPCMKMP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int COFKAKMLFGO = 1;

	private MHKHOABNEPG PBJMDGGFMAC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AFBHMPCMKMP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(25);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MHKHOABNEPG PPKCPCNMHNA
	{
		get
		{
			return PBJMDGGFMAC;
		}
		set
		{
			PBJMDGGFMAC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AFBHMPCMKMP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PBJMDGGFMAC != null)
		{
			if (PBJMDGGFMAC == null)
			{
				PPKCPCNMHNA = new MHKHOABNEPG();
			}
			PPKCPCNMHNA.MergeFrom(FAGMGGJEEDO.PPKCPCNMHNA);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PBJMDGGFMAC != null)
		{
			num ^= PPKCPCNMHNA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFBHMPCMKMP(AFBHMPCMKMP FAGMGGJEEDO)
		: this()
	{
		PBJMDGGFMAC = ((FAGMGGJEEDO.PBJMDGGFMAC != null) ? FAGMGGJEEDO.PBJMDGGFMAC.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PBJMDGGFMAC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PPKCPCNMHNA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFBHMPCMKMP Clone()
	{
		return new AFBHMPCMKMP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFBHMPCMKMP()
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
	public bool Equals(AFBHMPCMKMP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(PPKCPCNMHNA, FAGMGGJEEDO.PPKCPCNMHNA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PBJMDGGFMAC != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(PPKCPCNMHNA);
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
		return Equals(FAGMGGJEEDO as AFBHMPCMKMP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				continue;
			}
			if (PBJMDGGFMAC == null)
			{
				PPKCPCNMHNA = new MHKHOABNEPG();
			}
			NJLELAOLJLP.ReadMessage(PPKCPCNMHNA);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
