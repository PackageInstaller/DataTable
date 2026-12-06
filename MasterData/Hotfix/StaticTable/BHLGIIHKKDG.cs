using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BHLGIIHKKDG : global::LINLNMOMNGG<HBMJJEJGOAJ>, IMessage<BHLGIIHKKDG>, IMessage, IEquatable<BHLGIIHKKDG>, IDeepCloneable<BHLGIIHKKDG>
{
	private static readonly MessageParser<BHLGIIHKKDG> MMNJJHHIGGP = new MessageParser<BHLGIIHKKDG>(() => new BHLGIIHKKDG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HBMJJEJGOAJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HBMJJEJGOAJ.IDHIIDONIOL);

	private readonly RepeatedField<HBMJJEJGOAJ> LOMMLHFDEBO = new RepeatedField<HBMJJEJGOAJ>();

	[DebuggerNonUserCode]
	public static MessageParser<BHLGIIHKKDG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BuffShareLimitReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HBMJJEJGOAJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BHLGIIHKKDG()
	{
	}

	[DebuggerNonUserCode]
	public BHLGIIHKKDG(BHLGIIHKKDG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<HBMJJEJGOAJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BHLGIIHKKDG);
	}

	[DebuggerNonUserCode]
	public BHLGIIHKKDG Clone()
	{
		return new BHLGIIHKKDG(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BHLGIIHKKDG FAGMGGJEEDO)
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
	public bool Equals(BHLGIIHKKDG FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
