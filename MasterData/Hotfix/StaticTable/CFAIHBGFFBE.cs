using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CFAIHBGFFBE : global::LINLNMOMNGG<AFPAFNDDPKD>, IMessage<CFAIHBGFFBE>, IMessage, IEquatable<CFAIHBGFFBE>, IDeepCloneable<CFAIHBGFFBE>
{
	private static readonly MessageParser<CFAIHBGFFBE> MMNJJHHIGGP = new MessageParser<CFAIHBGFFBE>(() => new CFAIHBGFFBE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AFPAFNDDPKD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AFPAFNDDPKD.IDHIIDONIOL);

	private readonly RepeatedField<AFPAFNDDPKD> LOMMLHFDEBO = new RepeatedField<AFPAFNDDPKD>();

	[DebuggerNonUserCode]
	public static MessageParser<CFAIHBGFFBE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsCatalogueMainReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AFPAFNDDPKD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CFAIHBGFFBE()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<AFPAFNDDPKD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public bool Equals(CFAIHBGFFBE FAGMGGJEEDO)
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
	public void MergeFrom(CFAIHBGFFBE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public CFAIHBGFFBE(CFAIHBGFFBE FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CFAIHBGFFBE);
	}

	[DebuggerNonUserCode]
	public CFAIHBGFFBE Clone()
	{
		return new CFAIHBGFFBE(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
