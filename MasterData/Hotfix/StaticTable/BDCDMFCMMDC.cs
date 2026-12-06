using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BDCDMFCMMDC : global::LINLNMOMNGG<JMPHNEHBHJA>, IMessage<BDCDMFCMMDC>, IMessage, IEquatable<BDCDMFCMMDC>, IDeepCloneable<BDCDMFCMMDC>
{
	private static readonly MessageParser<BDCDMFCMMDC> MMNJJHHIGGP = new MessageParser<BDCDMFCMMDC>(() => new BDCDMFCMMDC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JMPHNEHBHJA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JMPHNEHBHJA.IDHIIDONIOL);

	private readonly RepeatedField<JMPHNEHBHJA> LOMMLHFDEBO = new RepeatedField<JMPHNEHBHJA>();

	[DebuggerNonUserCode]
	public static MessageParser<BDCDMFCMMDC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InfrastructurePositionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JMPHNEHBHJA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BDCDMFCMMDC);
	}

	[DebuggerNonUserCode]
	public BDCDMFCMMDC Clone()
	{
		return new BDCDMFCMMDC(this);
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

	[DebuggerNonUserCode]
	public void MergeFrom(BDCDMFCMMDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public BDCDMFCMMDC()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(BDCDMFCMMDC FAGMGGJEEDO)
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

	public override RepeatedField<JMPHNEHBHJA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public BDCDMFCMMDC(BDCDMFCMMDC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
