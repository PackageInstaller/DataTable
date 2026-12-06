using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OHFCMDNCJEG : global::LINLNMOMNGG<IJKBDEFCBOC>, IMessage<OHFCMDNCJEG>, IMessage, IEquatable<OHFCMDNCJEG>, IDeepCloneable<OHFCMDNCJEG>
{
	private static readonly MessageParser<OHFCMDNCJEG> MMNJJHHIGGP = new MessageParser<OHFCMDNCJEG>(() => new OHFCMDNCJEG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IJKBDEFCBOC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IJKBDEFCBOC.IDHIIDONIOL);

	private readonly RepeatedField<IJKBDEFCBOC> LOMMLHFDEBO = new RepeatedField<IJKBDEFCBOC>();

	[DebuggerNonUserCode]
	public static MessageParser<OHFCMDNCJEG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreCashSingleactReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IJKBDEFCBOC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(OHFCMDNCJEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
		return Equals(FAGMGGJEEDO as OHFCMDNCJEG);
	}

	public override RepeatedField<IJKBDEFCBOC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public OHFCMDNCJEG Clone()
	{
		return new OHFCMDNCJEG(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(OHFCMDNCJEG FAGMGGJEEDO)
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
	public OHFCMDNCJEG()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public OHFCMDNCJEG(OHFCMDNCJEG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
