using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KAHBPGGDLKJ : global::LINLNMOMNGG<DNKPEHPHNDE>, IMessage<KAHBPGGDLKJ>, IMessage, IEquatable<KAHBPGGDLKJ>, IDeepCloneable<KAHBPGGDLKJ>
{
	private static readonly MessageParser<KAHBPGGDLKJ> MMNJJHHIGGP = new MessageParser<KAHBPGGDLKJ>(() => new KAHBPGGDLKJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DNKPEHPHNDE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DNKPEHPHNDE.IDHIIDONIOL);

	private readonly RepeatedField<DNKPEHPHNDE> LOMMLHFDEBO = new RepeatedField<DNKPEHPHNDE>();

	[DebuggerNonUserCode]
	public static MessageParser<KAHBPGGDLKJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsIobjInteractReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DNKPEHPHNDE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KAHBPGGDLKJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KAHBPGGDLKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public KAHBPGGDLKJ Clone()
	{
		return new KAHBPGGDLKJ(this);
	}

	public override RepeatedField<DNKPEHPHNDE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public KAHBPGGDLKJ()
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
	public KAHBPGGDLKJ(KAHBPGGDLKJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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

	[DebuggerNonUserCode]
	public bool Equals(KAHBPGGDLKJ FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
