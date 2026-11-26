using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class FlymsgPetCatalog_CellGene : UIModule
{
	private class CellGeneItem
	{
		public CellPetGetGene m_CellPetGetGene;

		public LTextMeshProUGUI m_Txt;

		public GameObject m_Go;
	}

	private const string CellPetGetGene = "cellPetGetGene_";

	private const string TxtArticle = "txt_article_";

	private CellGeneItem[] m_Items = new CellGeneItem[4];

	public override void Created()
	{
		for (int i = 0; i < m_Items.Length; i++)
		{
			CellGeneItem cellGeneItem = new CellGeneItem();
			string key = string.Format("{0}{1}", "cellPetGetGene_", i);
			CellPetGetGene cellPetGetGene = (cellGeneItem.m_CellPetGetGene = UIEntityRegistry.CreateAndAddEntity<CellPetGetGene, GameObject>(bind.Get<UIBinding>(key).gameObject, this));
			cellGeneItem.m_Txt = bind.Get<LTextMeshProUGUI>(string.Format("{0}{1}", "txt_article_", i));
			cellGeneItem.m_Go = cellPetGetGene.gameObject.transform.parent.gameObject;
			m_Items[i] = cellGeneItem;
		}
	}

	public void SetData(PetData petData)
	{
		if (petData == null)
		{
			gameObject.SetActive(value: false);
			return;
		}
		gameObject.SetActive(value: true);
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("lv", petData.lv);
		luaTable.Set("guid", petData.guid);
		luaTable.Set("gene_infos", petData.geneInfos);
		LuaTable t = LuaShitManager.L_PetStore.DoFunc<LuaTable, LuaTable>("getGenePetSkills", luaTable);
		for (int i = 0; i < m_Items.Length; i++)
		{
			CellGeneItem cellGeneItem = m_Items[i];
			LuaTable luaTable2 = LuaShitManager.L_PetStore.DoFunc<LuaTable, int, LuaTable>("getDataByGuid", t, i + 1);
			if (luaTable2 != null)
			{
				string text = luaTable2.Get<string>("skillName");
				int geneId = luaTable2.Get<int>("geneId");
				int rarity = luaTable2.Get<int>("rarity");
				int genePos = luaTable2.SafeGet<int>("genePos");
				cellGeneItem.m_CellPetGetGene.Init(string.Empty, geneId, rarity, genePos);
				cellGeneItem.m_Txt.text = text;
				cellGeneItem.m_Go.SetActive(value: true);
			}
			else
			{
				cellGeneItem.m_Go.SetActive(value: false);
			}
		}
	}
}
