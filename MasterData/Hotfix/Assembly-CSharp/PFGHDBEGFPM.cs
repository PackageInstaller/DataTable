using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov.ECS;
using LogEngine;
using UnityEngine;

public sealed class PFGHDBEGFPM
{
	[CompilerGenerated]
	private string OOKBHNHKFFN__BackingField;

	private Dictionary<Type, UnityEngine.Object> ELPCHDDGFPI = new Dictionary<Type, UnityEngine.Object>(10);

	private readonly DarKovEntityMono NMMILDIJDLE;

	[CompilerGenerated]
	private ONLHGOEEJGA JJHDIEMCMGF__BackingField;

	public string MOLMKCBPIAH
	{
		[CompilerGenerated]
		get
		{
			return OOKBHNHKFFN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OOKBHNHKFFN__BackingField = value;
		}
	}

	public ONLHGOEEJGA MFECFGGGIGI
	{
		[CompilerGenerated]
		get
		{
			return JJHDIEMCMGF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JJHDIEMCMGF__BackingField = value;
		}
	}

	public GameObject LLJMDMEOLKJ => NMMILDIJDLE.gameObject;

	public bool CIDMEPDFGNC<T>(out T EAPNOODLPDG) where T : UnityEngine.Object
	{
		Type typeFromHandle = typeof(T);
		if (ELPCHDDGFPI.TryGetValue(typeFromHandle, out var value))
		{
			EAPNOODLPDG = value as T;
			return true;
		}
		if (null == LLJMDMEOLKJ)
		{
			EAPNOODLPDG = null;
			return false;
		}
		bool flag = LLJMDMEOLKJ.TryGetComponent<T>(out EAPNOODLPDG);
		if (flag)
		{
			ELPCHDDGFPI.Add(typeFromHandle, EAPNOODLPDG);
		}
		return flag;
	}

	public T HFDJAMHIMAA<T>(bool GFAMPEJGMOO = false) where T : UnityEngine.Object
	{
		if (CIDMEPDFGNC<T>(out var EAPNOODLPDG))
		{
			return EAPNOODLPDG;
		}
		if (!GFAMPEJGMOO)
		{
			LoggerHelper.Error($"Name = {MOLMKCBPIAH} 无法找到组件 Type= {typeof(T)}");
		}
		return null;
	}

	public void KDNGOJBGBPC(ONLHGOEEJGA MHIOGFFOLIM)
	{
		MOLMKCBPIAH = MHIOGFFOLIM.OIHEGFCFBPG;
		MFECFGGGIGI = MHIOGFFOLIM;
	}

	public PFGHDBEGFPM(DarKovEntityMono NMMILDIJDLE)
	{
		this.NMMILDIJDLE = NMMILDIJDLE;
	}
}
