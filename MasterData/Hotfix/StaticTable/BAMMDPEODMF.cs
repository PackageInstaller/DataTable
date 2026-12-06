using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BAMMDPEODMF : global::LINLNMOMNGG<OOMDKHJHFEP>, IMessage<BAMMDPEODMF>, IMessage, IEquatable<BAMMDPEODMF>, IDeepCloneable<BAMMDPEODMF>
{
	private static readonly MessageParser<BAMMDPEODMF> MMNJJHHIGGP = new MessageParser<BAMMDPEODMF>(() => new BAMMDPEODMF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OOMDKHJHFEP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OOMDKHJHFEP.IDHIIDONIOL);

	private readonly RepeatedField<OOMDKHJHFEP> LOMMLHFDEBO = new RepeatedField<OOMDKHJHFEP>();

	[DebuggerNonUserCode]
	public static MessageParser<BAMMDPEODMF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsStageLoadingReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OOMDKHJHFEP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BAMMDPEODMF(BAMMDPEODMF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<OOMDKHJHFEP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BAMMDPEODMF);
	}

	[DebuggerNonUserCode]
	public bool Equals(BAMMDPEODMF FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public BAMMDPEODMF Clone()
	{
		return new BAMMDPEODMF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BAMMDPEODMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public BAMMDPEODMF()
	{
	}
}
