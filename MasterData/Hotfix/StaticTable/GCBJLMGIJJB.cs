using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GCBJLMGIJJB : global::LINLNMOMNGG<KICJCHNINPC>, IMessage<GCBJLMGIJJB>, IMessage, IEquatable<GCBJLMGIJJB>, IDeepCloneable<GCBJLMGIJJB>
{
	private static readonly MessageParser<GCBJLMGIJJB> MMNJJHHIGGP = new MessageParser<GCBJLMGIJJB>(() => new GCBJLMGIJJB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KICJCHNINPC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KICJCHNINPC.IDHIIDONIOL);

	private readonly RepeatedField<KICJCHNINPC> LOMMLHFDEBO = new RepeatedField<KICJCHNINPC>();

	[DebuggerNonUserCode]
	public static MessageParser<GCBJLMGIJJB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspCalculateReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KICJCHNINPC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GCBJLMGIJJB Clone()
	{
		return new GCBJLMGIJJB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GCBJLMGIJJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<KICJCHNINPC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public GCBJLMGIJJB()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCBJLMGIJJB);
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
	public GCBJLMGIJJB(GCBJLMGIJJB FAGMGGJEEDO)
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
	public bool Equals(GCBJLMGIJJB FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
