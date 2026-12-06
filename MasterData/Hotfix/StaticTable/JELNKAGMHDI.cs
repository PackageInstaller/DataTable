using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JELNKAGMHDI : global::LINLNMOMNGG<LBJPEKAOIOD>, IMessage<JELNKAGMHDI>, IMessage, IEquatable<JELNKAGMHDI>, IDeepCloneable<JELNKAGMHDI>
{
	private static readonly MessageParser<JELNKAGMHDI> MMNJJHHIGGP = new MessageParser<JELNKAGMHDI>(() => new JELNKAGMHDI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LBJPEKAOIOD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LBJPEKAOIOD.IDHIIDONIOL);

	private readonly RepeatedField<LBJPEKAOIOD> LOMMLHFDEBO = new RepeatedField<LBJPEKAOIOD>();

	[DebuggerNonUserCode]
	public static MessageParser<JELNKAGMHDI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleTextReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LBJPEKAOIOD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(JELNKAGMHDI FAGMGGJEEDO)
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
	public JELNKAGMHDI()
	{
	}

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

	public override RepeatedField<LBJPEKAOIOD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JELNKAGMHDI Clone()
	{
		return new JELNKAGMHDI(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JELNKAGMHDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JELNKAGMHDI);
	}

	[DebuggerNonUserCode]
	public JELNKAGMHDI(JELNKAGMHDI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
