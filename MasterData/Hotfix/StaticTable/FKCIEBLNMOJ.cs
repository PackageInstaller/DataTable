using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FKCIEBLNMOJ : global::LINLNMOMNGG<EHJNFNLCJEG>, IMessage<FKCIEBLNMOJ>, IMessage, IEquatable<FKCIEBLNMOJ>, IDeepCloneable<FKCIEBLNMOJ>
{
	private static readonly MessageParser<FKCIEBLNMOJ> MMNJJHHIGGP = new MessageParser<FKCIEBLNMOJ>(() => new FKCIEBLNMOJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EHJNFNLCJEG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EHJNFNLCJEG.IDHIIDONIOL);

	private readonly RepeatedField<EHJNFNLCJEG> LOMMLHFDEBO = new RepeatedField<EHJNFNLCJEG>();

	[DebuggerNonUserCode]
	public static MessageParser<FKCIEBLNMOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSystemEndlessTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EHJNFNLCJEG> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<EHJNFNLCJEG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FKCIEBLNMOJ Clone()
	{
		return new FKCIEBLNMOJ(this);
	}

	[DebuggerNonUserCode]
	public FKCIEBLNMOJ(FKCIEBLNMOJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	[DebuggerNonUserCode]
	public FKCIEBLNMOJ()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FKCIEBLNMOJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(FKCIEBLNMOJ FAGMGGJEEDO)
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
	public void MergeFrom(FKCIEBLNMOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
