using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NKFEOBFICKO : global::LINLNMOMNGG<CDNBOCNOPHH>, IMessage<NKFEOBFICKO>, IMessage, IEquatable<NKFEOBFICKO>, IDeepCloneable<NKFEOBFICKO>
{
	private static readonly MessageParser<NKFEOBFICKO> MMNJJHHIGGP = new MessageParser<NKFEOBFICKO>(() => new NKFEOBFICKO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CDNBOCNOPHH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CDNBOCNOPHH.IDHIIDONIOL);

	private readonly RepeatedField<CDNBOCNOPHH> LOMMLHFDEBO = new RepeatedField<CDNBOCNOPHH>();

	[DebuggerNonUserCode]
	public static MessageParser<NKFEOBFICKO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMNgameDoodlejumpBoardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CDNBOCNOPHH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(NKFEOBFICKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKFEOBFICKO);
	}

	[DebuggerNonUserCode]
	public bool Equals(NKFEOBFICKO FAGMGGJEEDO)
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
	public NKFEOBFICKO()
	{
	}

	[DebuggerNonUserCode]
	public NKFEOBFICKO Clone()
	{
		return new NKFEOBFICKO(this);
	}

	[DebuggerNonUserCode]
	public NKFEOBFICKO(NKFEOBFICKO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	public override RepeatedField<CDNBOCNOPHH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
