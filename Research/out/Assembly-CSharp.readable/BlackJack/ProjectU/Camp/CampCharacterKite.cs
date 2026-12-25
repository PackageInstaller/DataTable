using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;

namespace BlackJack.ProjectU.Camp;

public class CampCharacterKite : CampCharacter
{
	public enum eKiteState
	{
		HasBonus,
		Idle,
		HasDelegate
	}

	public float m_fRefreshTimer;

	public float m_fAnimationTimer;

	private eKiteState m_eCurState;

	protected override string DefaultAnimation => m_eCurState switch
	{
		eKiteState.HasBonus => "HasBonus", 
		eKiteState.Idle => "NormalIdle_Sleep", 
		eKiteState.HasDelegate => "HasDelegate", 
		_ => base.DefaultAnimation, 
	};

	public override void OnInteraction()
	{
		if (CampMapTask.Instance.IsTimelineEnd())
		{
			ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
			int p = 0;
			if (!playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_DelegateMission, out p))
			{
				Hud.ShowDefRandomPopMsg();
			}
			else if (m_availableOpes.Count > 0)
			{
				base.OnInteraction();
			}
			else
			{
				CampMapTask.Instance.m_mapUITask.StartDelegateUITask();
			}
		}
	}

	protected override void Initial()
	{
		base.Initial();
		m_fRefreshTimer = 0f;
		RefreshState(p1: true);
	}

	protected override bool OnOperationSelectedEnd(int p1)
	{
		if (p1 < m_opeConf.FuncInfos.Count)
		{
			CampOperationFuncInfo campOperationFuncInfo = m_opeConf.FuncInfos.get_Item(p1);
			if (campOperationFuncInfo.Func == DialogueFuncEnum.DialogueFuncEnum_OpenUI && campOperationFuncInfo.P1 == 5)
			{
				CampMapTask.Instance.m_mapUITask.StartDelegateUITask();
				return false;
			}
		}
		return base.OnOperationSelectedEnd(p1);
	}

	public void RefreshState(bool p1)
	{
		eKiteState eKiteState2 = eKiteState.Idle;
		if (PlayerContext.GamePlayer._0024yQD().Count() > 0)
		{
			eKiteState2 = eKiteState.HasDelegate;
			foreach (ILBProcessingDelegateMissionBase item in PlayerContext.GamePlayer._0024yQD())
			{
				if (item._0024ZrD())
				{
					eKiteState2 = eKiteState.HasBonus;
				}
			}
		}
		if (p1 || m_eCurState != eKiteState2)
		{
			m_eCurState = eKiteState2;
			switch (m_eCurState)
			{
			case eKiteState.HasBonus:
				m_fAnimationTimer = 0f;
				break;
			case eKiteState.Idle:
				PlayAnimation("NormalIdle");
				break;
			case eKiteState.HasDelegate:
				m_fAnimationTimer = (float)(Time.frameCount % 2000) / 1000f + 10f;
				break;
			}
			PlayAnimation(DefaultAnimation);
		}
	}

	public override void Update(float p1)
	{
		base.Update(p1);
		if (ChrObj == null)
		{
			return;
		}
		m_fRefreshTimer += p1;
		if (m_fRefreshTimer > 5f)
		{
			RefreshState(p1: false);
		}
		if (m_eCurState == eKiteState.HasDelegate && m_fAnimationTimer > 0f)
		{
			m_fAnimationTimer -= p1;
			if (m_fAnimationTimer <= 0f)
			{
				PlayAnimation("HasDelegate_r");
				m_fAnimationTimer = (float)(Time.frameCount % 2000) / 1000f + 10f;
			}
		}
	}
}
