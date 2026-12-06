using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JBDDMMBNFBF : global::LINLNMOMNGG<GHKGGKADCBK>, IMessage<JBDDMMBNFBF>, IMessage, IEquatable<JBDDMMBNFBF>, IDeepCloneable<JBDDMMBNFBF>
{
	private static readonly MessageParser<JBDDMMBNFBF> MMNJJHHIGGP = new MessageParser<JBDDMMBNFBF>(() => new JBDDMMBNFBF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GHKGGKADCBK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GHKGGKADCBK.IDHIIDONIOL);

	private readonly RepeatedField<GHKGGKADCBK> LOMMLHFDEBO = new RepeatedField<GHKGGKADCBK>();

	[DebuggerNonUserCode]
	public static MessageParser<JBDDMMBNFBF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChallengeConditionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GHKGGKADCBK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(JBDDMMBNFBF FAGMGGJEEDO)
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
	public void MergeFrom(JBDDMMBNFBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<GHKGGKADCBK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public JBDDMMBNFBF()
	{
	}

	[DebuggerNonUserCode]
	public JBDDMMBNFBF Clone()
	{
		return new JBDDMMBNFBF(this);
	}

	[DebuggerNonUserCode]
	public JBDDMMBNFBF(JBDDMMBNFBF FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBDDMMBNFBF);
	}
}
