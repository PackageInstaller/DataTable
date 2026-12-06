using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BECFEABOBDM : global::LINLNMOMNGG<PBILKBKPBKH>, IMessage<BECFEABOBDM>, IMessage, IEquatable<BECFEABOBDM>, IDeepCloneable<BECFEABOBDM>
{
	private static readonly MessageParser<BECFEABOBDM> MMNJJHHIGGP = new MessageParser<BECFEABOBDM>(() => new BECFEABOBDM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PBILKBKPBKH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PBILKBKPBKH.IDHIIDONIOL);

	private readonly RepeatedField<PBILKBKPBKH> LOMMLHFDEBO = new RepeatedField<PBILKBKPBKH>();

	[DebuggerNonUserCode]
	public static MessageParser<BECFEABOBDM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitThemeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PBILKBKPBKH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BECFEABOBDM Clone()
	{
		return new BECFEABOBDM(this);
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
	public BECFEABOBDM(BECFEABOBDM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<PBILKBKPBKH> GHMPEKMPECH()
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BECFEABOBDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BECFEABOBDM FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as BECFEABOBDM);
	}

	[DebuggerNonUserCode]
	public BECFEABOBDM()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
