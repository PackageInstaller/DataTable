using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleAreaLevelExpInfo : UIModule
{
	private const string TXT_EXP = "txtExpValue";

	private const string IMG_EXP_FILL = "sldExp";

	private LTextMeshProUGUIBinderWrap<string> m_txtExp;

	private LSliderBinderWrapFloat m_sliderExp;

	private GameObjectBinderWrapBool m_activeMax;

	private GameObjectBinderWrapBool m_activeFill;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtExp = new LTextMeshProUGUIBinderWrap<string>("txtExpValue", bind);
		m_sliderExp = new LSliderBinderWrapFloat("sldExp", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
	}

	public override void Created()
	{
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		if (bind != null)
		{
			Refresh();
		}
	}

	private void Refresh()
	{
		if (!(options is AreaLevelExpInfoOptions areaLevelExpInfoOptions))
		{
			return;
		}
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		int level = areaLevelExpInfoOptions.level;
		int areaType = areaLevelExpInfoOptions.areaType;
		int areaExp = store.GetAreaExp(areaType);
		int areaLevel = store.GetAreaLevel(areaType);
		int level2 = ((level == areaLevel + 1) ? areaLevel : Mathf.Max(1, level - 1));
		int maxExpOfKiboDuelAreaLevelTable = store.GetMaxExpOfKiboDuelAreaLevelTable(areaType, level2);
		List<int> kiboDuelAreaLevelIds = store.GetKiboDuelAreaLevelIds(areaType);
		int num = ((kiboDuelAreaLevelIds != null && kiboDuelAreaLevelIds.Count > 0) ? kiboDuelAreaLevelIds.get_Item(kiboDuelAreaLevelIds.Count - 1) : 0);
		TDKiboDuelAreaLevel kiboDuelArealLevelConfigByAreaTypeAndLevel = store.GetKiboDuelArealLevelConfigByAreaTypeAndLevel(areaType, areaLevel + 1);
		TDKiboDuelAreaLevel kiboDuelArealLevelConfigByAreaTypeAndLevel2 = store.GetKiboDuelArealLevelConfigByAreaTypeAndLevel(areaType, areaLevel + 2);
		bool flag = kiboDuelArealLevelConfigByAreaTypeAndLevel.rowOffset != 0 && kiboDuelArealLevelConfigByAreaTypeAndLevel2.rowOffset == 0;
		bool flag2 = maxExpOfKiboDuelAreaLevelTable > 0 && areaExp >= maxExpOfKiboDuelAreaLevelTable;
		if ((num > 0 && areaLevel >= num) || (flag & flag2))
		{
			m_txtExp.Value = "Max";
			m_sliderExp.Value = 1f;
			return;
		}
		if (!string.IsNullOrEmpty(areaLevelExpInfoOptions.expHexColor))
		{
			m_txtExp.Value = $"<color={areaLevelExpInfoOptions.expHexColor}>{areaExp}</color>/{maxExpOfKiboDuelAreaLevelTable}";
		}
		else
		{
			m_txtExp.Value = $"{areaExp}/{maxExpOfKiboDuelAreaLevelTable}";
		}
		m_sliderExp.Value = ((maxExpOfKiboDuelAreaLevelTable > 0) ? ((float)areaExp / (float)maxExpOfKiboDuelAreaLevelTable) : 0f);
	}
}
