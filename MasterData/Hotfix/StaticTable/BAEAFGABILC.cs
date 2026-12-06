using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BAEAFGABILC : global::LINLNMOMNGG<LHFNNINMEIA>, IMessage<BAEAFGABILC>, IMessage, IEquatable<BAEAFGABILC>, IDeepCloneable<BAEAFGABILC>
{
	private static readonly MessageParser<BAEAFGABILC> MMNJJHHIGGP = new MessageParser<BAEAFGABILC>(() => new BAEAFGABILC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LHFNNINMEIA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LHFNNINMEIA.IDHIIDONIOL);

	private readonly RepeatedField<LHFNNINMEIA> LOMMLHFDEBO = new RepeatedField<LHFNNINMEIA>();

	[DebuggerNonUserCode]
	public static MessageParser<BAEAFGABILC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EmojiGroupReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LHFNNINMEIA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BAEAFGABILC()
	{
	}

	public override RepeatedField<LHFNNINMEIA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BAEAFGABILC);
	}

	[DebuggerNonUserCode]
	public BAEAFGABILC(BAEAFGABILC FAGMGGJEEDO)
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
	public void MergeFrom(BAEAFGABILC FAGMGGJEEDO)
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
	public bool Equals(BAEAFGABILC FAGMGGJEEDO)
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
	public BAEAFGABILC Clone()
	{
		return new BAEAFGABILC(this);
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
