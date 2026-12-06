using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HGDHLCGMLPN : global::LINLNMOMNGG<GGPAELDAODB>, IMessage<HGDHLCGMLPN>, IMessage, IEquatable<HGDHLCGMLPN>, IDeepCloneable<HGDHLCGMLPN>
{
	private static readonly MessageParser<HGDHLCGMLPN> MMNJJHHIGGP = new MessageParser<HGDHLCGMLPN>(() => new HGDHLCGMLPN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GGPAELDAODB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GGPAELDAODB.IDHIIDONIOL);

	private readonly RepeatedField<GGPAELDAODB> LOMMLHFDEBO = new RepeatedField<GGPAELDAODB>();

	[DebuggerNonUserCode]
	public static MessageParser<HGDHLCGMLPN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDialogueReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GGPAELDAODB> MDOEPDEILIN => LOMMLHFDEBO;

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
		return Equals(FAGMGGJEEDO as HGDHLCGMLPN);
	}

	[DebuggerNonUserCode]
	public HGDHLCGMLPN Clone()
	{
		return new HGDHLCGMLPN(this);
	}

	[DebuggerNonUserCode]
	public HGDHLCGMLPN()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HGDHLCGMLPN FAGMGGJEEDO)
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
	public bool Equals(HGDHLCGMLPN FAGMGGJEEDO)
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

	public override RepeatedField<GGPAELDAODB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public HGDHLCGMLPN(HGDHLCGMLPN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
