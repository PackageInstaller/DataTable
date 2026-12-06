using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LJLDGACBIOC : global::LINLNMOMNGG<EFMNBKOPFBF>, IMessage<LJLDGACBIOC>, IMessage, IEquatable<LJLDGACBIOC>, IDeepCloneable<LJLDGACBIOC>
{
	private static readonly MessageParser<LJLDGACBIOC> MMNJJHHIGGP = new MessageParser<LJLDGACBIOC>(() => new LJLDGACBIOC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EFMNBKOPFBF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EFMNBKOPFBF.IDHIIDONIOL);

	private readonly RepeatedField<EFMNBKOPFBF> LOMMLHFDEBO = new RepeatedField<EFMNBKOPFBF>();

	[DebuggerNonUserCode]
	public static MessageParser<LJLDGACBIOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDualInterReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EFMNBKOPFBF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LJLDGACBIOC Clone()
	{
		return new LJLDGACBIOC(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<EFMNBKOPFBF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LJLDGACBIOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJLDGACBIOC);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public LJLDGACBIOC()
	{
	}

	[DebuggerNonUserCode]
	public LJLDGACBIOC(LJLDGACBIOC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(LJLDGACBIOC FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
