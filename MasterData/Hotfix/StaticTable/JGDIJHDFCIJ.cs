using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JGDIJHDFCIJ : global::LINLNMOMNGG<HBLIICJJLDC>, IMessage<JGDIJHDFCIJ>, IMessage, IEquatable<JGDIJHDFCIJ>, IDeepCloneable<JGDIJHDFCIJ>
{
	private static readonly MessageParser<JGDIJHDFCIJ> MMNJJHHIGGP = new MessageParser<JGDIJHDFCIJ>(() => new JGDIJHDFCIJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HBLIICJJLDC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HBLIICJJLDC.IDHIIDONIOL);

	private readonly RepeatedField<HBLIICJJLDC> LOMMLHFDEBO = new RepeatedField<HBLIICJJLDC>();

	[DebuggerNonUserCode]
	public static MessageParser<JGDIJHDFCIJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DailyCheckinReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HBLIICJJLDC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(JGDIJHDFCIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JGDIJHDFCIJ Clone()
	{
		return new JGDIJHDFCIJ(this);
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

	public override RepeatedField<HBLIICJJLDC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGDIJHDFCIJ);
	}

	[DebuggerNonUserCode]
	public JGDIJHDFCIJ(JGDIJHDFCIJ FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public JGDIJHDFCIJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(JGDIJHDFCIJ FAGMGGJEEDO)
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
}
