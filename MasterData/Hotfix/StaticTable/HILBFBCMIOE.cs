using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HILBFBCMIOE : global::LINLNMOMNGG<GAOIJNLAHEE>, IMessage<HILBFBCMIOE>, IMessage, IEquatable<HILBFBCMIOE>, IDeepCloneable<HILBFBCMIOE>
{
	private static readonly MessageParser<HILBFBCMIOE> MMNJJHHIGGP = new MessageParser<HILBFBCMIOE>(() => new HILBFBCMIOE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GAOIJNLAHEE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GAOIJNLAHEE.IDHIIDONIOL);

	private readonly RepeatedField<GAOIJNLAHEE> LOMMLHFDEBO = new RepeatedField<GAOIJNLAHEE>();

	[DebuggerNonUserCode]
	public static MessageParser<HILBFBCMIOE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspTaskReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GAOIJNLAHEE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HILBFBCMIOE()
	{
	}

	[DebuggerNonUserCode]
	public HILBFBCMIOE Clone()
	{
		return new HILBFBCMIOE(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HILBFBCMIOE FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HILBFBCMIOE(HILBFBCMIOE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public void MergeFrom(HILBFBCMIOE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HILBFBCMIOE);
	}

	public override RepeatedField<GAOIJNLAHEE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
