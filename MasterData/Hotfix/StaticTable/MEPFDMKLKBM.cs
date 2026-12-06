using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MEPFDMKLKBM : global::LINLNMOMNGG<ABFCHMMHEJJ>, IMessage<MEPFDMKLKBM>, IMessage, IEquatable<MEPFDMKLKBM>, IDeepCloneable<MEPFDMKLKBM>
{
	private static readonly MessageParser<MEPFDMKLKBM> MMNJJHHIGGP = new MessageParser<MEPFDMKLKBM>(() => new MEPFDMKLKBM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ABFCHMMHEJJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ABFCHMMHEJJ.IDHIIDONIOL);

	private readonly RepeatedField<ABFCHMMHEJJ> LOMMLHFDEBO = new RepeatedField<ABFCHMMHEJJ>();

	[DebuggerNonUserCode]
	public static MessageParser<MEPFDMKLKBM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyHandmadeGiftListReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ABFCHMMHEJJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public MEPFDMKLKBM()
	{
	}

	[DebuggerNonUserCode]
	public MEPFDMKLKBM Clone()
	{
		return new MEPFDMKLKBM(this);
	}

	[DebuggerNonUserCode]
	public MEPFDMKLKBM(MEPFDMKLKBM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(MEPFDMKLKBM FAGMGGJEEDO)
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
	public void MergeFrom(MEPFDMKLKBM FAGMGGJEEDO)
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

	public override RepeatedField<ABFCHMMHEJJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MEPFDMKLKBM);
	}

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
}
