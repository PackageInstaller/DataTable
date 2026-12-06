using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PODAIEPDMNP : global::LINLNMOMNGG<NOJHKOIMOAL>, IMessage<PODAIEPDMNP>, IMessage, IEquatable<PODAIEPDMNP>, IDeepCloneable<PODAIEPDMNP>
{
	private static readonly MessageParser<PODAIEPDMNP> MMNJJHHIGGP = new MessageParser<PODAIEPDMNP>(() => new PODAIEPDMNP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NOJHKOIMOAL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NOJHKOIMOAL.IDHIIDONIOL);

	private readonly RepeatedField<NOJHKOIMOAL> LOMMLHFDEBO = new RepeatedField<NOJHKOIMOAL>();

	[DebuggerNonUserCode]
	public static MessageParser<PODAIEPDMNP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleObstacleReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NOJHKOIMOAL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PODAIEPDMNP()
	{
	}

	[DebuggerNonUserCode]
	public PODAIEPDMNP(PODAIEPDMNP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<NOJHKOIMOAL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PODAIEPDMNP);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public PODAIEPDMNP Clone()
	{
		return new PODAIEPDMNP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PODAIEPDMNP FAGMGGJEEDO)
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
	public bool Equals(PODAIEPDMNP FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
