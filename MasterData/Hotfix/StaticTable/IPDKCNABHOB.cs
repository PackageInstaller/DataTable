using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IPDKCNABHOB : global::LINLNMOMNGG<PPMHEKEHFDE>, IMessage<IPDKCNABHOB>, IMessage, IEquatable<IPDKCNABHOB>, IDeepCloneable<IPDKCNABHOB>
{
	private static readonly MessageParser<IPDKCNABHOB> MMNJJHHIGGP = new MessageParser<IPDKCNABHOB>(() => new IPDKCNABHOB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PPMHEKEHFDE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PPMHEKEHFDE.IDHIIDONIOL);

	private readonly RepeatedField<PPMHEKEHFDE> LOMMLHFDEBO = new RepeatedField<PPMHEKEHFDE>();

	[DebuggerNonUserCode]
	public static MessageParser<IPDKCNABHOB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LangPackageTableCnBuiltinReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PPMHEKEHFDE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IPDKCNABHOB()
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
	public IPDKCNABHOB Clone()
	{
		return new IPDKCNABHOB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(IPDKCNABHOB FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IPDKCNABHOB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<PPMHEKEHFDE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public IPDKCNABHOB(IPDKCNABHOB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPDKCNABHOB);
	}
}
