using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FMPMDBKPGHN : global::LINLNMOMNGG<KCKBEDGHFBB>, IMessage<FMPMDBKPGHN>, IMessage, IEquatable<FMPMDBKPGHN>, IDeepCloneable<FMPMDBKPGHN>
{
	private static readonly MessageParser<FMPMDBKPGHN> MMNJJHHIGGP = new MessageParser<FMPMDBKPGHN>(() => new FMPMDBKPGHN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KCKBEDGHFBB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KCKBEDGHFBB.IDHIIDONIOL);

	private readonly RepeatedField<KCKBEDGHFBB> LOMMLHFDEBO = new RepeatedField<KCKBEDGHFBB>();

	[DebuggerNonUserCode]
	public static MessageParser<FMPMDBKPGHN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimWeeklyRankingReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KCKBEDGHFBB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FMPMDBKPGHN);
	}

	[DebuggerNonUserCode]
	public FMPMDBKPGHN()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FMPMDBKPGHN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public FMPMDBKPGHN Clone()
	{
		return new FMPMDBKPGHN(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public FMPMDBKPGHN(FMPMDBKPGHN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(FMPMDBKPGHN FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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

	public override RepeatedField<KCKBEDGHFBB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
