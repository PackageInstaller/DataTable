using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BIHDMNOFBBL : IMessage<BIHDMNOFBBL>, IMessage, IEquatable<BIHDMNOFBBL>, IDeepCloneable<BIHDMNOFBBL>, IBufferMessage
{
	private static readonly MessageParser<BIHDMNOFBBL> MMNJJHHIGGP = new MessageParser<BIHDMNOFBBL>(() => new BIHDMNOFBBL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ONDBDMNBJLM = 1;

	private uint KJNLHPJOIAL;

	public const int ANGBBDKCHBG = 2;

	private DIEMOICPBOO DNNOMFEMBLD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BIHDMNOFBBL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GIJACPNFDLI
	{
		get
		{
			return KJNLHPJOIAL;
		}
		set
		{
			KJNLHPJOIAL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DIEMOICPBOO JENGONLLMDN
	{
		get
		{
			return DNNOMFEMBLD;
		}
		set
		{
			DNNOMFEMBLD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GIJACPNFDLI != 0)
		{
			num ^= GIJACPNFDLI.GetHashCode();
		}
		if (DNNOMFEMBLD != null)
		{
			num ^= JENGONLLMDN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GIJACPNFDLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GIJACPNFDLI);
		}
		if (DNNOMFEMBLD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JENGONLLMDN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BIHDMNOFBBL Clone()
	{
		return new BIHDMNOFBBL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GIJACPNFDLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GIJACPNFDLI);
		}
		if (DNNOMFEMBLD != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(JENGONLLMDN);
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
				GIJACPNFDLI = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (DNNOMFEMBLD == null)
				{
					JENGONLLMDN = new DIEMOICPBOO();
				}
				NJLELAOLJLP.ReadMessage(JENGONLLMDN);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BIHDMNOFBBL()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BIHDMNOFBBL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BIHDMNOFBBL(BIHDMNOFBBL FAGMGGJEEDO)
		: this()
	{
		KJNLHPJOIAL = FAGMGGJEEDO.KJNLHPJOIAL;
		DNNOMFEMBLD = ((FAGMGGJEEDO.DNNOMFEMBLD != null) ? FAGMGGJEEDO.DNNOMFEMBLD.Clone() : null);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BIHDMNOFBBL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GIJACPNFDLI != FAGMGGJEEDO.GIJACPNFDLI)
		{
			return false;
		}
		if (!object.Equals(JENGONLLMDN, FAGMGGJEEDO.JENGONLLMDN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BIHDMNOFBBL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GIJACPNFDLI != 0)
		{
			GIJACPNFDLI = FAGMGGJEEDO.GIJACPNFDLI;
		}
		if (FAGMGGJEEDO.DNNOMFEMBLD != null)
		{
			if (DNNOMFEMBLD == null)
			{
				JENGONLLMDN = new DIEMOICPBOO();
			}
			JENGONLLMDN.MergeFrom(FAGMGGJEEDO.JENGONLLMDN);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
