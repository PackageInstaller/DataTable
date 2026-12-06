using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NEPOMLFGDMI : global::LINLNMOMNGG<OMIONEBGOJB>, IMessage<NEPOMLFGDMI>, IMessage, IEquatable<NEPOMLFGDMI>, IDeepCloneable<NEPOMLFGDMI>
{
	private static readonly MessageParser<NEPOMLFGDMI> MMNJJHHIGGP = new MessageParser<NEPOMLFGDMI>(() => new NEPOMLFGDMI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OMIONEBGOJB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OMIONEBGOJB.IDHIIDONIOL);

	private readonly RepeatedField<OMIONEBGOJB> LOMMLHFDEBO = new RepeatedField<OMIONEBGOJB>();

	[DebuggerNonUserCode]
	public static MessageParser<NEPOMLFGDMI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTargetConditionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OMIONEBGOJB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(NEPOMLFGDMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NEPOMLFGDMI FAGMGGJEEDO)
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
	public NEPOMLFGDMI(NEPOMLFGDMI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<OMIONEBGOJB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public NEPOMLFGDMI()
	{
	}

	[DebuggerNonUserCode]
	public NEPOMLFGDMI Clone()
	{
		return new NEPOMLFGDMI(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NEPOMLFGDMI);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
}
