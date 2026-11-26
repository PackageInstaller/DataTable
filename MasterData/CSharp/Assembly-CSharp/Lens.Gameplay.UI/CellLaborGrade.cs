using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class CellLaborGrade : UIModule
{
	private const string LABOR_ICON = "laborIcon";

	private const string ACTIVE_LABOR_TYPE = "activeLaborType";

	private const string LABOR_GRADE = "laborGrade";

	private const string LABOR_TYPE_ICON = "laborTypeIcon";

	private const string IMG_FRAME = "img_frame";

	private const string IMG_LIGHT = "img_light";

	private LImageBinderWrap<string> m_laborIcon;

	private GameObjectBinderWrapBool m_activeLaborType;

	private LTextMeshProUGUIBinderWrap<string> m_laborGrade;

	private LImageBinderWrap<string> m_laborTypeIcon;

	private LImageBinderWrap<string> m_imgFrame;

	private LImageBinderWrap<string> m_imgLight;

	public override void BindComponent()
	{
		base.BindComponent();
		m_laborIcon = new LImageBinderWrap<string>("laborIcon", bind);
		m_activeLaborType = new GameObjectBinderWrapBool("activeLaborType", bind);
		m_laborGrade = new LTextMeshProUGUIBinderWrap<string>("laborGrade", bind);
		m_laborTypeIcon = new LImageBinderWrap<string>("laborTypeIcon", bind);
		m_imgFrame = new LImageBinderWrap<string>("img_frame", bind);
		m_imgLight = new LImageBinderWrap<string>("img_light", bind);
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

	public void RefreshUI(PetData petData, int idx)
	{
		laborInfo laborInfo2 = petData.GetLaborInfoList().get_Item(idx);
		TDHomeLaborType data = TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetData((int)laborInfo2.laborId);
		TDHomeTalent data2 = TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetData((int)GetTalentIdByLaborId(petData, laborInfo2.laborId));
		m_laborIcon.Value = data.icon.SafeGetData(0);
		m_activeLaborType.Value = !string.IsNullOrEmpty(data2.icon.SafeGetData(0));
		m_laborTypeIcon.Value = data2.typeIcon.SafeGetData(0);
		m_laborGrade.Value = $"{laborInfo2.laborGrade}";
	}
}
