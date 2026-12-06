using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OHOFGPEMHDD : global::LINLNMOMNGG<MDFJEHNFNHC>, IMessage<OHOFGPEMHDD>, IMessage, IEquatable<OHOFGPEMHDD>, IDeepCloneable<OHOFGPEMHDD>
{
	private static readonly MessageParser<OHOFGPEMHDD> MMNJJHHIGGP = new MessageParser<OHOFGPEMHDD>(() => new OHOFGPEMHDD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MDFJEHNFNHC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MDFJEHNFNHC.IDHIIDONIOL);

	private readonly RepeatedField<MDFJEHNFNHC> LOMMLHFDEBO = new RepeatedField<MDFJEHNFNHC>();

	[DebuggerNonUserCode]
	public static MessageParser<OHOFGPEMHDD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MDFJEHNFNHC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OHOFGPEMHDD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHOFGPEMHDD);
	}

	[DebuggerNonUserCode]
	public OHOFGPEMHDD()
	{
	}

	public override RepeatedField<MDFJEHNFNHC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public OHOFGPEMHDD(OHOFGPEMHDD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public OHOFGPEMHDD Clone()
	{
		return new OHOFGPEMHDD(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(OHOFGPEMHDD FAGMGGJEEDO)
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
