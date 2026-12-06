using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LJGOBAGPDJM : global::LINLNMOMNGG<FJEKOPKMGFC>, IMessage<LJGOBAGPDJM>, IMessage, IEquatable<LJGOBAGPDJM>, IDeepCloneable<LJGOBAGPDJM>
{
	private static readonly MessageParser<LJGOBAGPDJM> MMNJJHHIGGP = new MessageParser<LJGOBAGPDJM>(() => new LJGOBAGPDJM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FJEKOPKMGFC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FJEKOPKMGFC.IDHIIDONIOL);

	private readonly RepeatedField<FJEKOPKMGFC> LOMMLHFDEBO = new RepeatedField<FJEKOPKMGFC>();

	[DebuggerNonUserCode]
	public static MessageParser<LJGOBAGPDJM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NrtpvpTaskGuideReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FJEKOPKMGFC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LJGOBAGPDJM(LJGOBAGPDJM FAGMGGJEEDO)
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
	public LJGOBAGPDJM()
	{
	}

	public override RepeatedField<FJEKOPKMGFC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJGOBAGPDJM);
	}

	[DebuggerNonUserCode]
	public LJGOBAGPDJM Clone()
	{
		return new LJGOBAGPDJM(this);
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
	public bool Equals(LJGOBAGPDJM FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LJGOBAGPDJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
