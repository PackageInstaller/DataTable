using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NNCAILGMLHB : global::LINLNMOMNGG<DBFCIJNFINL>, IMessage<NNCAILGMLHB>, IMessage, IEquatable<NNCAILGMLHB>, IDeepCloneable<NNCAILGMLHB>
{
	private static readonly MessageParser<NNCAILGMLHB> MMNJJHHIGGP = new MessageParser<NNCAILGMLHB>(() => new NNCAILGMLHB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DBFCIJNFINL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DBFCIJNFINL.IDHIIDONIOL);

	private readonly RepeatedField<DBFCIJNFINL> LOMMLHFDEBO = new RepeatedField<DBFCIJNFINL>();

	[DebuggerNonUserCode]
	public static MessageParser<NNCAILGMLHB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitThemeSubReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DBFCIJNFINL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NNCAILGMLHB);
	}

	[DebuggerNonUserCode]
	public NNCAILGMLHB()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NNCAILGMLHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public bool Equals(NNCAILGMLHB FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NNCAILGMLHB(NNCAILGMLHB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<DBFCIJNFINL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public NNCAILGMLHB Clone()
	{
		return new NNCAILGMLHB(this);
	}
}
