using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BKIHNHFHPOJ : global::LINLNMOMNGG<HDNNHGHIHAH>, IMessage<BKIHNHFHPOJ>, IMessage, IEquatable<BKIHNHFHPOJ>, IDeepCloneable<BKIHNHFHPOJ>
{
	private static readonly MessageParser<BKIHNHFHPOJ> MMNJJHHIGGP = new MessageParser<BKIHNHFHPOJ>(() => new BKIHNHFHPOJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HDNNHGHIHAH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HDNNHGHIHAH.IDHIIDONIOL);

	private readonly RepeatedField<HDNNHGHIHAH> LOMMLHFDEBO = new RepeatedField<HDNNHGHIHAH>();

	[DebuggerNonUserCode]
	public static MessageParser<BKIHNHFHPOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanEventEnemyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HDNNHGHIHAH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BKIHNHFHPOJ()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<HDNNHGHIHAH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(BKIHNHFHPOJ FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public BKIHNHFHPOJ Clone()
	{
		return new BKIHNHFHPOJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BKIHNHFHPOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BKIHNHFHPOJ);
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
	public BKIHNHFHPOJ(BKIHNHFHPOJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
