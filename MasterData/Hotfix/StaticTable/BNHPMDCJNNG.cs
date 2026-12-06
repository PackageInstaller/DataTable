using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BNHPMDCJNNG : global::LINLNMOMNGG<DEHPPKFGHFD>, IMessage<BNHPMDCJNNG>, IMessage, IEquatable<BNHPMDCJNNG>, IDeepCloneable<BNHPMDCJNNG>
{
	private static readonly MessageParser<BNHPMDCJNNG> MMNJJHHIGGP = new MessageParser<BNHPMDCJNNG>(() => new BNHPMDCJNNG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DEHPPKFGHFD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DEHPPKFGHFD.IDHIIDONIOL);

	private readonly RepeatedField<DEHPPKFGHFD> LOMMLHFDEBO = new RepeatedField<DEHPPKFGHFD>();

	[DebuggerNonUserCode]
	public static MessageParser<BNHPMDCJNNG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ReplaceSkillReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DEHPPKFGHFD> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<DEHPPKFGHFD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BNHPMDCJNNG);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public BNHPMDCJNNG Clone()
	{
		return new BNHPMDCJNNG(this);
	}

	[DebuggerNonUserCode]
	public BNHPMDCJNNG()
	{
	}

	[DebuggerNonUserCode]
	public BNHPMDCJNNG(BNHPMDCJNNG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(BNHPMDCJNNG FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BNHPMDCJNNG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
