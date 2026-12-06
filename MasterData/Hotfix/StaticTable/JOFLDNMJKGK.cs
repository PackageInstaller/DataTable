using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JOFLDNMJKGK : global::LINLNMOMNGG<EJNIMGOPKGL>, IMessage<JOFLDNMJKGK>, IMessage, IEquatable<JOFLDNMJKGK>, IDeepCloneable<JOFLDNMJKGK>
{
	private static readonly MessageParser<JOFLDNMJKGK> MMNJJHHIGGP = new MessageParser<JOFLDNMJKGK>(() => new JOFLDNMJKGK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EJNIMGOPKGL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EJNIMGOPKGL.IDHIIDONIOL);

	private readonly RepeatedField<EJNIMGOPKGL> LOMMLHFDEBO = new RepeatedField<EJNIMGOPKGL>();

	[DebuggerNonUserCode]
	public static MessageParser<JOFLDNMJKGK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunWeaponReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EJNIMGOPKGL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JOFLDNMJKGK Clone()
	{
		return new JOFLDNMJKGK(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public JOFLDNMJKGK(JOFLDNMJKGK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(JOFLDNMJKGK FAGMGGJEEDO)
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

	public override RepeatedField<EJNIMGOPKGL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public JOFLDNMJKGK()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JOFLDNMJKGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JOFLDNMJKGK);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
