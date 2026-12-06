using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CHJKHIMECAA : global::LINLNMOMNGG<NDKKJGECHNN>, IMessage<CHJKHIMECAA>, IMessage, IEquatable<CHJKHIMECAA>, IDeepCloneable<CHJKHIMECAA>
{
	private static readonly MessageParser<CHJKHIMECAA> MMNJJHHIGGP = new MessageParser<CHJKHIMECAA>(() => new CHJKHIMECAA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NDKKJGECHNN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NDKKJGECHNN.IDHIIDONIOL);

	private readonly RepeatedField<NDKKJGECHNN> LOMMLHFDEBO = new RepeatedField<NDKKJGECHNN>();

	[DebuggerNonUserCode]
	public static MessageParser<CHJKHIMECAA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LanguageShieldReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NDKKJGECHNN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CHJKHIMECAA Clone()
	{
		return new CHJKHIMECAA(this);
	}

	[DebuggerNonUserCode]
	public CHJKHIMECAA()
	{
	}

	public override RepeatedField<NDKKJGECHNN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CHJKHIMECAA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CHJKHIMECAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public CHJKHIMECAA(CHJKHIMECAA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public bool Equals(CHJKHIMECAA FAGMGGJEEDO)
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
