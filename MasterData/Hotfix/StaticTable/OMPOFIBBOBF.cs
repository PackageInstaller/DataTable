using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OMPOFIBBOBF : global::LINLNMOMNGG<EGEBICHCFIF>, IMessage<OMPOFIBBOBF>, IMessage, IEquatable<OMPOFIBBOBF>, IDeepCloneable<OMPOFIBBOBF>
{
	private static readonly MessageParser<OMPOFIBBOBF> MMNJJHHIGGP = new MessageParser<OMPOFIBBOBF>(() => new OMPOFIBBOBF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EGEBICHCFIF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EGEBICHCFIF.IDHIIDONIOL);

	private readonly RepeatedField<EGEBICHCFIF> LOMMLHFDEBO = new RepeatedField<EGEBICHCFIF>();

	[DebuggerNonUserCode]
	public static MessageParser<OMPOFIBBOBF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SettingConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EGEBICHCFIF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OMPOFIBBOBF(OMPOFIBBOBF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public OMPOFIBBOBF Clone()
	{
		return new OMPOFIBBOBF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OMPOFIBBOBF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public OMPOFIBBOBF()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OMPOFIBBOBF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<EGEBICHCFIF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public bool Equals(OMPOFIBBOBF FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
