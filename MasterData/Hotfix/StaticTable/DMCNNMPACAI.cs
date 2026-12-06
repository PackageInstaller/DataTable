using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DMCNNMPACAI : global::LINLNMOMNGG<EIDHMKADBMG>, IMessage<DMCNNMPACAI>, IMessage, IEquatable<DMCNNMPACAI>, IDeepCloneable<DMCNNMPACAI>
{
	private static readonly MessageParser<DMCNNMPACAI> MMNJJHHIGGP = new MessageParser<DMCNNMPACAI>(() => new DMCNNMPACAI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EIDHMKADBMG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EIDHMKADBMG.IDHIIDONIOL);

	private readonly RepeatedField<EIDHMKADBMG> LOMMLHFDEBO = new RepeatedField<EIDHMKADBMG>();

	[DebuggerNonUserCode]
	public static MessageParser<DMCNNMPACAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimRecipeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EIDHMKADBMG> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DMCNNMPACAI(DMCNNMPACAI FAGMGGJEEDO)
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
	public DMCNNMPACAI()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(DMCNNMPACAI FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DMCNNMPACAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public DMCNNMPACAI Clone()
	{
		return new DMCNNMPACAI(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DMCNNMPACAI);
	}

	public override RepeatedField<EIDHMKADBMG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
