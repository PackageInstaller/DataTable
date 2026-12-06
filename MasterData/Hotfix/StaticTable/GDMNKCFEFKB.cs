using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GDMNKCFEFKB : global::LINLNMOMNGG<CGPMBGDKFIK>, IMessage<GDMNKCFEFKB>, IMessage, IEquatable<GDMNKCFEFKB>, IDeepCloneable<GDMNKCFEFKB>
{
	private static readonly MessageParser<GDMNKCFEFKB> MMNJJHHIGGP = new MessageParser<GDMNKCFEFKB>(() => new GDMNKCFEFKB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CGPMBGDKFIK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CGPMBGDKFIK.IDHIIDONIOL);

	private readonly RepeatedField<CGPMBGDKFIK> LOMMLHFDEBO = new RepeatedField<CGPMBGDKFIK>();

	[DebuggerNonUserCode]
	public static MessageParser<GDMNKCFEFKB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyFilterConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CGPMBGDKFIK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GDMNKCFEFKB()
	{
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
		return Equals(FAGMGGJEEDO as GDMNKCFEFKB);
	}

	[DebuggerNonUserCode]
	public bool Equals(GDMNKCFEFKB FAGMGGJEEDO)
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
	public GDMNKCFEFKB Clone()
	{
		return new GDMNKCFEFKB(this);
	}

	public override RepeatedField<CGPMBGDKFIK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GDMNKCFEFKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GDMNKCFEFKB(GDMNKCFEFKB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
