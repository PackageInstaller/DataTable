using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FLDLDJJGDKF : global::LINLNMOMNGG<INLKJLMALAA>, IMessage<FLDLDJJGDKF>, IMessage, IEquatable<FLDLDJJGDKF>, IDeepCloneable<FLDLDJJGDKF>
{
	private static readonly MessageParser<FLDLDJJGDKF> MMNJJHHIGGP = new MessageParser<FLDLDJJGDKF>(() => new FLDLDJJGDKF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<INLKJLMALAA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, INLKJLMALAA.IDHIIDONIOL);

	private readonly RepeatedField<INLKJLMALAA> LOMMLHFDEBO = new RepeatedField<INLKJLMALAA>();

	[DebuggerNonUserCode]
	public static MessageParser<FLDLDJJGDKF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsSeasonTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<INLKJLMALAA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FLDLDJJGDKF(FLDLDJJGDKF FAGMGGJEEDO)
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

	public override RepeatedField<INLKJLMALAA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FLDLDJJGDKF()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FLDLDJJGDKF);
	}

	[DebuggerNonUserCode]
	public FLDLDJJGDKF Clone()
	{
		return new FLDLDJJGDKF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FLDLDJJGDKF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FLDLDJJGDKF FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
