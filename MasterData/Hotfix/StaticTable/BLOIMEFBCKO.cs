using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BLOIMEFBCKO : global::LINLNMOMNGG<LLHDMCPOHCO>, IMessage<BLOIMEFBCKO>, IMessage, IEquatable<BLOIMEFBCKO>, IDeepCloneable<BLOIMEFBCKO>
{
	private static readonly MessageParser<BLOIMEFBCKO> MMNJJHHIGGP = new MessageParser<BLOIMEFBCKO>(() => new BLOIMEFBCKO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LLHDMCPOHCO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LLHDMCPOHCO.IDHIIDONIOL);

	private readonly RepeatedField<LLHDMCPOHCO> LOMMLHFDEBO = new RepeatedField<LLHDMCPOHCO>();

	[DebuggerNonUserCode]
	public static MessageParser<BLOIMEFBCKO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CommandBgmReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LLHDMCPOHCO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(BLOIMEFBCKO FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BLOIMEFBCKO);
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
	public BLOIMEFBCKO(BLOIMEFBCKO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<LLHDMCPOHCO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public BLOIMEFBCKO()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BLOIMEFBCKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public BLOIMEFBCKO Clone()
	{
		return new BLOIMEFBCKO(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
