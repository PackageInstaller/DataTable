using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KBPBOMLOOKG : global::LINLNMOMNGG<CHMLBMPKIFC>, IMessage<KBPBOMLOOKG>, IMessage, IEquatable<KBPBOMLOOKG>, IDeepCloneable<KBPBOMLOOKG>
{
	private static readonly MessageParser<KBPBOMLOOKG> MMNJJHHIGGP = new MessageParser<KBPBOMLOOKG>(() => new KBPBOMLOOKG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CHMLBMPKIFC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CHMLBMPKIFC.IDHIIDONIOL);

	private readonly RepeatedField<CHMLBMPKIFC> LOMMLHFDEBO = new RepeatedField<CHMLBMPKIFC>();

	[DebuggerNonUserCode]
	public static MessageParser<KBPBOMLOOKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EmojiGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CHMLBMPKIFC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KBPBOMLOOKG Clone()
	{
		return new KBPBOMLOOKG(this);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KBPBOMLOOKG);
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

	[DebuggerNonUserCode]
	public KBPBOMLOOKG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KBPBOMLOOKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public KBPBOMLOOKG(KBPBOMLOOKG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	public override RepeatedField<CHMLBMPKIFC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(KBPBOMLOOKG FAGMGGJEEDO)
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
}
