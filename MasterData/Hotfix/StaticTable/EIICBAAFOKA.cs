using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EIICBAAFOKA : global::LINLNMOMNGG<OBJMHCODOMD>, IMessage<EIICBAAFOKA>, IMessage, IEquatable<EIICBAAFOKA>, IDeepCloneable<EIICBAAFOKA>
{
	private static readonly MessageParser<EIICBAAFOKA> MMNJJHHIGGP = new MessageParser<EIICBAAFOKA>(() => new EIICBAAFOKA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OBJMHCODOMD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OBJMHCODOMD.IDHIIDONIOL);

	private readonly RepeatedField<OBJMHCODOMD> LOMMLHFDEBO = new RepeatedField<OBJMHCODOMD>();

	[DebuggerNonUserCode]
	public static MessageParser<EIICBAAFOKA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzMonsterDepotReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OBJMHCODOMD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EIICBAAFOKA Clone()
	{
		return new EIICBAAFOKA(this);
	}

	[DebuggerNonUserCode]
	public EIICBAAFOKA()
	{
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
	public bool Equals(EIICBAAFOKA FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EIICBAAFOKA FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EIICBAAFOKA);
	}

	public override RepeatedField<OBJMHCODOMD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public EIICBAAFOKA(EIICBAAFOKA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
