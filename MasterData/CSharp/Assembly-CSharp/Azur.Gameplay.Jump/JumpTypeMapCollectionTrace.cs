using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Map.BigMap.Module.Collection;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Jump;

public class JumpTypeMapCollectionTrace : JumpTypeBase
{
	private const string PAGE_BIG_MAP_NAME = "pageBigMap";

	public override DataConst.CommonJumpType jumpType => DataConst.CommonJumpType.MapCollectionTrace;

	public override bool Jump(TDCommonJump jumpCfg, JumpParamBase extraParam, bool ignoreProxyType)
	{
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(102))
		{
			return false;
		}
		int jumpId = jumpCfg.id;
		string pName = "pageBigMap";
		if (UIManager.GetPage(pName) != null)
		{
			OpenPageMapCollection(jumpId);
		}
		else
		{
			PageBigMapOptions pageBigMapOptions = ClassManager.Get<PageBigMapOptions>();
			pageBigMapOptions.openCallback = OnBigMapOpenCallBack;
			UIManager.Open(pName, pageBigMapOptions);
		}
		return true;
		void OnBigMapOpenCallBack()
		{
			TimerMgr.instance.Once(OnBigMapOpenTimerBack, 0.2f, "MapAnimWait");
		}
		void OnBigMapOpenTimerBack(float value)
		{
			OpenPageMapCollection(jumpId);
		}
	}

	private void OpenPageMapCollection(int jumpId)
	{
		TDCommonJump data = TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetData(jumpId);
		string text = "pageMapCollection";
		List<string> param = data.param;
		int result = 0;
		int result2 = 0;
		if (param != null && param.Count > 0)
		{
			int.TryParse(param.get_Item(0), out result);
			if (param.Count >= 2)
			{
				int.TryParse(param.get_Item(1), out result2);
			}
		}
		PageMapCollectionOptions pageMapCollectionOptions = ClassManager.Get<PageMapCollectionOptions>();
		pageMapCollectionOptions.sceneId = AzurWorld.Instance.CurWorldId;
		pageMapCollectionOptions.jumpTabId = result;
		pageMapCollectionOptions.jumpTarget = result2;
		if (UIManager.GetPage(text) != null)
		{
			UIManager.BackToPage(text, pageMapCollectionOptions);
		}
		else
		{
			UIManager.Open(text, pageMapCollectionOptions);
		}
	}
}
