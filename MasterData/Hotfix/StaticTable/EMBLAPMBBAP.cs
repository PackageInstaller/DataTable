using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EMBLAPMBBAP : global::LINLNMOMNGG<BBFGIKPHNGL>, IMessage<EMBLAPMBBAP>, IMessage, IEquatable<EMBLAPMBBAP>, IDeepCloneable<EMBLAPMBBAP>
{
	private static readonly MessageParser<EMBLAPMBBAP> MMNJJHHIGGP = new MessageParser<EMBLAPMBBAP>(() => new EMBLAPMBBAP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BBFGIKPHNGL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BBFGIKPHNGL.IDHIIDONIOL);

	private readonly RepeatedField<BBFGIKPHNGL> LOMMLHFDEBO = new RepeatedField<BBFGIKPHNGL>();

	[DebuggerNonUserCode]
	public static MessageParser<EMBLAPMBBAP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonthcardRecommendReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BBFGIKPHNGL> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<BBFGIKPHNGL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public EMBLAPMBBAP()
	{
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
	public void MergeFrom(EMBLAPMBBAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EMBLAPMBBAP);
	}

	[DebuggerNonUserCode]
	public EMBLAPMBBAP Clone()
	{
		return new EMBLAPMBBAP(this);
	}

	[DebuggerNonUserCode]
	public EMBLAPMBBAP(EMBLAPMBBAP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(EMBLAPMBBAP FAGMGGJEEDO)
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
