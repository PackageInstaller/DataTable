using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IIIMBHCMNBI : IMessage<IIIMBHCMNBI>, IMessage, IEquatable<IIIMBHCMNBI>, IDeepCloneable<IIIMBHCMNBI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IIIMBHCMNBI> MMNJJHHIGGP = new MessageParser<IIIMBHCMNBI>(() => new IIIMBHCMNBI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EFKAIPLJKEF = 1;

	private uint PHIBPMMPDFG;

	public const int EJNPEMGKBIJ = 2;

	private uint CDHCINDKHFE;

	public const int NIJCICBAOEB = 3;

	private bool NJGADHHBJPC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IIIMBHCMNBI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FriendReflection.Descriptor.MessageTypes.get_Item(40);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ANDCJEEHMGA
	{
		get
		{
			return PHIBPMMPDFG;
		}
		set
		{
			PHIBPMMPDFG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EKJELDGNEGF
	{
		get
		{
			return CDHCINDKHFE;
		}
		set
		{
			CDHCINDKHFE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool LHLMJBHDLLJ
	{
		get
		{
			return NJGADHHBJPC;
		}
		set
		{
			NJGADHHBJPC = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10651u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IIIMBHCMNBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ANDCJEEHMGA != FAGMGGJEEDO.ANDCJEEHMGA)
		{
			return false;
		}
		if (EKJELDGNEGF != FAGMGGJEEDO.EKJELDGNEGF)
		{
			return false;
		}
		if (LHLMJBHDLLJ != FAGMGGJEEDO.LHLMJBHDLLJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IIIMBHCMNBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ANDCJEEHMGA != 0)
			{
				ANDCJEEHMGA = FAGMGGJEEDO.ANDCJEEHMGA;
			}
			if (FAGMGGJEEDO.EKJELDGNEGF != 0)
			{
				EKJELDGNEGF = FAGMGGJEEDO.EKJELDGNEGF;
			}
			if (FAGMGGJEEDO.LHLMJBHDLLJ)
			{
				LHLMJBHDLLJ = FAGMGGJEEDO.LHLMJBHDLLJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				ANDCJEEHMGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				EKJELDGNEGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LHLMJBHDLLJ = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IIIMBHCMNBI()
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
		if (ANDCJEEHMGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ANDCJEEHMGA);
		}
		if (EKJELDGNEGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EKJELDGNEGF);
		}
		if (LHLMJBHDLLJ)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(LHLMJBHDLLJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IIIMBHCMNBI Clone()
	{
		return new IIIMBHCMNBI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IIIMBHCMNBI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ANDCJEEHMGA != 0)
		{
			num ^= ANDCJEEHMGA.GetHashCode();
		}
		if (EKJELDGNEGF != 0)
		{
			num ^= EKJELDGNEGF.GetHashCode();
		}
		if (LHLMJBHDLLJ)
		{
			num ^= LHLMJBHDLLJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IIIMBHCMNBI(IIIMBHCMNBI FAGMGGJEEDO)
		: this()
	{
		PHIBPMMPDFG = FAGMGGJEEDO.PHIBPMMPDFG;
		CDHCINDKHFE = FAGMGGJEEDO.CDHCINDKHFE;
		NJGADHHBJPC = FAGMGGJEEDO.NJGADHHBJPC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (ANDCJEEHMGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ANDCJEEHMGA);
		}
		if (EKJELDGNEGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKJELDGNEGF);
		}
		if (LHLMJBHDLLJ)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
