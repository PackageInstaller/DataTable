using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GBLBONMNHLN : global::LINLNMOMNGG<JGOOBIJNDNJ>, IMessage<GBLBONMNHLN>, IMessage, IEquatable<GBLBONMNHLN>, IDeepCloneable<GBLBONMNHLN>
{
	private static readonly MessageParser<GBLBONMNHLN> MMNJJHHIGGP = new MessageParser<GBLBONMNHLN>(() => new GBLBONMNHLN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JGOOBIJNDNJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JGOOBIJNDNJ.IDHIIDONIOL);

	private readonly RepeatedField<JGOOBIJNDNJ> LOMMLHFDEBO = new RepeatedField<JGOOBIJNDNJ>();

	[DebuggerNonUserCode]
	public static MessageParser<GBLBONMNHLN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeDifficultyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JGOOBIJNDNJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(GBLBONMNHLN FAGMGGJEEDO)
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
	public GBLBONMNHLN(GBLBONMNHLN FAGMGGJEEDO)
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

	public override RepeatedField<JGOOBIJNDNJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public GBLBONMNHLN()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GBLBONMNHLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public GBLBONMNHLN Clone()
	{
		return new GBLBONMNHLN(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBLBONMNHLN);
	}
}
