using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OFOPFAOPICD : global::LINLNMOMNGG<NEKBCONKJAN>, IMessage<OFOPFAOPICD>, IMessage, IEquatable<OFOPFAOPICD>, IDeepCloneable<OFOPFAOPICD>
{
	private static readonly MessageParser<OFOPFAOPICD> MMNJJHHIGGP = new MessageParser<OFOPFAOPICD>(() => new OFOPFAOPICD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NEKBCONKJAN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NEKBCONKJAN.IDHIIDONIOL);

	private readonly RepeatedField<NEKBCONKJAN> LOMMLHFDEBO = new RepeatedField<NEKBCONKJAN>();

	[DebuggerNonUserCode]
	public static MessageParser<OFOPFAOPICD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessPlayerLevelReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NEKBCONKJAN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(OFOPFAOPICD FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OFOPFAOPICD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public OFOPFAOPICD()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OFOPFAOPICD);
	}

	[DebuggerNonUserCode]
	public OFOPFAOPICD Clone()
	{
		return new OFOPFAOPICD(this);
	}

	[DebuggerNonUserCode]
	public OFOPFAOPICD(OFOPFAOPICD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<NEKBCONKJAN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
