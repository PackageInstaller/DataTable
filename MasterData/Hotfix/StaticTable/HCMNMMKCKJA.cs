using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HCMNMMKCKJA : global::LINLNMOMNGG<DKMAGOGOAMK>, IMessage<HCMNMMKCKJA>, IMessage, IEquatable<HCMNMMKCKJA>, IDeepCloneable<HCMNMMKCKJA>
{
	private static readonly MessageParser<HCMNMMKCKJA> MMNJJHHIGGP = new MessageParser<HCMNMMKCKJA>(() => new HCMNMMKCKJA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DKMAGOGOAMK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DKMAGOGOAMK.IDHIIDONIOL);

	private readonly RepeatedField<DKMAGOGOAMK> LOMMLHFDEBO = new RepeatedField<DKMAGOGOAMK>();

	[DebuggerNonUserCode]
	public static MessageParser<HCMNMMKCKJA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarStoryReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DKMAGOGOAMK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HCMNMMKCKJA(HCMNMMKCKJA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<DKMAGOGOAMK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HCMNMMKCKJA);
	}

	[DebuggerNonUserCode]
	public bool Equals(HCMNMMKCKJA FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HCMNMMKCKJA FAGMGGJEEDO)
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
	public HCMNMMKCKJA()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public HCMNMMKCKJA Clone()
	{
		return new HCMNMMKCKJA(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
