using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CFKOEBHAOKP : global::LINLNMOMNGG<OEANNKAKMHO>, IMessage<CFKOEBHAOKP>, IMessage, IEquatable<CFKOEBHAOKP>, IDeepCloneable<CFKOEBHAOKP>
{
	private static readonly MessageParser<CFKOEBHAOKP> MMNJJHHIGGP = new MessageParser<CFKOEBHAOKP>(() => new CFKOEBHAOKP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OEANNKAKMHO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OEANNKAKMHO.IDHIIDONIOL);

	private readonly RepeatedField<OEANNKAKMHO> LOMMLHFDEBO = new RepeatedField<OEANNKAKMHO>();

	[DebuggerNonUserCode]
	public static MessageParser<CFKOEBHAOKP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PlayerAvatarCollectionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OEANNKAKMHO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CFKOEBHAOKP Clone()
	{
		return new CFKOEBHAOKP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CFKOEBHAOKP FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(CFKOEBHAOKP FAGMGGJEEDO)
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
	public CFKOEBHAOKP(CFKOEBHAOKP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<OEANNKAKMHO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CFKOEBHAOKP);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public CFKOEBHAOKP()
	{
	}
}
