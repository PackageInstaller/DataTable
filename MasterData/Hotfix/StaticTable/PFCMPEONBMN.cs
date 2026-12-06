using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PFCMPEONBMN : global::LINLNMOMNGG<EPPIGPEPNHC>, IMessage<PFCMPEONBMN>, IMessage, IEquatable<PFCMPEONBMN>, IDeepCloneable<PFCMPEONBMN>
{
	private static readonly MessageParser<PFCMPEONBMN> MMNJJHHIGGP = new MessageParser<PFCMPEONBMN>(() => new PFCMPEONBMN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EPPIGPEPNHC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EPPIGPEPNHC.IDHIIDONIOL);

	private readonly RepeatedField<EPPIGPEPNHC> LOMMLHFDEBO = new RepeatedField<EPPIGPEPNHC>();

	[DebuggerNonUserCode]
	public static MessageParser<PFCMPEONBMN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildBattleRankReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EPPIGPEPNHC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(PFCMPEONBMN FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public PFCMPEONBMN()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(PFCMPEONBMN FAGMGGJEEDO)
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
	public PFCMPEONBMN(PFCMPEONBMN FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PFCMPEONBMN);
	}

	[DebuggerNonUserCode]
	public PFCMPEONBMN Clone()
	{
		return new PFCMPEONBMN(this);
	}

	public override RepeatedField<EPPIGPEPNHC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
