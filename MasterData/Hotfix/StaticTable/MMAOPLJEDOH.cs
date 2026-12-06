using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MMAOPLJEDOH : global::LINLNMOMNGG<FOPAPPOIDCO>, IMessage<MMAOPLJEDOH>, IMessage, IEquatable<MMAOPLJEDOH>, IDeepCloneable<MMAOPLJEDOH>
{
	private static readonly MessageParser<MMAOPLJEDOH> MMNJJHHIGGP = new MessageParser<MMAOPLJEDOH>(() => new MMAOPLJEDOH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FOPAPPOIDCO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FOPAPPOIDCO.IDHIIDONIOL);

	private readonly RepeatedField<FOPAPPOIDCO> LOMMLHFDEBO = new RepeatedField<FOPAPPOIDCO>();

	[DebuggerNonUserCode]
	public static MessageParser<MMAOPLJEDOH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneBaseReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FOPAPPOIDCO> MDOEPDEILIN => LOMMLHFDEBO;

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
	public bool Equals(MMAOPLJEDOH FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<FOPAPPOIDCO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public MMAOPLJEDOH(MMAOPLJEDOH FAGMGGJEEDO)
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
	public MMAOPLJEDOH()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MMAOPLJEDOH);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MMAOPLJEDOH FAGMGGJEEDO)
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
	public MMAOPLJEDOH Clone()
	{
		return new MMAOPLJEDOH(this);
	}
}
