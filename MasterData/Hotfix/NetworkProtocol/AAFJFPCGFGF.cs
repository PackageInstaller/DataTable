using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AAFJFPCGFGF : IMessage<AAFJFPCGFGF>, IMessage, IEquatable<AAFJFPCGFGF>, IDeepCloneable<AAFJFPCGFGF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AAFJFPCGFGF> MMNJJHHIGGP = new MessageParser<AAFJFPCGFGF>(() => new AAFJFPCGFGF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BIMHMMKKKCK = 1;

	private uint CJHNGMECLOM;

	public const int DPAJGBPCKNN = 2;

	private int GDHJBCAMDNP;

	public const int OELOJMBEAOP = 3;

	private string OAEALIJCKOI = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AAFJFPCGFGF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ErrorCodeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public int IBHNLJJEAMN
	{
		get
		{
			return GDHJBCAMDNP;
		}
		set
		{
			GDHJBCAMDNP = value;
		}
	}

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public int CalculateSize()
	{
		int num = 0;
		if (IMEGLDFKOOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IMEGLDFKOOA);
		}
		if (IBHNLJJEAMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IBHNLJJEAMN);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
			case 16u:
				IBHNLJJEAMN = NJLELAOLJLP.ReadInt32();
				break;
			case 26u:
				KHFNKFFHFAL = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IMEGLDFKOOA != 0)
		{
			num ^= IMEGLDFKOOA.GetHashCode();
		}
		if (IBHNLJJEAMN != 0)
		{
			num ^= IBHNLJJEAMN.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AAFJFPCGFGF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AAFJFPCGFGF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
		if (IBHNLJJEAMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(IBHNLJJEAMN);
		}
		if (KHFNKFFHFAL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(KHFNKFFHFAL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AAFJFPCGFGF Clone()
	{
		return new AAFJFPCGFGF(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 19900u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AAFJFPCGFGF(AAFJFPCGFGF FAGMGGJEEDO)
		: this()
	{
		CJHNGMECLOM = FAGMGGJEEDO.CJHNGMECLOM;
		GDHJBCAMDNP = FAGMGGJEEDO.GDHJBCAMDNP;
		OAEALIJCKOI = FAGMGGJEEDO.OAEALIJCKOI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AAFJFPCGFGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IMEGLDFKOOA != 0)
			{
				IMEGLDFKOOA = FAGMGGJEEDO.IMEGLDFKOOA;
			}
			if (FAGMGGJEEDO.IBHNLJJEAMN != 0)
			{
				IBHNLJJEAMN = FAGMGGJEEDO.IBHNLJJEAMN;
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AAFJFPCGFGF FAGMGGJEEDO)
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
		if (IBHNLJJEAMN != FAGMGGJEEDO.IBHNLJJEAMN)
		{
			return false;
		}
		if (KHFNKFFHFAL != FAGMGGJEEDO.KHFNKFFHFAL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
