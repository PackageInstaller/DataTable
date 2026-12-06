using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MHCKPBHPMHE : global::LINLNMOMNGG<JFBFKDAPMJG>, IMessage<MHCKPBHPMHE>, IMessage, IEquatable<MHCKPBHPMHE>, IDeepCloneable<MHCKPBHPMHE>
{
	private static readonly MessageParser<MHCKPBHPMHE> MMNJJHHIGGP = new MessageParser<MHCKPBHPMHE>(() => new MHCKPBHPMHE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JFBFKDAPMJG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JFBFKDAPMJG.IDHIIDONIOL);

	private readonly RepeatedField<JFBFKDAPMJG> LOMMLHFDEBO = new RepeatedField<JFBFKDAPMJG>();

	[DebuggerNonUserCode]
	public static MessageParser<MHCKPBHPMHE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RogueShopPlanCofigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JFBFKDAPMJG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MHCKPBHPMHE);
	}

	[DebuggerNonUserCode]
	public MHCKPBHPMHE Clone()
	{
		return new MHCKPBHPMHE(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MHCKPBHPMHE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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

	public override RepeatedField<JFBFKDAPMJG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(MHCKPBHPMHE FAGMGGJEEDO)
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
	public MHCKPBHPMHE(MHCKPBHPMHE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public MHCKPBHPMHE()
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
}
