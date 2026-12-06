using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class COGPMBMLCKO : global::LINLNMOMNGG<BMIFEJENMDL>, IMessage<COGPMBMLCKO>, IMessage, IEquatable<COGPMBMLCKO>, IDeepCloneable<COGPMBMLCKO>
{
	private static readonly MessageParser<COGPMBMLCKO> MMNJJHHIGGP = new MessageParser<COGPMBMLCKO>(() => new COGPMBMLCKO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BMIFEJENMDL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BMIFEJENMDL.IDHIIDONIOL);

	private readonly RepeatedField<BMIFEJENMDL> LOMMLHFDEBO = new RepeatedField<BMIFEJENMDL>();

	[DebuggerNonUserCode]
	public static MessageParser<COGPMBMLCKO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSentinelLevelReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BMIFEJENMDL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as COGPMBMLCKO);
	}

	[DebuggerNonUserCode]
	public COGPMBMLCKO(COGPMBMLCKO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<BMIFEJENMDL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(COGPMBMLCKO FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public COGPMBMLCKO()
	{
	}

	[DebuggerNonUserCode]
	public COGPMBMLCKO Clone()
	{
		return new COGPMBMLCKO(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(COGPMBMLCKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
