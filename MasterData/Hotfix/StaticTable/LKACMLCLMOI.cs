using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LKACMLCLMOI : global::LINLNMOMNGG<PEEDABLPDHP>, IMessage<LKACMLCLMOI>, IMessage, IEquatable<LKACMLCLMOI>, IDeepCloneable<LKACMLCLMOI>
{
	private static readonly MessageParser<LKACMLCLMOI> MMNJJHHIGGP = new MessageParser<LKACMLCLMOI>(() => new LKACMLCLMOI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PEEDABLPDHP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PEEDABLPDHP.IDHIIDONIOL);

	private readonly RepeatedField<PEEDABLPDHP> LOMMLHFDEBO = new RepeatedField<PEEDABLPDHP>();

	[DebuggerNonUserCode]
	public static MessageParser<LKACMLCLMOI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsAisysDefenderCommonReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PEEDABLPDHP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LKACMLCLMOI(LKACMLCLMOI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public LKACMLCLMOI Clone()
	{
		return new LKACMLCLMOI(this);
	}

	[DebuggerNonUserCode]
	public LKACMLCLMOI()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LKACMLCLMOI);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LKACMLCLMOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<PEEDABLPDHP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(LKACMLCLMOI FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}
}
