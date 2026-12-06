using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PEBDJFIOJAF : global::LINLNMOMNGG<LHPIMKLPKNJ>, IMessage<PEBDJFIOJAF>, IMessage, IEquatable<PEBDJFIOJAF>, IDeepCloneable<PEBDJFIOJAF>
{
	private static readonly MessageParser<PEBDJFIOJAF> MMNJJHHIGGP = new MessageParser<PEBDJFIOJAF>(() => new PEBDJFIOJAF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LHPIMKLPKNJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LHPIMKLPKNJ.IDHIIDONIOL);

	private readonly RepeatedField<LHPIMKLPKNJ> LOMMLHFDEBO = new RepeatedField<LHPIMKLPKNJ>();

	[DebuggerNonUserCode]
	public static MessageParser<PEBDJFIOJAF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanEventTextReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LHPIMKLPKNJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(PEBDJFIOJAF FAGMGGJEEDO)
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
	public PEBDJFIOJAF(PEBDJFIOJAF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<LHPIMKLPKNJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PEBDJFIOJAF FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PEBDJFIOJAF);
	}

	[DebuggerNonUserCode]
	public PEBDJFIOJAF()
	{
	}

	[DebuggerNonUserCode]
	public PEBDJFIOJAF Clone()
	{
		return new PEBDJFIOJAF(this);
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
}
