using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.KiboDuel;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellPlayerPetStatistics : UIModule
{
	private string MODULEPETSTATISTICS = "modulePetStatistics";

	private string IMGPETHEAD = "img_petAvatar";

	private string TXTPETLEVEL = "txt_level";

	private string TXTPETNAME = "txt_petName";

	private string LISTTAG = "tagLayout";

	private string IMGPETELEMENT = "element";

	private ModulePetStatistics modulePetStatistics;

	private LImage imgPetHead;

	private LImage imgPetElement;

	private LTextMeshProUGUI txtPetLevel;

	private LTextMeshProUGUI txtPetName;

	private LList listTag;

	private PetStatisticsData statisticsData;

	private TableComponent<CellPetKiboDuelTag> tablePetKiboDuelTag;

	private List<int> tagIds = new List<int>();

	public override void Created()
	{
	}

	public override void BindComponent()
	{
		base.BindComponent();
		modulePetStatistics = AddModule<ModulePetStatistics, GameObject>(this, bind.GetComponent<RectTransform>("modulePetStatistics").gameObject);
		imgPetHead = bind.GetComponent<LImage>(IMGPETHEAD);
		imgPetElement = bind.GetComponent<LImage>(IMGPETELEMENT);
		txtPetLevel = bind.GetComponent<LTextMeshProUGUI>(TXTPETLEVEL);
		txtPetName = bind.GetComponent<LTextMeshProUGUI>(TXTPETNAME);
		listTag = bind.GetComponent<LList>(LISTTAG);
		tablePetKiboDuelTag = AddComponent<TableComponent<CellPetKiboDuelTag>>();
	}

	public void SetData(PetStatisticsData data)
	{
		statisticsData = data;
		modulePetStatistics.SetData(data);
		InitPetInfo();
	}

	private void InitPetInfo()
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(statisticsData.petConfigId);
		imgPetHead.LoadSprite(data.petIcon[0]);
		txtPetName.text = data.name.value;
		txtPetLevel.text = "lv." + statisticsData.level;
		TDElementType data2 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(data.element.get_Item(0));
		if (!(data2 == null))
		{
			imgPetElement.LoadSprite(data2.petElem[0]);
			tagIds = data.kiboDuelTag;
			List<int> kiboDuelTag = data.kiboDuelTag;
			listTag.totalCount = kiboDuelTag.Count;
			LList lList = listTag;
			lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddItem));
			listTag.ReloadData();
		}
	}

	private void OnAddItem(GameObject go, int index, bool isAnim)
	{
		if (index >= 0 && index < tagIds.Count)
		{
			int data = tagIds.get_Item(index);
			tablePetKiboDuelTag.Spawn(go, index).SetData(data);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		listTag.onAddHandler = null;
	}
}
