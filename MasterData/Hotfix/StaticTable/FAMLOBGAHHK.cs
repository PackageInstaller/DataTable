using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FAMLOBGAHHK : global::LINLNMOMNGG<EKPJOPPKPGH>, IMessage<FAMLOBGAHHK>, IMessage, IEquatable<FAMLOBGAHHK>, IDeepCloneable<FAMLOBGAHHK>
{
	private static readonly MessageParser<FAMLOBGAHHK> MMNJJHHIGGP = new MessageParser<FAMLOBGAHHK>(() => new FAMLOBGAHHK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EKPJOPPKPGH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EKPJOPPKPGH.IDHIIDONIOL);

	private readonly RepeatedField<EKPJOPPKPGH> LOMMLHFDEBO = new RepeatedField<EKPJOPPKPGH>();

	[DebuggerNonUserCode]
	public static MessageParser<FAMLOBGAHHK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SandboxBossRankRewardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EKPJOPPKPGH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FAMLOBGAHHK);
	}

	[DebuggerNonUserCode]
	public bool Equals(FAMLOBGAHHK FAGMGGJEEDO)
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
	public void MergeFrom(FAMLOBGAHHK FAGMGGJEEDO)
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
	public FAMLOBGAHHK()
	{
	}

	[DebuggerNonUserCode]
	public FAMLOBGAHHK Clone()
	{
		return new FAMLOBGAHHK(this);
	}

	[DebuggerNonUserCode]
	public FAMLOBGAHHK(FAMLOBGAHHK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<EKPJOPPKPGH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
