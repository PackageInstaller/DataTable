using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PMFGFOFDCEA : global::LINLNMOMNGG<AGCFGEGKAGE>, IMessage<PMFGFOFDCEA>, IMessage, IEquatable<PMFGFOFDCEA>, IDeepCloneable<PMFGFOFDCEA>
{
	private static readonly MessageParser<PMFGFOFDCEA> MMNJJHHIGGP = new MessageParser<PMFGFOFDCEA>(() => new PMFGFOFDCEA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AGCFGEGKAGE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AGCFGEGKAGE.IDHIIDONIOL);

	private readonly RepeatedField<AGCFGEGKAGE> LOMMLHFDEBO = new RepeatedField<AGCFGEGKAGE>();

	[DebuggerNonUserCode]
	public static MessageParser<PMFGFOFDCEA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaOptionalReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AGCFGEGKAGE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PMFGFOFDCEA(PMFGFOFDCEA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<AGCFGEGKAGE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PMFGFOFDCEA);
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
	public void MergeFrom(PMFGFOFDCEA FAGMGGJEEDO)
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
	public PMFGFOFDCEA Clone()
	{
		return new PMFGFOFDCEA(this);
	}

	[DebuggerNonUserCode]
	public PMFGFOFDCEA()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(PMFGFOFDCEA FAGMGGJEEDO)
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
}
