using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KEAIEDPCGOJ : global::LINLNMOMNGG<GNGCAGBBAIF>, IMessage<KEAIEDPCGOJ>, IMessage, IEquatable<KEAIEDPCGOJ>, IDeepCloneable<KEAIEDPCGOJ>
{
	private static readonly MessageParser<KEAIEDPCGOJ> MMNJJHHIGGP = new MessageParser<KEAIEDPCGOJ>(() => new KEAIEDPCGOJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GNGCAGBBAIF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GNGCAGBBAIF.IDHIIDONIOL);

	private readonly RepeatedField<GNGCAGBBAIF> LOMMLHFDEBO = new RepeatedField<GNGCAGBBAIF>();

	[DebuggerNonUserCode]
	public static MessageParser<KEAIEDPCGOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoveDiaryReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GNGCAGBBAIF> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KEAIEDPCGOJ()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KEAIEDPCGOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public KEAIEDPCGOJ(KEAIEDPCGOJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KEAIEDPCGOJ);
	}

	[DebuggerNonUserCode]
	public KEAIEDPCGOJ Clone()
	{
		return new KEAIEDPCGOJ(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(KEAIEDPCGOJ FAGMGGJEEDO)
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

	public override RepeatedField<GNGCAGBBAIF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
