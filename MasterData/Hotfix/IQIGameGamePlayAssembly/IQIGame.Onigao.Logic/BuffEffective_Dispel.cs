using System;
using System.Collections.Generic;
using System.Linq;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.Logic;

public class BuffEffective_Dispel : BuffEffective
{
	private class ConfigData : BuffEffectiveConfig
	{
		public int dispelCount;

		public int dispelTag;

		public override void OnReset()
		{
			base.OnReset();
			dispelCount = 0;
			dispelTag = 0;
		}
	}

	protected override void OnInitProperty(BuffEffectData rData, BuffComponent rTarget)
	{
		base.OnInitProperty(rData, rTarget);
		ConfigData configData = ClassPool.Get<ConfigData>();
		configData.dispelCount = rData.param.get_Item(0);
		if (rData.param.Count > 1)
		{
			configData.dispelTag = rData.param.get_Item(1);
		}
		rData.userData = configData;
	}

	protected override void OnActive(BuffEffectContext rContext, BuffEffectData rConfig, int nRuntimeParam)
	{
		base.OnActive(rContext, rConfig, nRuntimeParam);
		if (!(rConfig.userData is ConfigData { dispelCount: var dispelCount } configData))
		{
			return;
		}
		BuffComponent target = rContext.buff.target;
		int guid = target.unit.guid;
		BattleUpdateResultContrller resultCtrl = target.unit.battle.playCtrl.resultCtrl;
		List<(int, int)> list = ListPool<(int, int)>.Get();
		try
		{
			int num = 0;
			for (int i = 0; i < target.buffList.Count; i++)
			{
				if (num >= dispelCount)
				{
					break;
				}
				BuffHandler buffHandler = target.buffList.get_Item(i);
				if (buffHandler.guid != 0 && !buffHandler.config.NotDispel && buffHandler != rContext.buff && (configData.dispelTag <= 0 || buffHandler.config.Tag.Contains(configData.dispelTag)))
				{
					int num2 = Math.Min(buffHandler.stack, dispelCount - num);
					list.Add((buffHandler.guid, num2));
					num += num2;
				}
			}
			bool flag = false;
			foreach (var item in list)
			{
				if (item.Item2 > 0 && target.TryGet(item.Item1, out var buff) && buff.stack > 0)
				{
					target.Remove(buff, item.Item2);
					flag = true;
				}
			}
			if (flag)
			{
				resultCtrl.Add(BattleUpdateFactory.CreateUnitDispel(guid));
			}
		}
		finally
		{
			ListPool<(int, int)>.Put(list);
		}
	}
}
