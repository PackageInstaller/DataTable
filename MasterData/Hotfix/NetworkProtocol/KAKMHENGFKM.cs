using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KAKMHENGFKM : IMessage<KAKMHENGFKM>, IMessage, IEquatable<KAKMHENGFKM>, IDeepCloneable<KAKMHENGFKM>, IBufferMessage
{
	private static readonly MessageParser<KAKMHENGFKM> MMNJJHHIGGP = new MessageParser<KAKMHENGFKM>(() => new KAKMHENGFKM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HGGFIBDKJFC = 1;

	private static readonly FieldCodec<KOBCEEDIILF> MFNNKMFEGIA = FieldCodec.ForMessage(10u, KOBCEEDIILF.IDHIIDONIOL);

	private readonly RepeatedField<KOBCEEDIILF> ELDLNOEPHDD = new RepeatedField<KOBCEEDIILF>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KAKMHENGFKM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MailReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KOBCEEDIILF> ODDMLHJIHPJ => ELDLNOEPHDD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KAKMHENGFKM(KAKMHENGFKM FAGMGGJEEDO)
		: this()
	{
		ELDLNOEPHDD = FAGMGGJEEDO.ELDLNOEPHDD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KAKMHENGFKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			ELDLNOEPHDD.Add(FAGMGGJEEDO.ELDLNOEPHDD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		num += ELDLNOEPHDD.CalculateSize(MFNNKMFEGIA);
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
		return Equals(FAGMGGJEEDO as KAKMHENGFKM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KAKMHENGFKM Clone()
	{
		return new KAKMHENGFKM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KAKMHENGFKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!ELDLNOEPHDD.Equals(FAGMGGJEEDO.ELDLNOEPHDD))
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
				ELDLNOEPHDD.AddEntriesFrom(ref NJLELAOLJLP, MFNNKMFEGIA);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KAKMHENGFKM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ELDLNOEPHDD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		ELDLNOEPHDD.WriteTo(ref PIDKCNDGKEF, MFNNKMFEGIA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
