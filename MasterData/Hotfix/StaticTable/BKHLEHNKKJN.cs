using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BKHLEHNKKJN : global::LINLNMOMNGG<LLKOOHJLCGB>, IMessage<BKHLEHNKKJN>, IMessage, IEquatable<BKHLEHNKKJN>, IDeepCloneable<BKHLEHNKKJN>
{
	private static readonly MessageParser<BKHLEHNKKJN> MMNJJHHIGGP = new MessageParser<BKHLEHNKKJN>(() => new BKHLEHNKKJN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LLKOOHJLCGB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LLKOOHJLCGB.IDHIIDONIOL);

	private readonly RepeatedField<LLKOOHJLCGB> LOMMLHFDEBO = new RepeatedField<LLKOOHJLCGB>();

	[DebuggerNonUserCode]
	public static MessageParser<BKHLEHNKKJN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PlayerAvatarCollectionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LLKOOHJLCGB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BKHLEHNKKJN()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BKHLEHNKKJN);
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
	public bool Equals(BKHLEHNKKJN FAGMGGJEEDO)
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

	public override RepeatedField<LLKOOHJLCGB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BKHLEHNKKJN FAGMGGJEEDO)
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
	public BKHLEHNKKJN Clone()
	{
		return new BKHLEHNKKJN(this);
	}

	[DebuggerNonUserCode]
	public BKHLEHNKKJN(BKHLEHNKKJN FAGMGGJEEDO)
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
}
