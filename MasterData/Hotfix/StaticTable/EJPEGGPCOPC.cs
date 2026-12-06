using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EJPEGGPCOPC : global::LINLNMOMNGG<AFCKECHJEKA>, IMessage<EJPEGGPCOPC>, IMessage, IEquatable<EJPEGGPCOPC>, IDeepCloneable<EJPEGGPCOPC>
{
	private static readonly MessageParser<EJPEGGPCOPC> MMNJJHHIGGP = new MessageParser<EJPEGGPCOPC>(() => new EJPEGGPCOPC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AFCKECHJEKA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AFCKECHJEKA.IDHIIDONIOL);

	private readonly RepeatedField<AFCKECHJEKA> LOMMLHFDEBO = new RepeatedField<AFCKECHJEKA>();

	[DebuggerNonUserCode]
	public static MessageParser<EJPEGGPCOPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DifficultyStoryReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AFCKECHJEKA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EJPEGGPCOPC(EJPEGGPCOPC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<AFCKECHJEKA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EJPEGGPCOPC FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EJPEGGPCOPC);
	}

	[DebuggerNonUserCode]
	public EJPEGGPCOPC()
	{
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
	public EJPEGGPCOPC Clone()
	{
		return new EJPEGGPCOPC(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(EJPEGGPCOPC FAGMGGJEEDO)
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
}
