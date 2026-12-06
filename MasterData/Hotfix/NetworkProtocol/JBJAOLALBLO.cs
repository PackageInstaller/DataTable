using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JBJAOLALBLO : IMessage<JBJAOLALBLO>, IMessage, IEquatable<JBJAOLALBLO>, IDeepCloneable<JBJAOLALBLO>, IBufferMessage
{
	private static readonly MessageParser<JBJAOLALBLO> MMNJJHHIGGP = new MessageParser<JBJAOLALBLO>(() => new JBJAOLALBLO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BJKKJOAEPKB = 1;

	private static readonly FieldCodec<BECHNHICKHM> PEJIFEGDNDB = FieldCodec.ForMessage(10u, BECHNHICKHM.IDHIIDONIOL);

	private readonly RepeatedField<BECHNHICKHM> BFPKGGJDBAO = new RepeatedField<BECHNHICKHM>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JBJAOLALBLO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BECHNHICKHM> JDEBILKPPIB => BFPKGGJDBAO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBJAOLALBLO(JBJAOLALBLO FAGMGGJEEDO)
		: this()
	{
		BFPKGGJDBAO = FAGMGGJEEDO.BFPKGGJDBAO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				BFPKGGJDBAO.AddEntriesFrom(ref NJLELAOLJLP, PEJIFEGDNDB);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += BFPKGGJDBAO.CalculateSize(PEJIFEGDNDB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JBJAOLALBLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BFPKGGJDBAO.Add(FAGMGGJEEDO.BFPKGGJDBAO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JBJAOLALBLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BFPKGGJDBAO.Equals(FAGMGGJEEDO.BFPKGGJDBAO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JBJAOLALBLO Clone()
	{
		return new JBJAOLALBLO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BFPKGGJDBAO.WriteTo(ref PIDKCNDGKEF, PEJIFEGDNDB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BFPKGGJDBAO.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBJAOLALBLO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBJAOLALBLO()
	{
	}
}
