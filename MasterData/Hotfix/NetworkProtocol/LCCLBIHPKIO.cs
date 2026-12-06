using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LCCLBIHPKIO : IMessage<LCCLBIHPKIO>, IMessage, IEquatable<LCCLBIHPKIO>, IDeepCloneable<LCCLBIHPKIO>, IBufferMessage
{
	private static readonly MessageParser<LCCLBIHPKIO> MMNJJHHIGGP = new MessageParser<LCCLBIHPKIO>(() => new LCCLBIHPKIO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BJDGGEFLBFF = 1;

	private uint AMNPIGBKFCJ;

	public const int IKLHCABPFDM = 2;

	private uint GHLNBMEMMDB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LCCLBIHPKIO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(44);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BHHDFGNPJGE
	{
		get
		{
			return AMNPIGBKFCJ;
		}
		set
		{
			AMNPIGBKFCJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LJEOANJKIHD
	{
		get
		{
			return GHLNBMEMMDB;
		}
		set
		{
			GHLNBMEMMDB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BHHDFGNPJGE != 0)
		{
			num ^= BHHDFGNPJGE.GetHashCode();
		}
		if (LJEOANJKIHD != 0)
		{
			num ^= LJEOANJKIHD.GetHashCode();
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
		if (BHHDFGNPJGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHHDFGNPJGE);
		}
		if (LJEOANJKIHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJEOANJKIHD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LCCLBIHPKIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BHHDFGNPJGE != FAGMGGJEEDO.BHHDFGNPJGE)
		{
			return false;
		}
		if (LJEOANJKIHD != FAGMGGJEEDO.LJEOANJKIHD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LCCLBIHPKIO()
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
	public void MergeFrom(LCCLBIHPKIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BHHDFGNPJGE != 0)
			{
				BHHDFGNPJGE = FAGMGGJEEDO.BHHDFGNPJGE;
			}
			if (FAGMGGJEEDO.LJEOANJKIHD != 0)
			{
				LJEOANJKIHD = FAGMGGJEEDO.LJEOANJKIHD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LCCLBIHPKIO(LCCLBIHPKIO FAGMGGJEEDO)
		: this()
	{
		AMNPIGBKFCJ = FAGMGGJEEDO.AMNPIGBKFCJ;
		GHLNBMEMMDB = FAGMGGJEEDO.GHLNBMEMMDB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LCCLBIHPKIO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BHHDFGNPJGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BHHDFGNPJGE);
		}
		if (LJEOANJKIHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LJEOANJKIHD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
				BHHDFGNPJGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LJEOANJKIHD = NJLELAOLJLP.ReadUInt32();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LCCLBIHPKIO Clone()
	{
		return new LCCLBIHPKIO(this);
	}
}
