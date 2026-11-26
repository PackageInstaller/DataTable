using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellHeroTrialItem : UIModule
{
	protected const string IMG_HERO = "img_hero";

	protected const string LIST_STAR = "list_star";

	protected const string ACTIVE_REDDOT = "active_reddot";

	protected const string ACTIVE_FINISH = "active_finish";

	protected const string ON_CLICK = "on_click";

	protected const string ACTIVE_SELECT = "active_select";

	protected LImageBinderWrap<string> m_imgHero;

	protected LListBinderModuleWrap<cellStarContainer> m_listStar;

	protected GameObjectBinderWrapBool m_activeReddot;

	protected GameObjectBinderWrapBool m_activeFinish;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected GameObjectBinderWrapBool m_activeSelect;

	protected const string ANIM = "anim";

	protected const string HOVER_BUTTON = "hover_button";

	protected Animation m_anim;

	protected LButton m_hoverButton;

	private int m_actId;

	private int m_systemId;

	private int m_IndexId;

	private Action<int> m_onClickAction;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_hoverButton = bind.GetComponent<LButton>("hover_button");
		m_imgHero = new LImageBinderWrap<string>("img_hero", bind);
		m_listStar = new LListBinderModuleWrap<cellStarContainer>("list_star", bind, this);
		m_activeReddot = new GameObjectBinderWrapBool("active_reddot", bind);
		m_activeFinish = new GameObjectBinderWrapBool("active_finish", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("on_click", bind);
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listStar.Dispose();
	}

	public override void Created()
	{
		m_onClick.Add = _OnClick;
		m_listStar.SetOnAddAction(_OnListStarAddCell);
	}

	public override void Destroy()
	{
		m_onClick.Remove = _OnClick;
		m_listStar.SetOnAddAction(null);
		base.Destroy();
	}

	public void SetData(int actId, int systemId, int indexId, Action<int> onClick)
	{
		m_actId = actId;
		m_systemId = systemId;
		m_IndexId = indexId;
		m_onClickAction = onClick;
		RefreshCell();
	}

	public void SetSelectIdx(int idx)
	{
		bool flag = idx == m_IndexId;
		m_activeSelect.Value = flag;
		m_hoverButton.enabled = !flag;
	}

	public void PlayEnterAnim(bool isPlay)
	{
		if (!(m_anim == null))
		{
			if (!isPlay)
			{
				_SampleAnimToEnd(m_anim);
				return;
			}
			m_anim.Stop();
			m_anim.Rewind();
			m_anim.Play();
		}
	}

	private static void _SampleAnimToEnd(Animation anim)
	{
		AnimationClip clip = anim.clip;
		if (!(clip == null))
		{
			AnimationState animationState = anim.get_Item(clip.name);
			if (!(animationState == null))
			{
				anim.Play();
				animationState.normalizedTime = 1f;
				anim.Sample();
				anim.Stop();
			}
		}
	}

	public void RefreshCell()
	{
		TDGameEventsHeroTrial data = TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetData(m_systemId);
		if (data == null)
		{
			return;
		}
		TDGameEventsHeroTrialList data2 = TDBaseTable<TDGameEventsHeroTrialListTable, TDGameEventsHeroTrialList, int>.GetData(data.listId.get_Item(m_IndexId));
		if (data2 == null)
		{
			return;
		}
		TDTrainTask data3 = TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetData(data2.trainTaskId);
		if (!(data3 == null))
		{
			TDHero data4 = TDBaseTable<TDHeroTable, TDHero, int>.GetData(data3.heroId);
			if (!(data4 == null))
			{
				m_imgHero.Value = $"HeroHeadBig/tex_hero_head_big_{data3.heroId}.png";
				m_listStar.Count = data4.rarity + 1;
				ActivityRewardState gameEventRewardState = StoreManager.GetStore<GameEventStore>().GetGameEventRewardState(m_actId, data.reward.get_Item(m_IndexId));
				m_activeReddot.Value = gameEventRewardState == ActivityRewardState.ArsFinish;
				m_activeFinish.Value = gameEventRewardState == ActivityRewardState.ArsRewarded;
			}
		}
	}

	private void _OnClick()
	{
		m_onClickAction?.Invoke(m_IndexId);
	}

	private void _OnListStarAddCell(GameObject go, int index, bool isAnim, cellStarContainer cell)
	{
		cell?.Refresh(1, bActive: true);
	}
}
