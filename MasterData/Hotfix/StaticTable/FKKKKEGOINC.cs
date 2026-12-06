using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FKKKKEGOINC : global::LINLNMOMNGG<KOMLADGNAHH>, IMessage<FKKKKEGOINC>, IMessage, IEquatable<FKKKKEGOINC>, IDeepCloneable<FKKKKEGOINC>
{
	private static readonly MessageParser<FKKKKEGOINC> MMNJJHHIGGP = new MessageParser<FKKKKEGOINC>(() => new FKKKKEGOINC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KOMLADGNAHH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KOMLADGNAHH.IDHIIDONIOL);

	private readonly RepeatedField<KOMLADGNAHH> LOMMLHFDEBO = new RepeatedField<KOMLADGNAHH>();

	[DebuggerNonUserCode]
	public static MessageParser<FKKKKEGOINC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RecordRoomReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KOMLADGNAHH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FKKKKEGOINC()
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

	public override RepeatedField<KOMLADGNAHH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(FKKKKEGOINC FAGMGGJEEDO)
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
	public FKKKKEGOINC Clone()
	{
		return new FKKKKEGOINC(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FKKKKEGOINC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FKKKKEGOINC(FKKKKEGOINC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FKKKKEGOINC);
	}
}
