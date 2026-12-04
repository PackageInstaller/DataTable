using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class ServiceUnitNonLevel : IReusableClass
{
	private TViewEntity _host;

	private CfgNonLevelServiceUnit _cfgUnit;

	public uint MaxStore => 200u;

	public void Init(TViewEntity host, int unitCid)
	{
		_host = host;
		_cfgUnit = TableCenter.nonLevelServiceUnit.Get(unitCid);
		if (_cfgUnit == null)
		{
			LogGame.LogError($"初始化主城服务错误：找不到NonLevelServiceUnit.Id: {unitCid}");
		}
	}

	public int Execute()
	{
		if (_cfgUnit == null)
		{
			return 0;
		}
		IGameplaySceneArea curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
		if (curSceneArea == null)
		{
			return 0;
		}
		if (curSceneArea.CheckCondition(_cfgUnit.ExecCondition, _host).Item1)
		{
			return _cfgUnit.MetExecution.Count;
		}
		return _cfgUnit.UnmetExecution.Count;
	}

	public void OnReset()
	{
		_host = null;
		_cfgUnit = null;
	}
}
