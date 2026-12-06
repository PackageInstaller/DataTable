using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CNDKBAAFHCP : global::LINLNMOMNGG<CMCNBPHKPHL>, IMessage<CNDKBAAFHCP>, IMessage, IEquatable<CNDKBAAFHCP>, IDeepCloneable<CNDKBAAFHCP>
{
	private static readonly MessageParser<CNDKBAAFHCP> MMNJJHHIGGP = new MessageParser<CNDKBAAFHCP>(() => new CNDKBAAFHCP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CMCNBPHKPHL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CMCNBPHKPHL.IDHIIDONIOL);

	private readonly RepeatedField<CMCNBPHKPHL> LOMMLHFDEBO = new RepeatedField<CMCNBPHKPHL>();

	[DebuggerNonUserCode]
	public static MessageParser<CNDKBAAFHCP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossIdcardListReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CMCNBPHKPHL> MDOEPDEILIN => LOMMLHFDEBO;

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
	public void MergeFrom(CNDKBAAFHCP FAGMGGJEEDO)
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
	public CNDKBAAFHCP Clone()
	{
		return new CNDKBAAFHCP(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(CNDKBAAFHCP FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as CNDKBAAFHCP);
	}

	public override RepeatedField<CMCNBPHKPHL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public CNDKBAAFHCP()
	{
	}

	[DebuggerNonUserCode]
	public CNDKBAAFHCP(CNDKBAAFHCP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
