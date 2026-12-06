using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JFJIBLEJDMM : global::LINLNMOMNGG<NHFNGHNLPHJ>, IMessage<JFJIBLEJDMM>, IMessage, IEquatable<JFJIBLEJDMM>, IDeepCloneable<JFJIBLEJDMM>
{
	private static readonly MessageParser<JFJIBLEJDMM> MMNJJHHIGGP = new MessageParser<JFJIBLEJDMM>(() => new JFJIBLEJDMM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NHFNGHNLPHJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NHFNGHNLPHJ.IDHIIDONIOL);

	private readonly RepeatedField<NHFNGHNLPHJ> LOMMLHFDEBO = new RepeatedField<NHFNGHNLPHJ>();

	[DebuggerNonUserCode]
	public static MessageParser<JFJIBLEJDMM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSeasonMothlyscoreReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NHFNGHNLPHJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(JFJIBLEJDMM FAGMGGJEEDO)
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
	public JFJIBLEJDMM(JFJIBLEJDMM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public JFJIBLEJDMM()
	{
	}

	[DebuggerNonUserCode]
	public JFJIBLEJDMM Clone()
	{
		return new JFJIBLEJDMM(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JFJIBLEJDMM);
	}

	public override RepeatedField<NHFNGHNLPHJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JFJIBLEJDMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
