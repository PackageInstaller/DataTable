using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ECFBKPIAHJM : global::LINLNMOMNGG<MJMOHAFLKLC>, IMessage<ECFBKPIAHJM>, IMessage, IEquatable<ECFBKPIAHJM>, IDeepCloneable<ECFBKPIAHJM>
{
	private static readonly MessageParser<ECFBKPIAHJM> MMNJJHHIGGP = new MessageParser<ECFBKPIAHJM>(() => new ECFBKPIAHJM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MJMOHAFLKLC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MJMOHAFLKLC.IDHIIDONIOL);

	private readonly RepeatedField<MJMOHAFLKLC> LOMMLHFDEBO = new RepeatedField<MJMOHAFLKLC>();

	[DebuggerNonUserCode]
	public static MessageParser<ECFBKPIAHJM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspItemTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MJMOHAFLKLC> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<MJMOHAFLKLC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ECFBKPIAHJM);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public ECFBKPIAHJM Clone()
	{
		return new ECFBKPIAHJM(this);
	}

	[DebuggerNonUserCode]
	public ECFBKPIAHJM(ECFBKPIAHJM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ECFBKPIAHJM FAGMGGJEEDO)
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
	public ECFBKPIAHJM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(ECFBKPIAHJM FAGMGGJEEDO)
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
}
