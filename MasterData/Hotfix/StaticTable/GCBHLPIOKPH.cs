using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GCBHLPIOKPH : global::LINLNMOMNGG<FLCDIJBGOHB>, IMessage<GCBHLPIOKPH>, IMessage, IEquatable<GCBHLPIOKPH>, IDeepCloneable<GCBHLPIOKPH>
{
	private static readonly MessageParser<GCBHLPIOKPH> MMNJJHHIGGP = new MessageParser<GCBHLPIOKPH>(() => new GCBHLPIOKPH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FLCDIJBGOHB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FLCDIJBGOHB.IDHIIDONIOL);

	private readonly RepeatedField<FLCDIJBGOHB> LOMMLHFDEBO = new RepeatedField<FLCDIJBGOHB>();

	[DebuggerNonUserCode]
	public static MessageParser<GCBHLPIOKPH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoungeDialogReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FLCDIJBGOHB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GCBHLPIOKPH Clone()
	{
		return new GCBHLPIOKPH(this);
	}

	public override RepeatedField<FLCDIJBGOHB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GCBHLPIOKPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public GCBHLPIOKPH(GCBHLPIOKPH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GCBHLPIOKPH);
	}

	[DebuggerNonUserCode]
	public GCBHLPIOKPH()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(GCBHLPIOKPH FAGMGGJEEDO)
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
