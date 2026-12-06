using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PPBNHOOKAJB : global::LINLNMOMNGG<NICBAOGDKPC>, IMessage<PPBNHOOKAJB>, IMessage, IEquatable<PPBNHOOKAJB>, IDeepCloneable<PPBNHOOKAJB>
{
	private static readonly MessageParser<PPBNHOOKAJB> MMNJJHHIGGP = new MessageParser<PPBNHOOKAJB>(() => new PPBNHOOKAJB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NICBAOGDKPC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NICBAOGDKPC.IDHIIDONIOL);

	private readonly RepeatedField<NICBAOGDKPC> LOMMLHFDEBO = new RepeatedField<NICBAOGDKPC>();

	[DebuggerNonUserCode]
	public static MessageParser<PPBNHOOKAJB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2DialogueReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NICBAOGDKPC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PPBNHOOKAJB);
	}

	[DebuggerNonUserCode]
	public PPBNHOOKAJB(PPBNHOOKAJB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PPBNHOOKAJB()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PPBNHOOKAJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PPBNHOOKAJB Clone()
	{
		return new PPBNHOOKAJB(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<NICBAOGDKPC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(PPBNHOOKAJB FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
