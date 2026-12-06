using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GJJBKGNKPCP : global::LINLNMOMNGG<JKOHMKFLPDG>, IMessage<GJJBKGNKPCP>, IMessage, IEquatable<GJJBKGNKPCP>, IDeepCloneable<GJJBKGNKPCP>
{
	private static readonly MessageParser<GJJBKGNKPCP> MMNJJHHIGGP = new MessageParser<GJJBKGNKPCP>(() => new GJJBKGNKPCP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JKOHMKFLPDG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JKOHMKFLPDG.IDHIIDONIOL);

	private readonly RepeatedField<JKOHMKFLPDG> LOMMLHFDEBO = new RepeatedField<JKOHMKFLPDG>();

	[DebuggerNonUserCode]
	public static MessageParser<GJJBKGNKPCP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomBenefitShowReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JKOHMKFLPDG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GJJBKGNKPCP(GJJBKGNKPCP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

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
	public GJJBKGNKPCP Clone()
	{
		return new GJJBKGNKPCP(this);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GJJBKGNKPCP);
	}

	public override RepeatedField<JKOHMKFLPDG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GJJBKGNKPCP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public GJJBKGNKPCP()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(GJJBKGNKPCP FAGMGGJEEDO)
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
}
