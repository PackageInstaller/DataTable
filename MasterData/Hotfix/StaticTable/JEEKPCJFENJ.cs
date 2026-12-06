using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JEEKPCJFENJ : global::LINLNMOMNGG<CMEPNJNDBML>, IMessage<JEEKPCJFENJ>, IMessage, IEquatable<JEEKPCJFENJ>, IDeepCloneable<JEEKPCJFENJ>
{
	private static readonly MessageParser<JEEKPCJFENJ> MMNJJHHIGGP = new MessageParser<JEEKPCJFENJ>(() => new JEEKPCJFENJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CMEPNJNDBML> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CMEPNJNDBML.IDHIIDONIOL);

	private readonly RepeatedField<CMEPNJNDBML> LOMMLHFDEBO = new RepeatedField<CMEPNJNDBML>();

	[DebuggerNonUserCode]
	public static MessageParser<JEEKPCJFENJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsEnemyEffectReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CMEPNJNDBML> MDOEPDEILIN => LOMMLHFDEBO;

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
	public JEEKPCJFENJ()
	{
	}

	[DebuggerNonUserCode]
	public JEEKPCJFENJ Clone()
	{
		return new JEEKPCJFENJ(this);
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
	public bool Equals(JEEKPCJFENJ FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as JEEKPCJFENJ);
	}

	[DebuggerNonUserCode]
	public JEEKPCJFENJ(JEEKPCJFENJ FAGMGGJEEDO)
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
	public void MergeFrom(JEEKPCJFENJ FAGMGGJEEDO)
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

	public override RepeatedField<CMEPNJNDBML> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
