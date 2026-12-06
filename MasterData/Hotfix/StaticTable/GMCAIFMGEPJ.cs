using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GMCAIFMGEPJ : global::LINLNMOMNGG<HMEFMPFPGKC>, IMessage<GMCAIFMGEPJ>, IMessage, IEquatable<GMCAIFMGEPJ>, IDeepCloneable<GMCAIFMGEPJ>
{
	private static readonly MessageParser<GMCAIFMGEPJ> MMNJJHHIGGP = new MessageParser<GMCAIFMGEPJ>(() => new GMCAIFMGEPJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HMEFMPFPGKC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HMEFMPFPGKC.IDHIIDONIOL);

	private readonly RepeatedField<HMEFMPFPGKC> LOMMLHFDEBO = new RepeatedField<HMEFMPFPGKC>();

	[DebuggerNonUserCode]
	public static MessageParser<GMCAIFMGEPJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CampFileReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HMEFMPFPGKC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GMCAIFMGEPJ(GMCAIFMGEPJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public GMCAIFMGEPJ()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GMCAIFMGEPJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<HMEFMPFPGKC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GMCAIFMGEPJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GMCAIFMGEPJ Clone()
	{
		return new GMCAIFMGEPJ(this);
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
	public bool Equals(GMCAIFMGEPJ FAGMGGJEEDO)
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
