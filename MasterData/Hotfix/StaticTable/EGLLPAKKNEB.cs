using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EGLLPAKKNEB : global::LINLNMOMNGG<KEBCNIKEMDF>, IMessage<EGLLPAKKNEB>, IMessage, IEquatable<EGLLPAKKNEB>, IDeepCloneable<EGLLPAKKNEB>
{
	private static readonly MessageParser<EGLLPAKKNEB> MMNJJHHIGGP = new MessageParser<EGLLPAKKNEB>(() => new EGLLPAKKNEB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KEBCNIKEMDF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KEBCNIKEMDF.IDHIIDONIOL);

	private readonly RepeatedField<KEBCNIKEMDF> LOMMLHFDEBO = new RepeatedField<KEBCNIKEMDF>();

	[DebuggerNonUserCode]
	public static MessageParser<EGLLPAKKNEB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPartySectionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KEBCNIKEMDF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EGLLPAKKNEB Clone()
	{
		return new EGLLPAKKNEB(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<KEBCNIKEMDF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EGLLPAKKNEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public EGLLPAKKNEB(EGLLPAKKNEB FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EGLLPAKKNEB);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EGLLPAKKNEB()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(EGLLPAKKNEB FAGMGGJEEDO)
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
}
