using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EBBFECFGPPI : global::LINLNMOMNGG<CDDKPIBKGFJ>, IMessage<EBBFECFGPPI>, IMessage, IEquatable<EBBFECFGPPI>, IDeepCloneable<EBBFECFGPPI>
{
	private static readonly MessageParser<EBBFECFGPPI> MMNJJHHIGGP = new MessageParser<EBBFECFGPPI>(() => new EBBFECFGPPI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CDDKPIBKGFJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CDDKPIBKGFJ.IDHIIDONIOL);

	private readonly RepeatedField<CDDKPIBKGFJ> LOMMLHFDEBO = new RepeatedField<CDDKPIBKGFJ>();

	[DebuggerNonUserCode]
	public static MessageParser<EBBFECFGPPI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BingoAvatarReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CDDKPIBKGFJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EBBFECFGPPI Clone()
	{
		return new EBBFECFGPPI(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EBBFECFGPPI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EBBFECFGPPI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<CDDKPIBKGFJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public EBBFECFGPPI(EBBFECFGPPI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public EBBFECFGPPI()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(EBBFECFGPPI FAGMGGJEEDO)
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
}
