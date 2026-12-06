using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OFCDHDADCAF : global::LINLNMOMNGG<FOKAAFLOCFA>, IMessage<OFCDHDADCAF>, IMessage, IEquatable<OFCDHDADCAF>, IDeepCloneable<OFCDHDADCAF>
{
	private static readonly MessageParser<OFCDHDADCAF> MMNJJHHIGGP = new MessageParser<OFCDHDADCAF>(() => new OFCDHDADCAF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FOKAAFLOCFA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FOKAAFLOCFA.IDHIIDONIOL);

	private readonly RepeatedField<FOKAAFLOCFA> LOMMLHFDEBO = new RepeatedField<FOKAAFLOCFA>();

	[DebuggerNonUserCode]
	public static MessageParser<OFCDHDADCAF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AccumulateRechargeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FOKAAFLOCFA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OFCDHDADCAF(OFCDHDADCAF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<FOKAAFLOCFA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public OFCDHDADCAF()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(OFCDHDADCAF FAGMGGJEEDO)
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
	public OFCDHDADCAF Clone()
	{
		return new OFCDHDADCAF(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OFCDHDADCAF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OFCDHDADCAF);
	}
}
