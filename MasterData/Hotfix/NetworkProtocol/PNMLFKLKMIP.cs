using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PNMLFKLKMIP : IMessage<PNMLFKLKMIP>, IMessage, IEquatable<PNMLFKLKMIP>, IDeepCloneable<PNMLFKLKMIP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PNMLFKLKMIP> MMNJJHHIGGP = new MessageParser<PNMLFKLKMIP>(() => new PNMLFKLKMIP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JIDGLKBCGLH = 1;

	private static readonly FieldCodec<FBABFDCANHJ> IOOOOKJHJBO = FieldCodec.ForMessage(10u, FBABFDCANHJ.IDHIIDONIOL);

	private readonly RepeatedField<FBABFDCANHJ> JAIMFCMCLOM = new RepeatedField<FBABFDCANHJ>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PNMLFKLKMIP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDishReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FBABFDCANHJ> CKIOEKAGNNF => JAIMFCMCLOM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JAIMFCMCLOM.WriteTo(ref PIDKCNDGKEF, IOOOOKJHJBO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PNMLFKLKMIP Clone()
	{
		return new PNMLFKLKMIP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PNMLFKLKMIP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += JAIMFCMCLOM.CalculateSize(IOOOOKJHJBO);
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
				JAIMFCMCLOM.AddEntriesFrom(ref NJLELAOLJLP, IOOOOKJHJBO);
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29516u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PNMLFKLKMIP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PNMLFKLKMIP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JAIMFCMCLOM.Add(FAGMGGJEEDO.JAIMFCMCLOM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PNMLFKLKMIP(PNMLFKLKMIP FAGMGGJEEDO)
		: this()
	{
		JAIMFCMCLOM = FAGMGGJEEDO.JAIMFCMCLOM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JAIMFCMCLOM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PNMLFKLKMIP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JAIMFCMCLOM.Equals(FAGMGGJEEDO.JAIMFCMCLOM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
