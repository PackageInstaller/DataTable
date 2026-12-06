using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MJKCNKHLFMD : global::LINLNMOMNGG<MCKFAPHHOMD>, IMessage<MJKCNKHLFMD>, IMessage, IEquatable<MJKCNKHLFMD>, IDeepCloneable<MJKCNKHLFMD>
{
	private static readonly MessageParser<MJKCNKHLFMD> MMNJJHHIGGP = new MessageParser<MJKCNKHLFMD>(() => new MJKCNKHLFMD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MCKFAPHHOMD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MCKFAPHHOMD.IDHIIDONIOL);

	private readonly RepeatedField<MCKFAPHHOMD> LOMMLHFDEBO = new RepeatedField<MCKFAPHHOMD>();

	[DebuggerNonUserCode]
	public static MessageParser<MJKCNKHLFMD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PartsEffectReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MCKFAPHHOMD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MJKCNKHLFMD(MJKCNKHLFMD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public MJKCNKHLFMD Clone()
	{
		return new MJKCNKHLFMD(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MJKCNKHLFMD FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<MCKFAPHHOMD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MJKCNKHLFMD);
	}

	[DebuggerNonUserCode]
	public MJKCNKHLFMD()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MJKCNKHLFMD FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
