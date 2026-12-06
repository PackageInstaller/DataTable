using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PMFCAMLDJDE : global::LINLNMOMNGG<OPGKNKPMHPA>, IMessage<PMFCAMLDJDE>, IMessage, IEquatable<PMFCAMLDJDE>, IDeepCloneable<PMFCAMLDJDE>
{
	private static readonly MessageParser<PMFCAMLDJDE> MMNJJHHIGGP = new MessageParser<PMFCAMLDJDE>(() => new PMFCAMLDJDE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OPGKNKPMHPA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OPGKNKPMHPA.IDHIIDONIOL);

	private readonly RepeatedField<OPGKNKPMHPA> LOMMLHFDEBO = new RepeatedField<OPGKNKPMHPA>();

	[DebuggerNonUserCode]
	public static MessageParser<PMFCAMLDJDE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SkillEventConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OPGKNKPMHPA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(PMFCAMLDJDE FAGMGGJEEDO)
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
	public PMFCAMLDJDE()
	{
	}

	[DebuggerNonUserCode]
	public PMFCAMLDJDE Clone()
	{
		return new PMFCAMLDJDE(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<OPGKNKPMHPA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public PMFCAMLDJDE(PMFCAMLDJDE FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PMFCAMLDJDE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PMFCAMLDJDE);
	}
}
