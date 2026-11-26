using Lens.Framework.Extension;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.UI;

public class CellPixelPet : UILuaModule, ILListItem<CellSubmitOptionsBase>
{
	private LuaFunction m_LuaResetData;

	private LuaFunction m_LuaRefreshView;

	private LuaFunction m_LuaRefresh;

	private LuaFunction m_LuaSetCount;

	private LuaFunction m_LuaClear;

	private LuaFunction m_LuaClose;

	public new CellSubmitOptionsBase options { get; private set; }

	public int itemId => options.itemId;

	public ulong guid => options.guid;

	public int quality => options.quality;

	public int maxCount { get; private set; }

	public int selectCount { get; private set; }

	public bool canSubmit => !options.activeMask;

	private void RefreshOption(LuaTable table)
	{
		table.Set("filterType", 1);
	}

	public override void SetUiName()
	{
		uiName = "cellPixelPet";
	}

	public new void Initialize(GameObject go)
	{
		base.Initialize(go);
		m_LuaResetData = scriptObject.Get<LuaFunction>("setPetDataContent");
		m_LuaRefreshView = scriptObject.Get<LuaFunction>("refreshView");
		m_LuaRefresh = scriptObject.Get<LuaFunction>("refreshSubCell");
		m_LuaSetCount = scriptObject.Get<LuaFunction>("setCount");
		m_LuaClear = scriptObject.Get<LuaFunction>("clearLockStatus");
		m_LuaClose = scriptObject.Get<LuaFunction>("close");
	}

	public void Init(LuaTable scriptObject)
	{
		base.scriptObject = scriptObject;
		m_LuaResetData = scriptObject.Get<LuaFunction>("setPetDataContent");
		m_LuaRefresh = scriptObject.Get<LuaFunction>("refreshSubCell");
		m_LuaSetCount = scriptObject.Get<LuaFunction>("setCount");
		m_LuaClear = scriptObject.Get<LuaFunction>("clearLockStatus");
		m_LuaClose = scriptObject.Get<LuaFunction>("close");
	}

	public void SetPetDataContent(ulong petGuid, LuaTable luaTable)
	{
		scriptObject.DoAction("setPetDataContent", petGuid, luaTable);
	}

	public void ResetData(CellSubmitOptionsBase options)
	{
		this.options = options;
		using LuaTable luaTable = options.ToLuaTable();
		RefreshOption(luaTable);
		maxCount = options.itemNum;
		selectCount = options.curCount;
		m_LuaResetData?.Action(scriptObject, luaTable.Get<ulong>("guid"), luaTable);
	}

	public void UnregisterListener()
	{
		m_LuaClose?.Action(scriptObject);
	}

	public void Refresh(bool forceClear = false)
	{
		m_LuaRefreshView?.Action(scriptObject);
		m_LuaRefresh?.Action(scriptObject);
		if (forceClear)
		{
			m_LuaClear?.Action(scriptObject);
		}
	}

	public void SetCount(int count)
	{
		selectCount = count;
		m_LuaSetCount?.Action(scriptObject, count);
	}

	public void SetSelect(bool isSelect)
	{
		scriptObject.DoAction("setSelect", isSelect, LuaCallMode.Self);
	}

	public void SetSelectNew(bool isSelect)
	{
		scriptObject.DoAction("setSelectNew", isSelect, LuaCallMode.Self);
	}

	public void SetGifPlay(bool isPlay)
	{
		scriptObject.DoAction("setGifPlay", isPlay, LuaCallMode.Self);
	}

	public void SetCatchingPet(bool isCatching, ulong petId = 0uL)
	{
		scriptObject.DoAction("setCatchingPet", isCatching, petId);
	}

	public void SetTrainReddotActive(ulong trainPetGuid, ulong partnerPetGuid, bool active)
	{
		scriptObject.DoAction("SetTrainReddotActive", trainPetGuid, partnerPetGuid, active, LuaCallMode.Self);
	}

	public int GetCount()
	{
		return selectCount;
	}

	public void OnAddToLList(CellSubmitOptionsBase options)
	{
		ResetData(options);
		Refresh();
	}

	public void OnRemoveFromLList()
	{
	}

	public void ChangeCellSize(float size)
	{
		gameObject.GetComponent<RectTransform>().SetScale(size, size, size);
	}
}
