using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EEMFKFAFAHK : IMessage<EEMFKFAFAHK>, IMessage, IEquatable<EEMFKFAFAHK>, IDeepCloneable<EEMFKFAFAHK>, IBufferMessage
{
	public enum HGBPNBIKDEJ
	{
		None,
		TsLimit
	}

	private static readonly MessageParser<EEMFKFAFAHK> MMNJJHHIGGP = new MessageParser<EEMFKFAFAHK>(() => new EEMFKFAFAHK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MLCHDEKIDLI = 1;

	private object GBMIEMFFMLF;

	private HGBPNBIKDEJ JAEGDBFEKNN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EEMFKFAFAHK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StorageReflection.Descriptor.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CFIAECPNFOE FFFCOPAFPOO
	{
		get
		{
			if (JAEGDBFEKNN != HGBPNBIKDEJ.TsLimit)
			{
				return null;
			}
			return (CFIAECPNFOE)GBMIEMFFMLF;
		}
		set
		{
			GBMIEMFFMLF = value;
			JAEGDBFEKNN = ((value != null) ? HGBPNBIKDEJ.TsLimit : HGBPNBIKDEJ.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HGBPNBIKDEJ CCBMFNHGAGA => JAEGDBFEKNN;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JAEGDBFEKNN == HGBPNBIKDEJ.TsLimit)
		{
			num ^= FFFCOPAFPOO.GetHashCode();
		}
		num ^= (int)JAEGDBFEKNN;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void PAEMBJGGIEP()
	{
		JAEGDBFEKNN = HGBPNBIKDEJ.None;
		GBMIEMFFMLF = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EEMFKFAFAHK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		HGBPNBIKDEJ hGBPNBIKDEJ = FAGMGGJEEDO.CCBMFNHGAGA;
		if (hGBPNBIKDEJ == HGBPNBIKDEJ.TsLimit)
		{
			if (FFFCOPAFPOO == null)
			{
				FFFCOPAFPOO = new CFIAECPNFOE();
			}
			FFFCOPAFPOO.MergeFrom(FAGMGGJEEDO.FFFCOPAFPOO);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EEMFKFAFAHK(EEMFKFAFAHK FAGMGGJEEDO)
		: this()
	{
		HGBPNBIKDEJ hGBPNBIKDEJ = FAGMGGJEEDO.CCBMFNHGAGA;
		if (hGBPNBIKDEJ == HGBPNBIKDEJ.TsLimit)
		{
			FFFCOPAFPOO = FAGMGGJEEDO.FFFCOPAFPOO.Clone();
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JAEGDBFEKNN == HGBPNBIKDEJ.TsLimit)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FFFCOPAFPOO);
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
		if (JAEGDBFEKNN == HGBPNBIKDEJ.TsLimit)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(FFFCOPAFPOO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EEMFKFAFAHK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(FFFCOPAFPOO, FAGMGGJEEDO.FFFCOPAFPOO))
		{
			return false;
		}
		if (CCBMFNHGAGA != FAGMGGJEEDO.CCBMFNHGAGA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EEMFKFAFAHK()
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
	public EEMFKFAFAHK Clone()
	{
		return new EEMFKFAFAHK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			CFIAECPNFOE cFIAECPNFOE = new CFIAECPNFOE();
			if (JAEGDBFEKNN == HGBPNBIKDEJ.TsLimit)
			{
				cFIAECPNFOE.MergeFrom(FFFCOPAFPOO);
			}
			NJLELAOLJLP.ReadMessage(cFIAECPNFOE);
			FFFCOPAFPOO = cFIAECPNFOE;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EEMFKFAFAHK);
	}
}
