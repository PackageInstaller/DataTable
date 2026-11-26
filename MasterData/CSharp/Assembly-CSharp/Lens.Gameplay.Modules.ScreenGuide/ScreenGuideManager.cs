using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.ScreenGuide;

public class ScreenGuideManager : BasePlay<EScreenGuideEvent>
{
	private static readonly Dictionary<EScreenGuideLogicType, Type> m_typeDefine = new Dictionary<EScreenGuideLogicType, Type>
	{
		[EScreenGuideLogicType.WorldIDTarget] = typeof(ScreenGuideWorldIDItem),
		[EScreenGuideLogicType.PetCatchTarget] = typeof(ScreenGuidePetCatchItem)
	};

	private Dictionary<EScreenGuideLogicType, List<ScreenGuideBaseItem>> m_guideItems;

	private Dictionary<int, ScreenGuideBaseItem> m_guideItemMap;

	private bool m_waitDispatch;

	public ScreenGuideBaseItem AddGuideItemByCond(List<int> condition = null, EScreenGuideShowFlag showFlag = EScreenGuideShowFlag.All)
	{
		if (condition == null || condition.Count == 0)
		{
			return null;
		}
		int num = condition.get_Item(0);
		if (num == 2500 && condition.Count > 1)
		{
			return AddGuideItem(EScreenGuideLogicType.WorldIDTarget, VarList.Get() < condition.get_Item(1), showFlag);
		}
		MJLog.LogError("[ScreenGuideManager][AddGuideItemByCond] 未找到对应条件的屏幕追踪类型：{0}", num, ELogModule.ScreenGuide);
		return null;
	}

	public ScreenGuideBaseItem AddGuideItem(EScreenGuideLogicType guideLogicType, VarList args = null, EScreenGuideShowFlag showFlag = EScreenGuideShowFlag.All, EGuideIconType iconType = EGuideIconType.Normal_Sub)
	{
		if (!m_typeDefine.TryGetValue(guideLogicType, out var value))
		{
			MJLog.LogError("[ScreenGuideManager][AddGuideItem] 屏幕追踪模块：未定义追踪类型--->{0}", guideLogicType, ELogModule.ScreenGuide);
			return null;
		}
		if (!(ClassManager.Get(value) is ScreenGuideBaseItem screenGuideBaseItem))
		{
			MJLog.LogError("[ScreenGuideManager][AddGuideItem] 屏幕追踪模块：追踪类型未继承基类--->{0}", value.Name, ELogModule.ScreenGuide);
			return null;
		}
		if (!m_guideItems.TryGetValue(guideLogicType, out var value2))
		{
			m_guideItems.set_Item(guideLogicType, value2 = new List<ScreenGuideBaseItem>());
		}
		screenGuideBaseItem.Init(args, showFlag, iconType);
		value2.Add(screenGuideBaseItem);
		m_guideItemMap.set_Item(screenGuideBaseItem.ID, screenGuideBaseItem);
		DispatchItemsUpdate().Forget();
		return screenGuideBaseItem;
	}

	public void RemoveItem(int id)
	{
		if (m_guideItemMap.TryGetValue(id, out var value))
		{
			if (!m_guideItems.TryGetValue(value.logicType, out var value2))
			{
				MJLog.LogError("[ScreenGuideManager][RemoveItem] 屏幕追踪模块：内部错误，未找到对应ID的追踪数据：{0}", id, ELogModule.ScreenGuide);
				m_guideItemMap.Remove(id);
			}
			else
			{
				RemoveAtIndex(value2, value2.IndexOf(value));
				DispatchItemsUpdate().Forget();
			}
		}
	}

	private async UniTask DispatchItemsUpdate()
	{
		if (!m_waitDispatch)
		{
			m_waitDispatch = true;
			await UniTask.Yield();
			if (m_waitDispatch)
			{
				m_waitDispatch = false;
				DispatchEvent(EScreenGuideEvent.ModuleUpdate);
			}
		}
	}

	private void RemoveAtIndex(List<ScreenGuideBaseItem> items, int index)
	{
		if (index >= 0 && index < items.Count)
		{
			m_guideItemMap.Remove(items.get_Item(index).ID);
			ClassManager.Free(items.get_Item(index));
			int num = items.Count - 1;
			if (index != num)
			{
				items.set_Item(index, items.get_Item(num));
			}
			items.RemoveAt(num);
		}
	}

	public IReadOnlyList<ScreenGuideBaseItem> GetGuideItems(EScreenGuideLogicType guideLogicType)
	{
		m_guideItems.TryGetValue(guideLogicType, out var value);
		return value;
	}

	public void GetGuideItems<T>(EScreenGuideLogicType guideLogicType, List<T> target) where T : ScreenGuideBaseItem, new()
	{
		if (target == null)
		{
			MJLog.LogError("[ScreenGuideManager][GetGuideItems] target为空", ELogModule.ScreenGuide);
			return;
		}
		target.Clear();
		if (!m_guideItems.TryGetValue(guideLogicType, out var value) || value == null)
		{
			return;
		}
		foreach (ScreenGuideBaseItem item2 in value)
		{
			if (item2 is T item)
			{
				target.Add(item);
			}
		}
	}

	private void OnCutWorldStart(EGameFlowEvent id, VarList args)
	{
		if (id == EGameFlowEvent.CutWorldStart)
		{
			ClearAll();
			DispatchItemsUpdate().Forget();
		}
	}

	private void ClearAll()
	{
		_ = m_guideItemMap?.Count;
		foreach (KeyValuePair<EScreenGuideLogicType, List<ScreenGuideBaseItem>> guideItem in m_guideItems)
		{
			foreach (ScreenGuideBaseItem item in guideItem.Value)
			{
				ClassManager.Free(item);
			}
		}
		m_waitDispatch = false;
		m_guideItems.Clear();
		m_guideItemMap.Clear();
	}

	protected override void OnCreate()
	{
		m_guideItems = new Dictionary<EScreenGuideLogicType, List<ScreenGuideBaseItem>>();
		m_guideItemMap = new Dictionary<int, ScreenGuideBaseItem>();
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
	}

	protected override void OnDispose()
	{
		ClearAll();
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
	}
}
