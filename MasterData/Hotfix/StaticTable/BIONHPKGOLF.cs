using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BIONHPKGOLF : global::LINLNMOMNGG<CNOGLFDCHIJ>, IMessage<BIONHPKGOLF>, IMessage, IEquatable<BIONHPKGOLF>, IDeepCloneable<BIONHPKGOLF>
{
	private static readonly MessageParser<BIONHPKGOLF> MMNJJHHIGGP = new MessageParser<BIONHPKGOLF>(() => new BIONHPKGOLF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CNOGLFDCHIJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CNOGLFDCHIJ.IDHIIDONIOL);

	private readonly RepeatedField<CNOGLFDCHIJ> LOMMLHFDEBO = new RepeatedField<CNOGLFDCHIJ>();

	[DebuggerNonUserCode]
	public static MessageParser<BIONHPKGOLF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsDifficultyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CNOGLFDCHIJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BIONHPKGOLF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(BIONHPKGOLF FAGMGGJEEDO)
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
	public BIONHPKGOLF(BIONHPKGOLF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BIONHPKGOLF);
	}

	[DebuggerNonUserCode]
	public BIONHPKGOLF Clone()
	{
		return new BIONHPKGOLF(this);
	}

	[DebuggerNonUserCode]
	public BIONHPKGOLF()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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

	public override RepeatedField<CNOGLFDCHIJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
