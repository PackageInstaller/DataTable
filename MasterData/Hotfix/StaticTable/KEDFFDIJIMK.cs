using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KEDFFDIJIMK : global::LINLNMOMNGG<CKMNHGAPBPG>, IMessage<KEDFFDIJIMK>, IMessage, IEquatable<KEDFFDIJIMK>, IDeepCloneable<KEDFFDIJIMK>
{
	private static readonly MessageParser<KEDFFDIJIMK> MMNJJHHIGGP = new MessageParser<KEDFFDIJIMK>(() => new KEDFFDIJIMK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CKMNHGAPBPG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CKMNHGAPBPG.IDHIIDONIOL);

	private readonly RepeatedField<CKMNHGAPBPG> LOMMLHFDEBO = new RepeatedField<CKMNHGAPBPG>();

	[DebuggerNonUserCode]
	public static MessageParser<KEDFFDIJIMK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MnShootSkillReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CKMNHGAPBPG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KEDFFDIJIMK Clone()
	{
		return new KEDFFDIJIMK(this);
	}

	[DebuggerNonUserCode]
	public KEDFFDIJIMK()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KEDFFDIJIMK);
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
	public void MergeFrom(KEDFFDIJIMK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KEDFFDIJIMK FAGMGGJEEDO)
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
	public KEDFFDIJIMK(KEDFFDIJIMK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<CKMNHGAPBPG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
