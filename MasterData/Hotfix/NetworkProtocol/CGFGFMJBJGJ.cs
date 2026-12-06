using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CGFGFMJBJGJ : IMessage<CGFGFMJBJGJ>, IMessage, IEquatable<CGFGFMJBJGJ>, IDeepCloneable<CGFGFMJBJGJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CGFGFMJBJGJ> MMNJJHHIGGP = new MessageParser<CGFGFMJBJGJ>(() => new CGFGFMJBJGJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BIMHMMKKKCK = 1;

	private uint CJHNGMECLOM;

	public const int OELOJMBEAOP = 2;

	private string OAEALIJCKOI = "";

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CGFGFMJBJGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ErrorCodeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IMEGLDFKOOA
	{
		get
		{
			return CJHNGMECLOM;
		}
		set
		{
			CJHNGMECLOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string KHFNKFFHFAL
	{
		get
		{
			return OAEALIJCKOI;
		}
		set
		{
			OAEALIJCKOI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CGFGFMJBJGJ()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IMEGLDFKOOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IMEGLDFKOOA);
		}
		if (KHFNKFFHFAL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KHFNKFFHFAL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CGFGFMJBJGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IMEGLDFKOOA != FAGMGGJEEDO.IMEGLDFKOOA)
		{
			return false;
		}
		if (KHFNKFFHFAL != FAGMGGJEEDO.KHFNKFFHFAL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CGFGFMJBJGJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IMEGLDFKOOA != 0)
		{
			num ^= IMEGLDFKOOA.GetHashCode();
		}
		if (KHFNKFFHFAL.Length != 0)
		{
			num ^= KHFNKFFHFAL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 19902u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CGFGFMJBJGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IMEGLDFKOOA != 0)
			{
				IMEGLDFKOOA = FAGMGGJEEDO.IMEGLDFKOOA;
			}
			if (FAGMGGJEEDO.KHFNKFFHFAL.Length != 0)
			{
				KHFNKFFHFAL = FAGMGGJEEDO.KHFNKFFHFAL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CGFGFMJBJGJ(CGFGFMJBJGJ FAGMGGJEEDO)
		: this()
	{
		CJHNGMECLOM = FAGMGGJEEDO.CJHNGMECLOM;
		OAEALIJCKOI = FAGMGGJEEDO.OAEALIJCKOI;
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
				IMEGLDFKOOA = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				KHFNKFFHFAL = NJLELAOLJLP.ReadString();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IMEGLDFKOOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IMEGLDFKOOA);
		}
		if (KHFNKFFHFAL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(KHFNKFFHFAL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CGFGFMJBJGJ Clone()
	{
		return new CGFGFMJBJGJ(this);
	}
}
