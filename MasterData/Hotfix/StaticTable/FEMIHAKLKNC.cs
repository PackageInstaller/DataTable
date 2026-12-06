using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FEMIHAKLKNC : global::LINLNMOMNGG<HFJJJEKHKDM>, IMessage<FEMIHAKLKNC>, IMessage, IEquatable<FEMIHAKLKNC>, IDeepCloneable<FEMIHAKLKNC>
{
	private static readonly MessageParser<FEMIHAKLKNC> MMNJJHHIGGP = new MessageParser<FEMIHAKLKNC>(() => new FEMIHAKLKNC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HFJJJEKHKDM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HFJJJEKHKDM.IDHIIDONIOL);

	private readonly RepeatedField<HFJJJEKHKDM> LOMMLHFDEBO = new RepeatedField<HFJJJEKHKDM>();

	[DebuggerNonUserCode]
	public static MessageParser<FEMIHAKLKNC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MNgameHocoldReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HFJJJEKHKDM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FEMIHAKLKNC FAGMGGJEEDO)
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

	public override RepeatedField<HFJJJEKHKDM> GHMPEKMPECH()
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
	public bool Equals(FEMIHAKLKNC FAGMGGJEEDO)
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
	public FEMIHAKLKNC Clone()
	{
		return new FEMIHAKLKNC(this);
	}

	[DebuggerNonUserCode]
	public FEMIHAKLKNC(FEMIHAKLKNC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public FEMIHAKLKNC()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FEMIHAKLKNC);
	}
}
