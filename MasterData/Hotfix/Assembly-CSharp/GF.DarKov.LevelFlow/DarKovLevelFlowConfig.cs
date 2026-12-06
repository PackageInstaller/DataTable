using UnityEngine;

namespace GF.DarKov.LevelFlow;

[CreateAssetMenu(fileName = "DarKovLevelFlow", menuName = "新暗区/关卡流程配置", order = 200)]
public sealed class DarKovLevelFlowConfig : ScriptableObject
{
	[Header("流程内容。编号即资产文件名")]
	public DarKovLevelFlowData flow = new DarKovLevelFlowData();

	public static DarKovLevelFlowConfig HCNACLAIJAB(uint MOFINOEMDNB)
	{
		if (MOFINOEMDNB == 0)
		{
			return null;
		}
		string text = FFHMEDHDOCG.PBBFDIHFMEE(MOFINOEMDNB);
		DarKovLevelFlowConfig darKovLevelFlowConfig = PBBDCHLHEGL.EOOJPPCBNLE<DarKovLevelFlowConfig>(text);
		if (darKovLevelFlowConfig == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[LevelFlow] config not found flowId={MOFINOEMDNB} path={text}");
			return null;
		}
		if (darKovLevelFlowConfig.flow != null && darKovLevelFlowConfig.flow.flowId != MOFINOEMDNB)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[LevelFlow] config id mismatch path={text} inner={darKovLevelFlowConfig.flow.flowId}");
		}
		return darKovLevelFlowConfig;
	}

	public DarKovLevelFlowData KCBJBMAKGMI()
	{
		return flow;
	}

	public static DarKovLevelFlowData OKJEDEBECBL(uint MOFINOEMDNB)
	{
		DarKovLevelFlowConfig darKovLevelFlowConfig = HCNACLAIJAB(MOFINOEMDNB);
		if (!(darKovLevelFlowConfig != null))
		{
			return null;
		}
		return darKovLevelFlowConfig.KCBJBMAKGMI();
	}
}
