using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JKOLCEHJIGK : global::LINLNMOMNGG<KNAOGKHFFAI>, IMessage<JKOLCEHJIGK>, IMessage, IEquatable<JKOLCEHJIGK>, IDeepCloneable<JKOLCEHJIGK>
{
	private static readonly MessageParser<JKOLCEHJIGK> MMNJJHHIGGP = new MessageParser<JKOLCEHJIGK>(() => new JKOLCEHJIGK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KNAOGKHFFAI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KNAOGKHFFAI.IDHIIDONIOL);

	private readonly RepeatedField<KNAOGKHFFAI> LOMMLHFDEBO = new RepeatedField<KNAOGKHFFAI>();

	[DebuggerNonUserCode]
	public static MessageParser<JKOLCEHJIGK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEquipReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KNAOGKHFFAI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(JKOLCEHJIGK FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKOLCEHJIGK);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JKOLCEHJIGK()
	{
	}

	public override RepeatedField<KNAOGKHFFAI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JKOLCEHJIGK Clone()
	{
		return new JKOLCEHJIGK(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JKOLCEHJIGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JKOLCEHJIGK(JKOLCEHJIGK FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
