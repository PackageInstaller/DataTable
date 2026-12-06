using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AKIBDGEJNJD : global::LINLNMOMNGG<KEKHHKLFMDH>, IMessage<AKIBDGEJNJD>, IMessage, IEquatable<AKIBDGEJNJD>, IDeepCloneable<AKIBDGEJNJD>
{
	private static readonly MessageParser<AKIBDGEJNJD> MMNJJHHIGGP = new MessageParser<AKIBDGEJNJD>(() => new AKIBDGEJNJD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KEKHHKLFMDH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KEKHHKLFMDH.IDHIIDONIOL);

	private readonly RepeatedField<KEKHHKLFMDH> LOMMLHFDEBO = new RepeatedField<KEKHHKLFMDH>();

	[DebuggerNonUserCode]
	public static MessageParser<AKIBDGEJNJD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ElementAddReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KEKHHKLFMDH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AKIBDGEJNJD);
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
	public bool Equals(AKIBDGEJNJD FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public AKIBDGEJNJD(AKIBDGEJNJD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AKIBDGEJNJD FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public AKIBDGEJNJD()
	{
	}

	[DebuggerNonUserCode]
	public AKIBDGEJNJD Clone()
	{
		return new AKIBDGEJNJD(this);
	}

	public override RepeatedField<KEKHHKLFMDH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
