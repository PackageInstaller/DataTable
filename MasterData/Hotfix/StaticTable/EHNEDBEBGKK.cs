using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EHNEDBEBGKK : global::LINLNMOMNGG<EHIGBFKMAAH>, IMessage<EHNEDBEBGKK>, IMessage, IEquatable<EHNEDBEBGKK>, IDeepCloneable<EHNEDBEBGKK>
{
	private static readonly MessageParser<EHNEDBEBGKK> MMNJJHHIGGP = new MessageParser<EHNEDBEBGKK>(() => new EHNEDBEBGKK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EHIGBFKMAAH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EHIGBFKMAAH.IDHIIDONIOL);

	private readonly RepeatedField<EHIGBFKMAAH> LOMMLHFDEBO = new RepeatedField<EHIGBFKMAAH>();

	[DebuggerNonUserCode]
	public static MessageParser<EHNEDBEBGKK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunDevelopTipsReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EHIGBFKMAAH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EHNEDBEBGKK()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(EHNEDBEBGKK FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as EHNEDBEBGKK);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EHNEDBEBGKK(EHNEDBEBGKK FAGMGGJEEDO)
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
	public void MergeFrom(EHNEDBEBGKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<EHIGBFKMAAH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public EHNEDBEBGKK Clone()
	{
		return new EHNEDBEBGKK(this);
	}
}
