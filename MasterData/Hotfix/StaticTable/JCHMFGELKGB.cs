using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JCHMFGELKGB : global::LINLNMOMNGG<HHHCLFCNNLL>, IMessage<JCHMFGELKGB>, IMessage, IEquatable<JCHMFGELKGB>, IDeepCloneable<JCHMFGELKGB>
{
	private static readonly MessageParser<JCHMFGELKGB> MMNJJHHIGGP = new MessageParser<JCHMFGELKGB>(() => new JCHMFGELKGB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HHHCLFCNNLL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HHHCLFCNNLL.IDHIIDONIOL);

	private readonly RepeatedField<HHHCLFCNNLL> LOMMLHFDEBO = new RepeatedField<HHHCLFCNNLL>();

	[DebuggerNonUserCode]
	public static MessageParser<JCHMFGELKGB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsSettingTagReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HHHCLFCNNLL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JCHMFGELKGB()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JCHMFGELKGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<HHHCLFCNNLL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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

	[DebuggerNonUserCode]
	public bool Equals(JCHMFGELKGB FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JCHMFGELKGB);
	}

	[DebuggerNonUserCode]
	public JCHMFGELKGB Clone()
	{
		return new JCHMFGELKGB(this);
	}

	[DebuggerNonUserCode]
	public JCHMFGELKGB(JCHMFGELKGB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
