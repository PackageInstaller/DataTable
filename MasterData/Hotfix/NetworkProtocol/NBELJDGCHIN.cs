using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class NBELJDGCHIN : IMessage<NBELJDGCHIN>, IMessage, IEquatable<NBELJDGCHIN>, IDeepCloneable<NBELJDGCHIN>, IBufferMessage
{
	private static readonly MessageParser<NBELJDGCHIN> MMNJJHHIGGP = new MessageParser<NBELJDGCHIN>(() => new NBELJDGCHIN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CGFJNLJOGLE = 1;

	private static readonly FieldCodec<int> BPOPLPCNJIM = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> AFHEJLGIDKB = new RepeatedField<int>();

	public const int NPKLAHMNFOC = 2;

	private static readonly FieldCodec<uint> OMMJJLEHLOH = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> AACEEMADAMI = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NBELJDGCHIN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> ABJMHMEFHOE => AFHEJLGIDKB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> JKENOPCEFFC => AACEEMADAMI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NBELJDGCHIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AFHEJLGIDKB.Equals(FAGMGGJEEDO.AFHEJLGIDKB))
		{
			return false;
		}
		if (!AACEEMADAMI.Equals(FAGMGGJEEDO.AACEEMADAMI))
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
		num += AFHEJLGIDKB.CalculateSize(BPOPLPCNJIM);
		num += AACEEMADAMI.CalculateSize(OMMJJLEHLOH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NBELJDGCHIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AFHEJLGIDKB.Add(FAGMGGJEEDO.AFHEJLGIDKB);
			AACEEMADAMI.Add(FAGMGGJEEDO.AACEEMADAMI);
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
	public NBELJDGCHIN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NBELJDGCHIN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NBELJDGCHIN Clone()
	{
		return new NBELJDGCHIN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		AFHEJLGIDKB.WriteTo(ref PIDKCNDGKEF, BPOPLPCNJIM);
		AACEEMADAMI.WriteTo(ref PIDKCNDGKEF, OMMJJLEHLOH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
				AFHEJLGIDKB.AddEntriesFrom(ref NJLELAOLJLP, BPOPLPCNJIM);
				break;
			case 16u:
			case 18u:
				AACEEMADAMI.AddEntriesFrom(ref NJLELAOLJLP, OMMJJLEHLOH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AFHEJLGIDKB.GetHashCode();
		num ^= AACEEMADAMI.GetHashCode();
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NBELJDGCHIN(NBELJDGCHIN FAGMGGJEEDO)
		: this()
	{
		AFHEJLGIDKB = FAGMGGJEEDO.AFHEJLGIDKB.Clone();
		AACEEMADAMI = FAGMGGJEEDO.AACEEMADAMI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
