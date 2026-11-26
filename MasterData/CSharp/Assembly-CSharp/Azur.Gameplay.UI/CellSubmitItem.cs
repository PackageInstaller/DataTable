using UnityEngine;
using XLua;

namespace Azur.Gameplay.UI;

public class CellSubmitItem : UILuaModule, ILListItem<CellSubmitOptionsBase>
{
	private LuaFunction m_LuaResetData;

	private LuaFunction m_LuaRefresh;

	private LuaFunction m_LuaSetCount;

	public new CellSubmitOptionsBase options { get; private set; }

	public int itemId => options.itemId;

	public ulong guid => options.guid;

	public int quality => options.quality;

	public int maxCount { get; private set; }

	public int selectCount { get; private set; }

	public bool canSubmit => !options.activeMask;

	public override void SetUiName()
	{
		uiName = "cellSubmitItem";
	}

	public new void Initialize(GameObject go)
	{
		base.Initialize(go);
		m_LuaResetData = scriptObject.Get<LuaFunction>("resetData");
		m_LuaRefresh = scriptObject.Get<LuaFunction>("refresh");
		m_LuaSetCount = scriptObject.Get<LuaFunction>("setCount");
	}

	public void Init(LuaTable scriptObject)
	{
		base.scriptObject = scriptObject;
		m_LuaResetData = scriptObject.Get<LuaFunction>("resetData");
		m_LuaRefresh = scriptObject.Get<LuaFunction>("refresh");
		m_LuaSetCount = scriptObject.Get<LuaFunction>("setCount");
	}

	public void ResetData(CellSubmitOptionsBase options)
	{
		this.options = options;
		using LuaTable a = options.ToLuaTable();
		maxCount = options.itemNum;
		selectCount = options.curCount;
		m_LuaResetData?.Action(scriptObject, a);
	}

	public void Refresh()
	{
		m_LuaRefresh?.Action(scriptObject);
	}

	public void SetCount(int count, int needCount = 0)
	{
		selectCount = count;
		m_LuaSetCount?.Action(scriptObject, count, needCount);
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
}
