using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AIBGBIGKEJD : global::LINLNMOMNGG<LKEFPCBINIE>, IMessage<AIBGBIGKEJD>, IMessage, IEquatable<AIBGBIGKEJD>, IDeepCloneable<AIBGBIGKEJD>
{
	private static readonly MessageParser<AIBGBIGKEJD> MMNJJHHIGGP = new MessageParser<AIBGBIGKEJD>(() => new AIBGBIGKEJD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LKEFPCBINIE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LKEFPCBINIE.IDHIIDONIOL);

	private readonly RepeatedField<LKEFPCBINIE> LOMMLHFDEBO = new RepeatedField<LKEFPCBINIE>();

	[DebuggerNonUserCode]
	public static MessageParser<AIBGBIGKEJD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LKEFPCBINIE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AIBGBIGKEJD()
	{
	}

	[DebuggerNonUserCode]
	public AIBGBIGKEJD Clone()
	{
		return new AIBGBIGKEJD(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<LKEFPCBINIE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public AIBGBIGKEJD(AIBGBIGKEJD FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AIBGBIGKEJD);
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
	public bool Equals(AIBGBIGKEJD FAGMGGJEEDO)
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
	public void MergeFrom(AIBGBIGKEJD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
