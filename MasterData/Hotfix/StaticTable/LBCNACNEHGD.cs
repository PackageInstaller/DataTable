using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LBCNACNEHGD : global::LINLNMOMNGG<EELKOGKFLLI>, IMessage<LBCNACNEHGD>, IMessage, IEquatable<LBCNACNEHGD>, IDeepCloneable<LBCNACNEHGD>
{
	private static readonly MessageParser<LBCNACNEHGD> MMNJJHHIGGP = new MessageParser<LBCNACNEHGD>(() => new LBCNACNEHGD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EELKOGKFLLI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EELKOGKFLLI.IDHIIDONIOL);

	private readonly RepeatedField<EELKOGKFLLI> LOMMLHFDEBO = new RepeatedField<EELKOGKFLLI>();

	[DebuggerNonUserCode]
	public static MessageParser<LBCNACNEHGD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SeasonColorReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EELKOGKFLLI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(LBCNACNEHGD FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public LBCNACNEHGD()
	{
	}

	public override RepeatedField<EELKOGKFLLI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LBCNACNEHGD);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LBCNACNEHGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LBCNACNEHGD Clone()
	{
		return new LBCNACNEHGD(this);
	}

	[DebuggerNonUserCode]
	public LBCNACNEHGD(LBCNACNEHGD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
