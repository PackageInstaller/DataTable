using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CKHHJGDCHMC : global::LINLNMOMNGG<NDPFEINONAK>, IMessage<CKHHJGDCHMC>, IMessage, IEquatable<CKHHJGDCHMC>, IDeepCloneable<CKHHJGDCHMC>
{
	private static readonly MessageParser<CKHHJGDCHMC> MMNJJHHIGGP = new MessageParser<CKHHJGDCHMC>(() => new CKHHJGDCHMC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NDPFEINONAK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NDPFEINONAK.IDHIIDONIOL);

	private readonly RepeatedField<NDPFEINONAK> LOMMLHFDEBO = new RepeatedField<NDPFEINONAK>();

	[DebuggerNonUserCode]
	public static MessageParser<CKHHJGDCHMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NrtpvpTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NDPFEINONAK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CKHHJGDCHMC(CKHHJGDCHMC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public CKHHJGDCHMC Clone()
	{
		return new CKHHJGDCHMC(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(CKHHJGDCHMC FAGMGGJEEDO)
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

	public override RepeatedField<NDPFEINONAK> GHMPEKMPECH()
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
	public CKHHJGDCHMC()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CKHHJGDCHMC FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CKHHJGDCHMC);
	}
}
