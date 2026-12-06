using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PNKAKDMFLPC : global::LINLNMOMNGG<HEPMAGOLCHF>, IMessage<PNKAKDMFLPC>, IMessage, IEquatable<PNKAKDMFLPC>, IDeepCloneable<PNKAKDMFLPC>
{
	private static readonly MessageParser<PNKAKDMFLPC> MMNJJHHIGGP = new MessageParser<PNKAKDMFLPC>(() => new PNKAKDMFLPC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HEPMAGOLCHF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HEPMAGOLCHF.IDHIIDONIOL);

	private readonly RepeatedField<HEPMAGOLCHF> LOMMLHFDEBO = new RepeatedField<HEPMAGOLCHF>();

	[DebuggerNonUserCode]
	public static MessageParser<PNKAKDMFLPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovEnemyArmorConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HEPMAGOLCHF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PNKAKDMFLPC(PNKAKDMFLPC FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PNKAKDMFLPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PNKAKDMFLPC()
	{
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

	public override RepeatedField<HEPMAGOLCHF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public PNKAKDMFLPC Clone()
	{
		return new PNKAKDMFLPC(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(PNKAKDMFLPC FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as PNKAKDMFLPC);
	}
}
