using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NIOBOPDEOAO : global::LINLNMOMNGG<OBGDIJOMKBA>, IMessage<NIOBOPDEOAO>, IMessage, IEquatable<NIOBOPDEOAO>, IDeepCloneable<NIOBOPDEOAO>
{
	private static readonly MessageParser<NIOBOPDEOAO> MMNJJHHIGGP = new MessageParser<NIOBOPDEOAO>(() => new NIOBOPDEOAO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OBGDIJOMKBA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OBGDIJOMKBA.IDHIIDONIOL);

	private readonly RepeatedField<OBGDIJOMKBA> LOMMLHFDEBO = new RepeatedField<OBGDIJOMKBA>();

	[DebuggerNonUserCode]
	public static MessageParser<NIOBOPDEOAO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PolarityTagReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OBGDIJOMKBA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NIOBOPDEOAO()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NIOBOPDEOAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public NIOBOPDEOAO(NIOBOPDEOAO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NIOBOPDEOAO Clone()
	{
		return new NIOBOPDEOAO(this);
	}

	public override RepeatedField<OBGDIJOMKBA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(NIOBOPDEOAO FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIOBOPDEOAO);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
