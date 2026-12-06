using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ILLMNEJIANG : global::LINLNMOMNGG<CNPFPMPDOAM>, IMessage<ILLMNEJIANG>, IMessage, IEquatable<ILLMNEJIANG>, IDeepCloneable<ILLMNEJIANG>
{
	private static readonly MessageParser<ILLMNEJIANG> MMNJJHHIGGP = new MessageParser<ILLMNEJIANG>(() => new ILLMNEJIANG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CNPFPMPDOAM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CNPFPMPDOAM.IDHIIDONIOL);

	private readonly RepeatedField<CNPFPMPDOAM> LOMMLHFDEBO = new RepeatedField<CNPFPMPDOAM>();

	[DebuggerNonUserCode]
	public static MessageParser<ILLMNEJIANG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageChallengeConditionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CNPFPMPDOAM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public ILLMNEJIANG()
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
	public ILLMNEJIANG Clone()
	{
		return new ILLMNEJIANG(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ILLMNEJIANG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILLMNEJIANG);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<CNPFPMPDOAM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(ILLMNEJIANG FAGMGGJEEDO)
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
	public ILLMNEJIANG(ILLMNEJIANG FAGMGGJEEDO)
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
