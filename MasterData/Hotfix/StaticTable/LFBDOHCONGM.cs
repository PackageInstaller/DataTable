using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LFBDOHCONGM : global::LINLNMOMNGG<HCIDPMCDHPK>, IMessage<LFBDOHCONGM>, IMessage, IEquatable<LFBDOHCONGM>, IDeepCloneable<LFBDOHCONGM>
{
	private static readonly MessageParser<LFBDOHCONGM> MMNJJHHIGGP = new MessageParser<LFBDOHCONGM>(() => new LFBDOHCONGM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HCIDPMCDHPK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HCIDPMCDHPK.IDHIIDONIOL);

	private readonly RepeatedField<HCIDPMCDHPK> LOMMLHFDEBO = new RepeatedField<HCIDPMCDHPK>();

	[DebuggerNonUserCode]
	public static MessageParser<LFBDOHCONGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LotteryPhaseReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HCIDPMCDHPK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public LFBDOHCONGM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(LFBDOHCONGM FAGMGGJEEDO)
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
	public void MergeFrom(LFBDOHCONGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LFBDOHCONGM Clone()
	{
		return new LFBDOHCONGM(this);
	}

	public override RepeatedField<HCIDPMCDHPK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LFBDOHCONGM);
	}

	[DebuggerNonUserCode]
	public LFBDOHCONGM(LFBDOHCONGM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
