using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LHDMLJGDDAC : global::LINLNMOMNGG<PANJFFLBDGH>, IMessage<LHDMLJGDDAC>, IMessage, IEquatable<LHDMLJGDDAC>, IDeepCloneable<LHDMLJGDDAC>
{
	private static readonly MessageParser<LHDMLJGDDAC> MMNJJHHIGGP = new MessageParser<LHDMLJGDDAC>(() => new LHDMLJGDDAC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PANJFFLBDGH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PANJFFLBDGH.IDHIIDONIOL);

	private readonly RepeatedField<PANJFFLBDGH> LOMMLHFDEBO = new RepeatedField<PANJFFLBDGH>();

	[DebuggerNonUserCode]
	public static MessageParser<LHDMLJGDDAC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyFestivalReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PANJFFLBDGH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public LHDMLJGDDAC(LHDMLJGDDAC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	[DebuggerNonUserCode]
	public LHDMLJGDDAC()
	{
	}

	public override RepeatedField<PANJFFLBDGH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LHDMLJGDDAC);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(LHDMLJGDDAC FAGMGGJEEDO)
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
	public LHDMLJGDDAC Clone()
	{
		return new LHDMLJGDDAC(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LHDMLJGDDAC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
