using System;
using System.Collections.Generic;
using LogEngine;

public class GMHBLMIOKPD
{
	private Dictionary<Type, KNHNGACMKLL> NEKKIPPOBPN;

	private LLLAEFENGBB DOOKDDOEPED;

	private KNHNGACMKLL MOFPJJDMELH;

	private List<KNHNGACMKLL> GKPHEECMDDL = new List<KNHNGACMKLL>();

	private bool FADECPJNGGL;

	public void LABAFKHCGAB<TState>() where TState : KNHNGACMKLL
	{
		Type typeFromHandle = typeof(TState);
		if (NEKKIPPOBPN.TryGetValue(typeFromHandle, out var value) && GKPHEECMDDL.Contains(value))
		{
			LoggerHelper.Info("[GuildWar]Active State: " + typeFromHandle.Name);
			GKPHEECMDDL.Remove(value);
			value.AJLIMIOCPGD();
		}
	}

	public void OBOONDNMPED<TState, TData>(TData DMLAAAJAFLL) where TState : global::LPKNAOGAHDN<TData>, new()
	{
		Type typeFromHandle = typeof(TState);
		if (FADECPJNGGL)
		{
			LoggerHelper.Error("[GuildWar]正在执行状态切换逻辑，不能再进行新的状态切换");
			return;
		}
		FADECPJNGGL = true;
		if (MOFPJJDMELH != null)
		{
			LoggerHelper.Info("[GuildWar]Exist State: " + MOFPJJDMELH.GetType().Name);
			MOFPJJDMELH.AJLIMIOCPGD();
			MOFPJJDMELH = null;
		}
		TState val;
		if (NEKKIPPOBPN.ContainsKey(typeFromHandle))
		{
			val = NEKKIPPOBPN.get_Item(typeFromHandle) as TState;
		}
		else
		{
			val = new TState();
			val.LPGHBBNLIFA(this, DOOKDDOEPED);
			NEKKIPPOBPN.Add(typeFromHandle, val);
		}
		MOFPJJDMELH = val;
		LoggerHelper.Info("[GuildWar]Enter State: " + typeFromHandle.Name);
		val.OALDFGABMCP(DMLAAAJAFLL);
		FADECPJNGGL = false;
	}

	public void OBOONDNMPED<TState>() where TState : global::LPKNAOGAHDN<HGOPGMBHKEE>, new()
	{
		if (!(MOFPJJDMELH is TState))
		{
			OBOONDNMPED<TState, HGOPGMBHKEE>(default);
		}
	}

	public void CDDHONHLOCA<TState>() where TState : global::LPKNAOGAHDN<HGOPGMBHKEE>, new()
	{
		Type typeFromHandle = typeof(TState);
		TState val;
		if (NEKKIPPOBPN.ContainsKey(typeFromHandle))
		{
			val = NEKKIPPOBPN.get_Item(typeFromHandle) as TState;
		}
		else
		{
			val = new TState();
			val.LPGHBBNLIFA(this, DOOKDDOEPED);
			NEKKIPPOBPN.Add(typeFromHandle, val);
		}
		LoggerHelper.Info("[GuildWar]Active State: " + typeFromHandle.Name);
		if (!GKPHEECMDDL.Contains(val))
		{
			val.OALDFGABMCP(default);
			GKPHEECMDDL.Add(val);
		}
	}

	public bool KOEDKFFPOIJ<T>() where T : KNHNGACMKLL
	{
		if (MOFPJJDMELH is T)
		{
			return true;
		}
		Type typeFromHandle = typeof(T);
		if (NEKKIPPOBPN.TryGetValue(typeFromHandle, out var value))
		{
			return GKPHEECMDDL.Contains(value);
		}
		return false;
	}

	public bool CFDOAINLGKB<TState>(out TState DCNCKLOKFJM) where TState : KNHNGACMKLL
	{
		Type typeFromHandle = typeof(TState);
		DCNCKLOKFJM = default;
		if (NEKKIPPOBPN.TryGetValue(typeFromHandle, out var value))
		{
			DCNCKLOKFJM = (TState)value;
			return true;
		}
		return false;
	}

	public void LPGHBBNLIFA(LLLAEFENGBB DOOKDDOEPED)
	{
		this.DOOKDDOEPED = DOOKDDOEPED;
		NEKKIPPOBPN = new Dictionary<Type, KNHNGACMKLL>();
	}

	public void Update(float PHLIBECGKMO)
	{
		if (MOFPJJDMELH != null)
		{
			MOFPJJDMELH.Update(PHLIBECGKMO);
		}
		for (int i = 0; i < GKPHEECMDDL.Count; i++)
		{
			GKPHEECMDDL.get_Item(i).Update(PHLIBECGKMO);
		}
	}

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<Type, KNHNGACMKLL> item in NEKKIPPOBPN)
		{
			item.Value.GCOIBHGFMOC();
		}
		NEKKIPPOBPN.Clear();
	}

	public void CDDHONHLOCA<TState, TData>(TData DMLAAAJAFLL) where TState : global::LPKNAOGAHDN<TData>, new()
	{
		Type typeFromHandle = typeof(TState);
		TState val;
		if (NEKKIPPOBPN.ContainsKey(typeFromHandle))
		{
			val = NEKKIPPOBPN.get_Item(typeFromHandle) as TState;
		}
		else
		{
			val = new TState();
			val.LPGHBBNLIFA(this, DOOKDDOEPED);
			NEKKIPPOBPN.Add(typeFromHandle, val);
		}
		LoggerHelper.Info("[GuildWar]Active State: " + typeFromHandle.Name);
		if (GKPHEECMDDL.Contains(val))
		{
			val.AJLIMIOCPGD();
			val.OALDFGABMCP(DMLAAAJAFLL);
		}
		else
		{
			val.OALDFGABMCP(DMLAAAJAFLL);
			GKPHEECMDDL.Add(val);
		}
	}
}
