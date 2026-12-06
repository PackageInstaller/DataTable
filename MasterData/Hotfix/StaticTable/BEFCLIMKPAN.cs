using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BEFCLIMKPAN : global::LINLNMOMNGG<IBDIIODGAHP>, IMessage<BEFCLIMKPAN>, IMessage, IEquatable<BEFCLIMKPAN>, IDeepCloneable<BEFCLIMKPAN>
{
	private static readonly MessageParser<BEFCLIMKPAN> MMNJJHHIGGP = new MessageParser<BEFCLIMKPAN>(() => new BEFCLIMKPAN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IBDIIODGAHP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IBDIIODGAHP.IDHIIDONIOL);

	private readonly RepeatedField<IBDIIODGAHP> LOMMLHFDEBO = new RepeatedField<IBDIIODGAHP>();

	[DebuggerNonUserCode]
	public static MessageParser<BEFCLIMKPAN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ButtgameWitnessReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IBDIIODGAHP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BEFCLIMKPAN()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BEFCLIMKPAN FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public BEFCLIMKPAN(BEFCLIMKPAN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	public override RepeatedField<IBDIIODGAHP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public BEFCLIMKPAN Clone()
	{
		return new BEFCLIMKPAN(this);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(BEFCLIMKPAN FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BEFCLIMKPAN);
	}
}
