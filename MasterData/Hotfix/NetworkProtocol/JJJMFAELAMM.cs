using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JJJMFAELAMM : IMessage<JJJMFAELAMM>, IMessage, IEquatable<JJJMFAELAMM>, IDeepCloneable<JJJMFAELAMM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JJJMFAELAMM> MMNJJHHIGGP = new MessageParser<JJJMFAELAMM>(() => new JJJMFAELAMM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MKBIPCFJNMP = 1;

	private static readonly FieldCodec<uint> DJBMGJLMHNC = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> MDGMCOIEFJI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JJJMFAELAMM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => QuestReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DDAJLKDBOMP => MDGMCOIEFJI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
		num ^= MDGMCOIEFJI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JJJMFAELAMM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JJJMFAELAMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MDGMCOIEFJI.Add(FAGMGGJEEDO.MDGMCOIEFJI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				MDGMCOIEFJI.AddEntriesFrom(ref NJLELAOLJLP, DJBMGJLMHNC);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MDGMCOIEFJI.CalculateSize(DJBMGJLMHNC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JJJMFAELAMM Clone()
	{
		return new JJJMFAELAMM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JJJMFAELAMM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JJJMFAELAMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MDGMCOIEFJI.Equals(FAGMGGJEEDO.MDGMCOIEFJI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MDGMCOIEFJI.WriteTo(ref PIDKCNDGKEF, DJBMGJLMHNC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10829u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JJJMFAELAMM(JJJMFAELAMM FAGMGGJEEDO)
		: this()
	{
		MDGMCOIEFJI = FAGMGGJEEDO.MDGMCOIEFJI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
