using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JKJNBFKHDCD : global::LINLNMOMNGG<KELIIHBFLPJ>, IMessage<JKJNBFKHDCD>, IMessage, IEquatable<JKJNBFKHDCD>, IDeepCloneable<JKJNBFKHDCD>
{
	private static readonly MessageParser<JKJNBFKHDCD> MMNJJHHIGGP = new MessageParser<JKJNBFKHDCD>(() => new JKJNBFKHDCD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KELIIHBFLPJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KELIIHBFLPJ.IDHIIDONIOL);

	private readonly RepeatedField<KELIIHBFLPJ> LOMMLHFDEBO = new RepeatedField<KELIIHBFLPJ>();

	[DebuggerNonUserCode]
	public static MessageParser<JKJNBFKHDCD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsIobjInfoReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KELIIHBFLPJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKJNBFKHDCD);
	}

	public override RepeatedField<KELIIHBFLPJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JKJNBFKHDCD Clone()
	{
		return new JKJNBFKHDCD(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(JKJNBFKHDCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LOMMLHFDEBO.Equals(FAGMGGJEEDO.LOMMLHFDEBO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				NJLELAOLJLP.SkipLastField();
			}
			else
			{
				LOMMLHFDEBO.AddEntriesFrom(NJLELAOLJLP, IKCNIGOHBDJ);
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JKJNBFKHDCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JKJNBFKHDCD(JKJNBFKHDCD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public JKJNBFKHDCD()
	{
	}
}
