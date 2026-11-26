using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudScanPetInfoComponent : HudSubBaseComponent, IUIEntity
{
	public LImage gradeBg;

	public LTextMeshProUGUI txt_grade_top;

	public LTextMeshProUGUI txt_grade_normal;

	public LImage icon_grade_rank;

	public LToggle toggle_isTop;

	private TableComponent<cellScanPetGene> m_list;

	private LuaTable m_petStore;

	private List<int> m_geneTplIds;

	private int gradeRank;

	private int scanlevel;

	private List<int> gradeBgIndex = new List<int> { 6, 6, 6, 5, 5, 4, 4, 3, 2, 1 };

	private BindDataComponent bind { get; set; }

	public IUIEntity parent { get; set; }

	public override void Init(HudSysView view)
	{
		base.Init(view);
		if (m_UserToken == null || !(m_UserToken is ScanPetInfoToken scanPetInfoToken))
		{
			return;
		}
		m_petStore = LuaShitManager.GetTable("L_PetStore");
		bind = UIEntityRegistry.CreateAndAddEntity<BindDataComponent, GameObject>(transform.gameObject, this);
		bind.Initialize(transform.gameObject);
		scanlevel = LuaShitManager.PetManager.DoFunc<int>("judgeShowScanPet");
		toggle_isTop.gameObject.SetActive(scanlevel > 1);
		if (scanlevel < 2)
		{
			return;
		}
		m_list = UIEntityRegistry.CreateAndAddEntity<TableComponent<cellScanPetGene>>(this);
		LList component = bind.GetComponent<LList>("geneList");
		m_geneTplIds = new List<int>();
		foreach (NewGeneInfo item in scanPetInfoToken.gene)
		{
			m_geneTplIds.Add((int)item.geneId);
		}
		component.onAddHandler = OnList_AddCell;
		component.onDeleteHandler = OnList_DeleteCell;
		component.totalCount = (int)((scanlevel > 2) ? scanPetInfoToken.geneSize : 0);
		component.ReloadData();
		gradeRank = ((scanPetInfoToken.grade != 0) ? m_petStore.DoFunc<int, int>("calGradeRank", (int)scanPetInfoToken.grade) : ((int)scanPetInfoToken.rank));
		TDPetGrade data = TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetData(gradeRank, showErrorTips: false);
		string path = $"UI/Atlas/PetScan/tex_starlink_lens_bg_pf0{gradeBgIndex.get_Item(gradeRank)}.png";
		gradeBg.LoadSprite(path);
		string path2 = ((data.gradeScore != null && data.gradeScore.Length != 0) ? data.gradeScore[0] : string.Empty);
		icon_grade_rank.LoadSprite(path2);
		txt_grade_normal.text = ((scanlevel > 4) ? scanPetInfoToken.grade.ToString() : "???");
		txt_grade_top.text = ((scanlevel > 4) ? scanPetInfoToken.grade.ToString() : "???");
		toggle_isTop.isOn = ((gradeRank == TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance().count) ? true : false);
	}

	private void OnList_AddCell(GameObject go, int index, bool isAnim)
	{
		if (scanlevel > 2)
		{
			cellScanPetGene cellScanPetGene2 = m_list.Spawn(go, index);
			int rarity = 0;
			if (m_geneTplIds.Count > index && m_geneTplIds.get_Item(index) > 0 && scanlevel > 3)
			{
				rarity = TDBaseTable<TDPetDnaTable, TDPetDna, int>.GetData(m_geneTplIds.get_Item(index)).rarity;
			}
			cellScanPetGene2.Refresh(rarity);
		}
	}

	private void OnList_DeleteCell(GameObject go, int index, bool isAnim)
	{
		m_list.Despawn(index);
	}

	public override void Reset2Cache()
	{
		m_View = null;
		bind.OnReset();
		UIEntityRegistry.ReleaseAndRemoveEntity(bind);
		UIEntityRegistry.ReleaseAndRemoveEntity(m_list);
	}
}
