using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PMBEGBEDHJF : global::LINLNMOMNGG<PPIHHMDHECK>, IMessage<PMBEGBEDHJF>, IMessage, IEquatable<PMBEGBEDHJF>, IDeepCloneable<PMBEGBEDHJF>
{
	private static readonly MessageParser<PMBEGBEDHJF> MMNJJHHIGGP = new MessageParser<PMBEGBEDHJF>(() => new PMBEGBEDHJF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PPIHHMDHECK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PPIHHMDHECK.IDHIIDONIOL);

	private readonly RepeatedField<PPIHHMDHECK> LOMMLHFDEBO = new RepeatedField<PPIHHMDHECK>();

	[DebuggerNonUserCode]
	public static MessageParser<PMBEGBEDHJF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPartReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PPIHHMDHECK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(PMBEGBEDHJF FAGMGGJEEDO)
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

	public override RepeatedField<PPIHHMDHECK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PMBEGBEDHJF);
	}

	[DebuggerNonUserCode]
	public PMBEGBEDHJF Clone()
	{
		return new PMBEGBEDHJF(this);
	}

	[DebuggerNonUserCode]
	public PMBEGBEDHJF(PMBEGBEDHJF FAGMGGJEEDO)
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
	public void MergeFrom(PMBEGBEDHJF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PMBEGBEDHJF()
	{
	}
}
