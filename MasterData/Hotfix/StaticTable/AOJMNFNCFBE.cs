using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AOJMNFNCFBE : global::LINLNMOMNGG<DFCCBHAKAFM>, IMessage<AOJMNFNCFBE>, IMessage, IEquatable<AOJMNFNCFBE>, IDeepCloneable<AOJMNFNCFBE>
{
	private static readonly MessageParser<AOJMNFNCFBE> MMNJJHHIGGP = new MessageParser<AOJMNFNCFBE>(() => new AOJMNFNCFBE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DFCCBHAKAFM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DFCCBHAKAFM.IDHIIDONIOL);

	private readonly RepeatedField<DFCCBHAKAFM> LOMMLHFDEBO = new RepeatedField<DFCCBHAKAFM>();

	[DebuggerNonUserCode]
	public static MessageParser<AOJMNFNCFBE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PowerSkillReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DFCCBHAKAFM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public AOJMNFNCFBE(AOJMNFNCFBE FAGMGGJEEDO)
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
	public void MergeFrom(AOJMNFNCFBE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AOJMNFNCFBE);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(AOJMNFNCFBE FAGMGGJEEDO)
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

	public override RepeatedField<DFCCBHAKAFM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public AOJMNFNCFBE()
	{
	}

	[DebuggerNonUserCode]
	public AOJMNFNCFBE Clone()
	{
		return new AOJMNFNCFBE(this);
	}
}
