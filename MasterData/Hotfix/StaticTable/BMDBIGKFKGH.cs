using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BMDBIGKFKGH : global::LINLNMOMNGG<LKMMKJBBGOL>, IMessage<BMDBIGKFKGH>, IMessage, IEquatable<BMDBIGKFKGH>, IDeepCloneable<BMDBIGKFKGH>
{
	private static readonly MessageParser<BMDBIGKFKGH> MMNJJHHIGGP = new MessageParser<BMDBIGKFKGH>(() => new BMDBIGKFKGH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LKMMKJBBGOL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LKMMKJBBGOL.IDHIIDONIOL);

	private readonly RepeatedField<LKMMKJBBGOL> LOMMLHFDEBO = new RepeatedField<LKMMKJBBGOL>();

	[DebuggerNonUserCode]
	public static MessageParser<BMDBIGKFKGH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovCharacterConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LKMMKJBBGOL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BMDBIGKFKGH(BMDBIGKFKGH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<LKMMKJBBGOL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BMDBIGKFKGH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BMDBIGKFKGH FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BMDBIGKFKGH Clone()
	{
		return new BMDBIGKFKGH(this);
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
	public BMDBIGKFKGH()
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
		return Equals(FAGMGGJEEDO as BMDBIGKFKGH);
	}
}
