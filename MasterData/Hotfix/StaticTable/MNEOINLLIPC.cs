using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MNEOINLLIPC : global::LINLNMOMNGG<KNINDHGECMC>, IMessage<MNEOINLLIPC>, IMessage, IEquatable<MNEOINLLIPC>, IDeepCloneable<MNEOINLLIPC>
{
	private static readonly MessageParser<MNEOINLLIPC> MMNJJHHIGGP = new MessageParser<MNEOINLLIPC>(() => new MNEOINLLIPC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KNINDHGECMC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KNINDHGECMC.IDHIIDONIOL);

	private readonly RepeatedField<KNINDHGECMC> LOMMLHFDEBO = new RepeatedField<KNINDHGECMC>();

	[DebuggerNonUserCode]
	public static MessageParser<MNEOINLLIPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ClothesPartReplaceReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KNINDHGECMC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MNEOINLLIPC Clone()
	{
		return new MNEOINLLIPC(this);
	}

	[DebuggerNonUserCode]
	public MNEOINLLIPC(MNEOINLLIPC FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(MNEOINLLIPC FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MNEOINLLIPC);
	}

	[DebuggerNonUserCode]
	public MNEOINLLIPC()
	{
	}

	public override RepeatedField<KNINDHGECMC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MNEOINLLIPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
