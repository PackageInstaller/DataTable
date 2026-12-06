using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MNJNFPFBKFO : global::LINLNMOMNGG<MFNCLMHDINI>, IMessage<MNJNFPFBKFO>, IMessage, IEquatable<MNJNFPFBKFO>, IDeepCloneable<MNJNFPFBKFO>
{
	private static readonly MessageParser<MNJNFPFBKFO> MMNJJHHIGGP = new MessageParser<MNJNFPFBKFO>(() => new MNJNFPFBKFO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MFNCLMHDINI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MFNCLMHDINI.IDHIIDONIOL);

	private readonly RepeatedField<MFNCLMHDINI> LOMMLHFDEBO = new RepeatedField<MFNCLMHDINI>();

	[DebuggerNonUserCode]
	public static MessageParser<MNJNFPFBKFO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneModeScheduleReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MFNCLMHDINI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(MNJNFPFBKFO FAGMGGJEEDO)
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
	public MNJNFPFBKFO Clone()
	{
		return new MNJNFPFBKFO(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MNJNFPFBKFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public MNJNFPFBKFO(MNJNFPFBKFO FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as MNJNFPFBKFO);
	}

	public override RepeatedField<MFNCLMHDINI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public MNJNFPFBKFO()
	{
	}
}
