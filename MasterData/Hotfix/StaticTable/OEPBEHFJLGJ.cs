using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OEPBEHFJLGJ : global::LINLNMOMNGG<ILEOMOLBNLL>, IMessage<OEPBEHFJLGJ>, IMessage, IEquatable<OEPBEHFJLGJ>, IDeepCloneable<OEPBEHFJLGJ>
{
	private static readonly MessageParser<OEPBEHFJLGJ> MMNJJHHIGGP = new MessageParser<OEPBEHFJLGJ>(() => new OEPBEHFJLGJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ILEOMOLBNLL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ILEOMOLBNLL.IDHIIDONIOL);

	private readonly RepeatedField<ILEOMOLBNLL> LOMMLHFDEBO = new RepeatedField<ILEOMOLBNLL>();

	[DebuggerNonUserCode]
	public static MessageParser<OEPBEHFJLGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HeadFrameReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ILEOMOLBNLL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(OEPBEHFJLGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OEPBEHFJLGJ FAGMGGJEEDO)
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
	public OEPBEHFJLGJ(OEPBEHFJLGJ FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OEPBEHFJLGJ);
	}

	public override RepeatedField<ILEOMOLBNLL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public OEPBEHFJLGJ Clone()
	{
		return new OEPBEHFJLGJ(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public OEPBEHFJLGJ()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
