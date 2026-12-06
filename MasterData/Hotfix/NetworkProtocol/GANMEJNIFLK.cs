using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GANMEJNIFLK : IMessage<GANMEJNIFLK>, IMessage, IEquatable<GANMEJNIFLK>, IDeepCloneable<GANMEJNIFLK>, IBufferMessage
{
	private static readonly MessageParser<GANMEJNIFLK> MMNJJHHIGGP = new MessageParser<GANMEJNIFLK>(() => new GANMEJNIFLK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JCJOABIDPPM = 1;

	private int ILKIBLGFBHE;

	public const int PDIACCOECLD = 2;

	private GBFPBLJIDCP EKGCKLMOPGM;

	public const int HFNNGJHKBGA = 3;

	private uint OJOPFCGMGIM;

	public const int CPEEJFACFCH = 4;

	private bool CKDIADNAIIM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GANMEJNIFLK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DLEKOMJHMGP
	{
		get
		{
			return ILKIBLGFBHE;
		}
		set
		{
			ILKIBLGFBHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GBFPBLJIDCP FJFJHNBDGDA
	{
		get
		{
			return EKGCKLMOPGM;
		}
		set
		{
			EKGCKLMOPGM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IKFEJIEOGIP
	{
		get
		{
			return OJOPFCGMGIM;
		}
		set
		{
			OJOPFCGMGIM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HJHIMCMNHJD
	{
		get
		{
			return CKDIADNAIIM;
		}
		set
		{
			CKDIADNAIIM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				DLEKOMJHMGP = NJLELAOLJLP.ReadInt32();
				break;
			case 18u:
				if (EKGCKLMOPGM == null)
				{
					FJFJHNBDGDA = new GBFPBLJIDCP();
				}
				NJLELAOLJLP.ReadMessage(FJFJHNBDGDA);
				break;
			case 24u:
				IKFEJIEOGIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HJHIMCMNHJD = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GANMEJNIFLK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DLEKOMJHMGP != FAGMGGJEEDO.DLEKOMJHMGP)
		{
			return false;
		}
		if (!object.Equals(FJFJHNBDGDA, FAGMGGJEEDO.FJFJHNBDGDA))
		{
			return false;
		}
		if (IKFEJIEOGIP != FAGMGGJEEDO.IKFEJIEOGIP)
		{
			return false;
		}
		if (HJHIMCMNHJD != FAGMGGJEEDO.HJHIMCMNHJD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GANMEJNIFLK()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (DLEKOMJHMGP != 0)
		{
			num ^= DLEKOMJHMGP.GetHashCode();
		}
		if (EKGCKLMOPGM != null)
		{
			num ^= FJFJHNBDGDA.GetHashCode();
		}
		if (IKFEJIEOGIP != 0)
		{
			num ^= IKFEJIEOGIP.GetHashCode();
		}
		if (HJHIMCMNHJD)
		{
			num ^= HJHIMCMNHJD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GANMEJNIFLK(GANMEJNIFLK FAGMGGJEEDO)
		: this()
	{
		ILKIBLGFBHE = FAGMGGJEEDO.ILKIBLGFBHE;
		EKGCKLMOPGM = ((FAGMGGJEEDO.EKGCKLMOPGM != null) ? FAGMGGJEEDO.EKGCKLMOPGM.Clone() : null);
		OJOPFCGMGIM = FAGMGGJEEDO.OJOPFCGMGIM;
		CKDIADNAIIM = FAGMGGJEEDO.CKDIADNAIIM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GANMEJNIFLK Clone()
	{
		return new GANMEJNIFLK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DLEKOMJHMGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(DLEKOMJHMGP);
		}
		if (EKGCKLMOPGM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(FJFJHNBDGDA);
		}
		if (IKFEJIEOGIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IKFEJIEOGIP);
		}
		if (HJHIMCMNHJD)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(HJHIMCMNHJD);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GANMEJNIFLK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.DLEKOMJHMGP != 0)
		{
			DLEKOMJHMGP = FAGMGGJEEDO.DLEKOMJHMGP;
		}
		if (FAGMGGJEEDO.EKGCKLMOPGM != null)
		{
			if (EKGCKLMOPGM == null)
			{
				FJFJHNBDGDA = new GBFPBLJIDCP();
			}
			FJFJHNBDGDA.MergeFrom(FAGMGGJEEDO.FJFJHNBDGDA);
		}
		if (FAGMGGJEEDO.IKFEJIEOGIP != 0)
		{
			IKFEJIEOGIP = FAGMGGJEEDO.IKFEJIEOGIP;
		}
		if (FAGMGGJEEDO.HJHIMCMNHJD)
		{
			HJHIMCMNHJD = FAGMGGJEEDO.HJHIMCMNHJD;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (DLEKOMJHMGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DLEKOMJHMGP);
		}
		if (EKGCKLMOPGM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FJFJHNBDGDA);
		}
		if (IKFEJIEOGIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKFEJIEOGIP);
		}
		if (HJHIMCMNHJD)
		{
			num += 2;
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
		return Equals(FAGMGGJEEDO as GANMEJNIFLK);
	}
}
