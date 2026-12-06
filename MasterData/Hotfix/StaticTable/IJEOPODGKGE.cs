using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IJEOPODGKGE : global::LINLNMOMNGG<AAKEJGEKGNE>, IMessage<IJEOPODGKGE>, IMessage, IEquatable<IJEOPODGKGE>, IDeepCloneable<IJEOPODGKGE>
{
	private static readonly MessageParser<IJEOPODGKGE> MMNJJHHIGGP = new MessageParser<IJEOPODGKGE>(() => new IJEOPODGKGE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AAKEJGEKGNE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AAKEJGEKGNE.IDHIIDONIOL);

	private readonly RepeatedField<AAKEJGEKGNE> LOMMLHFDEBO = new RepeatedField<AAKEJGEKGNE>();

	[DebuggerNonUserCode]
	public static MessageParser<IJEOPODGKGE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsQuestTypeIconReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AAKEJGEKGNE> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<AAKEJGEKGNE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IJEOPODGKGE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public IJEOPODGKGE Clone()
	{
		return new IJEOPODGKGE(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IJEOPODGKGE);
	}

	[DebuggerNonUserCode]
	public IJEOPODGKGE()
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
	public bool Equals(IJEOPODGKGE FAGMGGJEEDO)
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
	public IJEOPODGKGE(IJEOPODGKGE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
