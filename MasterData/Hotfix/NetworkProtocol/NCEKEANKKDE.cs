using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NCEKEANKKDE : IMessage<NCEKEANKKDE>, IMessage, IEquatable<NCEKEANKKDE>, IDeepCloneable<NCEKEANKKDE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NCEKEANKKDE> MMNJJHHIGGP = new MessageParser<NCEKEANKKDE>(() => new NCEKEANKKDE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DMNLMFOIFOG = 1;

	private static readonly FieldCodec<HJJCNPKOOOE> KHNALNCKEBB = FieldCodec.ForMessage(10u, HJJCNPKOOOE.IDHIIDONIOL);

	private readonly RepeatedField<HJJCNPKOOOE> FAFLIBDLNPM = new RepeatedField<HJJCNPKOOOE>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NCEKEANKKDE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<HJJCNPKOOOE> FDKDANOLAJH => FAFLIBDLNPM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NCEKEANKKDE()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 21913u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NCEKEANKKDE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FAFLIBDLNPM.Add(FAGMGGJEEDO.FAFLIBDLNPM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NCEKEANKKDE Clone()
	{
		return new NCEKEANKKDE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NCEKEANKKDE(NCEKEANKKDE FAGMGGJEEDO)
		: this()
	{
		FAFLIBDLNPM = FAGMGGJEEDO.FAFLIBDLNPM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				FAFLIBDLNPM.AddEntriesFrom(ref NJLELAOLJLP, KHNALNCKEBB);
			}
		}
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NCEKEANKKDE FAGMGGJEEDO)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCEKEANKKDE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
}
