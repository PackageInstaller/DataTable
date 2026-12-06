using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NLEODBMMGBO : global::LINLNMOMNGG<PHGOLGFEFCH>, IMessage<NLEODBMMGBO>, IMessage, IEquatable<NLEODBMMGBO>, IDeepCloneable<NLEODBMMGBO>
{
	private static readonly MessageParser<NLEODBMMGBO> MMNJJHHIGGP = new MessageParser<NLEODBMMGBO>(() => new NLEODBMMGBO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PHGOLGFEFCH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PHGOLGFEFCH.IDHIIDONIOL);

	private readonly RepeatedField<PHGOLGFEFCH> LOMMLHFDEBO = new RepeatedField<PHGOLGFEFCH>();

	[DebuggerNonUserCode]
	public static MessageParser<NLEODBMMGBO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2MainReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PHGOLGFEFCH> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<PHGOLGFEFCH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLEODBMMGBO);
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
	public NLEODBMMGBO Clone()
	{
		return new NLEODBMMGBO(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NLEODBMMGBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NLEODBMMGBO()
	{
	}

	[DebuggerNonUserCode]
	public NLEODBMMGBO(NLEODBMMGBO FAGMGGJEEDO)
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
	public bool Equals(NLEODBMMGBO FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
