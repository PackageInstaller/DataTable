using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FAJEIKFGEFJ : global::LINLNMOMNGG<KHODDFICOIP>, IMessage<FAJEIKFGEFJ>, IMessage, IEquatable<FAJEIKFGEFJ>, IDeepCloneable<FAJEIKFGEFJ>
{
	private static readonly MessageParser<FAJEIKFGEFJ> MMNJJHHIGGP = new MessageParser<FAJEIKFGEFJ>(() => new FAJEIKFGEFJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KHODDFICOIP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KHODDFICOIP.IDHIIDONIOL);

	private readonly RepeatedField<KHODDFICOIP> LOMMLHFDEBO = new RepeatedField<KHODDFICOIP>();

	[DebuggerNonUserCode]
	public static MessageParser<FAJEIKFGEFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StorePayReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KHODDFICOIP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FAJEIKFGEFJ(FAJEIKFGEFJ FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<KHODDFICOIP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public FAJEIKFGEFJ Clone()
	{
		return new FAJEIKFGEFJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FAJEIKFGEFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public FAJEIKFGEFJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FAJEIKFGEFJ FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FAJEIKFGEFJ);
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
}
