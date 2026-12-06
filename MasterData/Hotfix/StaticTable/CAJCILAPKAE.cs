using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CAJCILAPKAE : global::LINLNMOMNGG<FNOAMICEFEA>, IMessage<CAJCILAPKAE>, IMessage, IEquatable<CAJCILAPKAE>, IDeepCloneable<CAJCILAPKAE>
{
	private static readonly MessageParser<CAJCILAPKAE> MMNJJHHIGGP = new MessageParser<CAJCILAPKAE>(() => new CAJCILAPKAE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FNOAMICEFEA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FNOAMICEFEA.IDHIIDONIOL);

	private readonly RepeatedField<FNOAMICEFEA> LOMMLHFDEBO = new RepeatedField<FNOAMICEFEA>();

	[DebuggerNonUserCode]
	public static MessageParser<CAJCILAPKAE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyInterLimitedByInterTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FNOAMICEFEA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CAJCILAPKAE Clone()
	{
		return new CAJCILAPKAE(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CAJCILAPKAE FAGMGGJEEDO)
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
	public CAJCILAPKAE()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CAJCILAPKAE);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<FNOAMICEFEA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(CAJCILAPKAE FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public CAJCILAPKAE(CAJCILAPKAE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
