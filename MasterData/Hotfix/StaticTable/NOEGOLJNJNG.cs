using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NOEGOLJNJNG : global::LINLNMOMNGG<DLCIJELKEBM>, IMessage<NOEGOLJNJNG>, IMessage, IEquatable<NOEGOLJNJNG>, IDeepCloneable<NOEGOLJNJNG>
{
	private static readonly MessageParser<NOEGOLJNJNG> MMNJJHHIGGP = new MessageParser<NOEGOLJNJNG>(() => new NOEGOLJNJNG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DLCIJELKEBM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DLCIJELKEBM.IDHIIDONIOL);

	private readonly RepeatedField<DLCIJELKEBM> LOMMLHFDEBO = new RepeatedField<DLCIJELKEBM>();

	[DebuggerNonUserCode]
	public static MessageParser<NOEGOLJNJNG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessSelectTargetReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DLCIJELKEBM> MDOEPDEILIN => LOMMLHFDEBO;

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
	public bool Equals(NOEGOLJNJNG FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NOEGOLJNJNG(NOEGOLJNJNG FAGMGGJEEDO)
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
	public NOEGOLJNJNG()
	{
	}

	public override RepeatedField<DLCIJELKEBM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public NOEGOLJNJNG Clone()
	{
		return new NOEGOLJNJNG(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NOEGOLJNJNG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NOEGOLJNJNG);
	}
}
