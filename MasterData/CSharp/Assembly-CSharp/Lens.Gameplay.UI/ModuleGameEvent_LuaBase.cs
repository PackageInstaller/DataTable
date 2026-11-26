using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleGameEvent_LuaBase : UILuaModule, InterfaceModuleGameEvent
{
	protected const string IMG_KV_BG = "img_kv_bg";

	protected const string IMG_TITLE = "img_title";

	protected const string RECT_TITLE_HIDE = "rect_title_hide";

	protected const string RECT_PRE_UNLOCK = "rect_preUnlock";

	protected LImage m_imgKvBg;

	protected LImage m_imgTitle;

	protected RectTransform m_rectTitleHide;

	protected RectTransform m_rectPreUnLock;

	protected List<GameObject> mNeedHideGroupsOnShare = new List<GameObject>();

	protected Action mShareFunc;

	protected ModuleGameActPreUnlock m_preUnlock;

	public override void Initialize(GameObject go)
	{
		base.Initialize(go);
		m_imgKvBg = bind.GetComponent<LImage>("img_kv_bg");
		m_imgTitle = bind.GetComponent<LImage>("img_title");
		m_rectPreUnLock = bind.GetComponent<RectTransform>("rect_preUnlock");
	}

	public override void Created()
	{
		base.Created();
		if (m_rectPreUnLock != null)
		{
			m_preUnlock = AddModule<ModuleGameActPreUnlock, GameObject>(this, m_rectPreUnLock.gameObject);
		}
	}

	public virtual void SetActId(int actId, bool isRefresh)
	{
		scriptObject.DoAction("setActId", actId, isRefresh, LuaCallMode.Self);
	}

	public virtual void SetActParam(int actParam)
	{
	}

	public virtual bool SetPtShopButton(int actId, int ptShopId, int currencyId)
	{
		return false;
	}

	public virtual void SetPtShopButtonTime(double startTime, double endTime)
	{
	}

	public virtual void UpdateReddotState(int actId)
	{
	}

	public virtual void OnActClicked()
	{
	}

	public void SetImageKvBg(string imgName)
	{
		if (m_imgKvBg != null && !string.IsNullOrEmpty(imgName))
		{
			m_imgKvBg.LoadSprite(imgName, isAtlas: false);
		}
	}

	public void SetImageTitle(string imgName)
	{
		if (m_imgTitle != null && !string.IsNullOrEmpty(imgName))
		{
			m_imgTitle.LoadSprite(imgName, isAtlas: false);
			m_imgTitle.SetNativeSize();
			if (m_rectTitleHide != null)
			{
				m_imgTitle.gameObject.SetActive(value: true);
				m_rectTitleHide.gameObject.SetActive(value: false);
			}
		}
	}

	public virtual void InitNeedHideGroupsOnShare()
	{
	}

	public List<GameObject> GetNeedHideGroupsOnShare()
	{
		return mNeedHideGroupsOnShare;
	}

	public void SetShareFunc(Action func)
	{
		mShareFunc = func;
	}

	public void OnRefreshPreUnlock(int actId)
	{
		if (m_preUnlock != null)
		{
			m_preUnlock.OnRefreshData(actId);
			if (StoreManager.GetStore<GameEventStore>().TryGetGameEventData(actId, out var gameEventData))
			{
				bool active = gameEventData.IsShowPreUnlock();
				m_rectPreUnLock.gameObject.SetActive(active);
			}
			else
			{
				m_rectPreUnLock.gameObject.SetActive(value: false);
			}
		}
	}

	public bool IsShowPreUnlock()
	{
		_ = m_preUnlock;
		return false;
	}
}
