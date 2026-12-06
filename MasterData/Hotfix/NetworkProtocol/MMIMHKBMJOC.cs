using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MMIMHKBMJOC : IMessage<MMIMHKBMJOC>, IMessage, IEquatable<MMIMHKBMJOC>, IDeepCloneable<MMIMHKBMJOC>, IBufferMessage
{
	private static readonly MessageParser<MMIMHKBMJOC> MMNJJHHIGGP = new MessageParser<MMIMHKBMJOC>(() => new MMIMHKBMJOC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GFEHHDENKNL = 1;

	private bool ABINIBEJIOK;

	public const int KBKFMBLMDAI = 2;

	private uint FLHACPALPJI;

	public const int IMKMDIPANIK = 3;

	private CDFOKHHGKIP NNDCCGBBFBC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MMIMHKBMJOC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => QuestReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FGFLJALLNNH
	{
		get
		{
			return ABINIBEJIOK;
		}
		set
		{
			ABINIBEJIOK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GHCENHKAJGF
	{
		get
		{
			return FLHACPALPJI;
		}
		set
		{
			FLHACPALPJI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CDFOKHHGKIP MCBFJEEHPMN
	{
		get
		{
			return NNDCCGBBFBC;
		}
		set
		{
			NNDCCGBBFBC = value;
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
			case 8u:
				FGFLJALLNNH = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
				GHCENHKAJGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (NNDCCGBBFBC == null)
				{
					MCBFJEEHPMN = new CDFOKHHGKIP();
				}
				NJLELAOLJLP.ReadMessage(MCBFJEEHPMN);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MMIMHKBMJOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FGFLJALLNNH != FAGMGGJEEDO.FGFLJALLNNH)
		{
			return false;
		}
		if (GHCENHKAJGF != FAGMGGJEEDO.GHCENHKAJGF)
		{
			return false;
		}
		if (!object.Equals(MCBFJEEHPMN, FAGMGGJEEDO.MCBFJEEHPMN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MMIMHKBMJOC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MMIMHKBMJOC()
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
		if (FGFLJALLNNH)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(FGFLJALLNNH);
		}
		if (GHCENHKAJGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GHCENHKAJGF);
		}
		if (NNDCCGBBFBC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MCBFJEEHPMN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FGFLJALLNNH)
		{
			num += 2;
		}
		if (GHCENHKAJGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GHCENHKAJGF);
		}
		if (NNDCCGBBFBC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MCBFJEEHPMN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MMIMHKBMJOC(MMIMHKBMJOC FAGMGGJEEDO)
		: this()
	{
		ABINIBEJIOK = FAGMGGJEEDO.ABINIBEJIOK;
		FLHACPALPJI = FAGMGGJEEDO.FLHACPALPJI;
		NNDCCGBBFBC = ((FAGMGGJEEDO.NNDCCGBBFBC != null) ? FAGMGGJEEDO.NNDCCGBBFBC.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FGFLJALLNNH)
		{
			num ^= FGFLJALLNNH.GetHashCode();
		}
		if (GHCENHKAJGF != 0)
		{
			num ^= GHCENHKAJGF.GetHashCode();
		}
		if (NNDCCGBBFBC != null)
		{
			num ^= MCBFJEEHPMN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MMIMHKBMJOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FGFLJALLNNH)
		{
			FGFLJALLNNH = FAGMGGJEEDO.FGFLJALLNNH;
		}
		if (FAGMGGJEEDO.GHCENHKAJGF != 0)
		{
			GHCENHKAJGF = FAGMGGJEEDO.GHCENHKAJGF;
		}
		if (FAGMGGJEEDO.NNDCCGBBFBC != null)
		{
			if (NNDCCGBBFBC == null)
			{
				MCBFJEEHPMN = new CDFOKHHGKIP();
			}
			MCBFJEEHPMN.MergeFrom(FAGMGGJEEDO.MCBFJEEHPMN);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MMIMHKBMJOC Clone()
	{
		return new MMIMHKBMJOC(this);
	}
}
