using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PHLKFLALMLC : global::LINLNMOMNGG<NCDAEJGNEIG>, IMessage<PHLKFLALMLC>, IMessage, IEquatable<PHLKFLALMLC>, IDeepCloneable<PHLKFLALMLC>
{
	private static readonly MessageParser<PHLKFLALMLC> MMNJJHHIGGP = new MessageParser<PHLKFLALMLC>(() => new PHLKFLALMLC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NCDAEJGNEIG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NCDAEJGNEIG.IDHIIDONIOL);

	private readonly RepeatedField<NCDAEJGNEIG> LOMMLHFDEBO = new RepeatedField<NCDAEJGNEIG>();

	[DebuggerNonUserCode]
	public static MessageParser<PHLKFLALMLC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AppointmentReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NCDAEJGNEIG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PHLKFLALMLC Clone()
	{
		return new PHLKFLALMLC(this);
	}

	[DebuggerNonUserCode]
	public PHLKFLALMLC()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(PHLKFLALMLC FAGMGGJEEDO)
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
	public void MergeFrom(PHLKFLALMLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
		return Equals(FAGMGGJEEDO as PHLKFLALMLC);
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
	public PHLKFLALMLC(PHLKFLALMLC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<NCDAEJGNEIG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
}
