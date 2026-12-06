using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FPKEMDMFIBF : global::LINLNMOMNGG<ANIIJFHEGGK>, IMessage<FPKEMDMFIBF>, IMessage, IEquatable<FPKEMDMFIBF>, IDeepCloneable<FPKEMDMFIBF>
{
	private static readonly MessageParser<FPKEMDMFIBF> MMNJJHHIGGP = new MessageParser<FPKEMDMFIBF>(() => new FPKEMDMFIBF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ANIIJFHEGGK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ANIIJFHEGGK.IDHIIDONIOL);

	private readonly RepeatedField<ANIIJFHEGGK> LOMMLHFDEBO = new RepeatedField<ANIIJFHEGGK>();

	[DebuggerNonUserCode]
	public static MessageParser<FPKEMDMFIBF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeSelectionPoolReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ANIIJFHEGGK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(FPKEMDMFIBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPKEMDMFIBF);
	}

	[DebuggerNonUserCode]
	public FPKEMDMFIBF(FPKEMDMFIBF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public FPKEMDMFIBF()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FPKEMDMFIBF FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<ANIIJFHEGGK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public FPKEMDMFIBF Clone()
	{
		return new FPKEMDMFIBF(this);
	}
}
