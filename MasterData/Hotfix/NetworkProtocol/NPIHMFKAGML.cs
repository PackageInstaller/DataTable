using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class NPIHMFKAGML : IMessage<NPIHMFKAGML>, IMessage, IEquatable<NPIHMFKAGML>, IDeepCloneable<NPIHMFKAGML>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NPIHMFKAGML> MMNJJHHIGGP = new MessageParser<NPIHMFKAGML>(() => new NPIHMFKAGML());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FOMLPPPFODD = 1;

	private ByteString ALNABPEKICD = ByteString.Empty;

	public const int NOBHELNGJBJ = 2;

	private bool DOJHCJBDHPI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NPIHMFKAGML> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PvpHighReflection.Descriptor.MessageTypes.get_Item(20);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ByteString DABAJNOONEE
	{
		get
		{
			return ALNABPEKICD;
		}
		set
		{
			ALNABPEKICD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool JOECGJJLBAB
	{
		get
		{
			return DOJHCJBDHPI;
		}
		set
		{
			DOJHCJBDHPI = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 20121u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NPIHMFKAGML Clone()
	{
		return new NPIHMFKAGML(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NPIHMFKAGML(NPIHMFKAGML FAGMGGJEEDO)
		: this()
	{
		ALNABPEKICD = FAGMGGJEEDO.ALNABPEKICD;
		DOJHCJBDHPI = FAGMGGJEEDO.DOJHCJBDHPI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NPIHMFKAGML()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DABAJNOONEE.Length != 0)
		{
			num ^= DABAJNOONEE.GetHashCode();
		}
		if (JOECGJJLBAB)
		{
			num ^= JOECGJJLBAB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
			case 10u:
				DABAJNOONEE = NJLELAOLJLP.ReadBytes();
				break;
			case 16u:
				JOECGJJLBAB = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NPIHMFKAGML);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NPIHMFKAGML FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DABAJNOONEE.Length != 0)
			{
				DABAJNOONEE = FAGMGGJEEDO.DABAJNOONEE;
			}
			if (FAGMGGJEEDO.JOECGJJLBAB)
			{
				JOECGJJLBAB = FAGMGGJEEDO.JOECGJJLBAB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NPIHMFKAGML FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DABAJNOONEE != FAGMGGJEEDO.DABAJNOONEE)
		{
			return false;
		}
		if (JOECGJJLBAB != FAGMGGJEEDO.JOECGJJLBAB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DABAJNOONEE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteBytes(DABAJNOONEE);
		}
		if (JOECGJJLBAB)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(JOECGJJLBAB);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DABAJNOONEE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(DABAJNOONEE);
		}
		if (JOECGJJLBAB)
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
