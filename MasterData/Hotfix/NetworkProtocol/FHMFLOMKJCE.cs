using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FHMFLOMKJCE : IMessage<FHMFLOMKJCE>, IMessage, IEquatable<FHMFLOMKJCE>, IDeepCloneable<FHMFLOMKJCE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FHMFLOMKJCE> MMNJJHHIGGP = new MessageParser<FHMFLOMKJCE>(() => new FHMFLOMKJCE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DMNLMFOIFOG = 1;

	private static readonly FieldCodec<EGJIPMNLFBK> KHNALNCKEBB = FieldCodec.ForMessage(10u, EGJIPMNLFBK.IDHIIDONIOL);

	private readonly RepeatedField<EGJIPMNLFBK> FAFLIBDLNPM = new RepeatedField<EGJIPMNLFBK>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FHMFLOMKJCE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(17);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EGJIPMNLFBK> FDKDANOLAJH => FAFLIBDLNPM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FHMFLOMKJCE Clone()
	{
		return new FHMFLOMKJCE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FHMFLOMKJCE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FAFLIBDLNPM.Equals(FAGMGGJEEDO.FAFLIBDLNPM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 21945u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FHMFLOMKJCE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FHMFLOMKJCE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += FAFLIBDLNPM.CalculateSize(KHNALNCKEBB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FAFLIBDLNPM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FHMFLOMKJCE(FHMFLOMKJCE FAGMGGJEEDO)
		: this()
	{
		FAFLIBDLNPM = FAGMGGJEEDO.FAFLIBDLNPM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FAFLIBDLNPM.WriteTo(ref PIDKCNDGKEF, KHNALNCKEBB);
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
	public void MergeFrom(FHMFLOMKJCE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FAFLIBDLNPM.Add(FAGMGGJEEDO.FAFLIBDLNPM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				FAFLIBDLNPM.AddEntriesFrom(ref NJLELAOLJLP, KHNALNCKEBB);
			}
		}
	}
}
