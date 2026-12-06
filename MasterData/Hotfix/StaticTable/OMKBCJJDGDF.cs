using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OMKBCJJDGDF : global::LINLNMOMNGG<NCPMOGADLGO>, IMessage<OMKBCJJDGDF>, IMessage, IEquatable<OMKBCJJDGDF>, IDeepCloneable<OMKBCJJDGDF>
{
	private static readonly MessageParser<OMKBCJJDGDF> MMNJJHHIGGP = new MessageParser<OMKBCJJDGDF>(() => new OMKBCJJDGDF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NCPMOGADLGO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NCPMOGADLGO.IDHIIDONIOL);

	private readonly RepeatedField<NCPMOGADLGO> LOMMLHFDEBO = new RepeatedField<NCPMOGADLGO>();

	[DebuggerNonUserCode]
	public static MessageParser<OMKBCJJDGDF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AntiindulgedReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NCPMOGADLGO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OMKBCJJDGDF);
	}

	[DebuggerNonUserCode]
	public bool Equals(OMKBCJJDGDF FAGMGGJEEDO)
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
	public OMKBCJJDGDF()
	{
	}

	[DebuggerNonUserCode]
	public OMKBCJJDGDF Clone()
	{
		return new OMKBCJJDGDF(this);
	}

	[DebuggerNonUserCode]
	public OMKBCJJDGDF(OMKBCJJDGDF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public void MergeFrom(OMKBCJJDGDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<NCPMOGADLGO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
