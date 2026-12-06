using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KAEEONMILFA : global::LINLNMOMNGG<GAKNIEKAEPJ>, IMessage<KAEEONMILFA>, IMessage, IEquatable<KAEEONMILFA>, IDeepCloneable<KAEEONMILFA>
{
	private static readonly MessageParser<KAEEONMILFA> MMNJJHHIGGP = new MessageParser<KAEEONMILFA>(() => new KAEEONMILFA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GAKNIEKAEPJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GAKNIEKAEPJ.IDHIIDONIOL);

	private readonly RepeatedField<GAKNIEKAEPJ> LOMMLHFDEBO = new RepeatedField<GAKNIEKAEPJ>();

	[DebuggerNonUserCode]
	public static MessageParser<KAEEONMILFA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspSkillGReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GAKNIEKAEPJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KAEEONMILFA()
	{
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

	public override RepeatedField<GAKNIEKAEPJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KAEEONMILFA(KAEEONMILFA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public KAEEONMILFA Clone()
	{
		return new KAEEONMILFA(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KAEEONMILFA FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(KAEEONMILFA FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as KAEEONMILFA);
	}
}
