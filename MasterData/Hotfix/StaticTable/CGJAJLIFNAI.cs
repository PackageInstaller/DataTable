using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CGJAJLIFNAI : global::LINLNMOMNGG<PIFPDLFAIHL>, IMessage<CGJAJLIFNAI>, IMessage, IEquatable<CGJAJLIFNAI>, IDeepCloneable<CGJAJLIFNAI>
{
	private static readonly MessageParser<CGJAJLIFNAI> MMNJJHHIGGP = new MessageParser<CGJAJLIFNAI>(() => new CGJAJLIFNAI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PIFPDLFAIHL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PIFPDLFAIHL.IDHIIDONIOL);

	private readonly RepeatedField<PIFPDLFAIHL> LOMMLHFDEBO = new RepeatedField<PIFPDLFAIHL>();

	[DebuggerNonUserCode]
	public static MessageParser<CGJAJLIFNAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEquipAttachmentReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PIFPDLFAIHL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CGJAJLIFNAI()
	{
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
	public bool Equals(CGJAJLIFNAI FAGMGGJEEDO)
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
	public CGJAJLIFNAI Clone()
	{
		return new CGJAJLIFNAI(this);
	}

	public override RepeatedField<PIFPDLFAIHL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CGJAJLIFNAI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CGJAJLIFNAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public CGJAJLIFNAI(CGJAJLIFNAI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
