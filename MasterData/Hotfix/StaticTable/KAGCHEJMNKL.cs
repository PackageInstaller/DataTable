using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KAGCHEJMNKL : global::LINLNMOMNGG<HJNMDNJCDMI>, IMessage<KAGCHEJMNKL>, IMessage, IEquatable<KAGCHEJMNKL>, IDeepCloneable<KAGCHEJMNKL>
{
	private static readonly MessageParser<KAGCHEJMNKL> MMNJJHHIGGP = new MessageParser<KAGCHEJMNKL>(() => new KAGCHEJMNKL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HJNMDNJCDMI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HJNMDNJCDMI.IDHIIDONIOL);

	private readonly RepeatedField<HJNMDNJCDMI> LOMMLHFDEBO = new RepeatedField<HJNMDNJCDMI>();

	[DebuggerNonUserCode]
	public static MessageParser<KAGCHEJMNKL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AuditionStageReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HJNMDNJCDMI> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<HJNMDNJCDMI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public KAGCHEJMNKL Clone()
	{
		return new KAGCHEJMNKL(this);
	}

	[DebuggerNonUserCode]
	public KAGCHEJMNKL(KAGCHEJMNKL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public KAGCHEJMNKL()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KAGCHEJMNKL);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KAGCHEJMNKL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(KAGCHEJMNKL FAGMGGJEEDO)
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
