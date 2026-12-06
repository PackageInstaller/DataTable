using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ECKJEIFPEIP : global::LINLNMOMNGG<MAILIGGMICF>, IMessage<ECKJEIFPEIP>, IMessage, IEquatable<ECKJEIFPEIP>, IDeepCloneable<ECKJEIFPEIP>
{
	private static readonly MessageParser<ECKJEIFPEIP> MMNJJHHIGGP = new MessageParser<ECKJEIFPEIP>(() => new ECKJEIFPEIP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MAILIGGMICF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MAILIGGMICF.IDHIIDONIOL);

	private readonly RepeatedField<MAILIGGMICF> LOMMLHFDEBO = new RepeatedField<MAILIGGMICF>();

	[DebuggerNonUserCode]
	public static MessageParser<ECKJEIFPEIP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspPlayerReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MAILIGGMICF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public ECKJEIFPEIP()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(ECKJEIFPEIP FAGMGGJEEDO)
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
	public ECKJEIFPEIP(ECKJEIFPEIP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ECKJEIFPEIP FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ECKJEIFPEIP);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ECKJEIFPEIP Clone()
	{
		return new ECKJEIFPEIP(this);
	}

	public override RepeatedField<MAILIGGMICF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
