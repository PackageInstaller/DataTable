using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LBMJIKPNAAF : global::LINLNMOMNGG<NFFGBBOGGCB>, IMessage<LBMJIKPNAAF>, IMessage, IEquatable<LBMJIKPNAAF>, IDeepCloneable<LBMJIKPNAAF>
{
	private static readonly MessageParser<LBMJIKPNAAF> MMNJJHHIGGP = new MessageParser<LBMJIKPNAAF>(() => new LBMJIKPNAAF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NFFGBBOGGCB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NFFGBBOGGCB.IDHIIDONIOL);

	private readonly RepeatedField<NFFGBBOGGCB> LOMMLHFDEBO = new RepeatedField<NFFGBBOGGCB>();

	[DebuggerNonUserCode]
	public static MessageParser<LBMJIKPNAAF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarPointKindReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NFFGBBOGGCB> MDOEPDEILIN => LOMMLHFDEBO;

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
	public bool Equals(LBMJIKPNAAF FAGMGGJEEDO)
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
	public LBMJIKPNAAF()
	{
	}

	[DebuggerNonUserCode]
	public LBMJIKPNAAF Clone()
	{
		return new LBMJIKPNAAF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LBMJIKPNAAF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LBMJIKPNAAF(LBMJIKPNAAF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LBMJIKPNAAF);
	}

	public override RepeatedField<NFFGBBOGGCB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
