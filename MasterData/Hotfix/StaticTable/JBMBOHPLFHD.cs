using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JBMBOHPLFHD : global::LINLNMOMNGG<FKMNILKEKEL>, IMessage<JBMBOHPLFHD>, IMessage, IEquatable<JBMBOHPLFHD>, IDeepCloneable<JBMBOHPLFHD>
{
	private static readonly MessageParser<JBMBOHPLFHD> MMNJJHHIGGP = new MessageParser<JBMBOHPLFHD>(() => new JBMBOHPLFHD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FKMNILKEKEL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FKMNILKEKEL.IDHIIDONIOL);

	private readonly RepeatedField<FKMNILKEKEL> LOMMLHFDEBO = new RepeatedField<FKMNILKEKEL>();

	[DebuggerNonUserCode]
	public static MessageParser<JBMBOHPLFHD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyNpcReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FKMNILKEKEL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JBMBOHPLFHD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JBMBOHPLFHD Clone()
	{
		return new JBMBOHPLFHD(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(JBMBOHPLFHD FAGMGGJEEDO)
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
	public JBMBOHPLFHD()
	{
	}

	[DebuggerNonUserCode]
	public JBMBOHPLFHD(JBMBOHPLFHD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBMBOHPLFHD);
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

	public override RepeatedField<FKMNILKEKEL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
