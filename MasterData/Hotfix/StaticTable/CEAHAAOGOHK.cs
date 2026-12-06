using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CEAHAAOGOHK : global::LINLNMOMNGG<JEMBNDDLNME>, IMessage<CEAHAAOGOHK>, IMessage, IEquatable<CEAHAAOGOHK>, IDeepCloneable<CEAHAAOGOHK>
{
	private static readonly MessageParser<CEAHAAOGOHK> MMNJJHHIGGP = new MessageParser<CEAHAAOGOHK>(() => new CEAHAAOGOHK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JEMBNDDLNME> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JEMBNDDLNME.IDHIIDONIOL);

	private readonly RepeatedField<JEMBNDDLNME> LOMMLHFDEBO = new RepeatedField<JEMBNDDLNME>();

	[DebuggerNonUserCode]
	public static MessageParser<CEAHAAOGOHK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleTaskReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JEMBNDDLNME> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CEAHAAOGOHK);
	}

	public override RepeatedField<JEMBNDDLNME> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public CEAHAAOGOHK Clone()
	{
		return new CEAHAAOGOHK(this);
	}

	[DebuggerNonUserCode]
	public CEAHAAOGOHK(CEAHAAOGOHK FAGMGGJEEDO)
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
	public void MergeFrom(CEAHAAOGOHK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public CEAHAAOGOHK()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(CEAHAAOGOHK FAGMGGJEEDO)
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
