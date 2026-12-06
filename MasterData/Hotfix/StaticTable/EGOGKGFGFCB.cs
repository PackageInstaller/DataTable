using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EGOGKGFGFCB : global::LINLNMOMNGG<JEKKCIJLEMH>, IMessage<EGOGKGFGFCB>, IMessage, IEquatable<EGOGKGFGFCB>, IDeepCloneable<EGOGKGFGFCB>
{
	private static readonly MessageParser<EGOGKGFGFCB> MMNJJHHIGGP = new MessageParser<EGOGKGFGFCB>(() => new EGOGKGFGFCB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JEKKCIJLEMH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JEKKCIJLEMH.IDHIIDONIOL);

	private readonly RepeatedField<JEKKCIJLEMH> LOMMLHFDEBO = new RepeatedField<JEKKCIJLEMH>();

	[DebuggerNonUserCode]
	public static MessageParser<EGOGKGFGFCB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Slg2DzCellConvertReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JEKKCIJLEMH> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<JEKKCIJLEMH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public EGOGKGFGFCB Clone()
	{
		return new EGOGKGFGFCB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EGOGKGFGFCB FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EGOGKGFGFCB);
	}

	[DebuggerNonUserCode]
	public bool Equals(EGOGKGFGFCB FAGMGGJEEDO)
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
	public EGOGKGFGFCB(EGOGKGFGFCB FAGMGGJEEDO)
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
	public EGOGKGFGFCB()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
