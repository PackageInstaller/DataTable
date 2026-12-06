using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NJKHKIGJMDO : global::LINLNMOMNGG<LLNKICJCHCM>, IMessage<NJKHKIGJMDO>, IMessage, IEquatable<NJKHKIGJMDO>, IDeepCloneable<NJKHKIGJMDO>
{
	private static readonly MessageParser<NJKHKIGJMDO> MMNJJHHIGGP = new MessageParser<NJKHKIGJMDO>(() => new NJKHKIGJMDO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LLNKICJCHCM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LLNKICJCHCM.IDHIIDONIOL);

	private readonly RepeatedField<LLNKICJCHCM> LOMMLHFDEBO = new RepeatedField<LLNKICJCHCM>();

	[DebuggerNonUserCode]
	public static MessageParser<NJKHKIGJMDO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMagnetTypeCReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LLNKICJCHCM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NJKHKIGJMDO()
	{
	}

	public override RepeatedField<LLNKICJCHCM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public NJKHKIGJMDO Clone()
	{
		return new NJKHKIGJMDO(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NJKHKIGJMDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NJKHKIGJMDO FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as NJKHKIGJMDO);
	}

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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NJKHKIGJMDO(NJKHKIGJMDO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
