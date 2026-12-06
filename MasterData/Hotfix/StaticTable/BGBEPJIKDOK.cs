using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BGBEPJIKDOK : global::LINLNMOMNGG<ONKIIIMJEGC>, IMessage<BGBEPJIKDOK>, IMessage, IEquatable<BGBEPJIKDOK>, IDeepCloneable<BGBEPJIKDOK>
{
	private static readonly MessageParser<BGBEPJIKDOK> MMNJJHHIGGP = new MessageParser<BGBEPJIKDOK>(() => new BGBEPJIKDOK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ONKIIIMJEGC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ONKIIIMJEGC.IDHIIDONIOL);

	private readonly RepeatedField<ONKIIIMJEGC> LOMMLHFDEBO = new RepeatedField<ONKIIIMJEGC>();

	[DebuggerNonUserCode]
	public static MessageParser<BGBEPJIKDOK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleConditionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ONKIIIMJEGC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public BGBEPJIKDOK()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BGBEPJIKDOK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BGBEPJIKDOK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public BGBEPJIKDOK(BGBEPJIKDOK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(BGBEPJIKDOK FAGMGGJEEDO)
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
	public BGBEPJIKDOK Clone()
	{
		return new BGBEPJIKDOK(this);
	}

	public override RepeatedField<ONKIIIMJEGC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
