using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellActivatedWildCollectionInfo : UIModule
{
	protected const string TXT_TYPE_NAME = "txtTypeName";

	protected const string TXT_NUM = "txtNum";

	protected const string ON_CLICK = "onClick";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTypeName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	private int cacheHomeCollectionId;

	private int cacheWildType;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTypeName = new LTextMeshProUGUIBinderWrap<string>("txtTypeName", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txtNum", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClick;
	}

	public void SetData(int index, int homeCollectionId, int wildType)
	{
		cacheHomeCollectionId = homeCollectionId;
		cacheWildType = wildType;
		TDHomeBuildingCollectionType data = TDBaseTable<TDHomeBuildingCollectionTypeTable, TDHomeBuildingCollectionType, int>.GetData(cacheWildType);
		m_txtTypeName.Value = data.name.value;
		HomeStoreModule_WorldCollect worldCollectModule = StoreManager.GetStore<HomeStore>().WorldCollectModule;
		int unlockedCountByType = worldCollectModule.GetUnlockedCountByType(cacheWildType);
		int totalCountByType = worldCollectModule.GetTotalCountByType(cacheWildType);
		string arg = GameUtil.FillColor($"/{totalCountByType}", "#b9a698");
		m_txtNum.Value = $"{unlockedCountByType}{arg}";
	}

	private void OnClick()
	{
		WildCollectionEffectsDetailOptions wildCollectionEffectsDetailOptions = ClassManager.Get<WildCollectionEffectsDetailOptions>();
		wildCollectionEffectsDetailOptions.homeCollectionId = cacheHomeCollectionId;
		wildCollectionEffectsDetailOptions.wildCollectionType = cacheWildType;
		UIManager.Open("pageWildCollectionEffectsDetail", wildCollectionEffectsDetailOptions);
	}
}
