using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GHJEOABBPCK : global::LINLNMOMNGG<PDBIGJABHBL>, IMessage<GHJEOABBPCK>, IMessage, IEquatable<GHJEOABBPCK>, IDeepCloneable<GHJEOABBPCK>
{
	private static readonly MessageParser<GHJEOABBPCK> MMNJJHHIGGP = new MessageParser<GHJEOABBPCK>(() => new GHJEOABBPCK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PDBIGJABHBL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PDBIGJABHBL.IDHIIDONIOL);

	private readonly RepeatedField<PDBIGJABHBL> LOMMLHFDEBO = new RepeatedField<PDBIGJABHBL>();

	[DebuggerNonUserCode]
	public static MessageParser<GHJEOABBPCK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2PreciousSkillReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PDBIGJABHBL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(GHJEOABBPCK FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHJEOABBPCK);
	}

	[DebuggerNonUserCode]
	public GHJEOABBPCK()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GHJEOABBPCK FAGMGGJEEDO)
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

	public override RepeatedField<PDBIGJABHBL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public GHJEOABBPCK Clone()
	{
		return new GHJEOABBPCK(this);
	}

	[DebuggerNonUserCode]
	public GHJEOABBPCK(GHJEOABBPCK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
