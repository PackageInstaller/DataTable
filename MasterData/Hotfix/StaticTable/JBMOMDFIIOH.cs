using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JBMOMDFIIOH : global::LINLNMOMNGG<MFNFLIEADHP>, IMessage<JBMOMDFIIOH>, IMessage, IEquatable<JBMOMDFIIOH>, IDeepCloneable<JBMOMDFIIOH>
{
	private static readonly MessageParser<JBMOMDFIIOH> MMNJJHHIGGP = new MessageParser<JBMOMDFIIOH>(() => new JBMOMDFIIOH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MFNFLIEADHP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MFNFLIEADHP.IDHIIDONIOL);

	private readonly RepeatedField<MFNFLIEADHP> LOMMLHFDEBO = new RepeatedField<MFNFLIEADHP>();

	[DebuggerNonUserCode]
	public static MessageParser<JBMOMDFIIOH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityModuleReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MFNFLIEADHP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<MFNFLIEADHP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(JBMOMDFIIOH FAGMGGJEEDO)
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
	public JBMOMDFIIOH Clone()
	{
		return new JBMOMDFIIOH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JBMOMDFIIOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JBMOMDFIIOH()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public JBMOMDFIIOH(JBMOMDFIIOH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBMOMDFIIOH);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
