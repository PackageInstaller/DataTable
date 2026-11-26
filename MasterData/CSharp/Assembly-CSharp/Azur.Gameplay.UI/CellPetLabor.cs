using Azur.Gameplay.Table;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellPetLabor : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string TXT_COUNT = "txt_count";

	protected const string ACTIVE_IMG_LINE = "active_imgLine";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCount;

	protected GameObjectBinderWrapBool m_activeImgLine;

	protected const string ANI_CELL_PET_LABOR = "ani_cellPetLabor";

	protected Animation m_aniCellPetLabor;

	private int m_Num = -1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_aniCellPetLabor = bind.GetComponent<Animation>("ani_cellPetLabor");
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtCount = new LTextMeshProUGUIBinderWrap<string>("txt_count", bind);
		m_activeImgLine = new GameObjectBinderWrapBool("active_imgLine", bind);
	}

	public override void Created()
	{
	}

	public void RefreshView(int index, uint id, int num, int all)
	{
		TDHomeLaborType data = TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetData((int)id);
		m_imgIcon.Value = data.icon[0] ?? "";
		m_txtCount.Value = $"{num}";
		m_activeImgLine.Value = index + 1 != all;
		if (m_Num >= 0)
		{
			if (num > m_Num)
			{
				m_aniCellPetLabor.Play("anim_homecenter_petlabor_num_increase");
			}
			else if (num < m_Num)
			{
				m_aniCellPetLabor.Play("anim_homecenter_petlabor_num_decrease");
			}
		}
		m_Num = num;
	}

	public void OnClickCell()
	{
	}

	public void SetSelect(bool isSelect)
	{
	}
}
