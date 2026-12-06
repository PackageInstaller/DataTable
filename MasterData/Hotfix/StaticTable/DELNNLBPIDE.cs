using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DELNNLBPIDE : global::LINLNMOMNGG<HBALIMANELB>, IMessage<DELNNLBPIDE>, IMessage, IEquatable<DELNNLBPIDE>, IDeepCloneable<DELNNLBPIDE>
{
	private static readonly MessageParser<DELNNLBPIDE> MMNJJHHIGGP = new MessageParser<DELNNLBPIDE>(() => new DELNNLBPIDE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HBALIMANELB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HBALIMANELB.IDHIIDONIOL);

	private readonly RepeatedField<HBALIMANELB> LOMMLHFDEBO = new RepeatedField<HBALIMANELB>();

	[DebuggerNonUserCode]
	public static MessageParser<DELNNLBPIDE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PuzzleQuestionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HBALIMANELB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(DELNNLBPIDE FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public DELNNLBPIDE Clone()
	{
		return new DELNNLBPIDE(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DELNNLBPIDE);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public DELNNLBPIDE(DELNNLBPIDE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public DELNNLBPIDE()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DELNNLBPIDE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<HBALIMANELB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
