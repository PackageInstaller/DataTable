using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GGMHHOKNEAL : global::LINLNMOMNGG<IJFOEAFLPNN>, IMessage<GGMHHOKNEAL>, IMessage, IEquatable<GGMHHOKNEAL>, IDeepCloneable<GGMHHOKNEAL>
{
	private static readonly MessageParser<GGMHHOKNEAL> MMNJJHHIGGP = new MessageParser<GGMHHOKNEAL>(() => new GGMHHOKNEAL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IJFOEAFLPNN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IJFOEAFLPNN.IDHIIDONIOL);

	private readonly RepeatedField<IJFOEAFLPNN> LOMMLHFDEBO = new RepeatedField<IJFOEAFLPNN>();

	[DebuggerNonUserCode]
	public static MessageParser<GGMHHOKNEAL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovUnlockDetailReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IJFOEAFLPNN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GGMHHOKNEAL(GGMHHOKNEAL FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(GGMHHOKNEAL FAGMGGJEEDO)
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
	public GGMHHOKNEAL Clone()
	{
		return new GGMHHOKNEAL(this);
	}

	public override RepeatedField<IJFOEAFLPNN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGMHHOKNEAL);
	}

	[DebuggerNonUserCode]
	public GGMHHOKNEAL()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GGMHHOKNEAL FAGMGGJEEDO)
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
}
