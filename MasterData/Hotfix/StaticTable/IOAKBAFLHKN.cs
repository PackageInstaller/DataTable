using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IOAKBAFLHKN : global::LINLNMOMNGG<JJFEKGKJHJH>, IMessage<IOAKBAFLHKN>, IMessage, IEquatable<IOAKBAFLHKN>, IDeepCloneable<IOAKBAFLHKN>
{
	private static readonly MessageParser<IOAKBAFLHKN> MMNJJHHIGGP = new MessageParser<IOAKBAFLHKN>(() => new IOAKBAFLHKN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JJFEKGKJHJH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JJFEKGKJHJH.IDHIIDONIOL);

	private readonly RepeatedField<JJFEKGKJHJH> LOMMLHFDEBO = new RepeatedField<JJFEKGKJHJH>();

	[DebuggerNonUserCode]
	public static MessageParser<IOAKBAFLHKN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessScoreReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JJFEKGKJHJH> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<JJFEKGKJHJH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IOAKBAFLHKN);
	}

	[DebuggerNonUserCode]
	public IOAKBAFLHKN(IOAKBAFLHKN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IOAKBAFLHKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IOAKBAFLHKN FAGMGGJEEDO)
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
	public IOAKBAFLHKN()
	{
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
	public IOAKBAFLHKN Clone()
	{
		return new IOAKBAFLHKN(this);
	}
}
