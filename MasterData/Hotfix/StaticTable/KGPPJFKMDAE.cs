using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KGPPJFKMDAE : global::LINLNMOMNGG<AICBAHBNFCN>, IMessage<KGPPJFKMDAE>, IMessage, IEquatable<KGPPJFKMDAE>, IDeepCloneable<KGPPJFKMDAE>
{
	private static readonly MessageParser<KGPPJFKMDAE> MMNJJHHIGGP = new MessageParser<KGPPJFKMDAE>(() => new KGPPJFKMDAE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AICBAHBNFCN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AICBAHBNFCN.IDHIIDONIOL);

	private readonly RepeatedField<AICBAHBNFCN> LOMMLHFDEBO = new RepeatedField<AICBAHBNFCN>();

	[DebuggerNonUserCode]
	public static MessageParser<KGPPJFKMDAE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NLoungeNpcReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AICBAHBNFCN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(KGPPJFKMDAE FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KGPPJFKMDAE);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KGPPJFKMDAE(KGPPJFKMDAE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KGPPJFKMDAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public KGPPJFKMDAE Clone()
	{
		return new KGPPJFKMDAE(this);
	}

	[DebuggerNonUserCode]
	public KGPPJFKMDAE()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<AICBAHBNFCN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
