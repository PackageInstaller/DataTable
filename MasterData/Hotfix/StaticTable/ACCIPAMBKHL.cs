using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ACCIPAMBKHL : global::LINLNMOMNGG<BIMJNDICNMN>, IMessage<ACCIPAMBKHL>, IMessage, IEquatable<ACCIPAMBKHL>, IDeepCloneable<ACCIPAMBKHL>
{
	private static readonly MessageParser<ACCIPAMBKHL> MMNJJHHIGGP = new MessageParser<ACCIPAMBKHL>(() => new ACCIPAMBKHL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BIMJNDICNMN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BIMJNDICNMN.IDHIIDONIOL);

	private readonly RepeatedField<BIMJNDICNMN> LOMMLHFDEBO = new RepeatedField<BIMJNDICNMN>();

	[DebuggerNonUserCode]
	public static MessageParser<ACCIPAMBKHL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleSkillTargetReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BIMJNDICNMN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public ACCIPAMBKHL(ACCIPAMBKHL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public ACCIPAMBKHL()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ACCIPAMBKHL);
	}

	public override RepeatedField<BIMJNDICNMN> GHMPEKMPECH()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ACCIPAMBKHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public ACCIPAMBKHL Clone()
	{
		return new ACCIPAMBKHL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(ACCIPAMBKHL FAGMGGJEEDO)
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
}
