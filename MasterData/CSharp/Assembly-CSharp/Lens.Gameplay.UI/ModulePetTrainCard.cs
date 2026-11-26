using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using XLua;

namespace Lens.Gameplay.UI;

public class ModulePetTrainCard : UIModule
{
	private LuaTable m_sharedAttrInfo;

	public override void Created()
	{
	}

	public void SetSharedAttrInfo(LuaTable sharedAttrInfo)
	{
		m_sharedAttrInfo = sharedAttrInfo;
	}

	public void ClearSharedAttrInfo()
	{
		m_sharedAttrInfo = null;
	}

	public void SetTrainPet(PetData petData)
	{
		if (petData != null && m_sharedAttrInfo != null)
		{
			m_sharedAttrInfo.DoAction("setGuid", petData.guid);
		}
	}

	public void SetPartnerPet(PetData petData)
	{
		if (petData == null && m_sharedAttrInfo != null)
		{
			m_sharedAttrInfo.DoAction<LuaTable>("setPreviewPropertyDeltaMap", null);
		}
	}

	public void SetPreviewDeltaMap(LuaTable previewMap, bool playTransition = true)
	{
		LuaTable sharedAttrInfo = m_sharedAttrInfo;
		if (sharedAttrInfo != null)
		{
			sharedAttrInfo.DoAction("setPreviewPropertyDeltaMap", previewMap, playTransition, LuaCallMode.Self);
		}
	}

	public bool IsRecommendAttr(uint attrEnumId)
	{
		if (m_sharedAttrInfo != null)
		{
			return m_sharedAttrInfo.DoFunc<uint, bool>("isRecommendAttr", attrEnumId);
		}
		return false;
	}

	public ModulePetTrainPlanSelect GetTrainPlanSelect()
	{
		LuaTable sharedAttrInfo = m_sharedAttrInfo;
		if (sharedAttrInfo == null)
		{
			return null;
		}
		return sharedAttrInfo.DoFunc<ModulePetTrainPlanSelect>("getModulePetTrainPlanSelect");
	}
}
