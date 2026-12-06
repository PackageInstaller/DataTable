using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DAHFBJLFCHI : global::LINLNMOMNGG<GJEPLEHOIJI>, IMessage<DAHFBJLFCHI>, IMessage, IEquatable<DAHFBJLFCHI>, IDeepCloneable<DAHFBJLFCHI>
{
	private static readonly MessageParser<DAHFBJLFCHI> MMNJJHHIGGP = new MessageParser<DAHFBJLFCHI>(() => new DAHFBJLFCHI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GJEPLEHOIJI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GJEPLEHOIJI.IDHIIDONIOL);

	private readonly RepeatedField<GJEPLEHOIJI> LOMMLHFDEBO = new RepeatedField<GJEPLEHOIJI>();

	[DebuggerNonUserCode]
	public static MessageParser<DAHFBJLFCHI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarIndividualrewardReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GJEPLEHOIJI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DAHFBJLFCHI Clone()
	{
		return new DAHFBJLFCHI(this);
	}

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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DAHFBJLFCHI()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(DAHFBJLFCHI FAGMGGJEEDO)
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
	public void MergeFrom(DAHFBJLFCHI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DAHFBJLFCHI);
	}

	[DebuggerNonUserCode]
	public DAHFBJLFCHI(DAHFBJLFCHI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<GJEPLEHOIJI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
