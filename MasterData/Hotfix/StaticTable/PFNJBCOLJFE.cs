using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PFNJBCOLJFE : global::LINLNMOMNGG<KDDFIMOJALL>, IMessage<PFNJBCOLJFE>, IMessage, IEquatable<PFNJBCOLJFE>, IDeepCloneable<PFNJBCOLJFE>
{
	private static readonly MessageParser<PFNJBCOLJFE> MMNJJHHIGGP = new MessageParser<PFNJBCOLJFE>(() => new PFNJBCOLJFE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KDDFIMOJALL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KDDFIMOJALL.IDHIIDONIOL);

	private readonly RepeatedField<KDDFIMOJALL> LOMMLHFDEBO = new RepeatedField<KDDFIMOJALL>();

	[DebuggerNonUserCode]
	public static MessageParser<PFNJBCOLJFE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleWeaponBreakReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KDDFIMOJALL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PFNJBCOLJFE(PFNJBCOLJFE FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PFNJBCOLJFE);
	}

	public override RepeatedField<KDDFIMOJALL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public PFNJBCOLJFE Clone()
	{
		return new PFNJBCOLJFE(this);
	}

	[DebuggerNonUserCode]
	public PFNJBCOLJFE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(PFNJBCOLJFE FAGMGGJEEDO)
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
	public void MergeFrom(PFNJBCOLJFE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
