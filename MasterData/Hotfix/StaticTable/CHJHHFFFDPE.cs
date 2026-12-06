using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CHJHHFFFDPE : global::LINLNMOMNGG<BKPINDMPNFA>, IMessage<CHJHHFFFDPE>, IMessage, IEquatable<CHJHHFFFDPE>, IDeepCloneable<CHJHHFFFDPE>
{
	private static readonly MessageParser<CHJHHFFFDPE> MMNJJHHIGGP = new MessageParser<CHJHHFFFDPE>(() => new CHJHHFFFDPE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BKPINDMPNFA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BKPINDMPNFA.IDHIIDONIOL);

	private readonly RepeatedField<BKPINDMPNFA> LOMMLHFDEBO = new RepeatedField<BKPINDMPNFA>();

	[DebuggerNonUserCode]
	public static MessageParser<CHJHHFFFDPE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GoodsRecommendReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BKPINDMPNFA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CHJHHFFFDPE()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CHJHHFFFDPE);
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
	public CHJHHFFFDPE(CHJHHFFFDPE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public CHJHHFFFDPE Clone()
	{
		return new CHJHHFFFDPE(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CHJHHFFFDPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<BKPINDMPNFA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(CHJHHFFFDPE FAGMGGJEEDO)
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
