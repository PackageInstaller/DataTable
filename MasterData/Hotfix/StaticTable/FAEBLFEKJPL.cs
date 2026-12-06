using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FAEBLFEKJPL : global::LINLNMOMNGG<DOBCPHGEPKI>, IMessage<FAEBLFEKJPL>, IMessage, IEquatable<FAEBLFEKJPL>, IDeepCloneable<FAEBLFEKJPL>
{
	private static readonly MessageParser<FAEBLFEKJPL> MMNJJHHIGGP = new MessageParser<FAEBLFEKJPL>(() => new FAEBLFEKJPL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DOBCPHGEPKI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DOBCPHGEPKI.IDHIIDONIOL);

	private readonly RepeatedField<DOBCPHGEPKI> LOMMLHFDEBO = new RepeatedField<DOBCPHGEPKI>();

	[DebuggerNonUserCode]
	public static MessageParser<FAEBLFEKJPL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => IdcardTitleCollectionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DOBCPHGEPKI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FAEBLFEKJPL()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FAEBLFEKJPL);
	}

	[DebuggerNonUserCode]
	public FAEBLFEKJPL Clone()
	{
		return new FAEBLFEKJPL(this);
	}

	public override RepeatedField<DOBCPHGEPKI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FAEBLFEKJPL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public FAEBLFEKJPL(FAEBLFEKJPL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(FAEBLFEKJPL FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
