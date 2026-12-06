using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IMEKMENDJGG : global::LINLNMOMNGG<KGJJDHJHAJI>, IMessage<IMEKMENDJGG>, IMessage, IEquatable<IMEKMENDJGG>, IDeepCloneable<IMEKMENDJGG>
{
	private static readonly MessageParser<IMEKMENDJGG> MMNJJHHIGGP = new MessageParser<IMEKMENDJGG>(() => new IMEKMENDJGG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KGJJDHJHAJI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KGJJDHJHAJI.IDHIIDONIOL);

	private readonly RepeatedField<KGJJDHJHAJI> LOMMLHFDEBO = new RepeatedField<KGJJDHJHAJI>();

	[DebuggerNonUserCode]
	public static MessageParser<IMEKMENDJGG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AudioFurnitureReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KGJJDHJHAJI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IMEKMENDJGG Clone()
	{
		return new IMEKMENDJGG(this);
	}

	[DebuggerNonUserCode]
	public IMEKMENDJGG(IMEKMENDJGG FAGMGGJEEDO)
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
	public void MergeFrom(IMEKMENDJGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public IMEKMENDJGG()
	{
	}

	public override RepeatedField<KGJJDHJHAJI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IMEKMENDJGG);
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
	public bool Equals(IMEKMENDJGG FAGMGGJEEDO)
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
