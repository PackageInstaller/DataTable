using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellLaborDescItem : UIModule
{
	private const string TXT_LABOR_DESC = "txt_laborDesc";

	private LTextBinderWrap<string> m_txtLaborDesc;

	public int m_Index { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtLaborDesc = new LTextBinderWrap<string>("txt_laborDesc", bind);
	}

	public override void Created()
	{
	}

	public override void OnPreOpen()
	{
	}

	public override void OnClose()
	{
	}

	public uint GetTalentIdByLaborId(PetData petData, uint laborId)
	{
		foreach (uint talentId in petData.talentIds)
		{
			if (TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetData((int)talentId).laborTypeId == laborId)
			{
				return talentId;
			}
		}
		return 0u;
	}

	public void RefreshUI(string desc, int idx)
	{
		m_txtLaborDesc.Value = desc;
		m_Index = idx;
	}
}
