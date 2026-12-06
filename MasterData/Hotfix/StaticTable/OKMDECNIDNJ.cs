using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OKMDECNIDNJ : global::LINLNMOMNGG<AGHCPJJAOJM>, IMessage<OKMDECNIDNJ>, IMessage, IEquatable<OKMDECNIDNJ>, IDeepCloneable<OKMDECNIDNJ>
{
	private static readonly MessageParser<OKMDECNIDNJ> MMNJJHHIGGP = new MessageParser<OKMDECNIDNJ>(() => new OKMDECNIDNJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AGHCPJJAOJM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AGHCPJJAOJM.IDHIIDONIOL);

	private readonly RepeatedField<AGHCPJJAOJM> LOMMLHFDEBO = new RepeatedField<AGHCPJJAOJM>();

	[DebuggerNonUserCode]
	public static MessageParser<OKMDECNIDNJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyInterTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AGHCPJJAOJM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public OKMDECNIDNJ()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OKMDECNIDNJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public OKMDECNIDNJ Clone()
	{
		return new OKMDECNIDNJ(this);
	}

	[DebuggerNonUserCode]
	public OKMDECNIDNJ(OKMDECNIDNJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(OKMDECNIDNJ FAGMGGJEEDO)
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

	public override RepeatedField<AGHCPJJAOJM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OKMDECNIDNJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
