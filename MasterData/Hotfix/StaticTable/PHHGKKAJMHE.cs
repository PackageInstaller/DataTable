using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PHHGKKAJMHE : global::LINLNMOMNGG<AKPIIEGOPBJ>, IMessage<PHHGKKAJMHE>, IMessage, IEquatable<PHHGKKAJMHE>, IDeepCloneable<PHHGKKAJMHE>
{
	private static readonly MessageParser<PHHGKKAJMHE> MMNJJHHIGGP = new MessageParser<PHHGKKAJMHE>(() => new PHHGKKAJMHE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AKPIIEGOPBJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AKPIIEGOPBJ.IDHIIDONIOL);

	private readonly RepeatedField<AKPIIEGOPBJ> LOMMLHFDEBO = new RepeatedField<AKPIIEGOPBJ>();

	[DebuggerNonUserCode]
	public static MessageParser<PHHGKKAJMHE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsStoreReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AKPIIEGOPBJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PHHGKKAJMHE);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<AKPIIEGOPBJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public PHHGKKAJMHE()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PHHGKKAJMHE(PHHGKKAJMHE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public PHHGKKAJMHE Clone()
	{
		return new PHHGKKAJMHE(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(PHHGKKAJMHE FAGMGGJEEDO)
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
	public void MergeFrom(PHHGKKAJMHE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
