using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HOJEGFNGPNL : global::LINLNMOMNGG<GNDOGDADKIB>, IMessage<HOJEGFNGPNL>, IMessage, IEquatable<HOJEGFNGPNL>, IDeepCloneable<HOJEGFNGPNL>
{
	private static readonly MessageParser<HOJEGFNGPNL> MMNJJHHIGGP = new MessageParser<HOJEGFNGPNL>(() => new HOJEGFNGPNL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GNDOGDADKIB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GNDOGDADKIB.IDHIIDONIOL);

	private readonly RepeatedField<GNDOGDADKIB> LOMMLHFDEBO = new RepeatedField<GNDOGDADKIB>();

	[DebuggerNonUserCode]
	public static MessageParser<HOJEGFNGPNL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessCardReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GNDOGDADKIB> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<GNDOGDADKIB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public HOJEGFNGPNL()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public HOJEGFNGPNL Clone()
	{
		return new HOJEGFNGPNL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HOJEGFNGPNL FAGMGGJEEDO)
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
	public void MergeFrom(HOJEGFNGPNL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public HOJEGFNGPNL(HOJEGFNGPNL FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HOJEGFNGPNL);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
