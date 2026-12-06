using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MKPJIBBEJOG : global::LINLNMOMNGG<NGHBEOKLMHA>, IMessage<MKPJIBBEJOG>, IMessage, IEquatable<MKPJIBBEJOG>, IDeepCloneable<MKPJIBBEJOG>
{
	private static readonly MessageParser<MKPJIBBEJOG> MMNJJHHIGGP = new MessageParser<MKPJIBBEJOG>(() => new MKPJIBBEJOG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NGHBEOKLMHA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NGHBEOKLMHA.IDHIIDONIOL);

	private readonly RepeatedField<NGHBEOKLMHA> LOMMLHFDEBO = new RepeatedField<NGHBEOKLMHA>();

	[DebuggerNonUserCode]
	public static MessageParser<MKPJIBBEJOG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzBuffGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NGHBEOKLMHA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MKPJIBBEJOG(MKPJIBBEJOG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MKPJIBBEJOG);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<NGHBEOKLMHA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public MKPJIBBEJOG Clone()
	{
		return new MKPJIBBEJOG(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(MKPJIBBEJOG FAGMGGJEEDO)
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
	public MKPJIBBEJOG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MKPJIBBEJOG FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
