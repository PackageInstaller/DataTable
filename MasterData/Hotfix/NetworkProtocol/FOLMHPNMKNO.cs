using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FOLMHPNMKNO : IMessage<FOLMHPNMKNO>, IMessage, IEquatable<FOLMHPNMKNO>, IDeepCloneable<FOLMHPNMKNO>, IBufferMessage
{
	private static readonly MessageParser<FOLMHPNMKNO> MMNJJHHIGGP = new MessageParser<FOLMHPNMKNO>(() => new FOLMHPNMKNO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FDGNHKEJIIL = 1;

	private uint NLMFHGBNLDE;

	public const int FFNJPFOECFI = 2;

	private uint BGEACKFDGDK;

	public const int KHJEPCINPNG = 3;

	private uint AIJEOIEHAIN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FOLMHPNMKNO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BKIIGONJEHH
	{
		get
		{
			return NLMFHGBNLDE;
		}
		set
		{
			NLMFHGBNLDE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CLHPNMHFABA
	{
		get
		{
			return BGEACKFDGDK;
		}
		set
		{
			BGEACKFDGDK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IINBGHLAGCI
	{
		get
		{
			return AIJEOIEHAIN;
		}
		set
		{
			AIJEOIEHAIN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FOLMHPNMKNO(FOLMHPNMKNO FAGMGGJEEDO)
		: this()
	{
		NLMFHGBNLDE = FAGMGGJEEDO.NLMFHGBNLDE;
		BGEACKFDGDK = FAGMGGJEEDO.BGEACKFDGDK;
		AIJEOIEHAIN = FAGMGGJEEDO.AIJEOIEHAIN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				BKIIGONJEHH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CLHPNMHFABA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IINBGHLAGCI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FOLMHPNMKNO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FOLMHPNMKNO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BKIIGONJEHH != FAGMGGJEEDO.BKIIGONJEHH)
		{
			return false;
		}
		if (CLHPNMHFABA != FAGMGGJEEDO.CLHPNMHFABA)
		{
			return false;
		}
		if (IINBGHLAGCI != FAGMGGJEEDO.IINBGHLAGCI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FOLMHPNMKNO()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FOLMHPNMKNO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BKIIGONJEHH != 0)
			{
				BKIIGONJEHH = FAGMGGJEEDO.BKIIGONJEHH;
			}
			if (FAGMGGJEEDO.CLHPNMHFABA != 0)
			{
				CLHPNMHFABA = FAGMGGJEEDO.CLHPNMHFABA;
			}
			if (FAGMGGJEEDO.IINBGHLAGCI != 0)
			{
				IINBGHLAGCI = FAGMGGJEEDO.IINBGHLAGCI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BKIIGONJEHH != 0)
		{
			num ^= BKIIGONJEHH.GetHashCode();
		}
		if (CLHPNMHFABA != 0)
		{
			num ^= CLHPNMHFABA.GetHashCode();
		}
		if (IINBGHLAGCI != 0)
		{
			num ^= IINBGHLAGCI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FOLMHPNMKNO Clone()
	{
		return new FOLMHPNMKNO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BKIIGONJEHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BKIIGONJEHH);
		}
		if (CLHPNMHFABA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CLHPNMHFABA);
		}
		if (IINBGHLAGCI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IINBGHLAGCI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BKIIGONJEHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BKIIGONJEHH);
		}
		if (CLHPNMHFABA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CLHPNMHFABA);
		}
		if (IINBGHLAGCI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IINBGHLAGCI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
