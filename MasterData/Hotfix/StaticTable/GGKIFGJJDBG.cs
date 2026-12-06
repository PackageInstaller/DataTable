using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GGKIFGJJDBG : global::LINLNMOMNGG<JEIKLAEFOEM>, IMessage<GGKIFGJJDBG>, IMessage, IEquatable<GGKIFGJJDBG>, IDeepCloneable<GGKIFGJJDBG>
{
	private static readonly MessageParser<GGKIFGJJDBG> MMNJJHHIGGP = new MessageParser<GGKIFGJJDBG>(() => new GGKIFGJJDBG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JEIKLAEFOEM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JEIKLAEFOEM.IDHIIDONIOL);

	private readonly RepeatedField<JEIKLAEFOEM> LOMMLHFDEBO = new RepeatedField<JEIKLAEFOEM>();

	[DebuggerNonUserCode]
	public static MessageParser<GGKIFGJJDBG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanEventLandReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JEIKLAEFOEM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GGKIFGJJDBG()
	{
	}

	[DebuggerNonUserCode]
	public GGKIFGJJDBG(GGKIFGJJDBG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGKIFGJJDBG);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GGKIFGJJDBG FAGMGGJEEDO)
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
	public bool Equals(GGKIFGJJDBG FAGMGGJEEDO)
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
	public GGKIFGJJDBG Clone()
	{
		return new GGKIFGJJDBG(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<JEIKLAEFOEM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
