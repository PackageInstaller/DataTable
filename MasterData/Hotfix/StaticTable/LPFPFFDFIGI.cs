using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LPFPFFDFIGI : global::LINLNMOMNGG<OGPIJOIFLLB>, IMessage<LPFPFFDFIGI>, IMessage, IEquatable<LPFPFFDFIGI>, IDeepCloneable<LPFPFFDFIGI>
{
	private static readonly MessageParser<LPFPFFDFIGI> MMNJJHHIGGP = new MessageParser<LPFPFFDFIGI>(() => new LPFPFFDFIGI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OGPIJOIFLLB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OGPIJOIFLLB.IDHIIDONIOL);

	private readonly RepeatedField<OGPIJOIFLLB> LOMMLHFDEBO = new RepeatedField<OGPIJOIFLLB>();

	[DebuggerNonUserCode]
	public static MessageParser<LPFPFFDFIGI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponTagReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OGPIJOIFLLB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(LPFPFFDFIGI FAGMGGJEEDO)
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
	public LPFPFFDFIGI Clone()
	{
		return new LPFPFFDFIGI(this);
	}

	[DebuggerNonUserCode]
	public LPFPFFDFIGI()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LPFPFFDFIGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public LPFPFFDFIGI(LPFPFFDFIGI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<OGPIJOIFLLB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LPFPFFDFIGI);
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
}
