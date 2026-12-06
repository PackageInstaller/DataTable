using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NJDHDAIAINE : IMessage<NJDHDAIAINE>, IMessage, IEquatable<NJDHDAIAINE>, IDeepCloneable<NJDHDAIAINE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NJDHDAIAINE> MMNJJHHIGGP = new MessageParser<NJDHDAIAINE>(() => new NJDHDAIAINE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IAKBJECNGFN = 6;

	private uint EBOKFODAKBD;

	public const int PIMFMAIFECG = 7;

	private uint HCINBOPEHKJ;

	public const int LIMJGOOJELB = 8;

	private NAOONIFAMML BFMJDCHJIKG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NJDHDAIAINE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(55);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JJPOJJOMBMD
	{
		get
		{
			return EBOKFODAKBD;
		}
		set
		{
			EBOKFODAKBD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MOMJPJODJGC
	{
		get
		{
			return HCINBOPEHKJ;
		}
		set
		{
			HCINBOPEHKJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NAOONIFAMML OAEKDPPHBAH
	{
		get
		{
			return BFMJDCHJIKG;
		}
		set
		{
			BFMJDCHJIKG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NJDHDAIAINE()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JJPOJJOMBMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JJPOJJOMBMD);
		}
		if (MOMJPJODJGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MOMJPJODJGC);
		}
		if (BFMJDCHJIKG != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(OAEKDPPHBAH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			case 48u:
				JJPOJJOMBMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				MOMJPJODJGC = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (BFMJDCHJIKG == null)
				{
					OAEKDPPHBAH = new NAOONIFAMML();
				}
				NJLELAOLJLP.ReadMessage(OAEKDPPHBAH);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NJDHDAIAINE Clone()
	{
		return new NJDHDAIAINE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JJPOJJOMBMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JJPOJJOMBMD);
		}
		if (MOMJPJODJGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOMJPJODJGC);
		}
		if (BFMJDCHJIKG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OAEKDPPHBAH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JJPOJJOMBMD != 0)
		{
			num ^= JJPOJJOMBMD.GetHashCode();
		}
		if (MOMJPJODJGC != 0)
		{
			num ^= MOMJPJODJGC.GetHashCode();
		}
		if (BFMJDCHJIKG != null)
		{
			num ^= OAEKDPPHBAH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NJDHDAIAINE(NJDHDAIAINE FAGMGGJEEDO)
		: this()
	{
		EBOKFODAKBD = FAGMGGJEEDO.EBOKFODAKBD;
		HCINBOPEHKJ = FAGMGGJEEDO.HCINBOPEHKJ;
		BFMJDCHJIKG = ((FAGMGGJEEDO.BFMJDCHJIKG != null) ? FAGMGGJEEDO.BFMJDCHJIKG.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NJDHDAIAINE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NJDHDAIAINE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JJPOJJOMBMD != FAGMGGJEEDO.JJPOJJOMBMD)
		{
			return false;
		}
		if (MOMJPJODJGC != FAGMGGJEEDO.MOMJPJODJGC)
		{
			return false;
		}
		if (!object.Equals(OAEKDPPHBAH, FAGMGGJEEDO.OAEKDPPHBAH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 12550u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NJDHDAIAINE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JJPOJJOMBMD != 0)
		{
			JJPOJJOMBMD = FAGMGGJEEDO.JJPOJJOMBMD;
		}
		if (FAGMGGJEEDO.MOMJPJODJGC != 0)
		{
			MOMJPJODJGC = FAGMGGJEEDO.MOMJPJODJGC;
		}
		if (FAGMGGJEEDO.BFMJDCHJIKG != null)
		{
			if (BFMJDCHJIKG == null)
			{
				OAEKDPPHBAH = new NAOONIFAMML();
			}
			OAEKDPPHBAH.MergeFrom(FAGMGGJEEDO.OAEKDPPHBAH);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
