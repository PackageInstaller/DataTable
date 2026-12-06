using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HCAHLBBDOCJ : global::LINLNMOMNGG<GOIKOKMACNB>, IMessage<HCAHLBBDOCJ>, IMessage, IEquatable<HCAHLBBDOCJ>, IDeepCloneable<HCAHLBBDOCJ>
{
	private static readonly MessageParser<HCAHLBBDOCJ> MMNJJHHIGGP = new MessageParser<HCAHLBBDOCJ>(() => new HCAHLBBDOCJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GOIKOKMACNB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GOIKOKMACNB.IDHIIDONIOL);

	private readonly RepeatedField<GOIKOKMACNB> LOMMLHFDEBO = new RepeatedField<GOIKOKMACNB>();

	[DebuggerNonUserCode]
	public static MessageParser<HCAHLBBDOCJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChapterDifftypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GOIKOKMACNB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HCAHLBBDOCJ()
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
	public HCAHLBBDOCJ Clone()
	{
		return new HCAHLBBDOCJ(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HCAHLBBDOCJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public HCAHLBBDOCJ(HCAHLBBDOCJ FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HCAHLBBDOCJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(HCAHLBBDOCJ FAGMGGJEEDO)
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

	public override RepeatedField<GOIKOKMACNB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
