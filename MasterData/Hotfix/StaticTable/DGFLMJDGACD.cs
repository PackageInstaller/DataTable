using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DGFLMJDGACD : global::LINLNMOMNGG<GHKPLONLHHN>, IMessage<DGFLMJDGACD>, IMessage, IEquatable<DGFLMJDGACD>, IDeepCloneable<DGFLMJDGACD>
{
	private static readonly MessageParser<DGFLMJDGACD> MMNJJHHIGGP = new MessageParser<DGFLMJDGACD>(() => new DGFLMJDGACD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GHKPLONLHHN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GHKPLONLHHN.IDHIIDONIOL);

	private readonly RepeatedField<GHKPLONLHHN> LOMMLHFDEBO = new RepeatedField<GHKPLONLHHN>();

	[DebuggerNonUserCode]
	public static MessageParser<DGFLMJDGACD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeeklyDegreeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GHKPLONLHHN> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<GHKPLONLHHN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DGFLMJDGACD(DGFLMJDGACD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public DGFLMJDGACD Clone()
	{
		return new DGFLMJDGACD(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(DGFLMJDGACD FAGMGGJEEDO)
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
	public DGFLMJDGACD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DGFLMJDGACD);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DGFLMJDGACD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
