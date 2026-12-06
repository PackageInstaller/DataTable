using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IFHJGPEADMF : global::LINLNMOMNGG<CAFIHAANNGN>, IMessage<IFHJGPEADMF>, IMessage, IEquatable<IFHJGPEADMF>, IDeepCloneable<IFHJGPEADMF>
{
	private static readonly MessageParser<IFHJGPEADMF> MMNJJHHIGGP = new MessageParser<IFHJGPEADMF>(() => new IFHJGPEADMF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CAFIHAANNGN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CAFIHAANNGN.IDHIIDONIOL);

	private readonly RepeatedField<CAFIHAANNGN> LOMMLHFDEBO = new RepeatedField<CAFIHAANNGN>();

	[DebuggerNonUserCode]
	public static MessageParser<IFHJGPEADMF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PolarityAffixReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CAFIHAANNGN> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<CAFIHAANNGN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public IFHJGPEADMF()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public IFHJGPEADMF(IFHJGPEADMF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public IFHJGPEADMF Clone()
	{
		return new IFHJGPEADMF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IFHJGPEADMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IFHJGPEADMF FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as IFHJGPEADMF);
	}
}
