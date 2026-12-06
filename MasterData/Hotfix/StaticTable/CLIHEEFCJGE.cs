using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CLIHEEFCJGE : global::LINLNMOMNGG<IMDMKIDNBDE>, IMessage<CLIHEEFCJGE>, IMessage, IEquatable<CLIHEEFCJGE>, IDeepCloneable<CLIHEEFCJGE>
{
	private static readonly MessageParser<CLIHEEFCJGE> MMNJJHHIGGP = new MessageParser<CLIHEEFCJGE>(() => new CLIHEEFCJGE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IMDMKIDNBDE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IMDMKIDNBDE.IDHIIDONIOL);

	private readonly RepeatedField<IMDMKIDNBDE> LOMMLHFDEBO = new RepeatedField<IMDMKIDNBDE>();

	[DebuggerNonUserCode]
	public static MessageParser<CLIHEEFCJGE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDoorReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IMDMKIDNBDE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(CLIHEEFCJGE FAGMGGJEEDO)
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
	public CLIHEEFCJGE()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CLIHEEFCJGE Clone()
	{
		return new CLIHEEFCJGE(this);
	}

	public override RepeatedField<IMDMKIDNBDE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CLIHEEFCJGE FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as CLIHEEFCJGE);
	}

	[DebuggerNonUserCode]
	public CLIHEEFCJGE(CLIHEEFCJGE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
