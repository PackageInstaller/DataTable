using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PKIAIHCOICJ : IMessage<PKIAIHCOICJ>, IMessage, IEquatable<PKIAIHCOICJ>, IDeepCloneable<PKIAIHCOICJ>, IBufferMessage
{
	private static readonly MessageParser<PKIAIHCOICJ> MMNJJHHIGGP = new MessageParser<PKIAIHCOICJ>(() => new PKIAIHCOICJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MINENHPEAEA = 1;

	private uint CBJCEKMGAIJ;

	public const int IKMAALEJAJO = 2;

	private uint FHNHHMKHFDL;

	public const int OHOMGCBCGIP = 3;

	private uint PMDGAEGLIHE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PKIAIHCOICJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(157);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NCJEBBJBGDG
	{
		get
		{
			return FHNHHMKHFDL;
		}
		set
		{
			FHNHHMKHFDL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IDHIPDOANOF
	{
		get
		{
			return PMDGAEGLIHE;
		}
		set
		{
			PMDGAEGLIHE = value;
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
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NCJEBBJBGDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IDHIPDOANOF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PKIAIHCOICJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HADLJHNHFNC != 0)
			{
				HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
			}
			if (FAGMGGJEEDO.NCJEBBJBGDG != 0)
			{
				NCJEBBJBGDG = FAGMGGJEEDO.NCJEBBJBGDG;
			}
			if (FAGMGGJEEDO.IDHIPDOANOF != 0)
			{
				IDHIPDOANOF = FAGMGGJEEDO.IDHIPDOANOF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		if (NCJEBBJBGDG != 0)
		{
			num ^= NCJEBBJBGDG.GetHashCode();
		}
		if (IDHIPDOANOF != 0)
		{
			num ^= IDHIPDOANOF.GetHashCode();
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
	public PKIAIHCOICJ Clone()
	{
		return new PKIAIHCOICJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PKIAIHCOICJ()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		if (NCJEBBJBGDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NCJEBBJBGDG);
		}
		if (IDHIPDOANOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IDHIPDOANOF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PKIAIHCOICJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (NCJEBBJBGDG != FAGMGGJEEDO.NCJEBBJBGDG)
		{
			return false;
		}
		if (IDHIPDOANOF != FAGMGGJEEDO.IDHIPDOANOF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PKIAIHCOICJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		if (NCJEBBJBGDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCJEBBJBGDG);
		}
		if (IDHIPDOANOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHIPDOANOF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PKIAIHCOICJ(PKIAIHCOICJ FAGMGGJEEDO)
		: this()
	{
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		FHNHHMKHFDL = FAGMGGJEEDO.FHNHHMKHFDL;
		PMDGAEGLIHE = FAGMGGJEEDO.PMDGAEGLIHE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
