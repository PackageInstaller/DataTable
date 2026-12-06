using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JEPJKNHLFNN : global::LINLNMOMNGG<FDLCONFKGAI>, IMessage<JEPJKNHLFNN>, IMessage, IEquatable<JEPJKNHLFNN>, IDeepCloneable<JEPJKNHLFNN>
{
	private static readonly MessageParser<JEPJKNHLFNN> MMNJJHHIGGP = new MessageParser<JEPJKNHLFNN>(() => new JEPJKNHLFNN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FDLCONFKGAI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FDLCONFKGAI.IDHIIDONIOL);

	private readonly RepeatedField<FDLCONFKGAI> LOMMLHFDEBO = new RepeatedField<FDLCONFKGAI>();

	[DebuggerNonUserCode]
	public static MessageParser<JEPJKNHLFNN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InformationDetailTextReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FDLCONFKGAI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public JEPJKNHLFNN(JEPJKNHLFNN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(JEPJKNHLFNN FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public JEPJKNHLFNN Clone()
	{
		return new JEPJKNHLFNN(this);
	}

	public override RepeatedField<FDLCONFKGAI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JEPJKNHLFNN()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JEPJKNHLFNN);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JEPJKNHLFNN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
