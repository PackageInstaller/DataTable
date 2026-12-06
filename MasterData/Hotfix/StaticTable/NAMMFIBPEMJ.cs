using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NAMMFIBPEMJ : global::LINLNMOMNGG<NKNHEHFKCNL>, IMessage<NAMMFIBPEMJ>, IMessage, IEquatable<NAMMFIBPEMJ>, IDeepCloneable<NAMMFIBPEMJ>
{
	private static readonly MessageParser<NAMMFIBPEMJ> MMNJJHHIGGP = new MessageParser<NAMMFIBPEMJ>(() => new NAMMFIBPEMJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NKNHEHFKCNL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NKNHEHFKCNL.IDHIIDONIOL);

	private readonly RepeatedField<NKNHEHFKCNL> LOMMLHFDEBO = new RepeatedField<NKNHEHFKCNL>();

	[DebuggerNonUserCode]
	public static MessageParser<NAMMFIBPEMJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleDelayReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NKNHEHFKCNL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NAMMFIBPEMJ(NAMMFIBPEMJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public NAMMFIBPEMJ Clone()
	{
		return new NAMMFIBPEMJ(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(NAMMFIBPEMJ FAGMGGJEEDO)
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
	public void MergeFrom(NAMMFIBPEMJ FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NAMMFIBPEMJ);
	}

	[DebuggerNonUserCode]
	public NAMMFIBPEMJ()
	{
	}

	public override RepeatedField<NKNHEHFKCNL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
