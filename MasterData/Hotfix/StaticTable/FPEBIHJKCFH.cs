using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FPEBIHJKCFH : global::LINLNMOMNGG<BCMNEMGLKOD>, IMessage<FPEBIHJKCFH>, IMessage, IEquatable<FPEBIHJKCFH>, IDeepCloneable<FPEBIHJKCFH>
{
	private static readonly MessageParser<FPEBIHJKCFH> MMNJJHHIGGP = new MessageParser<FPEBIHJKCFH>(() => new FPEBIHJKCFH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BCMNEMGLKOD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BCMNEMGLKOD.IDHIIDONIOL);

	private readonly RepeatedField<BCMNEMGLKOD> LOMMLHFDEBO = new RepeatedField<BCMNEMGLKOD>();

	[DebuggerNonUserCode]
	public static MessageParser<FPEBIHJKCFH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GameplayBattleReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BCMNEMGLKOD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FPEBIHJKCFH Clone()
	{
		return new FPEBIHJKCFH(this);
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
	public bool Equals(FPEBIHJKCFH FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FPEBIHJKCFH(FPEBIHJKCFH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FPEBIHJKCFH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPEBIHJKCFH);
	}

	[DebuggerNonUserCode]
	public FPEBIHJKCFH()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<BCMNEMGLKOD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
