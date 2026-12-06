using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BEEIJBPIBAN : global::LINLNMOMNGG<AOHIOLJFJNL>, IMessage<BEEIJBPIBAN>, IMessage, IEquatable<BEEIJBPIBAN>, IDeepCloneable<BEEIJBPIBAN>
{
	private static readonly MessageParser<BEEIJBPIBAN> MMNJJHHIGGP = new MessageParser<BEEIJBPIBAN>(() => new BEEIJBPIBAN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AOHIOLJFJNL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AOHIOLJFJNL.IDHIIDONIOL);

	private readonly RepeatedField<AOHIOLJFJNL> LOMMLHFDEBO = new RepeatedField<AOHIOLJFJNL>();

	[DebuggerNonUserCode]
	public static MessageParser<BEEIJBPIBAN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponModDurReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AOHIOLJFJNL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BEEIJBPIBAN()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BEEIJBPIBAN);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<AOHIOLJFJNL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public BEEIJBPIBAN Clone()
	{
		return new BEEIJBPIBAN(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(BEEIJBPIBAN FAGMGGJEEDO)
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
	public BEEIJBPIBAN(BEEIJBPIBAN FAGMGGJEEDO)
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
	public void MergeFrom(BEEIJBPIBAN FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
