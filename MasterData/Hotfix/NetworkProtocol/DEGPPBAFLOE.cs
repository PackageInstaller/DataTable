using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DEGPPBAFLOE : IMessage<DEGPPBAFLOE>, IMessage, IEquatable<DEGPPBAFLOE>, IDeepCloneable<DEGPPBAFLOE>, IBufferMessage
{
	private static readonly MessageParser<DEGPPBAFLOE> MMNJJHHIGGP = new MessageParser<DEGPPBAFLOE>(() => new DEGPPBAFLOE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OJKJICMFCAN = 1;

	private uint KAPGPGMAAPL;

	public const int LFICDCOHGLF = 2;

	private static readonly FieldCodec<KJGONKDLOBH> HDALNKPLPJK = FieldCodec.ForMessage(18u, KJGONKDLOBH.IDHIIDONIOL);

	private readonly RepeatedField<KJGONKDLOBH> KECKOODOAJP = new RepeatedField<KJGONKDLOBH>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DEGPPBAFLOE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MIABIJBFLBE
	{
		get
		{
			return KAPGPGMAAPL;
		}
		set
		{
			KAPGPGMAAPL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<KJGONKDLOBH> CONMKNPOAPA => KECKOODOAJP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DEGPPBAFLOE(DEGPPBAFLOE FAGMGGJEEDO)
		: this()
	{
		KAPGPGMAAPL = FAGMGGJEEDO.KAPGPGMAAPL;
		KECKOODOAJP = FAGMGGJEEDO.KECKOODOAJP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				MIABIJBFLBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				KECKOODOAJP.AddEntriesFrom(ref NJLELAOLJLP, HDALNKPLPJK);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DEGPPBAFLOE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MIABIJBFLBE != 0)
			{
				MIABIJBFLBE = FAGMGGJEEDO.MIABIJBFLBE;
			}
			KECKOODOAJP.Add(FAGMGGJEEDO.KECKOODOAJP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MIABIJBFLBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MIABIJBFLBE);
		}
		KECKOODOAJP.WriteTo(ref PIDKCNDGKEF, HDALNKPLPJK);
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
		if (MIABIJBFLBE != 0)
		{
			num ^= MIABIJBFLBE.GetHashCode();
		}
		num ^= KECKOODOAJP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DEGPPBAFLOE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MIABIJBFLBE != FAGMGGJEEDO.MIABIJBFLBE)
		{
			return false;
		}
		if (!KECKOODOAJP.Equals(FAGMGGJEEDO.KECKOODOAJP))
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
		if (MIABIJBFLBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIABIJBFLBE);
		}
		num += KECKOODOAJP.CalculateSize(HDALNKPLPJK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DEGPPBAFLOE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DEGPPBAFLOE()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DEGPPBAFLOE Clone()
	{
		return new DEGPPBAFLOE(this);
	}
}
