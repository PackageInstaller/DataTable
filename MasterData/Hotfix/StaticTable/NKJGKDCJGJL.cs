using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NKJGKDCJGJL : global::LINLNMOMNGG<GACIPJJMPHF>, IMessage<NKJGKDCJGJL>, IMessage, IEquatable<NKJGKDCJGJL>, IDeepCloneable<NKJGKDCJGJL>
{
	private static readonly MessageParser<NKJGKDCJGJL> MMNJJHHIGGP = new MessageParser<NKJGKDCJGJL>(() => new NKJGKDCJGJL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GACIPJJMPHF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GACIPJJMPHF.IDHIIDONIOL);

	private readonly RepeatedField<GACIPJJMPHF> LOMMLHFDEBO = new RepeatedField<GACIPJJMPHF>();

	[DebuggerNonUserCode]
	public static MessageParser<NKJGKDCJGJL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ButtgameTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GACIPJJMPHF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKJGKDCJGJL);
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
	public NKJGKDCJGJL(NKJGKDCJGJL FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NKJGKDCJGJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NKJGKDCJGJL FAGMGGJEEDO)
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
	public NKJGKDCJGJL()
	{
	}

	[DebuggerNonUserCode]
	public NKJGKDCJGJL Clone()
	{
		return new NKJGKDCJGJL(this);
	}

	public override RepeatedField<GACIPJJMPHF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
