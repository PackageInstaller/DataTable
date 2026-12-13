using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

public class HotSpringActor
{
	public enum State
	{
		Idle,
		HasWishNormal,
		HasWishCombo
	}

	public struct WishData
	{
		public HotSpringGameWishType m_wishType;

		public TeaCup.TeaType? m_teaType;
	}

	[CompilerGenerated]
	private int _0024UTb;

	[CompilerGenerated]
	private GameInstance _0024vTb;

	[CompilerGenerated]
	private State _0024VTb;

	[CompilerGenerated]
	private WishData? _0024wTb;

	public int m_noLikeBubbleCountInSpaTime;

	public int m_totalSpawnBubbleCountInCurrentSpaTime;

	public Fix64 m_leftCanComboFrames;

	public Fix64 m_leftFramesCanSpawnWish = Fix64.Zero;

	public Fix64 m_totalCanComboFrames;

	[CompilerGenerated]
	private int _0024WTb;

	public List<WishData> m_completeWishes = new List<WishData>();

	public int m_charId
	{
		[CompilerGenerated]
		get
		{
			return _0024UTb;
		}
		[CompilerGenerated]
		private set
		{
			_0024UTb = value;
		}
	}

	public GameInstance m_gameInstance
	{
		[CompilerGenerated]
		get
		{
			return _0024vTb;
		}
		[CompilerGenerated]
		private set
		{
			_0024vTb = value;
		}
	}

	public State m_state
	{
		[CompilerGenerated]
		get
		{
			return _0024VTb;
		}
		[CompilerGenerated]
		private set
		{
			_0024VTb = value;
		}
	}

	public WishData? m_currentWishData
	{
		[CompilerGenerated]
		get
		{
			return _0024wTb;
		}
		[CompilerGenerated]
		private set
		{
			_0024wTb = value;
		}
	}

	public Fix64 m_canComboLeftTimeProgress => m_leftCanComboFrames / m_totalCanComboFrames;

	public int m_currentGetLikebilty
	{
		[CompilerGenerated]
		get
		{
			return _0024WTb;
		}
		[CompilerGenerated]
		private set
		{
			_0024WTb = value;
		}
	}

	public HotSpringActor _0024QWc(int _1, GameInstance _1)
	{
		m_charId = _1;
		m_gameInstance = _1;
		m_state = State.Idle;
		m_currentWishData = null;
		return this;
	}

	public void _0024rWc()
	{
		_0024RWc();
		if (m_state == State.Idle && m_leftFramesCanSpawnWish > Fix64.Zero)
		{
			m_leftFramesCanSpawnWish -= Fix64.One;
			if (m_leftFramesCanSpawnWish < Fix64.Zero)
			{
				m_leftFramesCanSpawnWish = Fix64.Zero;
			}
		}
	}

	public void _0024RWc()
	{
		if (m_gameInstance.m_gameContext.m_spaTimeStateData.m_isInSpaTimeState || m_state == State.Idle)
		{
			return;
		}
		if (!m_currentWishData.HasValue)
		{
			DebugUtility._0024rdb("charID:{0} state:{1} 角色没有愿望", m_charId, m_state);
		}
		else if (m_state == State.HasWishCombo)
		{
			m_leftCanComboFrames -= Fix64.One;
			if (m_leftCanComboFrames <= Fix64.Zero)
			{
				m_state = State.HasWishNormal;
				m_leftCanComboFrames = Fix64.Zero;
				WishComboEndEvent wishComboEndEvent = m_gameInstance._0024AWc<WishComboEndEvent>();
				wishComboEndEvent.m_charId = m_charId;
				m_gameInstance._0024cWc(wishComboEndEvent);
			}
		}
	}

	public void _0024sWc()
	{
		if (!m_gameInstance.m_gameContext.m_spaTimeStateData.m_isInSpaTimeState || m_totalSpawnBubbleCountInCurrentSpaTime >= m_gameInstance.m_gameContext.m_gameConfig.SpaTimeHeartSpawnLimit || _0024xWc() >= m_gameInstance.m_gameContext.m_gameConfig.SpaTimeHeartSpawnTotalLimit)
		{
			return;
		}
		if (m_noLikeBubbleCountInSpaTime >= m_gameInstance.m_gameContext.m_levelMapConfig.LikeBubbleGuaranteedDrawCount)
		{
			_0024VWc();
			return;
		}
		int likeBubbleSpawnProbabilityPerSecondPerActor = m_gameInstance.m_gameContext.m_levelMapConfig.LikeBubbleSpawnProbabilityPerSecondPerActor;
		if (m_gameInstance.m_gameContext.m_randomFix64.Next(0, 1001) >= likeBubbleSpawnProbabilityPerSecondPerActor)
		{
			_0024VWc();
		}
		else
		{
			m_noLikeBubbleCountInSpaTime++;
		}
	}

	public void _0024SWc(HotSpringGameWishType _1)
	{
		if (_1 == HotSpringGameWishType.HotSpringGameWishType_Unknow)
		{
			DebugUtility._0024rdb("charID:{0} state:{1} 愿望类型错误 wishType:{2}", m_charId, m_state, _1);
		}
		else
		{
			if (m_state != State.Idle)
			{
				return;
			}
			if (m_currentWishData.HasValue)
			{
				DebugUtility._0024rdb("charID:{0} state:{1} 角色已存在愿望 :{2}", m_charId, m_state, m_currentWishData.Value.m_wishType);
				return;
			}
			TeaCup.TeaType? teaType = null;
			switch (_1)
			{
			case HotSpringGameWishType.HotSpringGameWishType_Tea:
			{
				int value = m_gameInstance.m_gameContext.m_randomFix64.Next(0, 4);
				teaType = (TeaCup.TeaType)value;
				break;
			}
			}
			m_currentWishData = new WishData
			{
				m_wishType = _1,
				m_teaType = teaType
			};
			if (m_gameInstance.m_gameContext.m_levelMapConfig.EnableCombo)
			{
				m_state = State.HasWishCombo;
				m_totalCanComboFrames = new Fix64(m_gameInstance.m_gameContext.m_frameCountOneSecond) * new Fix64(m_gameInstance.m_gameContext.m_gameConfig.ComboDurationSeconds);
				m_leftCanComboFrames = m_totalCanComboFrames;
			}
			else
			{
				m_state = State.HasWishNormal;
				m_totalCanComboFrames = Fix64.Zero;
				m_leftCanComboFrames = Fix64.Zero;
			}
			WishSpawnEvent wishSpawnEvent = m_gameInstance._0024AWc<WishSpawnEvent>();
			wishSpawnEvent.m_charId = m_charId;
			m_gameInstance._0024cWc(wishSpawnEvent);
		}
	}

	public void _0024tWc()
	{
		if (m_state == State.Idle)
		{
			return;
		}
		if (!m_currentWishData.HasValue)
		{
			DebugUtility._0024rdb("charID:{0} state:{1} 没有愿望可以完成", m_charId, m_state);
			return;
		}
		switch (m_currentWishData.Value.m_wishType)
		{
		}
		Fix64 fix = _0024TWc();
		_0024vWc();
		bool flag = m_state == State.HasWishCombo;
		WishCompleteEvent wishCompleteEvent = m_gameInstance._0024AWc<WishCompleteEvent>();
		wishCompleteEvent.m_charId = m_charId;
		wishCompleteEvent.m_wishData = m_currentWishData.Value;
		wishCompleteEvent.m_isCombo = flag;
		wishCompleteEvent.m_getScore = (int)Math.Round((float)fix);
		m_gameInstance._0024cWc(wishCompleteEvent);
		m_completeWishes.Add(m_currentWishData.Value);
		m_currentWishData = null;
		m_leftFramesCanSpawnWish = new Fix64(m_gameInstance.m_gameContext.m_levelMapConfig.WishSpawnCDMillSeconds) / new Fix64(1000) * new Fix64(m_gameInstance.m_gameContext.m_frameCountOneSecond);
		m_state = State.Idle;
		HotSpringRoleInteractInfo hotSpringRoleInteractInfo = m_gameInstance._0024PWc(m_charId);
		hotSpringRoleInteractInfo.FinishWishCount++;
		if (flag)
		{
			hotSpringRoleInteractInfo.FinishTimeLimitWishCount++;
		}
	}

	private Fix64 _0024TWc()
	{
		Fix64 fix = new Fix64(m_gameInstance.m_gameContext.m_levelMapConfig.WishCompleteScore);
		Fix64 one = Fix64.One;
		Fix64 one2 = Fix64.One;
		if (m_state == State.HasWishCombo)
		{
			one += new Fix64(m_gameInstance.m_gameContext.m_gameConfig.ComboEffect) / new Fix64(100);
		}
		one2 += m_gameInstance._0024LWc() / new Fix64(100);
		Fix64 fix2 = fix * one * one2;
		m_gameInstance._0024NWc(fix2, m_state == State.HasWishCombo);
		return fix2;
	}

	public void _0024uWc()
	{
	}

	public void _0024UWc()
	{
		m_noLikeBubbleCountInSpaTime = 0;
		m_totalSpawnBubbleCountInCurrentSpaTime = 0;
		if (m_state == State.HasWishCombo)
		{
			m_leftCanComboFrames = m_totalCanComboFrames;
		}
	}

	public void _0024vWc()
	{
		if (!m_gameInstance.m_gameContext.m_spaTimeStateData.m_isInSpaTimeState && m_gameInstance.m_gameContext.m_levelMapConfig.EnableLikebilityGet)
		{
			int instanceId = m_gameInstance._0024kWc();
			LikeBubbleData likeBubbleData = new LikeBubbleData
			{
				m_leftFrames = new Fix64(m_gameInstance.m_gameContext.m_frameCountOneSecond) * new Fix64(m_gameInstance.m_gameContext.m_levelMapConfig.LikebilityBubbleDurationMillSeconds) / new Fix64(1000),
				m_isSpaTimeBubble = false,
				m_isBigLikeBubble = true,
				m_hasFadeOut = false,
				m_instanceId = instanceId,
				m_charId = m_charId,
				m_canGetLikabilityValue = m_gameInstance.m_gameContext.m_levelMapConfig.LikebilityGetValueOnWishComplete
			};
			m_gameInstance.m_gameContext.m_likeBubbleDict.Add(likeBubbleData.m_instanceId, likeBubbleData);
			LikeBubbleSpawnEvent likeBubbleSpawnEvent = m_gameInstance._0024AWc<LikeBubbleSpawnEvent>();
			likeBubbleSpawnEvent.m_bubbleInstanceId = likeBubbleData.m_instanceId;
			m_gameInstance._0024cWc(likeBubbleSpawnEvent);
		}
	}

	public void _0024VWc()
	{
		if (m_gameInstance.m_gameContext.m_spaTimeStateData.m_isInSpaTimeState)
		{
			m_totalSpawnBubbleCountInCurrentSpaTime++;
			int num = m_gameInstance.m_gameContext.m_gameConfig.SpaTimeHeartSpwenWeight.get_Item(0);
			int num2 = m_gameInstance.m_gameContext.m_gameConfig.SpaTimeHeartSpwenWeight.get_Item(1);
			bool flag = m_gameInstance.m_gameContext.m_randomFix64.Next(1, num + num2 + 1) > num;
			int instanceId = m_gameInstance._0024kWc();
			LikeBubbleData likeBubbleData = new LikeBubbleData
			{
				m_leftFrames = new Fix64(m_gameInstance.m_gameContext.m_frameCountOneSecond) * new Fix64(m_gameInstance.m_gameContext.m_levelMapConfig.LikebilityBubbleDurationMillSeconds) / new Fix64(1000),
				m_isSpaTimeBubble = true,
				m_hasFadeOut = false,
				m_isBigLikeBubble = flag,
				m_instanceId = instanceId,
				m_charId = m_charId,
				m_canGetLikabilityValue = (flag ? m_gameInstance.m_gameContext.m_gameConfig.SpaTimeBigHeartLikability : m_gameInstance.m_gameContext.m_gameConfig.SpaTimeSmallHeartLikability)
			};
			m_gameInstance.m_gameContext.m_likeBubbleDict.Add(likeBubbleData.m_instanceId, likeBubbleData);
			LikeBubbleSpawnEvent likeBubbleSpawnEvent = m_gameInstance._0024AWc<LikeBubbleSpawnEvent>();
			likeBubbleSpawnEvent.m_bubbleInstanceId = likeBubbleData.m_instanceId;
			m_gameInstance._0024cWc(likeBubbleSpawnEvent);
		}
	}

	public void _0024wWc(int _1)
	{
		m_currentGetLikebilty += _1;
		LikeBilityGetEvent likeBilityGetEvent = m_gameInstance._0024AWc<LikeBilityGetEvent>();
		likeBilityGetEvent.m_charId = m_charId;
		likeBilityGetEvent.m_getValue = _1;
		m_gameInstance._0024PWc(m_charId).Feeling += _1;
		m_gameInstance._0024cWc(likeBilityGetEvent);
	}

	public void _0024WWc(LikeBubbleData _1)
	{
		int likebilityGetValueOnWishComplete = m_gameInstance.m_gameContext.m_levelMapConfig.LikebilityGetValueOnWishComplete;
		_0024wWc(likebilityGetValueOnWishComplete);
		m_gameInstance._0024PWc(m_charId).HeartCount++;
		if (m_gameInstance.m_gameContext.m_spaTimeStateData.m_isInSpaTimeState)
		{
			int num = (_1.m_isBigLikeBubble ? m_gameInstance.m_gameContext.m_gameConfig.SpaTimeBigHeartScore : m_gameInstance.m_gameContext.m_gameConfig.SpaTimeSmallHeartScore);
			m_gameInstance._0024NWc(new Fix64(num), _1: false);
		}
	}

	public int _0024xWc()
	{
		int num = 0;
		foreach (LikeBubbleData value in m_gameInstance.m_gameContext.m_likeBubbleDict.Values)
		{
			if (value.m_charId == m_charId && value.m_isSpaTimeBubble)
			{
				num++;
			}
		}
		return num;
	}
}
