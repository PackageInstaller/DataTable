using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NHHLPJBBOAP : global::LINLNMOMNGG<LANLKNFDMKP>, IMessage<NHHLPJBBOAP>, IMessage, IEquatable<NHHLPJBBOAP>, IDeepCloneable<NHHLPJBBOAP>
{
	private static readonly MessageParser<NHHLPJBBOAP> MMNJJHHIGGP = new MessageParser<NHHLPJBBOAP>(() => new NHHLPJBBOAP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LANLKNFDMKP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LANLKNFDMKP.IDHIIDONIOL);

	private readonly RepeatedField<LANLKNFDMKP> LOMMLHFDEBO = new RepeatedField<LANLKNFDMKP>();

	[DebuggerNonUserCode]
	public static MessageParser<NHHLPJBBOAP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivitySpecialHintReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LANLKNFDMKP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NHHLPJBBOAP(NHHLPJBBOAP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public NHHLPJBBOAP Clone()
	{
		return new NHHLPJBBOAP(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NHHLPJBBOAP()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NHHLPJBBOAP FAGMGGJEEDO)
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

	public override RepeatedField<LANLKNFDMKP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NHHLPJBBOAP);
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
	public void MergeFrom(NHHLPJBBOAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
