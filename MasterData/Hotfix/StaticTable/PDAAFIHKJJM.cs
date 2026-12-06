using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PDAAFIHKJJM : global::LINLNMOMNGG<IAAPFJDJJHG>, IMessage<PDAAFIHKJJM>, IMessage, IEquatable<PDAAFIHKJJM>, IDeepCloneable<PDAAFIHKJJM>
{
	private static readonly MessageParser<PDAAFIHKJJM> MMNJJHHIGGP = new MessageParser<PDAAFIHKJJM>(() => new PDAAFIHKJJM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IAAPFJDJJHG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IAAPFJDJJHG.IDHIIDONIOL);

	private readonly RepeatedField<IAAPFJDJJHG> LOMMLHFDEBO = new RepeatedField<IAAPFJDJJHG>();

	[DebuggerNonUserCode]
	public static MessageParser<PDAAFIHKJJM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyTutorialGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IAAPFJDJJHG> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<IAAPFJDJJHG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(PDAAFIHKJJM FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public void MergeFrom(PDAAFIHKJJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PDAAFIHKJJM()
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
	public PDAAFIHKJJM Clone()
	{
		return new PDAAFIHKJJM(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PDAAFIHKJJM);
	}

	[DebuggerNonUserCode]
	public PDAAFIHKJJM(PDAAFIHKJJM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
