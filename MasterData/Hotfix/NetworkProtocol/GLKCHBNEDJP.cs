using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GLKCHBNEDJP : IMessage<GLKCHBNEDJP>, IMessage, IEquatable<GLKCHBNEDJP>, IDeepCloneable<GLKCHBNEDJP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GLKCHBNEDJP> MMNJJHHIGGP = new MessageParser<GLKCHBNEDJP>(() => new GLKCHBNEDJP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BKIOHBADPJH = 2;

	private uint HHCEGEODDCL;

	public const int CEGGAMCNOOM = 3;

	private static readonly FieldCodec<uint> LJONJOPCAEB = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> PLKLDBONGMB = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GLKCHBNEDJP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SupportTeamReflection.Descriptor.MessageTypes.get_Item(25);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ABNCCEFKMDP
	{
		get
		{
			return HHCEGEODDCL;
		}
		set
		{
			HHCEGEODDCL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> CDOBFIIKILP => PLKLDBONGMB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GLKCHBNEDJP(GLKCHBNEDJP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HHCEGEODDCL = FAGMGGJEEDO.HHCEGEODDCL;
		PLKLDBONGMB = FAGMGGJEEDO.PLKLDBONGMB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 22065u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GLKCHBNEDJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.ABNCCEFKMDP != 0)
			{
				ABNCCEFKMDP = FAGMGGJEEDO.ABNCCEFKMDP;
			}
			PLKLDBONGMB.Add(FAGMGGJEEDO.PLKLDBONGMB);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				ABNCCEFKMDP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				PLKLDBONGMB.AddEntriesFrom(ref NJLELAOLJLP, LJONJOPCAEB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GLKCHBNEDJP Clone()
	{
		return new GLKCHBNEDJP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ABNCCEFKMDP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABNCCEFKMDP);
		}
		num += PLKLDBONGMB.CalculateSize(LJONJOPCAEB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GLKCHBNEDJP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GLKCHBNEDJP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ABNCCEFKMDP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ABNCCEFKMDP);
		}
		PLKLDBONGMB.WriteTo(ref PIDKCNDGKEF, LJONJOPCAEB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (ABNCCEFKMDP != 0)
		{
			num ^= ABNCCEFKMDP.GetHashCode();
		}
		num ^= PLKLDBONGMB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GLKCHBNEDJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (ABNCCEFKMDP != FAGMGGJEEDO.ABNCCEFKMDP)
		{
			return false;
		}
		if (!PLKLDBONGMB.Equals(FAGMGGJEEDO.PLKLDBONGMB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
