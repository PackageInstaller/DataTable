using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EMEDMLHDMAM : global::LINLNMOMNGG<AEGAPKJHEHC>, IMessage<EMEDMLHDMAM>, IMessage, IEquatable<EMEDMLHDMAM>, IDeepCloneable<EMEDMLHDMAM>
{
	private static readonly MessageParser<EMEDMLHDMAM> MMNJJHHIGGP = new MessageParser<EMEDMLHDMAM>(() => new EMEDMLHDMAM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AEGAPKJHEHC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AEGAPKJHEHC.IDHIIDONIOL);

	private readonly RepeatedField<AEGAPKJHEHC> LOMMLHFDEBO = new RepeatedField<AEGAPKJHEHC>();

	[DebuggerNonUserCode]
	public static MessageParser<EMEDMLHDMAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OutfitCollectionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AEGAPKJHEHC> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EMEDMLHDMAM);
	}

	[DebuggerNonUserCode]
	public EMEDMLHDMAM()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(EMEDMLHDMAM FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public EMEDMLHDMAM(EMEDMLHDMAM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<AEGAPKJHEHC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public EMEDMLHDMAM Clone()
	{
		return new EMEDMLHDMAM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EMEDMLHDMAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
