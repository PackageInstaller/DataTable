using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MMMGJEAGEDA : global::LINLNMOMNGG<EJAJCLDJOFH>, IMessage<MMMGJEAGEDA>, IMessage, IEquatable<MMMGJEAGEDA>, IDeepCloneable<MMMGJEAGEDA>
{
	private static readonly MessageParser<MMMGJEAGEDA> MMNJJHHIGGP = new MessageParser<MMMGJEAGEDA>(() => new MMMGJEAGEDA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EJAJCLDJOFH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EJAJCLDJOFH.IDHIIDONIOL);

	private readonly RepeatedField<EJAJCLDJOFH> LOMMLHFDEBO = new RepeatedField<EJAJCLDJOFH>();

	[DebuggerNonUserCode]
	public static MessageParser<MMMGJEAGEDA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventFreeSkinTasklistReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EJAJCLDJOFH> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<EJAJCLDJOFH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public MMMGJEAGEDA(MMMGJEAGEDA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MMMGJEAGEDA);
	}

	[DebuggerNonUserCode]
	public bool Equals(MMMGJEAGEDA FAGMGGJEEDO)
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
	public MMMGJEAGEDA()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MMMGJEAGEDA FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MMMGJEAGEDA Clone()
	{
		return new MMMGJEAGEDA(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
