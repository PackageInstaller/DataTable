using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LMAKCFPPDGH : global::LINLNMOMNGG<NLIPJPDNPAP>, IMessage<LMAKCFPPDGH>, IMessage, IEquatable<LMAKCFPPDGH>, IDeepCloneable<LMAKCFPPDGH>
{
	private static readonly MessageParser<LMAKCFPPDGH> MMNJJHHIGGP = new MessageParser<LMAKCFPPDGH>(() => new LMAKCFPPDGH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NLIPJPDNPAP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NLIPJPDNPAP.IDHIIDONIOL);

	private readonly RepeatedField<NLIPJPDNPAP> LOMMLHFDEBO = new RepeatedField<NLIPJPDNPAP>();

	[DebuggerNonUserCode]
	public static MessageParser<LMAKCFPPDGH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyFilterReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NLIPJPDNPAP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LMAKCFPPDGH(LMAKCFPPDGH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(LMAKCFPPDGH FAGMGGJEEDO)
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
	public LMAKCFPPDGH Clone()
	{
		return new LMAKCFPPDGH(this);
	}

	public override RepeatedField<NLIPJPDNPAP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMAKCFPPDGH);
	}

	[DebuggerNonUserCode]
	public LMAKCFPPDGH()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LMAKCFPPDGH FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}
}
