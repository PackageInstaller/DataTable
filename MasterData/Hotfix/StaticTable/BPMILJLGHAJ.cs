using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BPMILJLGHAJ : global::LINLNMOMNGG<PCILLNJIANJ>, IMessage<BPMILJLGHAJ>, IMessage, IEquatable<BPMILJLGHAJ>, IDeepCloneable<BPMILJLGHAJ>
{
	private static readonly MessageParser<BPMILJLGHAJ> MMNJJHHIGGP = new MessageParser<BPMILJLGHAJ>(() => new BPMILJLGHAJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PCILLNJIANJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PCILLNJIANJ.IDHIIDONIOL);

	private readonly RepeatedField<PCILLNJIANJ> LOMMLHFDEBO = new RepeatedField<PCILLNJIANJ>();

	[DebuggerNonUserCode]
	public static MessageParser<BPMILJLGHAJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyStructureReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PCILLNJIANJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BPMILJLGHAJ Clone()
	{
		return new BPMILJLGHAJ(this);
	}

	[DebuggerNonUserCode]
	public BPMILJLGHAJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(BPMILJLGHAJ FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BPMILJLGHAJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public BPMILJLGHAJ(BPMILJLGHAJ FAGMGGJEEDO)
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

	public override RepeatedField<PCILLNJIANJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BPMILJLGHAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
