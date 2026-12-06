using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LFAPFMHNHNB : global::LINLNMOMNGG<BMLDAMNKKHM>, IMessage<LFAPFMHNHNB>, IMessage, IEquatable<LFAPFMHNHNB>, IDeepCloneable<LFAPFMHNHNB>
{
	private static readonly MessageParser<LFAPFMHNHNB> MMNJJHHIGGP = new MessageParser<LFAPFMHNHNB>(() => new LFAPFMHNHNB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BMLDAMNKKHM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BMLDAMNKKHM.IDHIIDONIOL);

	private readonly RepeatedField<BMLDAMNKKHM> LOMMLHFDEBO = new RepeatedField<BMLDAMNKKHM>();

	[DebuggerNonUserCode]
	public static MessageParser<LFAPFMHNHNB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleEffectReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BMLDAMNKKHM> MDOEPDEILIN => LOMMLHFDEBO;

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
	public LFAPFMHNHNB(LFAPFMHNHNB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LFAPFMHNHNB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LFAPFMHNHNB()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(LFAPFMHNHNB FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LFAPFMHNHNB);
	}

	public override RepeatedField<BMLDAMNKKHM> GHMPEKMPECH()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public LFAPFMHNHNB Clone()
	{
		return new LFAPFMHNHNB(this);
	}
}
