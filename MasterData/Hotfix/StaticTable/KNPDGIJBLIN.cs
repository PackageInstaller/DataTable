using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KNPDGIJBLIN : global::LINLNMOMNGG<CDLCELDEEAB>, IMessage<KNPDGIJBLIN>, IMessage, IEquatable<KNPDGIJBLIN>, IDeepCloneable<KNPDGIJBLIN>
{
	private static readonly MessageParser<KNPDGIJBLIN> MMNJJHHIGGP = new MessageParser<KNPDGIJBLIN>(() => new KNPDGIJBLIN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CDLCELDEEAB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CDLCELDEEAB.IDHIIDONIOL);

	private readonly RepeatedField<CDLCELDEEAB> LOMMLHFDEBO = new RepeatedField<CDLCELDEEAB>();

	[DebuggerNonUserCode]
	public static MessageParser<KNPDGIJBLIN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMessageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CDLCELDEEAB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KNPDGIJBLIN()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KNPDGIJBLIN);
	}

	[DebuggerNonUserCode]
	public bool Equals(KNPDGIJBLIN FAGMGGJEEDO)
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
	public void MergeFrom(KNPDGIJBLIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KNPDGIJBLIN Clone()
	{
		return new KNPDGIJBLIN(this);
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
	public KNPDGIJBLIN(KNPDGIJBLIN FAGMGGJEEDO)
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

	public override RepeatedField<CDLCELDEEAB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
