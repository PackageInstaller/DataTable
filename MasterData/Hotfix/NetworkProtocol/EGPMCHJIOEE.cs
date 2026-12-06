using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EGPMCHJIOEE : IMessage<EGPMCHJIOEE>, IMessage, IEquatable<EGPMCHJIOEE>, IDeepCloneable<EGPMCHJIOEE>, IBufferMessage
{
	private static readonly MessageParser<EGPMCHJIOEE> MMNJJHHIGGP = new MessageParser<EGPMCHJIOEE>(() => new EGPMCHJIOEE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AENIACEDBMN = 1;

	private static readonly MapField<uint, DKCPKIGDKBA>.Codec FJNMBOJODOC = new MapField<uint, DKCPKIGDKBA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, DKCPKIGDKBA.IDHIIDONIOL), 10u);

	private readonly MapField<uint, DKCPKIGDKBA> MDICMOJJHIE = new MapField<uint, DKCPKIGDKBA>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EGPMCHJIOEE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(44);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, DKCPKIGDKBA> BMMIPJLLCPI => MDICMOJJHIE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EGPMCHJIOEE(EGPMCHJIOEE FAGMGGJEEDO)
		: this()
	{
		MDICMOJJHIE = FAGMGGJEEDO.MDICMOJJHIE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BMMIPJLLCPI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EGPMCHJIOEE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EGPMCHJIOEE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MDICMOJJHIE.Add(FAGMGGJEEDO.MDICMOJJHIE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
		return Equals(FAGMGGJEEDO as EGPMCHJIOEE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EGPMCHJIOEE Clone()
	{
		return new EGPMCHJIOEE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EGPMCHJIOEE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BMMIPJLLCPI.Equals(FAGMGGJEEDO.BMMIPJLLCPI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				MDICMOJJHIE.AddEntriesFrom(ref NJLELAOLJLP, FJNMBOJODOC);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MDICMOJJHIE.WriteTo(ref PIDKCNDGKEF, FJNMBOJODOC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MDICMOJJHIE.CalculateSize(FJNMBOJODOC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
