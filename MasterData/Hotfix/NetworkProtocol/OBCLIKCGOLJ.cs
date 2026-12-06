using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OBCLIKCGOLJ : IMessage<OBCLIKCGOLJ>, IMessage, IEquatable<OBCLIKCGOLJ>, IDeepCloneable<OBCLIKCGOLJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<OBCLIKCGOLJ> MMNJJHHIGGP = new MessageParser<OBCLIKCGOLJ>(() => new OBCLIKCGOLJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HJIMCEJKBOK = 1;

	private static readonly FieldCodec<JDENBPILABA> ILEAIPAJDHC = FieldCodec.ForMessage(10u, JDENBPILABA.IDHIIDONIOL);

	private readonly RepeatedField<JDENBPILABA> PEFAICGPIOA = new RepeatedField<JDENBPILABA>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OBCLIKCGOLJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(89);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<JDENBPILABA> FOACDNMBADG => PEFAICGPIOA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OBCLIKCGOLJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PEFAICGPIOA.Equals(FAGMGGJEEDO.PEFAICGPIOA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBCLIKCGOLJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PEFAICGPIOA.WriteTo(ref PIDKCNDGKEF, ILEAIPAJDHC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += PEFAICGPIOA.CalculateSize(ILEAIPAJDHC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OBCLIKCGOLJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PEFAICGPIOA.Add(FAGMGGJEEDO.PEFAICGPIOA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PEFAICGPIOA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 20087u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OBCLIKCGOLJ Clone()
	{
		return new OBCLIKCGOLJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OBCLIKCGOLJ(OBCLIKCGOLJ FAGMGGJEEDO)
		: this()
	{
		PEFAICGPIOA = FAGMGGJEEDO.PEFAICGPIOA.Clone();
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
				PEFAICGPIOA.AddEntriesFrom(ref NJLELAOLJLP, ILEAIPAJDHC);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OBCLIKCGOLJ()
	{
	}
}
