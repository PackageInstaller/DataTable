using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ILPKBKLPKAJ : global::LINLNMOMNGG<LCCEHCNCFOM>, IMessage<ILPKBKLPKAJ>, IMessage, IEquatable<ILPKBKLPKAJ>, IDeepCloneable<ILPKBKLPKAJ>
{
	private static readonly MessageParser<ILPKBKLPKAJ> MMNJJHHIGGP = new MessageParser<ILPKBKLPKAJ>(() => new ILPKBKLPKAJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LCCEHCNCFOM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LCCEHCNCFOM.IDHIIDONIOL);

	private readonly RepeatedField<LCCEHCNCFOM> LOMMLHFDEBO = new RepeatedField<LCCEHCNCFOM>();

	[DebuggerNonUserCode]
	public static MessageParser<ILPKBKLPKAJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AffixGroupReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LCCEHCNCFOM> MDOEPDEILIN => LOMMLHFDEBO;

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
	public ILPKBKLPKAJ Clone()
	{
		return new ILPKBKLPKAJ(this);
	}

	[DebuggerNonUserCode]
	public ILPKBKLPKAJ()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<LCCEHCNCFOM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILPKBKLPKAJ);
	}

	[DebuggerNonUserCode]
	public ILPKBKLPKAJ(ILPKBKLPKAJ FAGMGGJEEDO)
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
	public void MergeFrom(ILPKBKLPKAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ILPKBKLPKAJ FAGMGGJEEDO)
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
