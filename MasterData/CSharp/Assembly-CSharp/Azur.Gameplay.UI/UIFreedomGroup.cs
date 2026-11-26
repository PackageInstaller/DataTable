using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Struct;

namespace Azur.Gameplay.UI;

public sealed class UIFreedomGroup : UIGroupBase
{
	private List<string> _needCacheList = new List<string> { "interactive", "pageNetworkWaiting", "pageCommonCutIn", "flymsgRoot" };

	private LRUCache<string, ScriptablePageMode> m_freeCache;

	public override GroupConfig config { get; } = new GroupConfig
	{
		openMask = false
	};

	public UIFreedomGroup()
	{
		m_freeCache = new LRUCache<string, ScriptablePageMode>(3, OnLRU_GarbageDestroy);
	}

	private bool OnLRU_GarbageDestroy(string str, ScriptablePageMode mode)
	{
		UniTask.DelayFrame(3);
		mode.Destroy();
		return true;
	}

	protected override ScriptablePageMode Spawn(PageConfig config)
	{
		ScriptablePageMode scriptablePageMode;
		if (_needCacheList.Contains(config.name))
		{
			scriptablePageMode = m_freeCache.Get(config.name);
			if (scriptablePageMode != null)
			{
				m_freeCache.Remove(config.name);
				dataList.Add(scriptablePageMode);
			}
			else
			{
				scriptablePageMode = base.Spawn(config);
			}
		}
		else
		{
			scriptablePageMode = base.Spawn(config);
		}
		return scriptablePageMode;
	}

	protected override async UniTask InternalCloseAsync(ScriptablePageMode mode, bool isTop, bool isTransition, bool isBackTo = false)
	{
		await mode.CloseAsync(isTransition, isDestroy: false);
		string name = mode.config.name;
		if (Get(name) != null)
		{
			await UniTask.DelayFrame(3);
			mode.Destroy();
		}
		else if (_needCacheList.Contains(name))
		{
			ScriptablePageMode scriptablePageMode = m_freeCache.Get(name);
			if (scriptablePageMode == null)
			{
				m_freeCache.Add(name, mode);
			}
			else if (scriptablePageMode != mode)
			{
				await UniTask.DelayFrame(3);
				mode.Destroy();
			}
		}
		else
		{
			await UniTask.DelayFrame(3);
			mode.Destroy();
		}
	}

	public override void RefreshSortingOrder()
	{
		UIManager.RefreshLSortingOrder();
	}

	public void OnLoginSuccess()
	{
		if (!m_freeCache.Contains("pageCommonCutIn"))
		{
			PageConfig pageConfig = UIManager.GetPageConfig("pageCommonCutIn");
			ScriptablePageMode scriptablePageMode = ScriptablePageMode.Create(pageConfig, this);
			scriptablePageMode.page.Generate(pageConfig.resConfig.assetRelateName, UIManager.root, isSync: true, defaultActive: true).Forget();
			m_freeCache.Add("pageCommonCutIn", scriptablePageMode);
			UIManager.Open("flymsgRoot");
		}
	}

	public bool IsNeedCache(string pageName)
	{
		return _needCacheList.Contains(pageName);
	}

	public void ClearCache()
	{
		m_freeCache.Dispose();
	}
}
