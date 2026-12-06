using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HFHOLAIEAIJ : IMessage<HFHOLAIEAIJ>, IMessage, IEquatable<HFHOLAIEAIJ>, IDeepCloneable<HFHOLAIEAIJ>, IBufferMessage
{
	private static readonly MessageParser<HFHOLAIEAIJ> MMNJJHHIGGP = new MessageParser<HFHOLAIEAIJ>(() => new HFHOLAIEAIJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KKJHBHBHHGC = 1;

	private uint EJANLFAKBLK;

	public const int EOOCGMPABIC = 2;

	private bool NGIANGJBAAG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HFHOLAIEAIJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(9);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OBMPCABEPHF
	{
		get
		{
			return EJANLFAKBLK;
		}
		set
		{
			EJANLFAKBLK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool NBAPDEDCKCE
	{
		get
		{
			return NGIANGJBAAG;
		}
		set
		{
			NGIANGJBAAG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OBMPCABEPHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBMPCABEPHF);
		}
		if (NBAPDEDCKCE)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(NBAPDEDCKCE);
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
				OBMPCABEPHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NBAPDEDCKCE = NJLELAOLJLP.ReadBool();
				break;
			}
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
	public void MergeFrom(HFHOLAIEAIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OBMPCABEPHF != 0)
			{
				OBMPCABEPHF = FAGMGGJEEDO.OBMPCABEPHF;
			}
			if (FAGMGGJEEDO.NBAPDEDCKCE)
			{
				NBAPDEDCKCE = FAGMGGJEEDO.NBAPDEDCKCE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public HFHOLAIEAIJ(HFHOLAIEAIJ FAGMGGJEEDO)
		: this()
	{
		EJANLFAKBLK = FAGMGGJEEDO.EJANLFAKBLK;
		NGIANGJBAAG = FAGMGGJEEDO.NGIANGJBAAG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HFHOLAIEAIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBMPCABEPHF != FAGMGGJEEDO.OBMPCABEPHF)
		{
			return false;
		}
		if (NBAPDEDCKCE != FAGMGGJEEDO.NBAPDEDCKCE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OBMPCABEPHF != 0)
		{
			num ^= OBMPCABEPHF.GetHashCode();
		}
		if (NBAPDEDCKCE)
		{
			num ^= NBAPDEDCKCE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HFHOLAIEAIJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFHOLAIEAIJ Clone()
	{
		return new HFHOLAIEAIJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFHOLAIEAIJ()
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
	public int CalculateSize()
	{
		int num = 0;
		if (OBMPCABEPHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBMPCABEPHF);
		}
		if (NBAPDEDCKCE)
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
