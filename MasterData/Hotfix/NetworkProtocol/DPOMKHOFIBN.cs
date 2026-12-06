using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DPOMKHOFIBN : IMessage<DPOMKHOFIBN>, IMessage, IEquatable<DPOMKHOFIBN>, IDeepCloneable<DPOMKHOFIBN>, IBufferMessage
{
	private static readonly MessageParser<DPOMKHOFIBN> MMNJJHHIGGP = new MessageParser<DPOMKHOFIBN>(() => new DPOMKHOFIBN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LGIFCGLEFMG = 1;

	private static readonly FieldCodec<CIDGKELKDDP> AALJFJKFDIM = FieldCodec.ForMessage(10u, CIDGKELKDDP.IDHIIDONIOL);

	private readonly RepeatedField<CIDGKELKDDP> NIGFGKAAPNJ = new RepeatedField<CIDGKELKDDP>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DPOMKHOFIBN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BarrackReflection.Descriptor.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<CIDGKELKDDP> AEFJFPLMFGH => NIGFGKAAPNJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DPOMKHOFIBN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DPOMKHOFIBN Clone()
	{
		return new DPOMKHOFIBN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NIGFGKAAPNJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DPOMKHOFIBN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NIGFGKAAPNJ.Add(FAGMGGJEEDO.NIGFGKAAPNJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DPOMKHOFIBN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NIGFGKAAPNJ.Equals(FAGMGGJEEDO.NIGFGKAAPNJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DPOMKHOFIBN(DPOMKHOFIBN FAGMGGJEEDO)
		: this()
	{
		NIGFGKAAPNJ = FAGMGGJEEDO.NIGFGKAAPNJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NIGFGKAAPNJ.WriteTo(ref PIDKCNDGKEF, AALJFJKFDIM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public DPOMKHOFIBN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += NIGFGKAAPNJ.CalculateSize(AALJFJKFDIM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				NIGFGKAAPNJ.AddEntriesFrom(ref NJLELAOLJLP, AALJFJKFDIM);
			}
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
	public override string ToString()
	{
		return string.Empty;
	}
}
