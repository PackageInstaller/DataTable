using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DCGKIMPCOCK : global::LINLNMOMNGG<BAKKLAHOEOB>, IMessage<DCGKIMPCOCK>, IMessage, IEquatable<DCGKIMPCOCK>, IDeepCloneable<DCGKIMPCOCK>
{
	private static readonly MessageParser<DCGKIMPCOCK> MMNJJHHIGGP = new MessageParser<DCGKIMPCOCK>(() => new DCGKIMPCOCK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BAKKLAHOEOB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BAKKLAHOEOB.IDHIIDONIOL);

	private readonly RepeatedField<BAKKLAHOEOB> LOMMLHFDEBO = new RepeatedField<BAKKLAHOEOB>();

	[DebuggerNonUserCode]
	public static MessageParser<DCGKIMPCOCK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2SupportReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BAKKLAHOEOB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DCGKIMPCOCK Clone()
	{
		return new DCGKIMPCOCK(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(DCGKIMPCOCK FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as DCGKIMPCOCK);
	}

	[DebuggerNonUserCode]
	public DCGKIMPCOCK()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DCGKIMPCOCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<BAKKLAHOEOB> GHMPEKMPECH()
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
	public DCGKIMPCOCK(DCGKIMPCOCK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
