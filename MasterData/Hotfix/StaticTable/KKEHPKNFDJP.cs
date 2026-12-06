using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KKEHPKNFDJP : global::LINLNMOMNGG<JFKDIEIOCMD>, IMessage<KKEHPKNFDJP>, IMessage, IEquatable<KKEHPKNFDJP>, IDeepCloneable<KKEHPKNFDJP>
{
	private static readonly MessageParser<KKEHPKNFDJP> MMNJJHHIGGP = new MessageParser<KKEHPKNFDJP>(() => new KKEHPKNFDJP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JFKDIEIOCMD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JFKDIEIOCMD.IDHIIDONIOL);

	private readonly RepeatedField<JFKDIEIOCMD> LOMMLHFDEBO = new RepeatedField<JFKDIEIOCMD>();

	[DebuggerNonUserCode]
	public static MessageParser<KKEHPKNFDJP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SandboxBossBattleGradeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JFKDIEIOCMD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KKEHPKNFDJP Clone()
	{
		return new KKEHPKNFDJP(this);
	}

	[DebuggerNonUserCode]
	public KKEHPKNFDJP(KKEHPKNFDJP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public KKEHPKNFDJP()
	{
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
	public void MergeFrom(KKEHPKNFDJP FAGMGGJEEDO)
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
	public bool Equals(KKEHPKNFDJP FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KKEHPKNFDJP);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<JFKDIEIOCMD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
