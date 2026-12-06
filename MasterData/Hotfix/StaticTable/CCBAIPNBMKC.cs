using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CCBAIPNBMKC : global::LINLNMOMNGG<MIAIMAGMJID>, IMessage<CCBAIPNBMKC>, IMessage, IEquatable<CCBAIPNBMKC>, IDeepCloneable<CCBAIPNBMKC>
{
	private static readonly MessageParser<CCBAIPNBMKC> MMNJJHHIGGP = new MessageParser<CCBAIPNBMKC>(() => new CCBAIPNBMKC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MIAIMAGMJID> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MIAIMAGMJID.IDHIIDONIOL);

	private readonly RepeatedField<MIAIMAGMJID> LOMMLHFDEBO = new RepeatedField<MIAIMAGMJID>();

	[DebuggerNonUserCode]
	public static MessageParser<CCBAIPNBMKC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PlayerCardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MIAIMAGMJID> MDOEPDEILIN => LOMMLHFDEBO;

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
		return Equals(FAGMGGJEEDO as CCBAIPNBMKC);
	}

	[DebuggerNonUserCode]
	public CCBAIPNBMKC(CCBAIPNBMKC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public CCBAIPNBMKC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CCBAIPNBMKC FAGMGGJEEDO)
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
	public CCBAIPNBMKC Clone()
	{
		return new CCBAIPNBMKC(this);
	}

	public override RepeatedField<MIAIMAGMJID> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(CCBAIPNBMKC FAGMGGJEEDO)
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
