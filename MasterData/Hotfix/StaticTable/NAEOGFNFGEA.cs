using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NAEOGFNFGEA : global::LINLNMOMNGG<OFKKIJKFKDA>, IMessage<NAEOGFNFGEA>, IMessage, IEquatable<NAEOGFNFGEA>, IDeepCloneable<NAEOGFNFGEA>
{
	private static readonly MessageParser<NAEOGFNFGEA> MMNJJHHIGGP = new MessageParser<NAEOGFNFGEA>(() => new NAEOGFNFGEA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OFKKIJKFKDA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OFKKIJKFKDA.IDHIIDONIOL);

	private readonly RepeatedField<OFKKIJKFKDA> LOMMLHFDEBO = new RepeatedField<OFKKIJKFKDA>();

	[DebuggerNonUserCode]
	public static MessageParser<NAEOGFNFGEA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ItemReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OFKKIJKFKDA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(NAEOGFNFGEA FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as NAEOGFNFGEA);
	}

	[DebuggerNonUserCode]
	public NAEOGFNFGEA()
	{
	}

	[DebuggerNonUserCode]
	public NAEOGFNFGEA Clone()
	{
		return new NAEOGFNFGEA(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NAEOGFNFGEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public NAEOGFNFGEA(NAEOGFNFGEA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<OFKKIJKFKDA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
