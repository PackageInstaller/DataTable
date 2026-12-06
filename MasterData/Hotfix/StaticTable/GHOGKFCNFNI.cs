using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GHOGKFCNFNI : global::LINLNMOMNGG<HBEHJGBBNDB>, IMessage<GHOGKFCNFNI>, IMessage, IEquatable<GHOGKFCNFNI>, IDeepCloneable<GHOGKFCNFNI>
{
	private static readonly MessageParser<GHOGKFCNFNI> MMNJJHHIGGP = new MessageParser<GHOGKFCNFNI>(() => new GHOGKFCNFNI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HBEHJGBBNDB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HBEHJGBBNDB.IDHIIDONIOL);

	private readonly RepeatedField<HBEHJGBBNDB> LOMMLHFDEBO = new RepeatedField<HBEHJGBBNDB>();

	[DebuggerNonUserCode]
	public static MessageParser<GHOGKFCNFNI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ProductRecommendReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HBEHJGBBNDB> MDOEPDEILIN => LOMMLHFDEBO;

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
	public GHOGKFCNFNI Clone()
	{
		return new GHOGKFCNFNI(this);
	}

	[DebuggerNonUserCode]
	public GHOGKFCNFNI(GHOGKFCNFNI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GHOGKFCNFNI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<HBEHJGBBNDB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public GHOGKFCNFNI()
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

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GHOGKFCNFNI);
	}

	[DebuggerNonUserCode]
	public bool Equals(GHOGKFCNFNI FAGMGGJEEDO)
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
}
