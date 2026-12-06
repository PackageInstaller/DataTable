using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class JIHPGLDJGIL : IMessage<JIHPGLDJGIL>, IMessage, IEquatable<JIHPGLDJGIL>, IDeepCloneable<JIHPGLDJGIL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JIHPGLDJGIL> MMNJJHHIGGP = new MessageParser<JIHPGLDJGIL>(() => new JIHPGLDJGIL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BOGOBLIEHNH = 1;

	private JLDADOPBPLH.NHDDLPFOEMK.BDFFPHHFJCI IIJNKJNAEBA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JIHPGLDJGIL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(16);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JLDADOPBPLH.NHDDLPFOEMK.BDFFPHHFJCI IPDLJHFJDII
	{
		get
		{
			return IIJNKJNAEBA;
		}
		set
		{
			IIJNKJNAEBA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JIHPGLDJGIL Clone()
	{
		return new JIHPGLDJGIL(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 12442u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IIJNKJNAEBA != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(IPDLJHFJDII);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JIHPGLDJGIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(IPDLJHFJDII, FAGMGGJEEDO.IPDLJHFJDII))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JIHPGLDJGIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IIJNKJNAEBA != null)
		{
			if (IIJNKJNAEBA == null)
			{
				IPDLJHFJDII = new JLDADOPBPLH.NHDDLPFOEMK.BDFFPHHFJCI();
			}
			IPDLJHFJDII.MergeFrom(FAGMGGJEEDO.IPDLJHFJDII);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IIJNKJNAEBA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IPDLJHFJDII);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JIHPGLDJGIL()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIHPGLDJGIL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JIHPGLDJGIL(JIHPGLDJGIL FAGMGGJEEDO)
		: this()
	{
		IIJNKJNAEBA = ((FAGMGGJEEDO.IIJNKJNAEBA != null) ? FAGMGGJEEDO.IIJNKJNAEBA.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IIJNKJNAEBA != null)
		{
			num ^= IPDLJHFJDII.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
			if (IIJNKJNAEBA == null)
			{
				IPDLJHFJDII = new JLDADOPBPLH.NHDDLPFOEMK.BDFFPHHFJCI();
			}
			NJLELAOLJLP.ReadMessage(IPDLJHFJDII);
		}
	}
}
