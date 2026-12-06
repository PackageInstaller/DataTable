using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OFECNDIDILL : global::LINLNMOMNGG<LLGKPLBBDFP>, IMessage<OFECNDIDILL>, IMessage, IEquatable<OFECNDIDILL>, IDeepCloneable<OFECNDIDILL>
{
	private static readonly MessageParser<OFECNDIDILL> MMNJJHHIGGP = new MessageParser<OFECNDIDILL>(() => new OFECNDIDILL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LLGKPLBBDFP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LLGKPLBBDFP.IDHIIDONIOL);

	private readonly RepeatedField<LLGKPLBBDFP> LOMMLHFDEBO = new RepeatedField<LLGKPLBBDFP>();

	[DebuggerNonUserCode]
	public static MessageParser<OFECNDIDILL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyTutorialCommanderMessageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LLGKPLBBDFP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OFECNDIDILL(OFECNDIDILL FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as OFECNDIDILL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OFECNDIDILL FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public OFECNDIDILL()
	{
	}

	[DebuggerNonUserCode]
	public OFECNDIDILL Clone()
	{
		return new OFECNDIDILL(this);
	}

	public override RepeatedField<LLGKPLBBDFP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(OFECNDIDILL FAGMGGJEEDO)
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
}
