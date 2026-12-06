using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MIICHLJMJDM : global::LINLNMOMNGG<BNIKMFGACHL>, IMessage<MIICHLJMJDM>, IMessage, IEquatable<MIICHLJMJDM>, IDeepCloneable<MIICHLJMJDM>
{
	private static readonly MessageParser<MIICHLJMJDM> MMNJJHHIGGP = new MessageParser<MIICHLJMJDM>(() => new MIICHLJMJDM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BNIKMFGACHL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BNIKMFGACHL.IDHIIDONIOL);

	private readonly RepeatedField<BNIKMFGACHL> LOMMLHFDEBO = new RepeatedField<BNIKMFGACHL>();

	[DebuggerNonUserCode]
	public static MessageParser<MIICHLJMJDM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsSeasonTaskReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BNIKMFGACHL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MIICHLJMJDM);
	}

	[DebuggerNonUserCode]
	public MIICHLJMJDM Clone()
	{
		return new MIICHLJMJDM(this);
	}

	[DebuggerNonUserCode]
	public MIICHLJMJDM(MIICHLJMJDM FAGMGGJEEDO)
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

	public override RepeatedField<BNIKMFGACHL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MIICHLJMJDM FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MIICHLJMJDM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MIICHLJMJDM FAGMGGJEEDO)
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
