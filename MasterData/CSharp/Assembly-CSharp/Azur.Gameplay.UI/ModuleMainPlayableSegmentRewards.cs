using System.Collections.Generic;
using Azur.Gameplay.WorldPlayable;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ModuleMainPlayableSegmentRewards : UIModule
{
	protected const string LIST_CHEST = "list_chest";

	protected const string IMG_BAR_FILL = "img_bar_fill";

	protected const string SEGMENT_REWARDS_ACTIVE = "segment_rewards_active";

	protected LListBinderModuleWrap<CellSegmentRewardChest> m_listChest;

	protected LImageBinderWrapFloat m_imgBarFill;

	protected GameObjectBinderWrapBool m_segmentRewardsActive;

	protected const string MODULE_MAIN_PLAYABLE_SEGMENT_REWARDS = "moduleMainPlayableSegmentRewards";

	protected const string SCORE_ONES = "score_ones";

	protected const string SCORE_TENS = "score_tens";

	protected Animation m_moduleMainPlayableSegmentRewards;

	protected ComboSingleTextController m_scoreOnes;

	protected ComboSingleTextController m_scoreTens;

	private const string ANIM_MODULE_IN = "anim_moduleMainPlayableSegmentRewards_in";

	private const string ANIM_BAR_SHAKE = "anim_moduleMainPlayableSegmentRewards_shake";

	private ESegmentRewardsMode m_mode;

	private int m_maxCount;

	private int m_currentCount;

	private List<int> m_stageValues;

	private List<bool> m_chestOpenedStates;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleMainPlayableSegmentRewards = bind.GetComponent<Animation>("moduleMainPlayableSegmentRewards");
		m_scoreOnes = bind.GetComponent<ComboSingleTextController>("score_ones");
		m_scoreTens = bind.GetComponent<ComboSingleTextController>("score_tens");
		m_listChest = new LListBinderModuleWrap<CellSegmentRewardChest>("list_chest", bind, this);
		m_imgBarFill = new LImageBinderWrapFloat("img_bar_fill", bind);
		m_segmentRewardsActive = new GameObjectBinderWrapBool("segment_rewards_active", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listChest.Dispose();
	}

	public override void Created()
	{
		m_scoreTens?.InitNumber(0);
		m_scoreOnes?.InitNumber(0);
	}

	public override void Destroy()
	{
		m_mode = ESegmentRewardsMode.Normal;
		m_maxCount = 0;
		m_currentCount = 0;
		m_stageValues = null;
		m_chestOpenedStates?.Clear();
		base.Destroy();
	}

	public override void SetOptions(UIModuleOptions newOptions)
	{
		if (newOptions is PlayableSegmentRewardsUIOptions playableSegmentRewardsUIOptions)
		{
			if (options != null)
			{
				ClassManager.Free(options);
				options = null;
			}
			base.SetOptions(newOptions);
			switch (playableSegmentRewardsUIOptions.command)
			{
			case PlayableSegmentRewardsCommand.Init:
				m_mode = playableSegmentRewardsUIOptions.mode;
				m_maxCount = playableSegmentRewardsUIOptions.maxCount;
				m_currentCount = 0;
				m_stageValues = playableSegmentRewardsUIOptions.chestCounts;
				m_listChest.SetOnAddAction(OnChestAddAction);
				InitChestStates();
				RefreshView(0, playBarShake: false, forceRefreshChestStates: true);
				SetVisible(visible: true);
				PlayEntranceAnimationNextFrame().Forget();
				break;
			case PlayableSegmentRewardsCommand.RefreshCount:
			{
				bool playBarShake = m_currentCount != playableSegmentRewardsUIOptions.currentCount;
				m_currentCount = playableSegmentRewardsUIOptions.currentCount;
				RefreshView(m_currentCount, playBarShake);
				break;
			}
			}
		}
	}

	public void SetVisible(bool visible)
	{
		m_segmentRewardsActive.Value = visible;
	}

	private async UniTaskVoid PlayEntranceAnimationNextFrame()
	{
		await UniTask.DelayFrame(1);
		PlayAnimation(m_moduleMainPlayableSegmentRewards, "anim_moduleMainPlayableSegmentRewards_in");
	}

	private void InitChestStates()
	{
		if (m_stageValues != null)
		{
			bool item = m_mode == ESegmentRewardsMode.Countdown;
			m_chestOpenedStates = new List<bool>(m_stageValues.Count);
			for (int i = 0; i < m_stageValues.Count; i++)
			{
				m_chestOpenedStates.Add(item);
			}
		}
	}

	private void RefreshView(int count, bool playBarShake, bool forceRefreshChestStates = false)
	{
		RefreshCountText(count);
		RefreshBarFill(count);
		RefreshChestStates(count, forceRefreshChestStates);
		if (playBarShake)
		{
			PlayAnimation(m_moduleMainPlayableSegmentRewards, "anim_moduleMainPlayableSegmentRewards_shake");
		}
	}

	private void RefreshCountText(int count)
	{
		count = Mathf.Clamp(count, 0, 99);
		m_scoreTens?.SetNumber(count / 10);
		m_scoreOnes?.SetNumber(count % 10);
	}

	private void RefreshBarFill(int count)
	{
		if (!(m_imgBarFill.bindData.obj == null))
		{
			if (m_maxCount <= 0)
			{
				m_imgBarFill.Value = 0f;
			}
			else
			{
				m_imgBarFill.Value = (float)count / (float)m_maxCount;
			}
		}
	}

	private void RefreshChestStates(int count, bool forceRefresh)
	{
		if (m_stageValues == null || m_chestOpenedStates == null)
		{
			return;
		}
		for (int i = 0; i < m_stageValues.Count; i++)
		{
			bool flag = count >= m_stageValues.get_Item(i);
			if (m_chestOpenedStates.get_Item(i) != flag)
			{
				m_chestOpenedStates.set_Item(i, flag);
				if (m_listChest.ModuleTable.TryGetCell(i, out var cell))
				{
					RefreshChestState(cell, i);
				}
			}
		}
		if (forceRefresh || m_listChest.Count != m_stageValues.Count)
		{
			m_listChest.Count = m_stageValues.Count;
		}
	}

	private void RefreshChestState(CellSegmentRewardChest cell, int index)
	{
		float ratio = ((m_maxCount > 0) ? ((float)m_stageValues.get_Item(index) / (float)m_maxCount) : 0f);
		int qualityStage = GetQualityStage(index, m_stageValues.Count);
		cell.SetData(ratio, m_chestOpenedStates.get_Item(index), m_stageValues.get_Item(index), qualityStage);
	}

	private int GetQualityStage(int index, int total)
	{
		if (total <= 1)
		{
			return index + 1;
		}
		return Mathf.Clamp(Mathf.CeilToInt((float)(index + 1) / (float)total * 3f), 1, 3);
	}

	private static void PlayAnimation(Animation animation, string animationName)
	{
		if (!(animation == null) && !(animation.GetClip(animationName) == null))
		{
			AnimationState animationState = animation.get_Item(animationName);
			animationState.time = 0f;
			animationState.speed = 1f;
			animation.Play(animationName);
			animation.Sample();
		}
	}

	private void OnChestAddAction(GameObject obj, int index, bool flag, CellSegmentRewardChest cell)
	{
		if (m_stageValues != null && index < m_stageValues.Count)
		{
			RefreshChestState(cell, index);
		}
	}
}
