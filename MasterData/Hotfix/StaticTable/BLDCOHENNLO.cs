using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BLDCOHENNLO : global::LINLNMOMNGG<OAPAMHPIAOH>, IMessage<BLDCOHENNLO>, IMessage, IEquatable<BLDCOHENNLO>, IDeepCloneable<BLDCOHENNLO>
{
	private static readonly MessageParser<BLDCOHENNLO> MMNJJHHIGGP = new MessageParser<BLDCOHENNLO>(() => new BLDCOHENNLO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OAPAMHPIAOH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OAPAMHPIAOH.IDHIIDONIOL);

	private readonly RepeatedField<OAPAMHPIAOH> LOMMLHFDEBO = new RepeatedField<OAPAMHPIAOH>();

	[DebuggerNonUserCode]
	public static MessageParser<BLDCOHENNLO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SummonedModelLgpReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OAPAMHPIAOH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(BLDCOHENNLO FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BLDCOHENNLO);
	}

	[DebuggerNonUserCode]
	public BLDCOHENNLO Clone()
	{
		return new BLDCOHENNLO(this);
	}

	[DebuggerNonUserCode]
	public BLDCOHENNLO()
	{
	}

	public override RepeatedField<OAPAMHPIAOH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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

	[DebuggerNonUserCode]
	public void MergeFrom(BLDCOHENNLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public BLDCOHENNLO(BLDCOHENNLO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
