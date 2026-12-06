using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MNHBDLBHJMA : global::LINLNMOMNGG<BEMGCGEFLBP>, IMessage<MNHBDLBHJMA>, IMessage, IEquatable<MNHBDLBHJMA>, IDeepCloneable<MNHBDLBHJMA>
{
	private static readonly MessageParser<MNHBDLBHJMA> MMNJJHHIGGP = new MessageParser<MNHBDLBHJMA>(() => new MNHBDLBHJMA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BEMGCGEFLBP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BEMGCGEFLBP.IDHIIDONIOL);

	private readonly RepeatedField<BEMGCGEFLBP> LOMMLHFDEBO = new RepeatedField<BEMGCGEFLBP>();

	[DebuggerNonUserCode]
	public static MessageParser<MNHBDLBHJMA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootCharReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BEMGCGEFLBP> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<BEMGCGEFLBP> GHMPEKMPECH()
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
	public MNHBDLBHJMA()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MNHBDLBHJMA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(MNHBDLBHJMA FAGMGGJEEDO)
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
	public MNHBDLBHJMA(MNHBDLBHJMA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public MNHBDLBHJMA Clone()
	{
		return new MNHBDLBHJMA(this);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MNHBDLBHJMA);
	}
}
