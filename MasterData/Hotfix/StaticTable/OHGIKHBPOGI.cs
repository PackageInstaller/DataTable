using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OHGIKHBPOGI : global::LINLNMOMNGG<DDOPBDJEJGF>, IMessage<OHGIKHBPOGI>, IMessage, IEquatable<OHGIKHBPOGI>, IDeepCloneable<OHGIKHBPOGI>
{
	private static readonly MessageParser<OHGIKHBPOGI> MMNJJHHIGGP = new MessageParser<OHGIKHBPOGI>(() => new OHGIKHBPOGI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DDOPBDJEJGF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DDOPBDJEJGF.IDHIIDONIOL);

	private readonly RepeatedField<DDOPBDJEJGF> LOMMLHFDEBO = new RepeatedField<DDOPBDJEJGF>();

	[DebuggerNonUserCode]
	public static MessageParser<OHGIKHBPOGI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovCalculateConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DDOPBDJEJGF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OHGIKHBPOGI(OHGIKHBPOGI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHGIKHBPOGI);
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
	public OHGIKHBPOGI Clone()
	{
		return new OHGIKHBPOGI(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(OHGIKHBPOGI FAGMGGJEEDO)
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
	public OHGIKHBPOGI()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OHGIKHBPOGI FAGMGGJEEDO)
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

	public override RepeatedField<DDOPBDJEJGF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
