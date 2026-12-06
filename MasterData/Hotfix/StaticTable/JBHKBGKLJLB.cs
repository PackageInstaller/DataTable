using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JBHKBGKLJLB : global::LINLNMOMNGG<CEOGPBEHIGH>, IMessage<JBHKBGKLJLB>, IMessage, IEquatable<JBHKBGKLJLB>, IDeepCloneable<JBHKBGKLJLB>
{
	private static readonly MessageParser<JBHKBGKLJLB> MMNJJHHIGGP = new MessageParser<JBHKBGKLJLB>(() => new JBHKBGKLJLB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CEOGPBEHIGH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CEOGPBEHIGH.IDHIIDONIOL);

	private readonly RepeatedField<CEOGPBEHIGH> LOMMLHFDEBO = new RepeatedField<CEOGPBEHIGH>();

	[DebuggerNonUserCode]
	public static MessageParser<JBHKBGKLJLB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsExplorationRewardReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CEOGPBEHIGH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBHKBGKLJLB);
	}

	[DebuggerNonUserCode]
	public JBHKBGKLJLB()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JBHKBGKLJLB FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public JBHKBGKLJLB(JBHKBGKLJLB FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(JBHKBGKLJLB FAGMGGJEEDO)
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

	public override RepeatedField<CEOGPBEHIGH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JBHKBGKLJLB Clone()
	{
		return new JBHKBGKLJLB(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
