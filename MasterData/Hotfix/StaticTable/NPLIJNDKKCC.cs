using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NPLIJNDKKCC : global::LINLNMOMNGG<PBFHMIAFLMF>, IMessage<NPLIJNDKKCC>, IMessage, IEquatable<NPLIJNDKKCC>, IDeepCloneable<NPLIJNDKKCC>
{
	private static readonly MessageParser<NPLIJNDKKCC> MMNJJHHIGGP = new MessageParser<NPLIJNDKKCC>(() => new NPLIJNDKKCC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PBFHMIAFLMF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PBFHMIAFLMF.IDHIIDONIOL);

	private readonly RepeatedField<PBFHMIAFLMF> LOMMLHFDEBO = new RepeatedField<PBFHMIAFLMF>();

	[DebuggerNonUserCode]
	public static MessageParser<NPLIJNDKKCC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AudioReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PBFHMIAFLMF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NPLIJNDKKCC);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NPLIJNDKKCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NPLIJNDKKCC(NPLIJNDKKCC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<PBFHMIAFLMF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public bool Equals(NPLIJNDKKCC FAGMGGJEEDO)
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
	public NPLIJNDKKCC Clone()
	{
		return new NPLIJNDKKCC(this);
	}

	[DebuggerNonUserCode]
	public NPLIJNDKKCC()
	{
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
}
