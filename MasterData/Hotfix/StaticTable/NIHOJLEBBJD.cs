using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NIHOJLEBBJD : global::LINLNMOMNGG<CAHCJNLEOII>, IMessage<NIHOJLEBBJD>, IMessage, IEquatable<NIHOJLEBBJD>, IDeepCloneable<NIHOJLEBBJD>
{
	private static readonly MessageParser<NIHOJLEBBJD> MMNJJHHIGGP = new MessageParser<NIHOJLEBBJD>(() => new NIHOJLEBBJD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CAHCJNLEOII> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CAHCJNLEOII.IDHIIDONIOL);

	private readonly RepeatedField<CAHCJNLEOII> LOMMLHFDEBO = new RepeatedField<CAHCJNLEOII>();

	[DebuggerNonUserCode]
	public static MessageParser<NIHOJLEBBJD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MinigameGReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CAHCJNLEOII> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NIHOJLEBBJD(NIHOJLEBBJD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NIHOJLEBBJD FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NIHOJLEBBJD Clone()
	{
		return new NIHOJLEBBJD(this);
	}

	[DebuggerNonUserCode]
	public NIHOJLEBBJD()
	{
	}

	public override RepeatedField<CAHCJNLEOII> GHMPEKMPECH()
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
	public bool Equals(NIHOJLEBBJD FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIHOJLEBBJD);
	}
}
