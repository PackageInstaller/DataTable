using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CIHMPOHEPMI : global::LINLNMOMNGG<BIPIHHMNNAA>, IMessage<CIHMPOHEPMI>, IMessage, IEquatable<CIHMPOHEPMI>, IDeepCloneable<CIHMPOHEPMI>
{
	private static readonly MessageParser<CIHMPOHEPMI> MMNJJHHIGGP = new MessageParser<CIHMPOHEPMI>(() => new CIHMPOHEPMI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BIPIHHMNNAA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BIPIHHMNNAA.IDHIIDONIOL);

	private readonly RepeatedField<BIPIHHMNNAA> LOMMLHFDEBO = new RepeatedField<BIPIHHMNNAA>();

	[DebuggerNonUserCode]
	public static MessageParser<CIHMPOHEPMI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MailTempReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BIPIHHMNNAA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CIHMPOHEPMI Clone()
	{
		return new CIHMPOHEPMI(this);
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
	public CIHMPOHEPMI(CIHMPOHEPMI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CIHMPOHEPMI);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CIHMPOHEPMI()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<BIPIHHMNNAA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CIHMPOHEPMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CIHMPOHEPMI FAGMGGJEEDO)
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
}
