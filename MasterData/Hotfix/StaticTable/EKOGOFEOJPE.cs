using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EKOGOFEOJPE : global::LINLNMOMNGG<KBNGIGGAEGA>, IMessage<EKOGOFEOJPE>, IMessage, IEquatable<EKOGOFEOJPE>, IDeepCloneable<EKOGOFEOJPE>
{
	private static readonly MessageParser<EKOGOFEOJPE> MMNJJHHIGGP = new MessageParser<EKOGOFEOJPE>(() => new EKOGOFEOJPE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KBNGIGGAEGA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KBNGIGGAEGA.IDHIIDONIOL);

	private readonly RepeatedField<KBNGIGGAEGA> LOMMLHFDEBO = new RepeatedField<KBNGIGGAEGA>();

	[DebuggerNonUserCode]
	public static MessageParser<EKOGOFEOJPE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityMainTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KBNGIGGAEGA> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<KBNGIGGAEGA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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

	[DebuggerNonUserCode]
	public void MergeFrom(EKOGOFEOJPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public EKOGOFEOJPE(EKOGOFEOJPE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public EKOGOFEOJPE Clone()
	{
		return new EKOGOFEOJPE(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(EKOGOFEOJPE FAGMGGJEEDO)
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
	public EKOGOFEOJPE()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKOGOFEOJPE);
	}
}
