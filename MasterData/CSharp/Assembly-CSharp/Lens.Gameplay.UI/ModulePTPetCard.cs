using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModulePTPetCard : UILuaModule
{
	private const string FOLLOW_MOTION = "followMotion";

	private SoulessenceFollowMotion m_followMotion;

	private int m_petId;

	private int m_specialPetIndex;

	private bool m_isStarColor;

	private bool m_isFlash;

	private bool m_hasCardData;

	public override void SetUiName()
	{
		uiName = "modulePetCard";
	}

	public override void Initialize(GameObject go)
	{
		base.Initialize(go);
		m_followMotion = bind.GetComponent<SoulessenceFollowMotion>("followMotion");
	}

	public void OnRefreshData(int petId, int specialPetIndex, bool isStarColor = false, bool isFlash = false)
	{
		bool value = !m_hasCardData || m_petId != petId || m_specialPetIndex != specialPetIndex || m_isStarColor != isStarColor || m_isFlash != isFlash;
		m_petId = petId;
		m_specialPetIndex = specialPetIndex;
		m_isStarColor = isStarColor;
		m_isFlash = isFlash;
		m_hasCardData = true;
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("petId", petId);
		luaTable.Set("specialId", specialPetIndex);
		luaTable.Set("isStarColor", isStarColor);
		luaTable.Set("isFlash", isFlash);
		LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
		luaTable2.Set("playSwitchAnim", value);
		scriptObject.DoAction("setData", luaTable, luaTable2);
		scriptObject.DoAction("setPetMaskScale", 25f, 6f, 3f);
	}

	public void SetIsAbleRotation(bool isAbleRotation)
	{
		if (m_followMotion != null)
		{
			m_followMotion.useFollowRotation = isAbleRotation;
		}
	}

	public void SetLimitMouseRange(bool limit, float minX, float maxX, float minY, float maxY)
	{
		if (m_followMotion != null)
		{
			m_followMotion.SetLimitMouseRange(limit, minX, maxX, minY, maxY);
		}
	}
}
