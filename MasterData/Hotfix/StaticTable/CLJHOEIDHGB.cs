using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CLJHOEIDHGB : global::LINLNMOMNGG<MKLCJPHLKMM>, IMessage<CLJHOEIDHGB>, IMessage, IEquatable<CLJHOEIDHGB>, IDeepCloneable<CLJHOEIDHGB>
{
	private static readonly MessageParser<CLJHOEIDHGB> MMNJJHHIGGP = new MessageParser<CLJHOEIDHGB>(() => new CLJHOEIDHGB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MKLCJPHLKMM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MKLCJPHLKMM.IDHIIDONIOL);

	private readonly RepeatedField<MKLCJPHLKMM> LOMMLHFDEBO = new RepeatedField<MKLCJPHLKMM>();

	[DebuggerNonUserCode]
	public static MessageParser<CLJHOEIDHGB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzEffectReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MKLCJPHLKMM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CLJHOEIDHGB()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public CLJHOEIDHGB(CLJHOEIDHGB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CLJHOEIDHGB);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CLJHOEIDHGB FAGMGGJEEDO)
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
	public CLJHOEIDHGB Clone()
	{
		return new CLJHOEIDHGB(this);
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

	public override RepeatedField<MKLCJPHLKMM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(CLJHOEIDHGB FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
