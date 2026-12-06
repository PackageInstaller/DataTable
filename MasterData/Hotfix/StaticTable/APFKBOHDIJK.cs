using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class APFKBOHDIJK : global::LINLNMOMNGG<DBBJEGLKHPI>, IMessage<APFKBOHDIJK>, IMessage, IEquatable<APFKBOHDIJK>, IDeepCloneable<APFKBOHDIJK>
{
	private static readonly MessageParser<APFKBOHDIJK> MMNJJHHIGGP = new MessageParser<APFKBOHDIJK>(() => new APFKBOHDIJK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DBBJEGLKHPI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DBBJEGLKHPI.IDHIIDONIOL);

	private readonly RepeatedField<DBBJEGLKHPI> LOMMLHFDEBO = new RepeatedField<DBBJEGLKHPI>();

	[DebuggerNonUserCode]
	public static MessageParser<APFKBOHDIJK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponAttachmentTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DBBJEGLKHPI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(APFKBOHDIJK FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as APFKBOHDIJK);
	}

	[DebuggerNonUserCode]
	public APFKBOHDIJK Clone()
	{
		return new APFKBOHDIJK(this);
	}

	[DebuggerNonUserCode]
	public APFKBOHDIJK()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<DBBJEGLKHPI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public APFKBOHDIJK(APFKBOHDIJK FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(APFKBOHDIJK FAGMGGJEEDO)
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
