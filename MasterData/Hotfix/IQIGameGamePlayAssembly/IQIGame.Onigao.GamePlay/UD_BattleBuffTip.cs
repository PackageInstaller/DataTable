using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_BattleBuffTip : UIBaseData
{
	public int targetGuid;

	public int spBuff = -1;

	public List<(int buffGuid, int previewCid)> buffs = new List<(int, int)>();

	public override void OnPoolReset()
	{
		targetGuid = 0;
		spBuff = -1;
		buffs.Clear();
	}

	public static UD_BattleBuffTip Create(int targetGuid, List<BuffView> buffs, int spBuff = -1)
	{
		UD_BattleBuffTip uD_BattleBuffTip = ClassPool<UD_BattleBuffTip>.Get();
		uD_BattleBuffTip.targetGuid = targetGuid;
		uD_BattleBuffTip.spBuff = spBuff;
		foreach (BuffView buff in buffs)
		{
			if (buff.visible && (spBuff < 0 || buff.isSpBuff == (spBuff == 1)))
			{
				uD_BattleBuffTip.buffs.Add((buff.guid != 0) ? (buff.guid, 0) : (0, buff.buffID));
			}
		}
		return uD_BattleBuffTip;
	}
}
