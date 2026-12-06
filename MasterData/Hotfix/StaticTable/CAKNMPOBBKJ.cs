using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CAKNMPOBBKJ : global::LINLNMOMNGG<PHCEMDPKFNO>, IMessage<CAKNMPOBBKJ>, IMessage, IEquatable<CAKNMPOBBKJ>, IDeepCloneable<CAKNMPOBBKJ>
{
	private static readonly MessageParser<CAKNMPOBBKJ> MMNJJHHIGGP = new MessageParser<CAKNMPOBBKJ>(() => new CAKNMPOBBKJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PHCEMDPKFNO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PHCEMDPKFNO.IDHIIDONIOL);

	private readonly RepeatedField<PHCEMDPKFNO> LOMMLHFDEBO = new RepeatedField<PHCEMDPKFNO>();

	[DebuggerNonUserCode]
	public static MessageParser<CAKNMPOBBKJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEmojiGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PHCEMDPKFNO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CAKNMPOBBKJ Clone()
	{
		return new CAKNMPOBBKJ(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(CAKNMPOBBKJ FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as CAKNMPOBBKJ);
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public CAKNMPOBBKJ()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CAKNMPOBBKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public CAKNMPOBBKJ(CAKNMPOBBKJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<PHCEMDPKFNO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
