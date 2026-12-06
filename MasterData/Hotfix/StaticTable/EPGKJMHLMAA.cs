using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EPGKJMHLMAA : global::LINLNMOMNGG<JOGJDFAGDHG>, IMessage<EPGKJMHLMAA>, IMessage, IEquatable<EPGKJMHLMAA>, IDeepCloneable<EPGKJMHLMAA>
{
	private static readonly MessageParser<EPGKJMHLMAA> MMNJJHHIGGP = new MessageParser<EPGKJMHLMAA>(() => new EPGKJMHLMAA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JOGJDFAGDHG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JOGJDFAGDHG.IDHIIDONIOL);

	private readonly RepeatedField<JOGJDFAGDHG> LOMMLHFDEBO = new RepeatedField<JOGJDFAGDHG>();

	[DebuggerNonUserCode]
	public static MessageParser<EPGKJMHLMAA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackBoxReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JOGJDFAGDHG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EPGKJMHLMAA(EPGKJMHLMAA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<JOGJDFAGDHG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EPGKJMHLMAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EPGKJMHLMAA FAGMGGJEEDO)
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
	public EPGKJMHLMAA Clone()
	{
		return new EPGKJMHLMAA(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPGKJMHLMAA);
	}

	[DebuggerNonUserCode]
	public EPGKJMHLMAA()
	{
	}
}
