using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LAEFDIEOLJC : global::LINLNMOMNGG<HNPNHOCJFFO>, IMessage<LAEFDIEOLJC>, IMessage, IEquatable<LAEFDIEOLJC>, IDeepCloneable<LAEFDIEOLJC>
{
	private static readonly MessageParser<LAEFDIEOLJC> MMNJJHHIGGP = new MessageParser<LAEFDIEOLJC>(() => new LAEFDIEOLJC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HNPNHOCJFFO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HNPNHOCJFFO.IDHIIDONIOL);

	private readonly RepeatedField<HNPNHOCJFFO> LOMMLHFDEBO = new RepeatedField<HNPNHOCJFFO>();

	[DebuggerNonUserCode]
	public static MessageParser<LAEFDIEOLJC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChapterRelationReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HNPNHOCJFFO> MDOEPDEILIN => LOMMLHFDEBO;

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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LAEFDIEOLJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(LAEFDIEOLJC FAGMGGJEEDO)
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
	public LAEFDIEOLJC(LAEFDIEOLJC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public LAEFDIEOLJC Clone()
	{
		return new LAEFDIEOLJC(this);
	}

	[DebuggerNonUserCode]
	public LAEFDIEOLJC()
	{
	}

	public override RepeatedField<HNPNHOCJFFO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LAEFDIEOLJC);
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
