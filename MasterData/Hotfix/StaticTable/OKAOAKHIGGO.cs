using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OKAOAKHIGGO : global::LINLNMOMNGG<KNIOEIAIJNI>, IMessage<OKAOAKHIGGO>, IMessage, IEquatable<OKAOAKHIGGO>, IDeepCloneable<OKAOAKHIGGO>
{
	private static readonly MessageParser<OKAOAKHIGGO> MMNJJHHIGGP = new MessageParser<OKAOAKHIGGO>(() => new OKAOAKHIGGO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KNIOEIAIJNI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KNIOEIAIJNI.IDHIIDONIOL);

	private readonly RepeatedField<KNIOEIAIJNI> LOMMLHFDEBO = new RepeatedField<KNIOEIAIJNI>();

	[DebuggerNonUserCode]
	public static MessageParser<OKAOAKHIGGO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SandboxBossBattleScoreReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KNIOEIAIJNI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(OKAOAKHIGGO FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OKAOAKHIGGO);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<KNIOEIAIJNI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OKAOAKHIGGO FAGMGGJEEDO)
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
	public OKAOAKHIGGO()
	{
	}

	[DebuggerNonUserCode]
	public OKAOAKHIGGO Clone()
	{
		return new OKAOAKHIGGO(this);
	}

	[DebuggerNonUserCode]
	public OKAOAKHIGGO(OKAOAKHIGGO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
