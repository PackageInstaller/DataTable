using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KFOLKHGAKEE : global::LINLNMOMNGG<COHMLBBEAAI>, IMessage<KFOLKHGAKEE>, IMessage, IEquatable<KFOLKHGAKEE>, IDeepCloneable<KFOLKHGAKEE>
{
	private static readonly MessageParser<KFOLKHGAKEE> MMNJJHHIGGP = new MessageParser<KFOLKHGAKEE>(() => new KFOLKHGAKEE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<COHMLBBEAAI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, COHMLBBEAAI.IDHIIDONIOL);

	private readonly RepeatedField<COHMLBBEAAI> LOMMLHFDEBO = new RepeatedField<COHMLBBEAAI>();

	[DebuggerNonUserCode]
	public static MessageParser<KFOLKHGAKEE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CycleStageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<COHMLBBEAAI> MDOEPDEILIN => LOMMLHFDEBO;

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
	public KFOLKHGAKEE()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KFOLKHGAKEE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public KFOLKHGAKEE Clone()
	{
		return new KFOLKHGAKEE(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFOLKHGAKEE);
	}

	public override RepeatedField<COHMLBBEAAI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KFOLKHGAKEE(KFOLKHGAKEE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(KFOLKHGAKEE FAGMGGJEEDO)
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
}
