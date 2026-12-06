using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MHKIOANEBGA : global::LINLNMOMNGG<JJMJDLIJMJC>, IMessage<MHKIOANEBGA>, IMessage, IEquatable<MHKIOANEBGA>, IDeepCloneable<MHKIOANEBGA>
{
	private static readonly MessageParser<MHKIOANEBGA> MMNJJHHIGGP = new MessageParser<MHKIOANEBGA>(() => new MHKIOANEBGA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JJMJDLIJMJC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JJMJDLIJMJC.IDHIIDONIOL);

	private readonly RepeatedField<JJMJDLIJMJC> LOMMLHFDEBO = new RepeatedField<JJMJDLIJMJC>();

	[DebuggerNonUserCode]
	public static MessageParser<MHKIOANEBGA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomMaterialReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JJMJDLIJMJC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MHKIOANEBGA()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MHKIOANEBGA(MHKIOANEBGA FAGMGGJEEDO)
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
	public bool Equals(MHKIOANEBGA FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MHKIOANEBGA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MHKIOANEBGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<JJMJDLIJMJC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public MHKIOANEBGA Clone()
	{
		return new MHKIOANEBGA(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
