using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DEIIHLGHHFG : global::LINLNMOMNGG<GIMIONPOFDE>, IMessage<DEIIHLGHHFG>, IMessage, IEquatable<DEIIHLGHHFG>, IDeepCloneable<DEIIHLGHHFG>
{
	private static readonly MessageParser<DEIIHLGHHFG> MMNJJHHIGGP = new MessageParser<DEIIHLGHHFG>(() => new DEIIHLGHHFG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GIMIONPOFDE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GIMIONPOFDE.IDHIIDONIOL);

	private readonly RepeatedField<GIMIONPOFDE> LOMMLHFDEBO = new RepeatedField<GIMIONPOFDE>();

	[DebuggerNonUserCode]
	public static MessageParser<DEIIHLGHHFG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SlgTimelineReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GIMIONPOFDE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DEIIHLGHHFG()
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
	public void MergeFrom(DEIIHLGHHFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DEIIHLGHHFG);
	}

	[DebuggerNonUserCode]
	public DEIIHLGHHFG Clone()
	{
		return new DEIIHLGHHFG(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(DEIIHLGHHFG FAGMGGJEEDO)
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
	public DEIIHLGHHFG(DEIIHLGHHFG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<GIMIONPOFDE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
