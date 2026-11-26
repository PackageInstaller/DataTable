using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Name("检查Hero是否在可反击范围内", 0)]
[Description("检查Hero是否在可反击范围内 默认判断和特效[pre_boss_attackhint_1]的距离")]
public class CheckHeroCanCounter : ConditionTask
{
	private const string DefaultEffectName = "pre_boss_attackhint_1";

	public BBParameter<EntityWrap> Hero;

	public BBParameter<string> EffectName;

	public BBParameter<float> Distance;

	private string _effectPath;

	protected override string info => "检查Hero是否在可反击范围内";

	protected override string OnInit()
	{
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(string.IsNullOrEmpty(EffectName.value) ? "pre_boss_attackhint_1" : EffectName.value);
		if (mediaPack == null)
		{
			return null;
		}
		_effectPath = mediaPack.GetVfxPrefab(0);
		return base.OnInit();
	}

	protected override bool OnCheck()
	{
		if (!(Hero?.value.entity?.entity is HeroEntity heroEntity) || string.IsNullOrEmpty(_effectPath))
		{
			return false;
		}
		foreach (EffectPool value in EffectManager.dic.Values)
		{
			if (!value.effectPath.Equals(_effectPath))
			{
				continue;
			}
			foreach (EffectPool.EffectHandle @using in value.usingList)
			{
				if (@using.IsDone && !(Vector2.Distance(heroEntity.transform.position.ToVector2XZ(), @using.effectGo.transform.position.ToVector2XZ()) > Distance.value))
				{
					return true;
				}
			}
		}
		return false;
	}
}
