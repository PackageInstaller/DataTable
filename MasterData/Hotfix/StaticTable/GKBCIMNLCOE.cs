using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GKBCIMNLCOE : global::LINLNMOMNGG<EDDDHJBMMMP>, IMessage<GKBCIMNLCOE>, IMessage, IEquatable<GKBCIMNLCOE>, IDeepCloneable<GKBCIMNLCOE>
{
	private static readonly MessageParser<GKBCIMNLCOE> MMNJJHHIGGP = new MessageParser<GKBCIMNLCOE>(() => new GKBCIMNLCOE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EDDDHJBMMMP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EDDDHJBMMMP.IDHIIDONIOL);

	private readonly RepeatedField<EDDDHJBMMMP> LOMMLHFDEBO = new RepeatedField<EDDDHJBMMMP>();

	[DebuggerNonUserCode]
	public static MessageParser<GKBCIMNLCOE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbySelfieActionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EDDDHJBMMMP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GKBCIMNLCOE Clone()
	{
		return new GKBCIMNLCOE(this);
	}

	public override RepeatedField<EDDDHJBMMMP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GKBCIMNLCOE);
	}

	[DebuggerNonUserCode]
	public GKBCIMNLCOE(GKBCIMNLCOE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(GKBCIMNLCOE FAGMGGJEEDO)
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
	public GKBCIMNLCOE()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GKBCIMNLCOE FAGMGGJEEDO)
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
}
