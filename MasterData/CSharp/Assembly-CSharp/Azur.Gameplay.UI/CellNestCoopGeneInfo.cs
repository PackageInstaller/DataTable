using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class CellNestCoopGeneInfo : UIModule
{
	private const string ON_CLICK = "ON_CLICK";

	private LButtonBinderWrap<UnityAction> m_onClick;

	private const string CELL_PET_NEW_GENE = "cellPetNewGene";

	private RectTransform m_cellPetNewGene;

	public TableComponent<CellPetNewGene> tableComponent_CellPetNewGene;

	public CellPetNewGene cellPetNewGene;

	private int skillId = -1;

	private int cellIndex;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellPetNewGene = bind.GetComponent<RectTransform>("cellPetNewGene");
		m_onClick = new LButtonBinderWrap<UnityAction>("ON_CLICK", bind);
	}

	public override void Created()
	{
		tableComponent_CellPetNewGene = AddComponent<TableComponent<CellPetNewGene>>();
		cellPetNewGene = tableComponent_CellPetNewGene.Spawn(m_cellPetNewGene.gameObject, 0);
		m_onClick.Add = OnClickGeneInfo;
	}

	public void SetInfo(int index, int targetSkillId)
	{
		cellIndex = index;
		skillId = targetSkillId;
		RefreshInfo();
	}

	public void Reset()
	{
		skillId = -1;
	}

	public void RefreshInfo()
	{
		if (skillId != -1)
		{
			cellPetNewGene.RefreshDataWithSkillId(skillId);
		}
	}

	public void OnClickGeneInfo()
	{
		if (skillId != -1)
		{
			int bubbleDir = ((cellIndex % 3 == 0) ? 2 : 0);
			cellPetNewGene.ShowTipBubbleWithCurrentInfo(bubbleDir);
		}
	}
}
