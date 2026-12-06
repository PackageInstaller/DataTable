using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HHMBAMLGEMJ : global::LINLNMOMNGG<POJJAPLJFGN>, IMessage<HHMBAMLGEMJ>, IMessage, IEquatable<HHMBAMLGEMJ>, IDeepCloneable<HHMBAMLGEMJ>
{
	private static readonly MessageParser<HHMBAMLGEMJ> MMNJJHHIGGP = new MessageParser<HHMBAMLGEMJ>(() => new HHMBAMLGEMJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<POJJAPLJFGN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, POJJAPLJFGN.IDHIIDONIOL);

	private readonly RepeatedField<POJJAPLJFGN> LOMMLHFDEBO = new RepeatedField<POJJAPLJFGN>();

	[DebuggerNonUserCode]
	public static MessageParser<HHMBAMLGEMJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2ArticleReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<POJJAPLJFGN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(HHMBAMLGEMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<POJJAPLJFGN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HHMBAMLGEMJ()
	{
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

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HHMBAMLGEMJ(HHMBAMLGEMJ FAGMGGJEEDO)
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
	public bool Equals(HHMBAMLGEMJ FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HHMBAMLGEMJ);
	}

	[DebuggerNonUserCode]
	public HHMBAMLGEMJ Clone()
	{
		return new HHMBAMLGEMJ(this);
	}
}
