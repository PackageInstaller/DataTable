using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KBACHICEDKK : global::LINLNMOMNGG<MMNMOENLJMI>, IMessage<KBACHICEDKK>, IMessage, IEquatable<KBACHICEDKK>, IDeepCloneable<KBACHICEDKK>
{
	private static readonly MessageParser<KBACHICEDKK> MMNJJHHIGGP = new MessageParser<KBACHICEDKK>(() => new KBACHICEDKK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MMNMOENLJMI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MMNMOENLJMI.IDHIIDONIOL);

	private readonly RepeatedField<MMNMOENLJMI> LOMMLHFDEBO = new RepeatedField<MMNMOENLJMI>();

	[DebuggerNonUserCode]
	public static MessageParser<KBACHICEDKK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2RecipeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MMNMOENLJMI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KBACHICEDKK Clone()
	{
		return new KBACHICEDKK(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KBACHICEDKK FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as KBACHICEDKK);
	}

	[DebuggerNonUserCode]
	public KBACHICEDKK(KBACHICEDKK FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KBACHICEDKK()
	{
	}

	public override RepeatedField<MMNMOENLJMI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(KBACHICEDKK FAGMGGJEEDO)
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
}
