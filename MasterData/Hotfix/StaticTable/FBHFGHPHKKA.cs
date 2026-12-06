using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FBHFGHPHKKA : global::LINLNMOMNGG<IOFINNGBLAP>, IMessage<FBHFGHPHKKA>, IMessage, IEquatable<FBHFGHPHKKA>, IDeepCloneable<FBHFGHPHKKA>
{
	private static readonly MessageParser<FBHFGHPHKKA> MMNJJHHIGGP = new MessageParser<FBHFGHPHKKA>(() => new FBHFGHPHKKA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IOFINNGBLAP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IOFINNGBLAP.IDHIIDONIOL);

	private readonly RepeatedField<IOFINNGBLAP> LOMMLHFDEBO = new RepeatedField<IOFINNGBLAP>();

	[DebuggerNonUserCode]
	public static MessageParser<FBHFGHPHKKA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IOFINNGBLAP> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<IOFINNGBLAP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FBHFGHPHKKA);
	}

	[DebuggerNonUserCode]
	public FBHFGHPHKKA Clone()
	{
		return new FBHFGHPHKKA(this);
	}

	[DebuggerNonUserCode]
	public FBHFGHPHKKA()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FBHFGHPHKKA(FBHFGHPHKKA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(FBHFGHPHKKA FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FBHFGHPHKKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
