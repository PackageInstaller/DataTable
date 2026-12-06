using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BNBGKFPLAAM : global::LINLNMOMNGG<DNAENOMKKCH>, IMessage<BNBGKFPLAAM>, IMessage, IEquatable<BNBGKFPLAAM>, IDeepCloneable<BNBGKFPLAAM>
{
	private static readonly MessageParser<BNBGKFPLAAM> MMNJJHHIGGP = new MessageParser<BNBGKFPLAAM>(() => new BNBGKFPLAAM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DNAENOMKKCH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DNAENOMKKCH.IDHIIDONIOL);

	private readonly RepeatedField<DNAENOMKKCH> LOMMLHFDEBO = new RepeatedField<DNAENOMKKCH>();

	[DebuggerNonUserCode]
	public static MessageParser<BNBGKFPLAAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AuditionStageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DNAENOMKKCH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BNBGKFPLAAM);
	}

	[DebuggerNonUserCode]
	public BNBGKFPLAAM(BNBGKFPLAAM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BNBGKFPLAAM FAGMGGJEEDO)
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

	public override RepeatedField<DNAENOMKKCH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public BNBGKFPLAAM()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BNBGKFPLAAM Clone()
	{
		return new BNBGKFPLAAM(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(BNBGKFPLAAM FAGMGGJEEDO)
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
