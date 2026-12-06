using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IJCAMCDMKKA : global::LINLNMOMNGG<AOPONOIBMIH>, IMessage<IJCAMCDMKKA>, IMessage, IEquatable<IJCAMCDMKKA>, IDeepCloneable<IJCAMCDMKKA>
{
	private static readonly MessageParser<IJCAMCDMKKA> MMNJJHHIGGP = new MessageParser<IJCAMCDMKKA>(() => new IJCAMCDMKKA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AOPONOIBMIH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AOPONOIBMIH.IDHIIDONIOL);

	private readonly RepeatedField<AOPONOIBMIH> LOMMLHFDEBO = new RepeatedField<AOPONOIBMIH>();

	[DebuggerNonUserCode]
	public static MessageParser<IJCAMCDMKKA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CardflipStageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AOPONOIBMIH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IJCAMCDMKKA(IJCAMCDMKKA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public IJCAMCDMKKA()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IJCAMCDMKKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<AOPONOIBMIH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(IJCAMCDMKKA FAGMGGJEEDO)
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
	public IJCAMCDMKKA Clone()
	{
		return new IJCAMCDMKKA(this);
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IJCAMCDMKKA);
	}
}
