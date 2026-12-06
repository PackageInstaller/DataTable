using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JIKOMHLMHGL : global::LINLNMOMNGG<PNAAEOKDMGL>, IMessage<JIKOMHLMHGL>, IMessage, IEquatable<JIKOMHLMHGL>, IDeepCloneable<JIKOMHLMHGL>
{
	private static readonly MessageParser<JIKOMHLMHGL> MMNJJHHIGGP = new MessageParser<JIKOMHLMHGL>(() => new JIKOMHLMHGL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PNAAEOKDMGL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PNAAEOKDMGL.IDHIIDONIOL);

	private readonly RepeatedField<PNAAEOKDMGL> LOMMLHFDEBO = new RepeatedField<PNAAEOKDMGL>();

	[DebuggerNonUserCode]
	public static MessageParser<JIKOMHLMHGL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTaskListReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PNAAEOKDMGL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JIKOMHLMHGL(JIKOMHLMHGL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public JIKOMHLMHGL()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIKOMHLMHGL);
	}

	[DebuggerNonUserCode]
	public JIKOMHLMHGL Clone()
	{
		return new JIKOMHLMHGL(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JIKOMHLMHGL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JIKOMHLMHGL FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<PNAAEOKDMGL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
}
