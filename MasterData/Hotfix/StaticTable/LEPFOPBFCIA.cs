using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LEPFOPBFCIA : global::LINLNMOMNGG<LCCFGMEDLMG>, IMessage<LEPFOPBFCIA>, IMessage, IEquatable<LEPFOPBFCIA>, IDeepCloneable<LEPFOPBFCIA>
{
	private static readonly MessageParser<LEPFOPBFCIA> MMNJJHHIGGP = new MessageParser<LEPFOPBFCIA>(() => new LEPFOPBFCIA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LCCFGMEDLMG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LCCFGMEDLMG.IDHIIDONIOL);

	private readonly RepeatedField<LCCFGMEDLMG> LOMMLHFDEBO = new RepeatedField<LCCFGMEDLMG>();

	[DebuggerNonUserCode]
	public static MessageParser<LEPFOPBFCIA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TargetTrainingLevelReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LCCFGMEDLMG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LEPFOPBFCIA()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LEPFOPBFCIA);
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

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public LEPFOPBFCIA Clone()
	{
		return new LEPFOPBFCIA(this);
	}

	public override RepeatedField<LCCFGMEDLMG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(LEPFOPBFCIA FAGMGGJEEDO)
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
	public void MergeFrom(LEPFOPBFCIA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LEPFOPBFCIA(LEPFOPBFCIA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
