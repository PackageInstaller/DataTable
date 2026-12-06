using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KKLCBPHBCDL : global::LINLNMOMNGG<KFCFAKPNHCD>, IMessage<KKLCBPHBCDL>, IMessage, IEquatable<KKLCBPHBCDL>, IDeepCloneable<KKLCBPHBCDL>
{
	private static readonly MessageParser<KKLCBPHBCDL> MMNJJHHIGGP = new MessageParser<KKLCBPHBCDL>(() => new KKLCBPHBCDL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KFCFAKPNHCD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KFCFAKPNHCD.IDHIIDONIOL);

	private readonly RepeatedField<KFCFAKPNHCD> LOMMLHFDEBO = new RepeatedField<KFCFAKPNHCD>();

	[DebuggerNonUserCode]
	public static MessageParser<KKLCBPHBCDL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessAttributeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KFCFAKPNHCD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(KKLCBPHBCDL FAGMGGJEEDO)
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
	public KKLCBPHBCDL()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KKLCBPHBCDL Clone()
	{
		return new KKLCBPHBCDL(this);
	}

	[DebuggerNonUserCode]
	public KKLCBPHBCDL(KKLCBPHBCDL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KKLCBPHBCDL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KKLCBPHBCDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<KFCFAKPNHCD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
