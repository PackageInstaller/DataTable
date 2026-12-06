using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MODICPFNIOC : global::LINLNMOMNGG<NPEIDOLBJFH>, IMessage<MODICPFNIOC>, IMessage, IEquatable<MODICPFNIOC>, IDeepCloneable<MODICPFNIOC>
{
	private static readonly MessageParser<MODICPFNIOC> MMNJJHHIGGP = new MessageParser<MODICPFNIOC>(() => new MODICPFNIOC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NPEIDOLBJFH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NPEIDOLBJFH.IDHIIDONIOL);

	private readonly RepeatedField<NPEIDOLBJFH> LOMMLHFDEBO = new RepeatedField<NPEIDOLBJFH>();

	[DebuggerNonUserCode]
	public static MessageParser<MODICPFNIOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeAvatarActReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NPEIDOLBJFH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MODICPFNIOC(MODICPFNIOC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MODICPFNIOC);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MODICPFNIOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<NPEIDOLBJFH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public MODICPFNIOC Clone()
	{
		return new MODICPFNIOC(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MODICPFNIOC()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MODICPFNIOC FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
