using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AONAOKGHOGN : global::LINLNMOMNGG<IPJJFEGDLPB>, IMessage<AONAOKGHOGN>, IMessage, IEquatable<AONAOKGHOGN>, IDeepCloneable<AONAOKGHOGN>
{
	private static readonly MessageParser<AONAOKGHOGN> MMNJJHHIGGP = new MessageParser<AONAOKGHOGN>(() => new AONAOKGHOGN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IPJJFEGDLPB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IPJJFEGDLPB.IDHIIDONIOL);

	private readonly RepeatedField<IPJJFEGDLPB> LOMMLHFDEBO = new RepeatedField<IPJJFEGDLPB>();

	[DebuggerNonUserCode]
	public static MessageParser<AONAOKGHOGN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimSynthesisOrderReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IPJJFEGDLPB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public AONAOKGHOGN()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AONAOKGHOGN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AONAOKGHOGN);
	}

	[DebuggerNonUserCode]
	public AONAOKGHOGN(AONAOKGHOGN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<IPJJFEGDLPB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public AONAOKGHOGN Clone()
	{
		return new AONAOKGHOGN(this);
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
	public bool Equals(AONAOKGHOGN FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
