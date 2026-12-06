using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GEGLHJAMGBL : IMessage<GEGLHJAMGBL>, IMessage, IEquatable<GEGLHJAMGBL>, IDeepCloneable<GEGLHJAMGBL>, IBufferMessage
{
	private static readonly MessageParser<GEGLHJAMGBL> MMNJJHHIGGP = new MessageParser<GEGLHJAMGBL>(() => new GEGLHJAMGBL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EEGMOAAGOMA = 1;

	private static readonly FieldCodec<uint> PMFGPMOFLME = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> EKLHBHHEEEM = new RepeatedField<uint>();

	public const int JFGKCFNPPDP = 2;

	private static readonly FieldCodec<uint> ICEGHHFLCOB = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> HEKMHPCLLLN = new RepeatedField<uint>();

	public const int KKGJKFHNLDL = 3;

	private static readonly FieldCodec<uint> LDIMPEHIFBG = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> BNOOEHNCLCP = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GEGLHJAMGBL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(92);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DCPIPPLDOFG => EKLHBHHEEEM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> IOHGKGNJPDM => HEKMHPCLLLN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> CPEDCAPIOAD => BNOOEHNCLCP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GEGLHJAMGBL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			EKLHBHHEEEM.Add(FAGMGGJEEDO.EKLHBHHEEEM);
			HEKMHPCLLLN.Add(FAGMGGJEEDO.HEKMHPCLLLN);
			BNOOEHNCLCP.Add(FAGMGGJEEDO.BNOOEHNCLCP);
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
			case 10u:
				EKLHBHHEEEM.AddEntriesFrom(ref NJLELAOLJLP, PMFGPMOFLME);
				break;
			case 16u:
			case 18u:
				HEKMHPCLLLN.AddEntriesFrom(ref NJLELAOLJLP, ICEGHHFLCOB);
				break;
			case 24u:
			case 26u:
				BNOOEHNCLCP.AddEntriesFrom(ref NJLELAOLJLP, LDIMPEHIFBG);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		EKLHBHHEEEM.WriteTo(ref PIDKCNDGKEF, PMFGPMOFLME);
		HEKMHPCLLLN.WriteTo(ref PIDKCNDGKEF, ICEGHHFLCOB);
		BNOOEHNCLCP.WriteTo(ref PIDKCNDGKEF, LDIMPEHIFBG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GEGLHJAMGBL(GEGLHJAMGBL FAGMGGJEEDO)
		: this()
	{
		EKLHBHHEEEM = FAGMGGJEEDO.EKLHBHHEEEM.Clone();
		HEKMHPCLLLN = FAGMGGJEEDO.HEKMHPCLLLN.Clone();
		BNOOEHNCLCP = FAGMGGJEEDO.BNOOEHNCLCP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GEGLHJAMGBL Clone()
	{
		return new GEGLHJAMGBL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GEGLHJAMGBL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= EKLHBHHEEEM.GetHashCode();
		num ^= HEKMHPCLLLN.GetHashCode();
		num ^= BNOOEHNCLCP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GEGLHJAMGBL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!EKLHBHHEEEM.Equals(FAGMGGJEEDO.EKLHBHHEEEM))
		{
			return false;
		}
		if (!HEKMHPCLLLN.Equals(FAGMGGJEEDO.HEKMHPCLLLN))
		{
			return false;
		}
		if (!BNOOEHNCLCP.Equals(FAGMGGJEEDO.BNOOEHNCLCP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += EKLHBHHEEEM.CalculateSize(PMFGPMOFLME);
		num += HEKMHPCLLLN.CalculateSize(ICEGHHFLCOB);
		num += BNOOEHNCLCP.CalculateSize(LDIMPEHIFBG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GEGLHJAMGBL()
	{
	}
}
