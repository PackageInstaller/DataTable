using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BJBENJIFFIP : IMessage<BJBENJIFFIP>, IMessage, IEquatable<BJBENJIFFIP>, IDeepCloneable<BJBENJIFFIP>, IBufferMessage
{
	private static readonly MessageParser<BJBENJIFFIP> MMNJJHHIGGP = new MessageParser<BJBENJIFFIP>(() => new BJBENJIFFIP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AJOMFBCEGGB = 1;

	private static readonly MapField<uint, GGAILGGFCGM>.Codec CFCEOMOAEGK = new MapField<uint, GGAILGGFCGM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GGAILGGFCGM.IDHIIDONIOL), 10u);

	private readonly MapField<uint, GGAILGGFCGM> DFHFKEAOIOI = new MapField<uint, GGAILGGFCGM>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BJBENJIFFIP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BaseReflection.Descriptor.MessageTypes.get_Item(14);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, GGAILGGFCGM> LPFKNNMFFHL => DFHFKEAOIOI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BJBENJIFFIP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			DFHFKEAOIOI.Add(FAGMGGJEEDO.DFHFKEAOIOI);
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
	public bool Equals(BJBENJIFFIP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LPFKNNMFFHL.Equals(FAGMGGJEEDO.LPFKNNMFFHL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJBENJIFFIP(BJBENJIFFIP FAGMGGJEEDO)
		: this()
	{
		DFHFKEAOIOI = FAGMGGJEEDO.DFHFKEAOIOI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		DFHFKEAOIOI.WriteTo(ref PIDKCNDGKEF, CFCEOMOAEGK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJBENJIFFIP Clone()
	{
		return new BJBENJIFFIP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += DFHFKEAOIOI.CalculateSize(CFCEOMOAEGK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BJBENJIFFIP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LPFKNNMFFHL.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
		return Equals(FAGMGGJEEDO as BJBENJIFFIP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				DFHFKEAOIOI.AddEntriesFrom(ref NJLELAOLJLP, CFCEOMOAEGK);
			}
		}
	}
}
