using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OLLIFCKCJGJ : global::LINLNMOMNGG<HAEAMGPOLGF>, IMessage<OLLIFCKCJGJ>, IMessage, IEquatable<OLLIFCKCJGJ>, IDeepCloneable<OLLIFCKCJGJ>
{
	private static readonly MessageParser<OLLIFCKCJGJ> MMNJJHHIGGP = new MessageParser<OLLIFCKCJGJ>(() => new OLLIFCKCJGJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HAEAMGPOLGF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HAEAMGPOLGF.IDHIIDONIOL);

	private readonly RepeatedField<HAEAMGPOLGF> LOMMLHFDEBO = new RepeatedField<HAEAMGPOLGF>();

	[DebuggerNonUserCode]
	public static MessageParser<OLLIFCKCJGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMNgameDoodlejumpBuffReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HAEAMGPOLGF> MDOEPDEILIN => LOMMLHFDEBO;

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
		return Equals(FAGMGGJEEDO as OLLIFCKCJGJ);
	}

	[DebuggerNonUserCode]
	public OLLIFCKCJGJ()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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

	[DebuggerNonUserCode]
	public OLLIFCKCJGJ Clone()
	{
		return new OLLIFCKCJGJ(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(OLLIFCKCJGJ FAGMGGJEEDO)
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

	public override RepeatedField<HAEAMGPOLGF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public OLLIFCKCJGJ(OLLIFCKCJGJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OLLIFCKCJGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
