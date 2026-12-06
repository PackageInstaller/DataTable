using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ODJKEOKMMHL : global::LINLNMOMNGG<NFDIPPMGKBL>, IMessage<ODJKEOKMMHL>, IMessage, IEquatable<ODJKEOKMMHL>, IDeepCloneable<ODJKEOKMMHL>
{
	private static readonly MessageParser<ODJKEOKMMHL> MMNJJHHIGGP = new MessageParser<ODJKEOKMMHL>(() => new ODJKEOKMMHL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NFDIPPMGKBL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NFDIPPMGKBL.IDHIIDONIOL);

	private readonly RepeatedField<NFDIPPMGKBL> LOMMLHFDEBO = new RepeatedField<NFDIPPMGKBL>();

	[DebuggerNonUserCode]
	public static MessageParser<ODJKEOKMMHL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BpUnlockRewardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NFDIPPMGKBL> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ODJKEOKMMHL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ODJKEOKMMHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(ODJKEOKMMHL FAGMGGJEEDO)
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
	public ODJKEOKMMHL(ODJKEOKMMHL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public ODJKEOKMMHL Clone()
	{
		return new ODJKEOKMMHL(this);
	}

	public override RepeatedField<NFDIPPMGKBL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public ODJKEOKMMHL()
	{
	}
}
