using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GKOBLMJOEAC : global::LINLNMOMNGG<DMCNOKAMCMM>, IMessage<GKOBLMJOEAC>, IMessage, IEquatable<GKOBLMJOEAC>, IDeepCloneable<GKOBLMJOEAC>
{
	private static readonly MessageParser<GKOBLMJOEAC> MMNJJHHIGGP = new MessageParser<GKOBLMJOEAC>(() => new GKOBLMJOEAC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DMCNOKAMCMM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DMCNOKAMCMM.IDHIIDONIOL);

	private readonly RepeatedField<DMCNOKAMCMM> LOMMLHFDEBO = new RepeatedField<DMCNOKAMCMM>();

	[DebuggerNonUserCode]
	public static MessageParser<GKOBLMJOEAC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MNgameDoodlejumpEnermyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DMCNOKAMCMM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GKOBLMJOEAC()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(GKOBLMJOEAC FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as GKOBLMJOEAC);
	}

	[DebuggerNonUserCode]
	public GKOBLMJOEAC Clone()
	{
		return new GKOBLMJOEAC(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GKOBLMJOEAC FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<DMCNOKAMCMM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public GKOBLMJOEAC(GKOBLMJOEAC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
