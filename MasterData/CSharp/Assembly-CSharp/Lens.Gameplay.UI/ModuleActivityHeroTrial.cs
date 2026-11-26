using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Utility;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleActivityHeroTrial : ModuleGameEvent_Base
{
	protected const string BG_N = "bgN";

	protected RectTransformBinderWrapVector2 m_bgN;

	protected const string ANIM_BGN = "anim_bgn";

	protected const string ANIM_ROOT = "anim_root";

	protected const string IMG_BG = "img_bg";

	protected const string DYNAMIC_TYPE = "dynamic_type";

	protected Animation m_animBgn;

	protected Animation m_animRoot;

	protected LImage m_imgBg;

	protected LDynamicModule m_dynamicType;

	private int m_actId;

	private int m_systemId;

	private int m_curSelectIdx;

	private bool isInit;

	private bool m_isTypeAnimPlayed;

	private ModuleActivityHeroTrialType m_curTypeModule;

	private Vector2 m_heroListPos;

	private string m_typeModulePath = "UI/Pages/GameAct/Modules/{0}";

	public override void BindComponent()
	{
		base.BindComponent();
		m_animBgn = bind.GetComponent<Animation>("anim_bgn");
		m_animRoot = bind.GetComponent<Animation>("anim_root");
		m_imgBg = bind.GetComponent<LImage>("img_bg");
		m_dynamicType = bind.GetComponent<LDynamicModule>("dynamic_type");
		m_bgN = new RectTransformBinderWrapVector2("bgN", bind);
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		UIPageAreaStateMachine.instance.AddKeyListener(GetParentPageName(), "Default", EInputKeyType.EGamepadUI_L1, OnGamepadL1);
		UIPageAreaStateMachine.instance.AddKeyListener(GetParentPageName(), "Default", EInputKeyType.EGamepadUI_R1, OnGamepadR1);
	}

	public override void OnClose()
	{
		isInit = false;
		m_isTypeAnimPlayed = false;
		m_curTypeModule = null;
		m_heroListPos = Vector2.zero;
		UIPageAreaStateMachine.instance.RemoveKeyListener(GetParentPageName(), "Default", EInputKeyType.EGamepadUI_L1, OnGamepadL1);
		UIPageAreaStateMachine.instance.RemoveKeyListener(GetParentPageName(), "Default", EInputKeyType.EGamepadUI_R1, OnGamepadR1);
	}

	public override void SetActId(int actId, bool isRefresh)
	{
		m_actId = actId;
		_InitModule();
	}

	public override void SetActParam(int actParam)
	{
		_OnCurSelectChange(actParam);
	}

	public override void OnActClicked()
	{
		m_isTypeAnimPlayed = false;
		_OnCurSelectChange(0);
	}

	private void _InitModule()
	{
		if (isInit)
		{
			return;
		}
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		if (!(data == null))
		{
			m_systemId = data.systemId;
			if (!(TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetData(m_systemId) == null))
			{
				_OnCurSelectChange(0);
				isInit = true;
			}
		}
	}

	private void _OnTabClicked(int curSelectIdx)
	{
		_OnCurSelectChange(curSelectIdx, isClicked: true);
	}

	private void _OnCurSelectChange(int curSelectIdx, bool isClicked = false)
	{
		TDGameEventsHeroTrial data = TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetData(m_systemId);
		if (curSelectIdx < 0 || curSelectIdx >= data.listId.Count || (isClicked && m_curSelectIdx == curSelectIdx))
		{
			return;
		}
		m_curSelectIdx = curSelectIdx;
		TDGameEventsHeroTrialList data2 = TDBaseTable<TDGameEventsHeroTrialListTable, TDGameEventsHeroTrialList, int>.GetData(data.listId.get_Item(m_curSelectIdx));
		if (!(data2 == null))
		{
			string parentPageName = GetParentPageName();
			string text = data2.mainbg[0];
			if (AppConfigManager.IsPcPlatformForUI && ResolutionUtility.CheckSuperWidthScreen())
			{
				m_bgN.Value = TDArtScreenOffsetTable.GetScreenOffset(text, parentPageName, 1);
			}
			else if (ResolutionUtility.CheckFoldScreen())
			{
				m_bgN.Value = TDArtScreenOffsetTable.GetScreenOffset(text, parentPageName, 0);
			}
			else
			{
				m_bgN.Value = Vector2.zero;
			}
			m_imgBg.LoadSprite(text, isAtlas: false);
			_SetCurTypeModule(data2.color, isClicked);
			if (isClicked)
			{
				_PlayFadeIn();
			}
		}
	}

	private void _SetCurTypeModule(string typePrefabName, bool isClicked)
	{
		if (m_dynamicType == null || string.IsNullOrEmpty(typePrefabName))
		{
			return;
		}
		if (m_curTypeModule != null)
		{
			m_heroListPos = m_curTypeModule.GetHeroListPos();
		}
		string assetName = string.Format(m_typeModulePath, typePrefabName);
		m_dynamicType.SetCurrentModule(this, typePrefabName, assetName, ELPrefabLoadType.ForceSync, (ModuleActivityHeroTrialType module) =>
		{
			bool flag = m_curTypeModule != module;
			m_curTypeModule = module;
			module.SetData(m_actId, m_systemId, _OnRewardGot, _OnTabClicked);
			module.SetSelectIdx(m_curSelectIdx, isClicked);
			if (flag)
			{
				module.SetHeroListPos(m_heroListPos);
			}
			bool isPlay = !m_isTypeAnimPlayed;
			m_isTypeAnimPlayed = true;
			module.PlayEnterAnim(isPlay);
		});
	}

	private void _OnRewardGot()
	{
		m_curTypeModule?.RefreshHeroList();
		_OnCurSelectChange(m_curSelectIdx);
	}

	private void _PlayFadeIn()
	{
		m_animRoot?.Stop();
		m_animBgn.Stop();
		m_animBgn.Rewind();
		m_animBgn.Play();
	}

	private void OnGamepadL1(bool isPress)
	{
		if (!gameObject.activeInHierarchy)
		{
			return;
		}
		TDGameEventsHeroTrial data = TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetData(m_systemId);
		if (data == null)
		{
			return;
		}
		int count = data.listId.Count;
		if (count > 0)
		{
			int num = m_curSelectIdx - 1;
			if (num < 0)
			{
				num += count;
			}
			_OnTabClicked(num);
		}
	}

	private void OnGamepadR1(bool isPress)
	{
		if (!gameObject.activeInHierarchy)
		{
			return;
		}
		TDGameEventsHeroTrial data = TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetData(m_systemId);
		if (!(data == null))
		{
			int count = data.listId.Count;
			if (count > 0)
			{
				int curSelectIdx = (m_curSelectIdx + 1) % count;
				_OnTabClicked(curSelectIdx);
			}
		}
	}
}
