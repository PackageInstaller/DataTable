using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DALMPDIACIM : global::LINLNMOMNGG<JOMGLNKKGBO>, IMessage<DALMPDIACIM>, IMessage, IEquatable<DALMPDIACIM>, IDeepCloneable<DALMPDIACIM>
{
	private static readonly MessageParser<DALMPDIACIM> MMNJJHHIGGP = new MessageParser<DALMPDIACIM>(() => new DALMPDIACIM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JOMGLNKKGBO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JOMGLNKKGBO.IDHIIDONIOL);

	private readonly RepeatedField<JOMGLNKKGBO> LOMMLHFDEBO = new RepeatedField<JOMGLNKKGBO>();

	[DebuggerNonUserCode]
	public static MessageParser<DALMPDIACIM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportSkillGroupReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JOMGLNKKGBO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DALMPDIACIM);
	}

	[DebuggerNonUserCode]
	public DALMPDIACIM(DALMPDIACIM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public DALMPDIACIM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(DALMPDIACIM FAGMGGJEEDO)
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
	public DALMPDIACIM Clone()
	{
		return new DALMPDIACIM(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DALMPDIACIM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<JOMGLNKKGBO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
