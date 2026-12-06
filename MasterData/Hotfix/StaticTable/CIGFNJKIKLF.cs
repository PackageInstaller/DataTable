using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CIGFNJKIKLF : global::LINLNMOMNGG<PNFKKDCFCEH>, IMessage<CIGFNJKIKLF>, IMessage, IEquatable<CIGFNJKIKLF>, IDeepCloneable<CIGFNJKIKLF>
{
	private static readonly MessageParser<CIGFNJKIKLF> MMNJJHHIGGP = new MessageParser<CIGFNJKIKLF>(() => new CIGFNJKIKLF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PNFKKDCFCEH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PNFKKDCFCEH.IDHIIDONIOL);

	private readonly RepeatedField<PNFKKDCFCEH> LOMMLHFDEBO = new RepeatedField<PNFKKDCFCEH>();

	[DebuggerNonUserCode]
	public static MessageParser<CIGFNJKIKLF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SquadTalentGunReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PNFKKDCFCEH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CIGFNJKIKLF Clone()
	{
		return new CIGFNJKIKLF(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CIGFNJKIKLF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CIGFNJKIKLF FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(CIGFNJKIKLF FAGMGGJEEDO)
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

	public override RepeatedField<PNFKKDCFCEH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CIGFNJKIKLF()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public CIGFNJKIKLF(CIGFNJKIKLF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
