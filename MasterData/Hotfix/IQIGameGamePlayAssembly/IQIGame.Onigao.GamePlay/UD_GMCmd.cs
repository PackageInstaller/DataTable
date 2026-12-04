using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class UD_GMCmd : IReusableClass
{
	public int cid { get; private set; }

	public string cmdValue { get; private set; }

	public CfgGmCmd cfgCmd { get; private set; }

	public string name { get; private set; }

	public string cmd => cfgCmd.Cmd;

	public uint MaxStore => 10u;

	public UD_GMCmd Sync(CfgGmCmd cfgData, string cmdValue = null, string name = null, int cid = 0)
	{
		cfgCmd = cfgData;
		this.cmdValue = cmdValue ?? cfgCmd.DefaultParam;
		this.name = name ?? cfgCmd.Name;
		this.cid = ((cid == 0) ? cfgCmd.Id : cid);
		return this;
	}

	public bool IsContains(string filter)
	{
		if (string.IsNullOrEmpty(filter))
		{
			return false;
		}
		if (cid.ToString().Contains(filter))
		{
			return true;
		}
		if (name.Contains(filter))
		{
			return true;
		}
		if (cmd.Contains(filter))
		{
			return true;
		}
		return false;
	}

	public void Clear()
	{
		cid = 0;
		cfgCmd = null;
		cmdValue = null;
		name = null;
	}

	public void OnReset()
	{
		Clear();
	}

	public void Put2Pool()
	{
		ClassPool.Put(this);
	}

	public static UD_GMCmd NewFromPool()
	{
		return ClassPool<UD_GMCmd>.Get();
	}
}
