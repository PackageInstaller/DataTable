using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GDLIIIJNPAE : IMessage<GDLIIIJNPAE>, IMessage, IEquatable<GDLIIIJNPAE>, IDeepCloneable<GDLIIIJNPAE>, IBufferMessage
{
	private static readonly MessageParser<GDLIIIJNPAE> MMNJJHHIGGP = new MessageParser<GDLIIIJNPAE>(() => new GDLIIIJNPAE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GFEPDLLMBIK = 1;

	private static readonly FieldCodec<KDIKNDHONGM> OIEMNOBEHNG = FieldCodec.ForMessage(10u, KDIKNDHONGM.IDHIIDONIOL);

	private readonly RepeatedField<KDIKNDHONGM> IKJABADJMGB = new RepeatedField<KDIKNDHONGM>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GDLIIIJNPAE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KDIKNDHONGM> EKKCDMOBMPC => IKJABADJMGB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += IKJABADJMGB.CalculateSize(OIEMNOBEHNG);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GDLIIIJNPAE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GDLIIIJNPAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IKJABADJMGB.Add(FAGMGGJEEDO.IKJABADJMGB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IKJABADJMGB.WriteTo(ref PIDKCNDGKEF, OIEMNOBEHNG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GDLIIIJNPAE()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GDLIIIJNPAE(GDLIIIJNPAE FAGMGGJEEDO)
		: this()
	{
		IKJABADJMGB = FAGMGGJEEDO.IKJABADJMGB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GDLIIIJNPAE Clone()
	{
		return new GDLIIIJNPAE(this);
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
				IKJABADJMGB.AddEntriesFrom(ref NJLELAOLJLP, OIEMNOBEHNG);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GDLIIIJNPAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!IKJABADJMGB.Equals(FAGMGGJEEDO.IKJABADJMGB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= IKJABADJMGB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
