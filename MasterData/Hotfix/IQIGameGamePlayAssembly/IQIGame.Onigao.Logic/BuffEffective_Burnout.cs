using System.Linq;

namespace IQIGame.Onigao.Logic;

public class BuffEffective_Burnout : BuffEffective
{
	protected override void OnActive(BuffEffectContext rContext, BuffEffectData rConfig, int nRuntimeParam)
	{
		base.OnActive(rContext, rConfig, nRuntimeParam);
		BuffComponent target = rContext.buff.target;
		BuffHandler buffHandler = null;
		for (int i = 0; i < target.buffList.Count; i++)
		{
			BuffHandler buffHandler2 = target.buffList.get_Item(i);
			if (buffHandler2.guid != 0 && buffHandler2.config.Tag.Contains(101))
			{
				buffHandler = buffHandler2;
				break;
			}
		}
		if (buffHandler != null)
		{
			int guid = buffHandler.guid;
			buffHandler.OnDot(EBuffDotTriggerType.All, notify: false);
			if (buffHandler.guid == guid)
			{
				target.Remove(buffHandler);
			}
		}
	}
}
