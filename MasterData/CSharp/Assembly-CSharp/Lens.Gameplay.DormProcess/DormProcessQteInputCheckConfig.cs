using System;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessQteInputCheckConfig
{
	public enum EInputCheckResult
	{
		Success,
		Fail
	}

	[Label("输入判定结果")]
	public EInputCheckResult result;
}
