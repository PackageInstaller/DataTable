using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LGHCPDNDKJK : global::LINLNMOMNGG<AMBOBCBHDLA>, IMessage<LGHCPDNDKJK>, IMessage, IEquatable<LGHCPDNDKJK>, IDeepCloneable<LGHCPDNDKJK>
{
	private static readonly MessageParser<LGHCPDNDKJK> MMNJJHHIGGP = new MessageParser<LGHCPDNDKJK>(() => new LGHCPDNDKJK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AMBOBCBHDLA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AMBOBCBHDLA.IDHIIDONIOL);

	private readonly RepeatedField<AMBOBCBHDLA> LOMMLHFDEBO = new RepeatedField<AMBOBCBHDLA>();

	[DebuggerNonUserCode]
	public static MessageParser<LGHCPDNDKJK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MapResourceReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AMBOBCBHDLA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LGHCPDNDKJK(LGHCPDNDKJK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<AMBOBCBHDLA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LGHCPDNDKJK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LGHCPDNDKJK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LGHCPDNDKJK()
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
	public bool Equals(LGHCPDNDKJK FAGMGGJEEDO)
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
	public LGHCPDNDKJK Clone()
	{
		return new LGHCPDNDKJK(this);
	}
}
