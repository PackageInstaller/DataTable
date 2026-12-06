using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GLKICIIFEDM : global::LINLNMOMNGG<LJNJDOMKBGA>, IMessage<GLKICIIFEDM>, IMessage, IEquatable<GLKICIIFEDM>, IDeepCloneable<GLKICIIFEDM>
{
	private static readonly MessageParser<GLKICIIFEDM> MMNJJHHIGGP = new MessageParser<GLKICIIFEDM>(() => new GLKICIIFEDM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LJNJDOMKBGA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LJNJDOMKBGA.IDHIIDONIOL);

	private readonly RepeatedField<LJNJDOMKBGA> LOMMLHFDEBO = new RepeatedField<LJNJDOMKBGA>();

	[DebuggerNonUserCode]
	public static MessageParser<GLKICIIFEDM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimGradeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LJNJDOMKBGA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GLKICIIFEDM()
	{
	}

	[DebuggerNonUserCode]
	public GLKICIIFEDM(GLKICIIFEDM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public GLKICIIFEDM Clone()
	{
		return new GLKICIIFEDM(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(GLKICIIFEDM FAGMGGJEEDO)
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

	public override RepeatedField<LJNJDOMKBGA> GHMPEKMPECH()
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
	public void MergeFrom(GLKICIIFEDM FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GLKICIIFEDM);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
