using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CKEEHHOGOPA : global::LINLNMOMNGG<MLKDHFOFLBM>, IMessage<CKEEHHOGOPA>, IMessage, IEquatable<CKEEHHOGOPA>, IDeepCloneable<CKEEHHOGOPA>
{
	private static readonly MessageParser<CKEEHHOGOPA> MMNJJHHIGGP = new MessageParser<CKEEHHOGOPA>(() => new CKEEHHOGOPA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MLKDHFOFLBM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MLKDHFOFLBM.IDHIIDONIOL);

	private readonly RepeatedField<MLKDHFOFLBM> LOMMLHFDEBO = new RepeatedField<MLKDHFOFLBM>();

	[DebuggerNonUserCode]
	public static MessageParser<CKEEHHOGOPA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UnlockReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MLKDHFOFLBM> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CKEEHHOGOPA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CKEEHHOGOPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public CKEEHHOGOPA Clone()
	{
		return new CKEEHHOGOPA(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(CKEEHHOGOPA FAGMGGJEEDO)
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
	public CKEEHHOGOPA()
	{
	}

	[DebuggerNonUserCode]
	public CKEEHHOGOPA(CKEEHHOGOPA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	public override RepeatedField<MLKDHFOFLBM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
