using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JIKCJJKJODJ : global::LINLNMOMNGG<MIHNNHMNDNH>, IMessage<JIKCJJKJODJ>, IMessage, IEquatable<JIKCJJKJODJ>, IDeepCloneable<JIKCJJKJODJ>
{
	private static readonly MessageParser<JIKCJJKJODJ> MMNJJHHIGGP = new MessageParser<JIKCJJKJODJ>(() => new JIKCJJKJODJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MIHNNHMNDNH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MIHNNHMNDNH.IDHIIDONIOL);

	private readonly RepeatedField<MIHNNHMNDNH> LOMMLHFDEBO = new RepeatedField<MIHNNHMNDNH>();

	[DebuggerNonUserCode]
	public static MessageParser<JIKCJJKJODJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackActivityPaidSignReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MIHNNHMNDNH> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<MIHNNHMNDNH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(JIKCJJKJODJ FAGMGGJEEDO)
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
	public JIKCJJKJODJ Clone()
	{
		return new JIKCJJKJODJ(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JIKCJJKJODJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JIKCJJKJODJ()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIKCJJKJODJ);
	}

	[DebuggerNonUserCode]
	public JIKCJJKJODJ(JIKCJJKJODJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
