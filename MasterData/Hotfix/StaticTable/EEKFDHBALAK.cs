using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EEKFDHBALAK : global::LINLNMOMNGG<GIJNDGOJOBF>, IMessage<EEKFDHBALAK>, IMessage, IEquatable<EEKFDHBALAK>, IDeepCloneable<EEKFDHBALAK>
{
	private static readonly MessageParser<EEKFDHBALAK> MMNJJHHIGGP = new MessageParser<EEKFDHBALAK>(() => new EEKFDHBALAK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GIJNDGOJOBF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GIJNDGOJOBF.IDHIIDONIOL);

	private readonly RepeatedField<GIJNDGOJOBF> LOMMLHFDEBO = new RepeatedField<GIJNDGOJOBF>();

	[DebuggerNonUserCode]
	public static MessageParser<EEKFDHBALAK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaClothesExchangeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GIJNDGOJOBF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EEKFDHBALAK()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(EEKFDHBALAK FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EEKFDHBALAK);
	}

	public override RepeatedField<GIJNDGOJOBF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public EEKFDHBALAK Clone()
	{
		return new EEKFDHBALAK(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EEKFDHBALAK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public EEKFDHBALAK(EEKFDHBALAK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
