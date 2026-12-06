using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JHOMHCAFCFJ : global::LINLNMOMNGG<HNPPBHHFKFE>, IMessage<JHOMHCAFCFJ>, IMessage, IEquatable<JHOMHCAFCFJ>, IDeepCloneable<JHOMHCAFCFJ>
{
	private static readonly MessageParser<JHOMHCAFCFJ> MMNJJHHIGGP = new MessageParser<JHOMHCAFCFJ>(() => new JHOMHCAFCFJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HNPPBHHFKFE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HNPPBHHFKFE.IDHIIDONIOL);

	private readonly RepeatedField<HNPPBHHFKFE> LOMMLHFDEBO = new RepeatedField<HNPPBHHFKFE>();

	[DebuggerNonUserCode]
	public static MessageParser<JHOMHCAFCFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyActionListReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HNPPBHHFKFE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(JHOMHCAFCFJ FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as JHOMHCAFCFJ);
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

	[DebuggerNonUserCode]
	public JHOMHCAFCFJ Clone()
	{
		return new JHOMHCAFCFJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JHOMHCAFCFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<HNPPBHHFKFE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public JHOMHCAFCFJ()
	{
	}

	[DebuggerNonUserCode]
	public JHOMHCAFCFJ(JHOMHCAFCFJ FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
