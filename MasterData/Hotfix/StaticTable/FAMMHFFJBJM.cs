using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FAMMHFFJBJM : global::LINLNMOMNGG<HMMNICKNJON>, IMessage<FAMMHFFJBJM>, IMessage, IEquatable<FAMMHFFJBJM>, IDeepCloneable<FAMMHFFJBJM>
{
	private static readonly MessageParser<FAMMHFFJBJM> MMNJJHHIGGP = new MessageParser<FAMMHFFJBJM>(() => new FAMMHFFJBJM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HMMNICKNJON> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HMMNICKNJON.IDHIIDONIOL);

	private readonly RepeatedField<HMMNICKNJON> LOMMLHFDEBO = new RepeatedField<HMMNICKNJON>();

	[DebuggerNonUserCode]
	public static MessageParser<FAMMHFFJBJM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspSkillTReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HMMNICKNJON> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FAMMHFFJBJM Clone()
	{
		return new FAMMHFFJBJM(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(FAMMHFFJBJM FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as FAMMHFFJBJM);
	}

	[DebuggerNonUserCode]
	public FAMMHFFJBJM(FAMMHFFJBJM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FAMMHFFJBJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<HMMNICKNJON> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public FAMMHFFJBJM()
	{
	}
}
