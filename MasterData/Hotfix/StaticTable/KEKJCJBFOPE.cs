using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KEKJCJBFOPE : global::LINLNMOMNGG<HMNJLKCOLCB>, IMessage<KEKJCJBFOPE>, IMessage, IEquatable<KEKJCJBFOPE>, IDeepCloneable<KEKJCJBFOPE>
{
	private static readonly MessageParser<KEKJCJBFOPE> MMNJJHHIGGP = new MessageParser<KEKJCJBFOPE>(() => new KEKJCJBFOPE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HMNJLKCOLCB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HMNJLKCOLCB.IDHIIDONIOL);

	private readonly RepeatedField<HMNJLKCOLCB> LOMMLHFDEBO = new RepeatedField<HMNJLKCOLCB>();

	[DebuggerNonUserCode]
	public static MessageParser<KEKJCJBFOPE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActionObjectReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HMNJLKCOLCB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KEKJCJBFOPE Clone()
	{
		return new KEKJCJBFOPE(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KEKJCJBFOPE);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KEKJCJBFOPE FAGMGGJEEDO)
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
	public KEKJCJBFOPE(KEKJCJBFOPE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	public override RepeatedField<HMNJLKCOLCB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public KEKJCJBFOPE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KEKJCJBFOPE FAGMGGJEEDO)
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
