using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HCBGKHLEPPB : global::LINLNMOMNGG<KFNBGCNJBEK>, IMessage<HCBGKHLEPPB>, IMessage, IEquatable<HCBGKHLEPPB>, IDeepCloneable<HCBGKHLEPPB>
{
	private static readonly MessageParser<HCBGKHLEPPB> MMNJJHHIGGP = new MessageParser<HCBGKHLEPPB>(() => new HCBGKHLEPPB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KFNBGCNJBEK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KFNBGCNJBEK.IDHIIDONIOL);

	private readonly RepeatedField<KFNBGCNJBEK> LOMMLHFDEBO = new RepeatedField<KFNBGCNJBEK>();

	[DebuggerNonUserCode]
	public static MessageParser<HCBGKHLEPPB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LotteryPhaseReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KFNBGCNJBEK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(HCBGKHLEPPB FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HCBGKHLEPPB FAGMGGJEEDO)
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
	public HCBGKHLEPPB Clone()
	{
		return new HCBGKHLEPPB(this);
	}

	[DebuggerNonUserCode]
	public HCBGKHLEPPB()
	{
	}

	public override RepeatedField<KFNBGCNJBEK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public HCBGKHLEPPB(HCBGKHLEPPB FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HCBGKHLEPPB);
	}
}
