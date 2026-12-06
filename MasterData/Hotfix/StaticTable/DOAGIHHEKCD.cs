using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DOAGIHHEKCD : global::LINLNMOMNGG<EJMJEEIHKKG>, IMessage<DOAGIHHEKCD>, IMessage, IEquatable<DOAGIHHEKCD>, IDeepCloneable<DOAGIHHEKCD>
{
	private static readonly MessageParser<DOAGIHHEKCD> MMNJJHHIGGP = new MessageParser<DOAGIHHEKCD>(() => new DOAGIHHEKCD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EJMJEEIHKKG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EJMJEEIHKKG.IDHIIDONIOL);

	private readonly RepeatedField<EJMJEEIHKKG> LOMMLHFDEBO = new RepeatedField<EJMJEEIHKKG>();

	[DebuggerNonUserCode]
	public static MessageParser<DOAGIHHEKCD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCustomwallBgpReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EJMJEEIHKKG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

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
	public bool Equals(DOAGIHHEKCD FAGMGGJEEDO)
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
	public DOAGIHHEKCD()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DOAGIHHEKCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public DOAGIHHEKCD(DOAGIHHEKCD FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DOAGIHHEKCD);
	}

	public override RepeatedField<EJMJEEIHKKG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public DOAGIHHEKCD Clone()
	{
		return new DOAGIHHEKCD(this);
	}
}
