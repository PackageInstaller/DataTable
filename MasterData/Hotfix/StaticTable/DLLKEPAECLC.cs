using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DLLKEPAECLC : global::LINLNMOMNGG<MNNHBKHCNLN>, IMessage<DLLKEPAECLC>, IMessage, IEquatable<DLLKEPAECLC>, IDeepCloneable<DLLKEPAECLC>
{
	private static readonly MessageParser<DLLKEPAECLC> MMNJJHHIGGP = new MessageParser<DLLKEPAECLC>(() => new DLLKEPAECLC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MNNHBKHCNLN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MNNHBKHCNLN.IDHIIDONIOL);

	private readonly RepeatedField<MNNHBKHCNLN> LOMMLHFDEBO = new RepeatedField<MNNHBKHCNLN>();

	[DebuggerNonUserCode]
	public static MessageParser<DLLKEPAECLC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventDispatchBuffReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MNNHBKHCNLN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DLLKEPAECLC Clone()
	{
		return new DLLKEPAECLC(this);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DLLKEPAECLC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DLLKEPAECLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<MNNHBKHCNLN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(DLLKEPAECLC FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as DLLKEPAECLC);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DLLKEPAECLC(DLLKEPAECLC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
