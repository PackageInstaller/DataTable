using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NGNCKMNKJLJ : global::LINLNMOMNGG<KHAKBJENBDL>, IMessage<NGNCKMNKJLJ>, IMessage, IEquatable<NGNCKMNKJLJ>, IDeepCloneable<NGNCKMNKJLJ>
{
	private static readonly MessageParser<NGNCKMNKJLJ> MMNJJHHIGGP = new MessageParser<NGNCKMNKJLJ>(() => new NGNCKMNKJLJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KHAKBJENBDL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KHAKBJENBDL.IDHIIDONIOL);

	private readonly RepeatedField<KHAKBJENBDL> LOMMLHFDEBO = new RepeatedField<KHAKBJENBDL>();

	[DebuggerNonUserCode]
	public static MessageParser<NGNCKMNKJLJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BpRewardDescReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KHAKBJENBDL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NGNCKMNKJLJ(NGNCKMNKJLJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public NGNCKMNKJLJ()
	{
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<KHAKBJENBDL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public void MergeFrom(NGNCKMNKJLJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NGNCKMNKJLJ FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as NGNCKMNKJLJ);
	}

	[DebuggerNonUserCode]
	public NGNCKMNKJLJ Clone()
	{
		return new NGNCKMNKJLJ(this);
	}
}
