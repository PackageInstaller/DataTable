using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HDDADAHLMGL : global::LINLNMOMNGG<DCBFDFCJPGM>, IMessage<HDDADAHLMGL>, IMessage, IEquatable<HDDADAHLMGL>, IDeepCloneable<HDDADAHLMGL>
{
	private static readonly MessageParser<HDDADAHLMGL> MMNJJHHIGGP = new MessageParser<HDDADAHLMGL>(() => new HDDADAHLMGL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DCBFDFCJPGM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DCBFDFCJPGM.IDHIIDONIOL);

	private readonly RepeatedField<DCBFDFCJPGM> LOMMLHFDEBO = new RepeatedField<DCBFDFCJPGM>();

	[DebuggerNonUserCode]
	public static MessageParser<HDDADAHLMGL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormDecorationReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DCBFDFCJPGM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HDDADAHLMGL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(HDDADAHLMGL FAGMGGJEEDO)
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
	public HDDADAHLMGL Clone()
	{
		return new HDDADAHLMGL(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HDDADAHLMGL FAGMGGJEEDO)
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
	public HDDADAHLMGL(HDDADAHLMGL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HDDADAHLMGL);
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<DCBFDFCJPGM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
