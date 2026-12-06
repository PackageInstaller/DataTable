using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MACCFJOEEDO : global::LINLNMOMNGG<HBNPBKKNGHC>, IMessage<MACCFJOEEDO>, IMessage, IEquatable<MACCFJOEEDO>, IDeepCloneable<MACCFJOEEDO>
{
	private static readonly MessageParser<MACCFJOEEDO> MMNJJHHIGGP = new MessageParser<MACCFJOEEDO>(() => new MACCFJOEEDO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HBNPBKKNGHC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HBNPBKKNGHC.IDHIIDONIOL);

	private readonly RepeatedField<HBNPBKKNGHC> LOMMLHFDEBO = new RepeatedField<HBNPBKKNGHC>();

	[DebuggerNonUserCode]
	public static MessageParser<MACCFJOEEDO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerRankReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HBNPBKKNGHC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MACCFJOEEDO Clone()
	{
		return new MACCFJOEEDO(this);
	}

	[DebuggerNonUserCode]
	public MACCFJOEEDO()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MACCFJOEEDO);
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

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MACCFJOEEDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MACCFJOEEDO FAGMGGJEEDO)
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
	public MACCFJOEEDO(MACCFJOEEDO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<HBNPBKKNGHC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
