using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KCCKCCDNHGH : global::LINLNMOMNGG<GDACGAEBKJM>, IMessage<KCCKCCDNHGH>, IMessage, IEquatable<KCCKCCDNHGH>, IDeepCloneable<KCCKCCDNHGH>
{
	private static readonly MessageParser<KCCKCCDNHGH> MMNJJHHIGGP = new MessageParser<KCCKCCDNHGH>(() => new KCCKCCDNHGH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GDACGAEBKJM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GDACGAEBKJM.IDHIIDONIOL);

	private readonly RepeatedField<GDACGAEBKJM> LOMMLHFDEBO = new RepeatedField<GDACGAEBKJM>();

	[DebuggerNonUserCode]
	public static MessageParser<KCCKCCDNHGH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneUnitCameraReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GDACGAEBKJM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KCCKCCDNHGH(KCCKCCDNHGH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(KCCKCCDNHGH FAGMGGJEEDO)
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
	public KCCKCCDNHGH()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KCCKCCDNHGH FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KCCKCCDNHGH Clone()
	{
		return new KCCKCCDNHGH(this);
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
		return Equals(FAGMGGJEEDO as KCCKCCDNHGH);
	}

	public override RepeatedField<GDACGAEBKJM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
