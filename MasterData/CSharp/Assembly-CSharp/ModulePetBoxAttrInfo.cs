using Azur.Gameplay.UI;
using Lens.Gameplay.UI;
using UnityEngine;
using XLua;

public class ModulePetBoxAttrInfo : UILuaModule
{
	private LuaFunction m_luaSetGuid;

	private LuaFunction m_luaSetPreviewPropertyDeltaMap;

	private LuaFunction m_luaSetTrainResultPreview;

	private LuaFunction m_luaIsRecommendAttr;

	private LuaFunction m_luaGetTrainPlanSelect;

	private LuaFunction m_luaSetRadarSizeBig;

	private LuaFunction m_luaGetAttributeFinalValue;

	public override void SetUiName()
	{
		uiName = "modulePetBoxAttrInfo";
	}

	public override void Initialize(GameObject go)
	{
		base.Initialize(go);
		m_luaSetGuid = scriptObject.Get<LuaFunction>("setGuid");
		m_luaSetPreviewPropertyDeltaMap = scriptObject.Get<LuaFunction>("setPreviewPropertyDeltaMap");
		m_luaSetTrainResultPreview = scriptObject.Get<LuaFunction>("setTrainResultPreview");
		m_luaIsRecommendAttr = scriptObject.Get<LuaFunction>("isRecommendAttr");
		m_luaGetTrainPlanSelect = scriptObject.Get<LuaFunction>("getModulePetTrainPlanSelect");
		m_luaSetRadarSizeBig = scriptObject.Get<LuaFunction>("setRadarSizeBig");
		m_luaGetAttributeFinalValue = scriptObject.Get<LuaFunction>("getAttributeFinalValue");
	}

	public override void Destroy()
	{
		base.Destroy();
		m_luaSetGuid?.Dispose();
		m_luaSetGuid = null;
		m_luaSetPreviewPropertyDeltaMap?.Dispose();
		m_luaSetPreviewPropertyDeltaMap = null;
		m_luaSetTrainResultPreview?.Dispose();
		m_luaSetTrainResultPreview = null;
		m_luaIsRecommendAttr?.Dispose();
		m_luaIsRecommendAttr = null;
		m_luaGetTrainPlanSelect?.Dispose();
		m_luaGetTrainPlanSelect = null;
		m_luaSetRadarSizeBig?.Dispose();
		m_luaSetRadarSizeBig = null;
		m_luaGetAttributeFinalValue?.Dispose();
		m_luaGetAttributeFinalValue = null;
	}

	public void SetGuid(ulong petGuid, bool isKiboArena = false)
	{
		m_luaSetGuid.Action(scriptObject, petGuid, isKiboArena);
	}

	public void SetRadarSizeBig(bool isBig)
	{
		m_luaSetRadarSizeBig.Action(scriptObject, isBig);
	}

	public void SetPreviewPropertyDeltaMap(LuaTable previewMap)
	{
		m_luaSetPreviewPropertyDeltaMap.Action(scriptObject, previewMap);
	}

	public int GetAttributeFinalValue(uint attrEnumId)
	{
		return m_luaGetAttributeFinalValue.Func<LuaTable, uint, int>(scriptObject, attrEnumId);
	}

	public void SetTrainResultPreview(uint attrEnumId, int delta, int previousLevel, int currentLevel)
	{
		m_luaSetTrainResultPreview.Action(scriptObject, attrEnumId, delta, previousLevel, currentLevel);
	}

	public bool IsRecommendAttr(uint attrEnumId)
	{
		if (m_luaIsRecommendAttr == null)
		{
			return false;
		}
		object[] array = m_luaIsRecommendAttr.Call(scriptObject, attrEnumId);
		bool flag = default;
		int num;
		if (array != null && array.Length != 0)
		{
			object obj = array[0];
			if (obj is bool)
			{
				flag = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
		}
		else
		{
			num = 0;
		}
		return (byte)((uint)num & (flag ? 1u : 0u)) != 0;
	}

	public ModulePetTrainPlanSelect GetTrainPlanSelect()
	{
		if (m_luaGetTrainPlanSelect == null)
		{
			return null;
		}
		object[] array = m_luaGetTrainPlanSelect.Call(scriptObject);
		if (array != null && array.Length != 0 && array[0] is ModulePetTrainPlanSelect result)
		{
			return result;
		}
		return null;
	}
}
