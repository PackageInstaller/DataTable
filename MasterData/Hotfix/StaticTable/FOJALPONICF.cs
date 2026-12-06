using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FOJALPONICF : global::LINLNMOMNGG<IJBIKCBBIFJ>, IMessage<FOJALPONICF>, IMessage, IEquatable<FOJALPONICF>, IDeepCloneable<FOJALPONICF>
{
	private static readonly MessageParser<FOJALPONICF> MMNJJHHIGGP = new MessageParser<FOJALPONICF>(() => new FOJALPONICF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IJBIKCBBIFJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IJBIKCBBIFJ.IDHIIDONIOL);

	private readonly RepeatedField<IJBIKCBBIFJ> LOMMLHFDEBO = new RepeatedField<IJBIKCBBIFJ>();

	[DebuggerNonUserCode]
	public static MessageParser<FOJALPONICF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeChipCollectionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IJBIKCBBIFJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FOJALPONICF Clone()
	{
		return new FOJALPONICF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(FOJALPONICF FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public FOJALPONICF()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FOJALPONICF);
	}

	[DebuggerNonUserCode]
	public FOJALPONICF(FOJALPONICF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<IJBIKCBBIFJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FOJALPONICF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
}
