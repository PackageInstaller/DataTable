using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JIAOKOMIIAO : global::LINLNMOMNGG<JPAAKEKGGFK>, IMessage<JIAOKOMIIAO>, IMessage, IEquatable<JIAOKOMIIAO>, IDeepCloneable<JIAOKOMIIAO>
{
	private static readonly MessageParser<JIAOKOMIIAO> MMNJJHHIGGP = new MessageParser<JIAOKOMIIAO>(() => new JIAOKOMIIAO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JPAAKEKGGFK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JPAAKEKGGFK.IDHIIDONIOL);

	private readonly RepeatedField<JPAAKEKGGFK> LOMMLHFDEBO = new RepeatedField<JPAAKEKGGFK>();

	[DebuggerNonUserCode]
	public static MessageParser<JIAOKOMIIAO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PublicAnimationReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JPAAKEKGGFK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public JIAOKOMIIAO(JIAOKOMIIAO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public JIAOKOMIIAO()
	{
	}

	[DebuggerNonUserCode]
	public JIAOKOMIIAO Clone()
	{
		return new JIAOKOMIIAO(this);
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
		return Equals(FAGMGGJEEDO as JIAOKOMIIAO);
	}

	[DebuggerNonUserCode]
	public bool Equals(JIAOKOMIIAO FAGMGGJEEDO)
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

	public override RepeatedField<JPAAKEKGGFK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JIAOKOMIIAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
