using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NKMEAMJCDJA : global::LINLNMOMNGG<EEBJLNLDEAL>, IMessage<NKMEAMJCDJA>, IMessage, IEquatable<NKMEAMJCDJA>, IDeepCloneable<NKMEAMJCDJA>
{
	private static readonly MessageParser<NKMEAMJCDJA> MMNJJHHIGGP = new MessageParser<NKMEAMJCDJA>(() => new NKMEAMJCDJA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EEBJLNLDEAL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EEBJLNLDEAL.IDHIIDONIOL);

	private readonly RepeatedField<EEBJLNLDEAL> LOMMLHFDEBO = new RepeatedField<EEBJLNLDEAL>();

	[DebuggerNonUserCode]
	public static MessageParser<NKMEAMJCDJA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonMapReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EEBJLNLDEAL> MDOEPDEILIN => LOMMLHFDEBO;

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
	public NKMEAMJCDJA Clone()
	{
		return new NKMEAMJCDJA(this);
	}

	[DebuggerNonUserCode]
	public NKMEAMJCDJA(NKMEAMJCDJA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NKMEAMJCDJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public NKMEAMJCDJA()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKMEAMJCDJA);
	}

	[DebuggerNonUserCode]
	public bool Equals(NKMEAMJCDJA FAGMGGJEEDO)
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

	public override RepeatedField<EEBJLNLDEAL> GHMPEKMPECH()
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
}
