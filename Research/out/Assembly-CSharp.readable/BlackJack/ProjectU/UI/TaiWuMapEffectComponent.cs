using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TaiWuMapEffectComponent : TaiWuMapComponentBase
{
	public void RefreshEffects()
	{
		if (!(Owner == null))
		{
			RefreshEffects(Owner.CurrentMapId);
		}
	}

	public void RefreshEffects(int p1)
	{
		if (!(Owner == null) && p1 > 0)
		{
			RefreshEffects(Owner.GetMapComponent<TaiWuMapLoaderComponent>()?.GetLoadedRuntime(p1));
		}
	}

	private static void RefreshEffects(TaiWuMapLoadedRuntime p1)
	{
		if (p1 == null || p1.LoadedRoot == null || p1.MapConfig == null)
		{
			return;
		}
		for (int i = 0; i < p1.MapConfig.EffectIds.Count; i++)
		{
			ConfigDataTaiWuLinkageMapEffectClientInfo configDataTaiWuLinkageMapEffectClientInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuLinkageMapEffectClientInfo(p1.MapConfig.EffectIds.get_Item(i));
			if (configDataTaiWuLinkageMapEffectClientInfo != null && !string.IsNullOrEmpty(configDataTaiWuLinkageMapEffectClientInfo.EffectNodePath))
			{
				Transform transform = TaiWuUnrealSeaUIUtility.FindChildByPath(p1.LoadedRoot.transform, configDataTaiWuLinkageMapEffectClientInfo.EffectNodePath);
				if (!(transform == null))
				{
					bool flag = configDataTaiWuLinkageMapEffectClientInfo.ShowCond == null || configDataTaiWuLinkageMapEffectClientInfo.ShowCond.Count == 0 || IsConditionsMatch(configDataTaiWuLinkageMapEffectClientInfo.ShowCond);
					bool flag2 = configDataTaiWuLinkageMapEffectClientInfo.HideCond != null && configDataTaiWuLinkageMapEffectClientInfo.HideCond.Count != 0 && IsConditionsMatch(configDataTaiWuLinkageMapEffectClientInfo.HideCond);
					SetEffectVisible(transform.gameObject, flag && !flag2);
				}
			}
		}
	}

	private static bool IsConditionsMatch(RepeatedField<ConditionInfo> p1)
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return false;
		}
		int p2;
		return GameStaticVar.gamePlayer._0024cQD(p1, out p2);
	}

	private static void SetEffectVisible(GameObject p1, bool p2)
	{
		if (!(p1 == null))
		{
			CommonUIStateController component = p1.GetComponent<CommonUIStateController>();
			if (p2)
			{
				p1.SetActiveSafely(p2: true);
				TaiWuUnrealSeaUIUtility.SetState(component, "Show");
			}
			else if (component != null && component.GetUIStateDescByName("Hide") != null)
			{
				p1.SetActiveSafely(p2: true);
				component.SetToUIStateExtra("Hide");
			}
			else
			{
				p1.SetActiveSafely(p2: false);
			}
		}
	}
}
