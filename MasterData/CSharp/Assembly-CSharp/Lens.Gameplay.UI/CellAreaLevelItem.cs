using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellAreaLevelItem : UIModule
{
	private const string ACTIVE_NORMAL = "imgNormal";

	private const string ACTIVE_SELECT = "imgSelect";

	private const string ACTIVE_GET = "imgGet";

	private const string IMG_ICON = "imgIcon";

	private const string TXT_LEVEL = "txtLevel";

	private const string ACTIVE_CONTENT = "activeContent";

	private const string ACTIVE_EMPTY = "activeEmpty";

	private const string BTN_CLICK_SELECT = "btnClickSelect";

	private GameObjectBinderWrapBool m_activeNoraml;

	private GameObjectBinderWrapBool m_activeSelect;

	private GameObjectBinderWrapBool m_activeGet;

	private LImageBinderWrap<string> m_imgIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	private GameObjectBinderWrapBool m_activeContent;

	private GameObjectBinderWrapBool m_activeEmpty;

	private LButtonBinderWrap<UnityAction> m_onClickSelect;

	private const string ANIM = "anim";

	private const string REDDOT_TRAN = "reddotTran";

	private Animation m_anim;

	private RectTransform m_reddotTran;

	public Action<int> OnClickItem;

	private const string PAGE_KIBO_DUAL_AREA_NAME = "pageKiboDuelAreaLevel";

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeNoraml = new GameObjectBinderWrapBool("imgNormal", bind);
		m_activeSelect = new GameObjectBinderWrapBool("imgSelect", bind);
		m_activeGet = new GameObjectBinderWrapBool("imgGet", bind);
		m_imgIcon = new LImageBinderWrap<string>("imgIcon", bind);
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txtLevel", bind);
		m_activeContent = new GameObjectBinderWrapBool("activeContent", bind);
		m_activeEmpty = new GameObjectBinderWrapBool("activeEmpty", bind);
		m_onClickSelect = new LButtonBinderWrap<UnityAction>("btnClickSelect", bind);
		m_anim = bind.GetComponent<Animation>("anim");
		m_reddotTran = bind.GetComponent<RectTransform>("reddotTran");
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
	}

	public override void Created()
	{
		m_onClickSelect.Add = OnBtnSelectClick;
	}

	private void OnBtnSelectClick()
	{
		if (options is CellAreaLevelItemUIOptions cellAreaLevelItemUIOptions && OnClickItem != null && cellAreaLevelItemUIOptions.level > 0)
		{
			OnClickItem(cellAreaLevelItemUIOptions.level);
		}
		Page parentPage = GetParentPage();
		if (parentPage != null && parentPage.name == "pageKiboDuelAreaLevel")
		{
			parentPage.navigationBinding?.ResetCurrentArea(0, -1, ignoreRestore: true);
		}
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		if (bind != null)
		{
			Refresh();
		}
	}

	public float GetCircleDuration(string clipName)
	{
		return m_anim.GetClip(clipName).length;
	}

	public void SetCirclePose(string clipName, float elapsed, bool continuePlaying)
	{
		AnimationClip clip = m_anim.GetClip(clipName);
		m_anim.Stop();
		float num = Mathf.Min(elapsed, clip.length);
		clip.SampleAnimation(m_anim.gameObject, num);
		if (continuePlaying && num < clip.length)
		{
			m_anim.Play(clipName);
			m_anim.get_Item(clipName).time = num;
		}
	}

	public void SetSelect(bool isSelected)
	{
		_ = bind;
	}

	public new void PlayAnimation(string animName)
	{
		if (!(m_anim == null))
		{
			m_anim.Stop();
			m_anim.Play(animName);
		}
	}

	public void SampleAnimationEndState(string animName)
	{
		if (!(m_anim == null))
		{
			AnimationClip clip = m_anim.GetClip(animName);
			if (clip != null)
			{
				m_anim.Stop();
				clip.SampleAnimation(m_anim.gameObject, clip.length);
			}
		}
	}

	private void Refresh()
	{
		if (options is CellAreaLevelItemUIOptions cellAreaLevelItemUIOptions)
		{
			if (cellAreaLevelItemUIOptions.isEmpty)
			{
				RefreshEmpty();
			}
			else
			{
				RefreshContent(cellAreaLevelItemUIOptions);
			}
		}
	}

	protected void RefreshEmpty()
	{
		m_activeEmpty.Value = true;
		m_activeContent.Value = false;
		OnClickItem = null;
	}

	protected void RefreshContent(CellAreaLevelItemUIOptions data)
	{
		TDKiboDuelAreaType data2 = TDBaseTable<TDKiboDuelAreaTypeTable, TDKiboDuelAreaType, int>.GetData(data.areaType);
		m_activeEmpty.Value = false;
		m_activeContent.Value = true;
		m_txtLevel.Value = DataConst.Number2Roma.get_Item(data.level);
		m_activeGet.Value = data.rewardStatus == 3;
		m_imgIcon.Value = ((data2.uiIcon != null && data2.uiIcon.Length != 0) ? data2.uiIcon[0] : "");
		bind.Get<LImage>("imgIcon").SetNativeSize();
		SetSelect(data.isSelected);
		m_reddotTran.gameObject.SetActive(data.rewardStatus == 1);
	}

	public int GetLevel()
	{
		if (options is CellAreaLevelItemUIOptions cellAreaLevelItemUIOptions)
		{
			return cellAreaLevelItemUIOptions.level;
		}
		return 0;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_onClickSelect.Remove = OnBtnSelectClick;
		OnClickItem = null;
	}
}
