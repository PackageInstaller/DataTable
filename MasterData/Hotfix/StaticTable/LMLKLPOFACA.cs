using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LMLKLPOFACA : global::LINLNMOMNGG<JLLDGNGINGB>, IMessage<LMLKLPOFACA>, IMessage, IEquatable<LMLKLPOFACA>, IDeepCloneable<LMLKLPOFACA>
{
	private static readonly MessageParser<LMLKLPOFACA> MMNJJHHIGGP = new MessageParser<LMLKLPOFACA>(() => new LMLKLPOFACA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JLLDGNGINGB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JLLDGNGINGB.IDHIIDONIOL);

	private readonly RepeatedField<JLLDGNGINGB> LOMMLHFDEBO = new RepeatedField<JLLDGNGINGB>();

	[DebuggerNonUserCode]
	public static MessageParser<LMLKLPOFACA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityBingoTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JLLDGNGINGB> MDOEPDEILIN => LOMMLHFDEBO;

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
	public LMLKLPOFACA()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LMLKLPOFACA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LMLKLPOFACA(LMLKLPOFACA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public LMLKLPOFACA Clone()
	{
		return new LMLKLPOFACA(this);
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

	public override RepeatedField<JLLDGNGINGB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
		return Equals(FAGMGGJEEDO as LMLKLPOFACA);
	}

	[DebuggerNonUserCode]
	public bool Equals(LMLKLPOFACA FAGMGGJEEDO)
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
