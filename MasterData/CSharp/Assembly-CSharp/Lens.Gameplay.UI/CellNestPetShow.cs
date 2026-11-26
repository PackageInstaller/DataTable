using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellNestPetShow : UIModule
{
	private class CellNestGeneData : IClass
	{
		public int lv;

		public ulong guid;

		public List<CNewGeneInfo> gene_infos;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
		}
	}

	private const string TXT_NAME = "Txt_Name";

	private const string TXT_CONTENT = "Txt_Content";

	private const string PIXEL = "Pixel";

	private const string RECT_CELL_PIXEL = "rectCellPixel";

	private const string GO_BG_SHOW = "goBgShow";

	private const string GO_GENE = "goGene";

	private const string GO_FX = "goFx";

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtContent;

	private GameObjectBinderWrapBool m_pixel;

	private RectTransformBinderWrapVector2 m_rectCellPixel;

	private GameObjectBinderWrapBool m_goBgShow;

	private GameObjectBinderWrapBool m_goGene;

	private GameObjectBinderWrapBool m_goFx;

	private const string ANIM_NEST_KIBO = "anim_nestKibo";

	private const string CELL_PET_GET_GENE_1 = "cellPetGetGene_1";

	private const string CELL_PET_GET_GENE_2 = "cellPetGetGene_2";

	private const string CELL_PET_GET_GENE_3 = "cellPetGetGene_3";

	private const string CELL_PET_GET_GENE_4 = "cellPetGetGene_4";

	private Animation m_animNestKibo;

	private RectTransform m_cellPetGetGene1;

	private RectTransform m_cellPetGetGene2;

	private RectTransform m_cellPetGetGene3;

	private RectTransform m_cellPetGetGene4;

	private CellPixelPet m_CellPixelPet = new CellPixelPet();

	private List<CellPetGetGene> m_CellPetGetGene = new List<CellPetGetGene>();

	private readonly List<string> m_CellPetGetGeneNames = new List<string> { "cellPetGetGene_1", "cellPetGetGene_2", "cellPetGetGene_3", "cellPetGetGene_4" };

	private Action<int, LuaTable> m_OnShow;

	private LuaTable m_GeneList;

	private int m_pos;

	private Vector2 m_posCatched = new Vector2(-7.59668f, 54.96027f);

	private Vector2 m_posCatching = new Vector2(23.2f, 39.5f);

	public override void BindComponent()
	{
		base.BindComponent();
		m_animNestKibo = bind.GetComponent<Animation>("anim_nestKibo");
		m_cellPetGetGene1 = bind.GetComponent<RectTransform>("cellPetGetGene_1");
		m_cellPetGetGene2 = bind.GetComponent<RectTransform>("cellPetGetGene_2");
		m_cellPetGetGene3 = bind.GetComponent<RectTransform>("cellPetGetGene_3");
		m_cellPetGetGene4 = bind.GetComponent<RectTransform>("cellPetGetGene_4");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("Txt_Name", bind);
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("Txt_Content", bind);
		m_pixel = new GameObjectBinderWrapBool("Pixel", bind);
		m_rectCellPixel = new RectTransformBinderWrapVector2("rectCellPixel", bind);
		m_goBgShow = new GameObjectBinderWrapBool("goBgShow", bind);
		m_goGene = new GameObjectBinderWrapBool("goGene", bind);
		m_goFx = new GameObjectBinderWrapBool("goFx", bind);
	}

	public override void Created()
	{
		Builder();
	}

	public override void Destroy()
	{
		base.Destroy();
		Clear();
	}

	public void Init(int pos, string Name, string Content, PetData petData, bool isSelf, Action<int, LuaTable> onShow)
	{
		m_pos = pos;
		SetName(Name);
		m_OnShow = onShow;
		m_goFx.Value = isSelf;
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		if (petData == null)
		{
			if (!string.IsNullOrEmpty(Content))
			{
				SetContent(Content);
			}
			SetContentVisible(visible: true);
			SetBgShowVisible(visible: false);
			SetGeneVisible(visible: false);
			LuaManager.GetLuaEnv().NewTable();
			int basePetId = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(AzurWorld.NestCoopKiboDuelMgr.GetCurrentLevel()).enemyID).GetBasePetId();
			m_CellPixelPet?.SetPetDataContent(0uL, luaTable);
			m_CellPixelPet?.SetCatchingPet(isCatching: true, (ulong)basePetId);
			m_rectCellPixel.Value = m_posCatching;
			return;
		}
		SetContentVisible(visible: false);
		SetBgShowVisible(visible: true);
		SetGeneVisible(visible: true);
		LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
		luaTable2.Set("guid", petData.guid);
		luaTable2.Set("id", petData.configId);
		luaTable2.Set("rank", petData.rank);
		luaTable2.Set("rank", petData.rank);
		luaTable2.Set("lv", petData.lv);
		luaTable2.Set("grade", petData.grade);
		luaTable2.Set("grade", petData.grade);
		luaTable2.Set("color", petData.color);
		luaTable2.Set("special", petData.special);
		luaTable.Set("petInfo", luaTable2);
		m_CellPixelPet?.SetPetDataContent(petData.guid, luaTable);
		m_CellPixelPet?.SetCatchingPet(isCatching: false, 0uL);
		m_rectCellPixel.Value = m_posCatched;
		LuaTable luaTable3 = LuaManager.GetLuaEnv().NewTable();
		luaTable3.Set("lv", petData.lv);
		luaTable3.Set("guid", petData.guid);
		luaTable3.Set("gene_infos", petData.geneInfos);
		m_GeneList = LuaShitManager.L_PetStore.DoFunc<LuaTable, LuaTable>("getGenePetSkills", luaTable3);
		for (int i = 0; i < m_CellPetGetGene.Count; i++)
		{
			CellPetGetGene cellPetGetGene = m_CellPetGetGene.get_Item(i);
			LuaTable luaTable4 = LuaShitManager.L_PetStore.DoFunc<LuaTable, int, LuaTable>("getDataByGuid", m_GeneList, i + 1);
			if (luaTable4 != null)
			{
				string skillName = luaTable4.Get<string>("skillName");
				int geneId = luaTable4.Get<int>("geneId");
				int rarity = luaTable4.Get<int>("rarity");
				cellPetGetGene.Init(skillName, geneId, rarity);
				cellPetGetGene.AddAction(ShowPage);
			}
		}
	}

	public void ShowPage()
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		for (int i = 0; i < m_CellPetGetGene.Count; i++)
		{
			LuaTable value = LuaShitManager.L_PetStore.DoFunc<LuaTable, int, LuaTable>("getDataByGuid", m_GeneList, i + 1);
			luaTable.Set(i + 1, value);
		}
		m_OnShow?.Invoke(m_pos, luaTable);
	}

	private void SetName(string name)
	{
		LTextMeshProUGUI lTextMeshProUGUI = bind.Get<LTextMeshProUGUI>("Txt_Name");
		if (lTextMeshProUGUI != null)
		{
			lTextMeshProUGUI.SetText(name);
		}
	}

	private void SetContent(string content)
	{
		LTextMeshProUGUI lTextMeshProUGUI = bind.Get<LTextMeshProUGUI>("Txt_Content");
		if (lTextMeshProUGUI != null)
		{
			lTextMeshProUGUI.text = content;
		}
	}

	private void SetCatchting(bool isCatchting)
	{
	}

	private void SetContentVisible(bool visible)
	{
		LTextMeshProUGUI lTextMeshProUGUI = bind.Get<LTextMeshProUGUI>("Txt_Content");
		if (lTextMeshProUGUI != null)
		{
			lTextMeshProUGUI.gameObject.SetActive(visible);
		}
	}

	private void SetBgShowVisible(bool visible)
	{
		m_goBgShow.Value = visible;
	}

	private void SetGeneVisible(bool visible)
	{
		m_goGene.Value = visible;
	}

	public void PlayInAnim()
	{
		m_animNestKibo.Play("anim_nest_settlement_kiboitem_in");
	}

	private void Builder()
	{
		m_CellPixelPet = UIEntityRegistry.CreateAndAddEntity<CellPixelPet, GameObject>(bind.Get<GameObject>("Pixel"), this);
		if (m_CellPixelPet == null)
		{
			MJLog.LogError("CellPixelPet is null", ELogModule.MultiNest);
		}
		m_CellPetGetGene.Clear();
		foreach (string cellPetGetGeneName in m_CellPetGetGeneNames)
		{
			CellPetGetGene item = UIEntityRegistry.CreateAndAddEntity<CellPetGetGene, GameObject>(bind.GetComponent<RectTransform>(cellPetGetGeneName)?.gameObject, this);
			if (m_CellPixelPet == null)
			{
				MJLog.LogError("cellPetGetGene is null {0}", cellPetGetGeneName, ELogModule.MultiNest);
			}
			m_CellPetGetGene.Add(item);
		}
	}

	private void Clear()
	{
		UIEntityRegistry.ReleaseAndRemoveEntity(m_CellPixelPet);
		m_CellPixelPet = null;
		foreach (CellPetGetGene item in m_CellPetGetGene)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(item);
		}
		m_CellPetGetGene.Clear();
	}
}
