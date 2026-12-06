using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IGLNDOFHNIN : global::LINLNMOMNGG<ACJNHKJHCFC>, IMessage<IGLNDOFHNIN>, IMessage, IEquatable<IGLNDOFHNIN>, IDeepCloneable<IGLNDOFHNIN>
{
	private static readonly MessageParser<IGLNDOFHNIN> MMNJJHHIGGP = new MessageParser<IGLNDOFHNIN>(() => new IGLNDOFHNIN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ACJNHKJHCFC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ACJNHKJHCFC.IDHIIDONIOL);

	private readonly RepeatedField<ACJNHKJHCFC> LOMMLHFDEBO = new RepeatedField<ACJNHKJHCFC>();

	[DebuggerNonUserCode]
	public static MessageParser<IGLNDOFHNIN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EmojiReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ACJNHKJHCFC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IGLNDOFHNIN(IGLNDOFHNIN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public IGLNDOFHNIN Clone()
	{
		return new IGLNDOFHNIN(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IGLNDOFHNIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public bool Equals(IGLNDOFHNIN FAGMGGJEEDO)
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
	public IGLNDOFHNIN()
	{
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IGLNDOFHNIN);
	}

	public override RepeatedField<ACJNHKJHCFC> GHMPEKMPECH()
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
}
