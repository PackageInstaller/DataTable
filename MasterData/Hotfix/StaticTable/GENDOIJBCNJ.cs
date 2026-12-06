using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GENDOIJBCNJ : global::LINLNMOMNGG<KMFHNLHHFJK>, IMessage<GENDOIJBCNJ>, IMessage, IEquatable<GENDOIJBCNJ>, IDeepCloneable<GENDOIJBCNJ>
{
	private static readonly MessageParser<GENDOIJBCNJ> MMNJJHHIGGP = new MessageParser<GENDOIJBCNJ>(() => new GENDOIJBCNJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KMFHNLHHFJK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KMFHNLHHFJK.IDHIIDONIOL);

	private readonly RepeatedField<KMFHNLHHFJK> LOMMLHFDEBO = new RepeatedField<KMFHNLHHFJK>();

	[DebuggerNonUserCode]
	public static MessageParser<GENDOIJBCNJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsKillEffectReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KMFHNLHHFJK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GENDOIJBCNJ Clone()
	{
		return new GENDOIJBCNJ(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public GENDOIJBCNJ()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GENDOIJBCNJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GENDOIJBCNJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GENDOIJBCNJ FAGMGGJEEDO)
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

	public override RepeatedField<KMFHNLHHFJK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public GENDOIJBCNJ(GENDOIJBCNJ FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
}
