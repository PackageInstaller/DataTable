using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FEHPDHOGMPJ : global::LINLNMOMNGG<BKBDKIMEANJ>, IMessage<FEHPDHOGMPJ>, IMessage, IEquatable<FEHPDHOGMPJ>, IDeepCloneable<FEHPDHOGMPJ>
{
	private static readonly MessageParser<FEHPDHOGMPJ> MMNJJHHIGGP = new MessageParser<FEHPDHOGMPJ>(() => new FEHPDHOGMPJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BKBDKIMEANJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BKBDKIMEANJ.IDHIIDONIOL);

	private readonly RepeatedField<BKBDKIMEANJ> LOMMLHFDEBO = new RepeatedField<BKBDKIMEANJ>();

	[DebuggerNonUserCode]
	public static MessageParser<FEHPDHOGMPJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AiChatSelfThemeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BKBDKIMEANJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FEHPDHOGMPJ(FEHPDHOGMPJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FEHPDHOGMPJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<BKBDKIMEANJ> GHMPEKMPECH()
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
	public void MergeFrom(FEHPDHOGMPJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public FEHPDHOGMPJ Clone()
	{
		return new FEHPDHOGMPJ(this);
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
	public bool Equals(FEHPDHOGMPJ FAGMGGJEEDO)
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
	public FEHPDHOGMPJ()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
