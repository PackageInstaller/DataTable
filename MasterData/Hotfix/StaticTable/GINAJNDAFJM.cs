using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GINAJNDAFJM : global::LINLNMOMNGG<ICCPLPEBJMI>, IMessage<GINAJNDAFJM>, IMessage, IEquatable<GINAJNDAFJM>, IDeepCloneable<GINAJNDAFJM>
{
	private static readonly MessageParser<GINAJNDAFJM> MMNJJHHIGGP = new MessageParser<GINAJNDAFJM>(() => new GINAJNDAFJM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ICCPLPEBJMI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ICCPLPEBJMI.IDHIIDONIOL);

	private readonly RepeatedField<ICCPLPEBJMI> LOMMLHFDEBO = new RepeatedField<ICCPLPEBJMI>();

	[DebuggerNonUserCode]
	public static MessageParser<GINAJNDAFJM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanEventEnemyReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ICCPLPEBJMI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GINAJNDAFJM(GINAJNDAFJM FAGMGGJEEDO)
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
	public void MergeFrom(GINAJNDAFJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GINAJNDAFJM);
	}

	[DebuggerNonUserCode]
	public bool Equals(GINAJNDAFJM FAGMGGJEEDO)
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

	public override RepeatedField<ICCPLPEBJMI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public GINAJNDAFJM()
	{
	}

	[DebuggerNonUserCode]
	public GINAJNDAFJM Clone()
	{
		return new GINAJNDAFJM(this);
	}
}
