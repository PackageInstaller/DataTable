using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LPAAKKNAAIA : global::LINLNMOMNGG<BAKDEEOMEOF>, IMessage<LPAAKKNAAIA>, IMessage, IEquatable<LPAAKKNAAIA>, IDeepCloneable<LPAAKKNAAIA>
{
	private static readonly MessageParser<LPAAKKNAAIA> MMNJJHHIGGP = new MessageParser<LPAAKKNAAIA>(() => new LPAAKKNAAIA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BAKDEEOMEOF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BAKDEEOMEOF.IDHIIDONIOL);

	private readonly RepeatedField<BAKDEEOMEOF> LOMMLHFDEBO = new RepeatedField<BAKDEEOMEOF>();

	[DebuggerNonUserCode]
	public static MessageParser<LPAAKKNAAIA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeChipBuildReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BAKDEEOMEOF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LPAAKKNAAIA(LPAAKKNAAIA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LPAAKKNAAIA);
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
	public void MergeFrom(LPAAKKNAAIA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LPAAKKNAAIA()
	{
	}

	public override RepeatedField<BAKDEEOMEOF> GHMPEKMPECH()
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

	[DebuggerNonUserCode]
	public LPAAKKNAAIA Clone()
	{
		return new LPAAKKNAAIA(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(LPAAKKNAAIA FAGMGGJEEDO)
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
