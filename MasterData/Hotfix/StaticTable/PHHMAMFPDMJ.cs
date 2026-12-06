using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PHHMAMFPDMJ : global::LINLNMOMNGG<LFEPPEKACGB>, IMessage<PHHMAMFPDMJ>, IMessage, IEquatable<PHHMAMFPDMJ>, IDeepCloneable<PHHMAMFPDMJ>
{
	private static readonly MessageParser<PHHMAMFPDMJ> MMNJJHHIGGP = new MessageParser<PHHMAMFPDMJ>(() => new PHHMAMFPDMJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LFEPPEKACGB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LFEPPEKACGB.IDHIIDONIOL);

	private readonly RepeatedField<LFEPPEKACGB> LOMMLHFDEBO = new RepeatedField<LFEPPEKACGB>();

	[DebuggerNonUserCode]
	public static MessageParser<PHHMAMFPDMJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NrtpvpMapReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LFEPPEKACGB> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<LFEPPEKACGB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public PHHMAMFPDMJ(PHHMAMFPDMJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public void MergeFrom(PHHMAMFPDMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PHHMAMFPDMJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PHHMAMFPDMJ()
	{
	}

	[DebuggerNonUserCode]
	public PHHMAMFPDMJ Clone()
	{
		return new PHHMAMFPDMJ(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(PHHMAMFPDMJ FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
