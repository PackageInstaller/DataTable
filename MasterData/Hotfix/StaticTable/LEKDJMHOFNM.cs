using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LEKDJMHOFNM : global::LINLNMOMNGG<JEGLADMEFDP>, IMessage<LEKDJMHOFNM>, IMessage, IEquatable<LEKDJMHOFNM>, IDeepCloneable<LEKDJMHOFNM>
{
	private static readonly MessageParser<LEKDJMHOFNM> MMNJJHHIGGP = new MessageParser<LEKDJMHOFNM>(() => new LEKDJMHOFNM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JEGLADMEFDP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JEGLADMEFDP.IDHIIDONIOL);

	private readonly RepeatedField<JEGLADMEFDP> LOMMLHFDEBO = new RepeatedField<JEGLADMEFDP>();

	[DebuggerNonUserCode]
	public static MessageParser<LEKDJMHOFNM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportAmmunitionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JEGLADMEFDP> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public LEKDJMHOFNM(LEKDJMHOFNM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LEKDJMHOFNM FAGMGGJEEDO)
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
	public bool Equals(LEKDJMHOFNM FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public LEKDJMHOFNM Clone()
	{
		return new LEKDJMHOFNM(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LEKDJMHOFNM()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LEKDJMHOFNM);
	}

	public override RepeatedField<JEGLADMEFDP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
