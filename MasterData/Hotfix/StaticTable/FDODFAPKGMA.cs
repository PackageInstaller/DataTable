using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FDODFAPKGMA : global::LINLNMOMNGG<MGPNMCHGHNF>, IMessage<FDODFAPKGMA>, IMessage, IEquatable<FDODFAPKGMA>, IDeepCloneable<FDODFAPKGMA>
{
	private static readonly MessageParser<FDODFAPKGMA> MMNJJHHIGGP = new MessageParser<FDODFAPKGMA>(() => new FDODFAPKGMA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MGPNMCHGHNF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MGPNMCHGHNF.IDHIIDONIOL);

	private readonly RepeatedField<MGPNMCHGHNF> LOMMLHFDEBO = new RepeatedField<MGPNMCHGHNF>();

	[DebuggerNonUserCode]
	public static MessageParser<FDODFAPKGMA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsMapTargetTraceReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MGPNMCHGHNF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FDODFAPKGMA()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FDODFAPKGMA FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as FDODFAPKGMA);
	}

	[DebuggerNonUserCode]
	public FDODFAPKGMA(FDODFAPKGMA FAGMGGJEEDO)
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
	public FDODFAPKGMA Clone()
	{
		return new FDODFAPKGMA(this);
	}

	public override RepeatedField<MGPNMCHGHNF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FDODFAPKGMA FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
