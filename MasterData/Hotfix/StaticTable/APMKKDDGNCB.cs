using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class APMKKDDGNCB : global::LINLNMOMNGG<HEOCHJLMBFC>, IMessage<APMKKDDGNCB>, IMessage, IEquatable<APMKKDDGNCB>, IDeepCloneable<APMKKDDGNCB>
{
	private static readonly MessageParser<APMKKDDGNCB> MMNJJHHIGGP = new MessageParser<APMKKDDGNCB>(() => new APMKKDDGNCB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HEOCHJLMBFC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HEOCHJLMBFC.IDHIIDONIOL);

	private readonly RepeatedField<HEOCHJLMBFC> LOMMLHFDEBO = new RepeatedField<HEOCHJLMBFC>();

	[DebuggerNonUserCode]
	public static MessageParser<APMKKDDGNCB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleBuffSettlementReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HEOCHJLMBFC> MDOEPDEILIN => LOMMLHFDEBO;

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
	public bool Equals(APMKKDDGNCB FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as APMKKDDGNCB);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public APMKKDDGNCB(APMKKDDGNCB FAGMGGJEEDO)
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
	public APMKKDDGNCB()
	{
	}

	public override RepeatedField<HEOCHJLMBFC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(APMKKDDGNCB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public APMKKDDGNCB Clone()
	{
		return new APMKKDDGNCB(this);
	}
}
