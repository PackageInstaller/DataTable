using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AJMKJJNADDG : global::LINLNMOMNGG<JAMFFPELABC>, IMessage<AJMKJJNADDG>, IMessage, IEquatable<AJMKJJNADDG>, IDeepCloneable<AJMKJJNADDG>
{
	private static readonly MessageParser<AJMKJJNADDG> MMNJJHHIGGP = new MessageParser<AJMKJJNADDG>(() => new AJMKJJNADDG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JAMFFPELABC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JAMFFPELABC.IDHIIDONIOL);

	private readonly RepeatedField<JAMFFPELABC> LOMMLHFDEBO = new RepeatedField<JAMFFPELABC>();

	[DebuggerNonUserCode]
	public static MessageParser<AJMKJJNADDG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyWelcomeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JAMFFPELABC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AJMKJJNADDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AJMKJJNADDG);
	}

	[DebuggerNonUserCode]
	public AJMKJJNADDG Clone()
	{
		return new AJMKJJNADDG(this);
	}

	[DebuggerNonUserCode]
	public AJMKJJNADDG(AJMKJJNADDG FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public AJMKJJNADDG()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(AJMKJJNADDG FAGMGGJEEDO)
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

	public override RepeatedField<JAMFFPELABC> GHMPEKMPECH()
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
}
