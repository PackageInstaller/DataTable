using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PFHEBLPFABH : global::LINLNMOMNGG<AJECJKAEEKC>, IMessage<PFHEBLPFABH>, IMessage, IEquatable<PFHEBLPFABH>, IDeepCloneable<PFHEBLPFABH>
{
	private static readonly MessageParser<PFHEBLPFABH> MMNJJHHIGGP = new MessageParser<PFHEBLPFABH>(() => new PFHEBLPFABH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AJECJKAEEKC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AJECJKAEEKC.IDHIIDONIOL);

	private readonly RepeatedField<AJECJKAEEKC> LOMMLHFDEBO = new RepeatedField<AJECJKAEEKC>();

	[DebuggerNonUserCode]
	public static MessageParser<PFHEBLPFABH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootValueReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AJECJKAEEKC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PFHEBLPFABH()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PFHEBLPFABH);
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public void MergeFrom(PFHEBLPFABH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PFHEBLPFABH(PFHEBLPFABH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(PFHEBLPFABH FAGMGGJEEDO)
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

	public override RepeatedField<AJECJKAEEKC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public PFHEBLPFABH Clone()
	{
		return new PFHEBLPFABH(this);
	}
}
