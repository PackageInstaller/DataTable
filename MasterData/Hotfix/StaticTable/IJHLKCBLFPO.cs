using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IJHLKCBLFPO : global::LINLNMOMNGG<FDHCMHILANM>, IMessage<IJHLKCBLFPO>, IMessage, IEquatable<IJHLKCBLFPO>, IDeepCloneable<IJHLKCBLFPO>
{
	private static readonly MessageParser<IJHLKCBLFPO> MMNJJHHIGGP = new MessageParser<IJHLKCBLFPO>(() => new IJHLKCBLFPO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FDHCMHILANM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FDHCMHILANM.IDHIIDONIOL);

	private readonly RepeatedField<FDHCMHILANM> LOMMLHFDEBO = new RepeatedField<FDHCMHILANM>();

	[DebuggerNonUserCode]
	public static MessageParser<IJHLKCBLFPO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PeriodQuestReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FDHCMHILANM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public IJHLKCBLFPO(IJHLKCBLFPO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public IJHLKCBLFPO()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(IJHLKCBLFPO FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IJHLKCBLFPO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public IJHLKCBLFPO Clone()
	{
		return new IJHLKCBLFPO(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IJHLKCBLFPO);
	}

	public override RepeatedField<FDHCMHILANM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
