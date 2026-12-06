using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JGOODOFALKP : global::LINLNMOMNGG<DANBANMBJHL>, IMessage<JGOODOFALKP>, IMessage, IEquatable<JGOODOFALKP>, IDeepCloneable<JGOODOFALKP>
{
	private static readonly MessageParser<JGOODOFALKP> MMNJJHHIGGP = new MessageParser<JGOODOFALKP>(() => new JGOODOFALKP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DANBANMBJHL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DANBANMBJHL.IDHIIDONIOL);

	private readonly RepeatedField<DANBANMBJHL> LOMMLHFDEBO = new RepeatedField<DANBANMBJHL>();

	[DebuggerNonUserCode]
	public static MessageParser<JGOODOFALKP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DANBANMBJHL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(JGOODOFALKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public JGOODOFALKP Clone()
	{
		return new JGOODOFALKP(this);
	}

	[DebuggerNonUserCode]
	public JGOODOFALKP()
	{
	}

	[DebuggerNonUserCode]
	public JGOODOFALKP(JGOODOFALKP FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGOODOFALKP);
	}

	[DebuggerNonUserCode]
	public bool Equals(JGOODOFALKP FAGMGGJEEDO)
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

	public override RepeatedField<DANBANMBJHL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
