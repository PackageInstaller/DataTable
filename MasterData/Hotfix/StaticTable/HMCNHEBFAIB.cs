using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HMCNHEBFAIB : global::LINLNMOMNGG<GOHLCAAIGCF>, IMessage<HMCNHEBFAIB>, IMessage, IEquatable<HMCNHEBFAIB>, IDeepCloneable<HMCNHEBFAIB>
{
	private static readonly MessageParser<HMCNHEBFAIB> MMNJJHHIGGP = new MessageParser<HMCNHEBFAIB>(() => new HMCNHEBFAIB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GOHLCAAIGCF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GOHLCAAIGCF.IDHIIDONIOL);

	private readonly RepeatedField<GOHLCAAIGCF> LOMMLHFDEBO = new RepeatedField<GOHLCAAIGCF>();

	[DebuggerNonUserCode]
	public static MessageParser<HMCNHEBFAIB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventDispatchConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GOHLCAAIGCF> MDOEPDEILIN => LOMMLHFDEBO;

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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HMCNHEBFAIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HMCNHEBFAIB);
	}

	[DebuggerNonUserCode]
	public HMCNHEBFAIB()
	{
	}

	public override RepeatedField<GOHLCAAIGCF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(HMCNHEBFAIB FAGMGGJEEDO)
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
	public HMCNHEBFAIB Clone()
	{
		return new HMCNHEBFAIB(this);
	}

	[DebuggerNonUserCode]
	public HMCNHEBFAIB(HMCNHEBFAIB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
}
