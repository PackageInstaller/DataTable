using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using HT.Framework;
using UnityEngine;

public class DMMADHLIJON
{
	private Dictionary<Type, Type> HNJGHKNGEFN = new Dictionary<Type, Type>();

	public KKJLBKHHMKJ LHHPFCPHEMM;

	[CompilerGenerated]
	private EDGEICKCMLA ONCGPEKGBFC__BackingField;

	public EDGEICKCMLA JOMCFOGAKJM
	{
		[CompilerGenerated]
		get
		{
			return ONCGPEKGBFC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ONCGPEKGBFC__BackingField = value;
		}
	}

	public DMMADHLIJON()
	{
		Type typeFromHandle = typeof(EDGEICKCMLA);
		List<Type> list = MKMJBDFNACA.CFNACJKIFJE();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).IsSubclassOf(typeFromHandle))
			{
				LEOAGHJNHIB customAttribute = list.get_Item(i).GetCustomAttribute<LEOAGHJNHIB>();
				if (customAttribute != null)
				{
					HNJGHKNGEFN.Add(customAttribute.HMANFAKHFAB, list.get_Item(i));
				}
			}
		}
	}

	public void KMLHPPAKNHP<T>(Transform PPJGFEAOAKE) where T : Component
	{
		KKJLBKHHMKJ kKJLBKHHMKJ = Gf2DebugManager.NEHNHKGKEHF.debugPool.JCOAMEFCCJG<KKJLBKHHMKJ>();
		kKJLBKHHMKJ.KKGEHCPMFDC = PPJGFEAOAKE.gameObject;
		kKJLBKHHMKJ.MOLMKCBPIAH = PPJGFEAOAKE.gameObject.name;
		kKJLBKHHMKJ.MPGDGALNHOB = LayerMask.LayerToName(PPJGFEAOAKE.gameObject.layer);
		kKJLBKHHMKJ.MJKGBIBNEHC = null;
		LHHPFCPHEMM = kKJLBKHHMKJ;
		if (JOMCFOGAKJM != null)
		{
			Gf2DebugManager.NEHNHKGKEHF.debugPool.GCKELGPBNCK(JOMCFOGAKJM);
			JOMCFOGAKJM = null;
		}
		Type typeFromHandle = typeof(T);
		T componentInChildren = PPJGFEAOAKE.gameObject.GetComponentInChildren<T>();
		JOMCFOGAKJM = Gf2DebugManager.NEHNHKGKEHF.debugPool.JCOAMEFCCJG(HNJGHKNGEFN.get_Item(typeFromHandle)) as EDGEICKCMLA;
		JOMCFOGAKJM.KKGEHCPMFDC = componentInChildren;
		JOMCFOGAKJM.KEINKKPOJNL();
	}
}
