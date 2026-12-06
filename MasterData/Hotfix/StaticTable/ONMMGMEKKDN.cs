using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ONMMGMEKKDN : global::LINLNMOMNGG<BHGJFHFEIKH>, IMessage<ONMMGMEKKDN>, IMessage, IEquatable<ONMMGMEKKDN>, IDeepCloneable<ONMMGMEKKDN>
{
	private static readonly MessageParser<ONMMGMEKKDN> MMNJJHHIGGP = new MessageParser<ONMMGMEKKDN>(() => new ONMMGMEKKDN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BHGJFHFEIKH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BHGJFHFEIKH.IDHIIDONIOL);

	private readonly RepeatedField<BHGJFHFEIKH> LOMMLHFDEBO = new RepeatedField<BHGJFHFEIKH>();

	[DebuggerNonUserCode]
	public static MessageParser<ONMMGMEKKDN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalCardIndexReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BHGJFHFEIKH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ONMMGMEKKDN);
	}

	[DebuggerNonUserCode]
	public ONMMGMEKKDN Clone()
	{
		return new ONMMGMEKKDN(this);
	}

	public override RepeatedField<BHGJFHFEIKH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public ONMMGMEKKDN(ONMMGMEKKDN FAGMGGJEEDO)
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
	public void MergeFrom(ONMMGMEKKDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ONMMGMEKKDN FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public ONMMGMEKKDN()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
