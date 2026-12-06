using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FMCFNCNLEOO : global::LINLNMOMNGG<JINKJOJHFKN>, IMessage<FMCFNCNLEOO>, IMessage, IEquatable<FMCFNCNLEOO>, IDeepCloneable<FMCFNCNLEOO>
{
	private static readonly MessageParser<FMCFNCNLEOO> MMNJJHHIGGP = new MessageParser<FMCFNCNLEOO>(() => new FMCFNCNLEOO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JINKJOJHFKN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JINKJOJHFKN.IDHIIDONIOL);

	private readonly RepeatedField<JINKJOJHFKN> LOMMLHFDEBO = new RepeatedField<JINKJOJHFKN>();

	[DebuggerNonUserCode]
	public static MessageParser<FMCFNCNLEOO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InformationReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JINKJOJHFKN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FMCFNCNLEOO()
	{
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FMCFNCNLEOO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FMCFNCNLEOO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public FMCFNCNLEOO Clone()
	{
		return new FMCFNCNLEOO(this);
	}

	public override RepeatedField<JINKJOJHFKN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public bool Equals(FMCFNCNLEOO FAGMGGJEEDO)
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
	public FMCFNCNLEOO(FMCFNCNLEOO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
