using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public class CellPetTrainResultAttr : UIModule
{
	protected const string IMG_ATTR_ICON = "img_attrIcon";

	protected const string TXT_ATTR_NAME = "txt_attrName";

	protected const string TXT_ATTR_VALUE = "txt_attrValue";

	protected const string TXT_ATTR_DELTA = "txt_attrDelta";

	protected const string IMG_LEVEL_ICON_L = "img_levelIconL";

	protected const string IMG_LEVEL_ICON_R = "img_levelIconR";

	protected LImageBinderWrap<string> m_imgAttrIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAttrName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAttrValue;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAttrDelta;

	protected LImageBinderWrap<string> m_imgLevelIconL;

	protected LImageBinderWrap<string> m_imgLevelIconR;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgAttrIcon = new LImageBinderWrap<string>("img_attrIcon", bind);
		m_txtAttrName = new LTextMeshProUGUIBinderWrap<string>("txt_attrName", bind);
		m_txtAttrValue = new LTextMeshProUGUIBinderWrap<string>("txt_attrValue", bind);
		m_txtAttrDelta = new LTextMeshProUGUIBinderWrap<string>("txt_attrDelta", bind);
		m_imgLevelIconL = new LImageBinderWrap<string>("img_levelIconL", bind);
		m_imgLevelIconR = new LImageBinderWrap<string>("img_levelIconR", bind);
	}

	public override void Created()
	{
	}

	public void SetData(uint attrId, int currentValue, int delta, int previousLevel, int currentLevel)
	{
		TDPetLearningenum dataByEnumId = TDBaseTable<TDPetLearningenumTable, TDPetLearningenum, int>.GetInstance().GetDataByEnumId((int)attrId);
		if (dataByEnumId != null)
		{
			string[] newIcon = dataByEnumId.newIcon;
			if (newIcon != null && newIcon.Length != 0)
			{
				m_imgAttrIcon.Value = newIcon[0];
			}
			m_txtAttrName.Value = dataByEnumId.name.ToString();
		}
		m_imgLevelIconL.Value = GetLevelIcon(attrId, previousLevel);
		m_imgLevelIconR.Value = GetLevelIcon(attrId, currentLevel);
		m_txtAttrValue.Value = FormatAttrValue(attrId, currentValue - delta);
		if (delta > 0)
		{
			m_txtAttrDelta.Value = FormatAttrValue(attrId, currentValue);
		}
		else
		{
			m_txtAttrDelta.Value = string.Empty;
		}
	}

	public void ShowFinalValueOnly(int finalValue, uint attrId)
	{
	}

	private static string FormatAttrValue(uint attrId, int value)
	{
		TDBattleInfo data = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData((int)attrId);
		if (data != null && data.isRatio != 0)
		{
			return $"{(float)value / 100f:F1}%";
		}
		return DataNumUtil.GetNumString(value);
	}

	private static string GetLevelIcon(uint attrId, int level)
	{
		TDPetLearningenum dataByEnumId = TDBaseTable<TDPetLearningenumTable, TDPetLearningenum, int>.GetInstance().GetDataByEnumId((int)attrId);
		if (dataByEnumId == null)
		{
			return string.Empty;
		}
		List<TDPetLearningtalentTable.EPetLearningTalentValueKey> idsByEnumId = TDBaseTable<TDPetLearningtalentTable, TDPetLearningtalent, int>.GetInstance().GetIdsByEnumId(dataByEnumId.id);
		if (idsByEnumId == null)
		{
			return string.Empty;
		}
		for (int i = 0; i < idsByEnumId.Count; i++)
		{
			TDPetLearningtalent data = TDBaseTable<TDPetLearningtalentTable, TDPetLearningtalent, int>.GetData(idsByEnumId.get_Item(i).id);
			if (data != null && data.type == level && data.icon != null && data.icon.Length != 0)
			{
				return data.icon[0];
			}
		}
		return string.Empty;
	}
}
