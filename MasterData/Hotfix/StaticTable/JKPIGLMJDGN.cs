using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JKPIGLMJDGN : global::LINLNMOMNGG<KOKAKOFIFFO>, IMessage<JKPIGLMJDGN>, IMessage, IEquatable<JKPIGLMJDGN>, IDeepCloneable<JKPIGLMJDGN>
{
	private static readonly MessageParser<JKPIGLMJDGN> MMNJJHHIGGP = new MessageParser<JKPIGLMJDGN>(() => new JKPIGLMJDGN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KOKAKOFIFFO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KOKAKOFIFFO.IDHIIDONIOL);

	private readonly RepeatedField<KOKAKOFIFFO> LOMMLHFDEBO = new RepeatedField<KOKAKOFIFFO>();

	[DebuggerNonUserCode]
	public static MessageParser<JKPIGLMJDGN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossScoreRewardsReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KOKAKOFIFFO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(JKPIGLMJDGN FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JKPIGLMJDGN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<KOKAKOFIFFO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKPIGLMJDGN);
	}

	[DebuggerNonUserCode]
	public JKPIGLMJDGN Clone()
	{
		return new JKPIGLMJDGN(this);
	}

	[DebuggerNonUserCode]
	public JKPIGLMJDGN()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public JKPIGLMJDGN(JKPIGLMJDGN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
