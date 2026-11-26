using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellTagPetHomeLabor : UIModule
{
	protected const string IMG_FRAME = "img_frame";

	protected const string ACTIVE_FRAME = "active_frame";

	protected const string IMG_ICON = "img_icon";

	protected const string IMG_TIME = "img_time";

	protected const string ACTIVE_TIME = "active_time";

	protected const string IMG_LIGHT = "img_light";

	protected const string ACTIVE_LIGHT = "active_light";

	protected const string TEXT_GRADE = "text_grade";

	protected LImageBinderWrap<string> m_imgFrame;

	protected GameObjectBinderWrapBool m_activeFrame;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LImageBinderWrap<string> m_imgTime;

	protected GameObjectBinderWrapBool m_activeTime;

	protected LImageBinderWrap<string> m_imgLight;

	protected GameObjectBinderWrapBool m_activeLight;

	protected LTextMeshProUGUIBinderWrap<string> m_textGrade;

	private static readonly string[] PathFrame = new string[3] { "UI/Atlas/PetTalentObsolute/tex_pet_frame_gongzhong_bg1.png", "UI/Atlas/PetTalentObsolute/tex_pet_frame_gongzhong_bg2.png", "UI/Atlas/PetTalentObsolute/tex_pet_frame_gongzhong_bg3.png" };

	private static readonly string[] PathLight = new string[3] { "UI/Atlas/PetTalentObsolute/tex_pet_dec_gongzhong_light1.png", "UI/Atlas/PetTalentObsolute/tex_pet_dec_gongzhong_light2.png", "UI/Atlas/PetTalentObsolute/tex_pet_dec_gongzhong_light3.png" };

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgFrame = new LImageBinderWrap<string>("img_frame", bind);
		m_activeFrame = new GameObjectBinderWrapBool("active_frame", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_imgTime = new LImageBinderWrap<string>("img_time", bind);
		m_activeTime = new GameObjectBinderWrapBool("active_time", bind);
		m_imgLight = new LImageBinderWrap<string>("img_light", bind);
		m_activeLight = new GameObjectBinderWrapBool("active_light", bind);
		m_textGrade = new LTextMeshProUGUIBinderWrap<string>("text_grade", bind);
	}

	public override void Created()
	{
	}

	public void RefreshUI(uint laborId, uint laborGrade, uint talentId)
	{
		TDHomeLaborType data = TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetData((int)laborId);
		if (data != null)
		{
			m_imgIcon.Value = data.icon.SafeGetData(0);
		}
		m_textGrade.Value = $"{laborGrade}";
		if (talentId != 0)
		{
			TDHomeTalent data2 = TDBaseTable<TDHomeTalentTable, TDHomeTalent, int>.GetData((int)talentId);
			if (data2 != null)
			{
				int num = Mathf.Clamp(data2.talentLevel - 1, 0, PathFrame.Length - 1);
				m_activeFrame.Value = true;
				m_imgFrame.Value = PathFrame[num];
				m_imgTime.Value = data2.typeIcon.SafeGetData(0);
				m_activeTime.Value = true;
				m_activeLight.Value = true;
				m_imgLight.Value = PathLight[num];
				return;
			}
		}
		m_activeFrame.Value = false;
		m_activeTime.Value = false;
		m_activeLight.Value = false;
	}
}
