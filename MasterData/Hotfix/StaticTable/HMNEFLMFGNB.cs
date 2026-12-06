using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HMNEFLMFGNB : global::LINLNMOMNGG<GMDMODINALK>, IMessage<HMNEFLMFGNB>, IMessage, IEquatable<HMNEFLMFGNB>, IDeepCloneable<HMNEFLMFGNB>
{
	private static readonly MessageParser<HMNEFLMFGNB> MMNJJHHIGGP = new MessageParser<HMNEFLMFGNB>(() => new HMNEFLMFGNB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GMDMODINALK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GMDMODINALK.IDHIIDONIOL);

	private readonly RepeatedField<GMDMODINALK> LOMMLHFDEBO = new RepeatedField<GMDMODINALK>();

	[DebuggerNonUserCode]
	public static MessageParser<HMNEFLMFGNB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyEventIllustratedbookReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GMDMODINALK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HMNEFLMFGNB()
	{
	}

	[DebuggerNonUserCode]
	public HMNEFLMFGNB(HMNEFLMFGNB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HMNEFLMFGNB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HMNEFLMFGNB);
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
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<GMDMODINALK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public HMNEFLMFGNB Clone()
	{
		return new HMNEFLMFGNB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HMNEFLMFGNB FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
