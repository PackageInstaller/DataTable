using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EDCDIMEPOAI : global::LINLNMOMNGG<LBAOEEPHAKB>, IMessage<EDCDIMEPOAI>, IMessage, IEquatable<EDCDIMEPOAI>, IDeepCloneable<EDCDIMEPOAI>
{
	private static readonly MessageParser<EDCDIMEPOAI> MMNJJHHIGGP = new MessageParser<EDCDIMEPOAI>(() => new EDCDIMEPOAI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LBAOEEPHAKB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LBAOEEPHAKB.IDHIIDONIOL);

	private readonly RepeatedField<LBAOEEPHAKB> LOMMLHFDEBO = new RepeatedField<LBAOEEPHAKB>();

	[DebuggerNonUserCode]
	public static MessageParser<EDCDIMEPOAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CombatEventChatReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LBAOEEPHAKB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public EDCDIMEPOAI()
	{
	}

	public override RepeatedField<LBAOEEPHAKB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EDCDIMEPOAI);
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
	public void MergeFrom(EDCDIMEPOAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public EDCDIMEPOAI(EDCDIMEPOAI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public EDCDIMEPOAI Clone()
	{
		return new EDCDIMEPOAI(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(EDCDIMEPOAI FAGMGGJEEDO)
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
