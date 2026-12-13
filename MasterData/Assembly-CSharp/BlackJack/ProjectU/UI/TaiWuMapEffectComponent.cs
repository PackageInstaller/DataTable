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

	public void RefreshEffects(int _1)
	{
		if (!(Owner == null) && _1 > 0)
		{
			RefreshEffects(Owner.GetMapComponent<TaiWuMapLoaderComponent>()?.GetLoadedRuntime(_1));
		}
	}

	private static void RefreshEffects(TaiWuMapLoadedRuntime _1)
	{
		if (_1 == null || _1.LoadedRoot == null || _1.MapConfig == null)
		{
			return;
		}
		for (int i = 0; i < _1.MapConfig.EffectIds.Count; i++)
		{
			ConfigDataTaiWuLinkageMapEffectClientInfo configDataTaiWuLinkageMapEffectClientInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuLinkageMapEffectClientInfo(_1.MapConfig.EffectIds.get_Item(i));
			if (configDataTaiWuLinkageMapEffectClientInfo != null && !string.IsNullOrEmpty(configDataTaiWuLinkageMapEffectClientInfo.EffectNodePath))
			{
				Transform transform = TaiWuUnrealSeaUIUtility.FindChildByPath(_1.LoadedRoot.transform, configDataTaiWuLinkageMapEffectClientInfo.EffectNodePath);
				if (!(transform == null))
				{
					bool flag = configDataTaiWuLinkageMapEffectClientInfo.ShowCond == null || configDataTaiWuLinkageMapEffectClientInfo.ShowCond.Count == 0 || IsConditionsMatch(configDataTaiWuLinkageMapEffectClientInfo.ShowCond);
					bool flag2 = configDataTaiWuLinkageMapEffectClientInfo.HideCond != null && configDataTaiWuLinkageMapEffectClientInfo.HideCond.Count != 0 && IsConditionsMatch(configDataTaiWuLinkageMapEffectClientInfo.HideCond);
					SetEffectVisible(transform.gameObject, flag && !flag2);
				}
			}
		}
	}

	private static bool IsConditionsMatch(RepeatedField<ConditionInfo> _1)
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return false;
		}
		int _2;
		return GameStaticVar.gamePlayer._0024kkD(_1, out _2);
	}

	private static void SetEffectVisible(GameObject _1, bool _1)
	{
		if (!(_1 == null))
		{
			CommonUIStateController component = _1.GetComponent<CommonUIStateController>();
			if (_1)
			{
				_1.SetActiveSafely(_1: true);
				TaiWuUnrealSeaUIUtility.SetState(component, "Show");
			}
			else if (component != null && component.GetUIStateDescByName("Hide") != null)
			{
				_1.SetActiveSafely(_1: true);
				component.SetToUIStateExtra("Hide");
			}
			else
			{
				_1.SetActiveSafely(_1: false);
			}
		}
	}
}
