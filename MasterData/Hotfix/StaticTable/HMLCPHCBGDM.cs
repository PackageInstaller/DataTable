using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HMLCPHCBGDM : global::LINLNMOMNGG<HPCFEEFLHGJ>, IMessage<HMLCPHCBGDM>, IMessage, IEquatable<HMLCPHCBGDM>, IDeepCloneable<HMLCPHCBGDM>
{
	private static readonly MessageParser<HMLCPHCBGDM> MMNJJHHIGGP = new MessageParser<HMLCPHCBGDM>(() => new HMLCPHCBGDM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HPCFEEFLHGJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HPCFEEFLHGJ.IDHIIDONIOL);

	private readonly RepeatedField<HPCFEEFLHGJ> LOMMLHFDEBO = new RepeatedField<HPCFEEFLHGJ>();

	[DebuggerNonUserCode]
	public static MessageParser<HMLCPHCBGDM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ClothesGradeGroupReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HPCFEEFLHGJ> MDOEPDEILIN => LOMMLHFDEBO;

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
		return Equals(FAGMGGJEEDO as HMLCPHCBGDM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HMLCPHCBGDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public HMLCPHCBGDM Clone()
	{
		return new HMLCPHCBGDM(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(HMLCPHCBGDM FAGMGGJEEDO)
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

	public override RepeatedField<HPCFEEFLHGJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public HMLCPHCBGDM(HMLCPHCBGDM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public HMLCPHCBGDM()
	{
	}
}
