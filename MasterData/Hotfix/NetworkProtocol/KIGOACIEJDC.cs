using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KIGOACIEJDC : IMessage<KIGOACIEJDC>, IMessage, IEquatable<KIGOACIEJDC>, IDeepCloneable<KIGOACIEJDC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KIGOACIEJDC> MMNJJHHIGGP = new MessageParser<KIGOACIEJDC>(() => new KIGOACIEJDC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BCMNEOIHLDG = 1;

	private uint MJFFPKPOJJJ;

	public const int KPBJLPOALOH = 2;

	private uint JKPPCLGHOOP;

	public const int LPDMKABEHLJ = 3;

	private uint PPEKMLDDNND;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KIGOACIEJDC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunEquipReflection.Descriptor.MessageTypes.get_Item(82);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FMKFMEAFALO
	{
		get
		{
			return MJFFPKPOJJJ;
		}
		set
		{
			MJFFPKPOJJJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CMPPNBJHLLP
	{
		get
		{
			return JKPPCLGHOOP;
		}
		set
		{
			JKPPCLGHOOP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KIGOACIEJDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FMKFMEAFALO != FAGMGGJEEDO.FMKFMEAFALO)
		{
			return false;
		}
		if (CMPPNBJHLLP != FAGMGGJEEDO.CMPPNBJHLLP)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KIGOACIEJDC Clone()
	{
		return new KIGOACIEJDC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KIGOACIEJDC()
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
	public int CalculateSize()
	{
		int num = 0;
		if (FMKFMEAFALO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMKFMEAFALO);
		}
		if (CMPPNBJHLLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMPPNBJHLLP);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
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
		return Equals(FAGMGGJEEDO as KIGOACIEJDC);
	}

	public uint KGGCAEPMFHB()
	{
		return 11158u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KIGOACIEJDC(KIGOACIEJDC FAGMGGJEEDO)
		: this()
	{
		MJFFPKPOJJJ = FAGMGGJEEDO.MJFFPKPOJJJ;
		JKPPCLGHOOP = FAGMGGJEEDO.JKPPCLGHOOP;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FMKFMEAFALO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FMKFMEAFALO);
		}
		if (CMPPNBJHLLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CMPPNBJHLLP);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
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
				FMKFMEAFALO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CMPPNBJHLLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KIGOACIEJDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FMKFMEAFALO != 0)
			{
				FMKFMEAFALO = FAGMGGJEEDO.FMKFMEAFALO;
			}
			if (FAGMGGJEEDO.CMPPNBJHLLP != 0)
			{
				CMPPNBJHLLP = FAGMGGJEEDO.CMPPNBJHLLP;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FMKFMEAFALO != 0)
		{
			num ^= FMKFMEAFALO.GetHashCode();
		}
		if (CMPPNBJHLLP != 0)
		{
			num ^= CMPPNBJHLLP.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
