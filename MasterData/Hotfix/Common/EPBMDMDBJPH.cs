using System;
using System.Collections.Generic;

internal struct EPBMDMDBJPH<TKey, TValue>(TKey JJHIEGJDPCP, TValue IMBDBDFDNLH) : IEquatable<global::EPBMDMDBJPH<TKey, TValue>>
{
	public readonly TKey OMLJOLDNBOE = JJHIEGJDPCP;

	public readonly TValue DNKINNAGKKE = IMBDBDFDNLH;

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is global::EPBMDMDBJPH<TKey, TValue> fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}

	public bool Equals(global::EPBMDMDBJPH<TKey, TValue> FAGMGGJEEDO)
	{
		return EqualityComparer<TKey>.Default.Equals(OMLJOLDNBOE, FAGMGGJEEDO.OMLJOLDNBOE);
	}

	public override int GetHashCode()
	{
		if (OMLJOLDNBOE == null)
		{
			return 0;
		}
		return OMLJOLDNBOE.GetHashCode();
	}
}
