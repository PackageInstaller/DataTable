using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HOPJKOJOIEB : IMessage<HOPJKOJOIEB>, IMessage, IEquatable<HOPJKOJOIEB>, IDeepCloneable<HOPJKOJOIEB>, IBufferMessage
{
	private static readonly MessageParser<HOPJKOJOIEB> MMNJJHHIGGP = new MessageParser<HOPJKOJOIEB>(() => new HOPJKOJOIEB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LIJGGEGJANO = 1;

	private int HGPEKBFNPLL;

	public const int CLCNCIJILLL = 2;

	private static readonly FieldCodec<JIBNNNKHFIB> JAHDEKGOLIA = FieldCodec.ForMessage(18u, JIBNNNKHFIB.IDHIIDONIOL);

	private readonly RepeatedField<JIBNNNKHFIB> JAHCAJPGKKC = new RepeatedField<JIBNNNKHFIB>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HOPJKOJOIEB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovItemReflection.Descriptor.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int BNGGGICOKPO
	{
		get
		{
			return HGPEKBFNPLL;
		}
		set
		{
			HGPEKBFNPLL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<JIBNNNKHFIB> CGEIPFNNNGC => JAHCAJPGKKC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HOPJKOJOIEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BNGGGICOKPO != FAGMGGJEEDO.BNGGGICOKPO)
		{
			return false;
		}
		if (!JAHCAJPGKKC.Equals(FAGMGGJEEDO.JAHCAJPGKKC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BNGGGICOKPO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BNGGGICOKPO);
		}
		num += JAHCAJPGKKC.CalculateSize(JAHDEKGOLIA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BNGGGICOKPO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BNGGGICOKPO);
		}
		JAHCAJPGKKC.WriteTo(ref PIDKCNDGKEF, JAHDEKGOLIA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOPJKOJOIEB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HOPJKOJOIEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BNGGGICOKPO != 0)
			{
				BNGGGICOKPO = FAGMGGJEEDO.BNGGGICOKPO;
			}
			JAHCAJPGKKC.Add(FAGMGGJEEDO.JAHCAJPGKKC);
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				BNGGGICOKPO = NJLELAOLJLP.ReadInt32();
				break;
			case 18u:
				JAHCAJPGKKC.AddEntriesFrom(ref NJLELAOLJLP, JAHDEKGOLIA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOPJKOJOIEB Clone()
	{
		return new HOPJKOJOIEB(this);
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
		return Equals(FAGMGGJEEDO as HOPJKOJOIEB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOPJKOJOIEB(HOPJKOJOIEB FAGMGGJEEDO)
		: this()
	{
		HGPEKBFNPLL = FAGMGGJEEDO.HGPEKBFNPLL;
		JAHCAJPGKKC = FAGMGGJEEDO.JAHCAJPGKKC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BNGGGICOKPO != 0)
		{
			num ^= BNGGGICOKPO.GetHashCode();
		}
		num ^= JAHCAJPGKKC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
