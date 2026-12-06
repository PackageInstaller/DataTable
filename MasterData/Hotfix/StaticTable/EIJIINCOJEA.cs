using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EIJIINCOJEA : global::LINLNMOMNGG<FHHHDLBEJLB>, IMessage<EIJIINCOJEA>, IMessage, IEquatable<EIJIINCOJEA>, IDeepCloneable<EIJIINCOJEA>
{
	private static readonly MessageParser<EIJIINCOJEA> MMNJJHHIGGP = new MessageParser<EIJIINCOJEA>(() => new EIJIINCOJEA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FHHHDLBEJLB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FHHHDLBEJLB.IDHIIDONIOL);

	private readonly RepeatedField<FHHHDLBEJLB> LOMMLHFDEBO = new RepeatedField<FHHHDLBEJLB>();

	[DebuggerNonUserCode]
	public static MessageParser<EIJIINCOJEA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneEnemyRandomReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FHHHDLBEJLB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EIJIINCOJEA(EIJIINCOJEA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public EIJIINCOJEA Clone()
	{
		return new EIJIINCOJEA(this);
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
	public EIJIINCOJEA()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(EIJIINCOJEA FAGMGGJEEDO)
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

	public override RepeatedField<FHHHDLBEJLB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EIJIINCOJEA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EIJIINCOJEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
