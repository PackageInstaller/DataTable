using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LIKEKBKPGIK : IMessage<LIKEKBKPGIK>, IMessage, IEquatable<LIKEKBKPGIK>, IDeepCloneable<LIKEKBKPGIK>, IBufferMessage
{
	private static readonly MessageParser<LIKEKBKPGIK> MMNJJHHIGGP = new MessageParser<LIKEKBKPGIK>(() => new LIKEKBKPGIK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DCDIPHMEPLP = 1;

	private uint HNANFBKEIEM;

	public const int MEHPCBAALHB = 2;

	private ByteString FNEHGJHMDED = ByteString.Empty;

	public const int LNAEDGKLMEM = 3;

	private ByteString NNPHCEDBNMP = ByteString.Empty;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LIKEKBKPGIK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(45);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EACMNNEDNMH
	{
		get
		{
			return HNANFBKEIEM;
		}
		set
		{
			HNANFBKEIEM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString DKFPBFLNCDB
	{
		get
		{
			return FNEHGJHMDED;
		}
		set
		{
			FNEHGJHMDED = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ByteString BEJAJPMEFLF
	{
		get
		{
			return NNPHCEDBNMP;
		}
		set
		{
			NNPHCEDBNMP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LIKEKBKPGIK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LIKEKBKPGIK Clone()
	{
		return new LIKEKBKPGIK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LIKEKBKPGIK(LIKEKBKPGIK FAGMGGJEEDO)
		: this()
	{
		HNANFBKEIEM = FAGMGGJEEDO.HNANFBKEIEM;
		FNEHGJHMDED = FAGMGGJEEDO.FNEHGJHMDED;
		NNPHCEDBNMP = FAGMGGJEEDO.NNPHCEDBNMP;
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
				EACMNNEDNMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				DKFPBFLNCDB = NJLELAOLJLP.ReadBytes();
				break;
			case 26u:
				BEJAJPMEFLF = NJLELAOLJLP.ReadBytes();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EACMNNEDNMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EACMNNEDNMH);
		}
		if (DKFPBFLNCDB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(DKFPBFLNCDB);
		}
		if (BEJAJPMEFLF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(BEJAJPMEFLF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LIKEKBKPGIK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EACMNNEDNMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EACMNNEDNMH);
		}
		if (DKFPBFLNCDB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteBytes(DKFPBFLNCDB);
		}
		if (BEJAJPMEFLF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteBytes(BEJAJPMEFLF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LIKEKBKPGIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EACMNNEDNMH != 0)
			{
				EACMNNEDNMH = FAGMGGJEEDO.EACMNNEDNMH;
			}
			if (FAGMGGJEEDO.DKFPBFLNCDB.Length != 0)
			{
				DKFPBFLNCDB = FAGMGGJEEDO.DKFPBFLNCDB;
			}
			if (FAGMGGJEEDO.BEJAJPMEFLF.Length != 0)
			{
				BEJAJPMEFLF = FAGMGGJEEDO.BEJAJPMEFLF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LIKEKBKPGIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EACMNNEDNMH != FAGMGGJEEDO.EACMNNEDNMH)
		{
			return false;
		}
		if (DKFPBFLNCDB != FAGMGGJEEDO.DKFPBFLNCDB)
		{
			return false;
		}
		if (BEJAJPMEFLF != FAGMGGJEEDO.BEJAJPMEFLF)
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
		if (EACMNNEDNMH != 0)
		{
			num ^= EACMNNEDNMH.GetHashCode();
		}
		if (DKFPBFLNCDB.Length != 0)
		{
			num ^= DKFPBFLNCDB.GetHashCode();
		}
		if (BEJAJPMEFLF.Length != 0)
		{
			num ^= BEJAJPMEFLF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
