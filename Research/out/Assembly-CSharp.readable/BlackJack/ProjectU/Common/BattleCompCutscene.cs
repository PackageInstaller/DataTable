using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompCutscene : BattleCompBase, IBattleCompCutscene, IBattleCompBase
{
	protected IBattleCompSceneActionHandler m_compSceneActionHandler;

	protected IBattleCompEventTrigger m_compEventTrigger;

	protected IBattleCompFightBase m_compFight;

	protected Battle4CutScene m_playingBattle4CutScene;

	public BattleCompCutscene(IBattleCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		m_compFight = m_owner._0024VDd();
		m_compSceneActionHandler = m_owner._0024XDd();
		int sceneActionGroupId = m_compBasicCtx._0024yeC().SceneActionGroupId;
		m_compSceneActionHandler._0024xBd(sceneActionGroupId);
		return true;
	}

	public override void _0024XeC(uint p1)
	{
		if (m_playingBattle4CutScene != null)
		{
			if (m_playingBattle4CutScene._0024Xdd())
			{
				m_playingBattle4CutScene = null;
			}
			else
			{
				m_playingBattle4CutScene._0024HDd(p1);
			}
		}
	}

	public bool _0024MzC()
	{
		if (m_playingBattle4CutScene != null)
		{
			if (m_playingBattle4CutScene._0024ydd())
			{
				return false;
			}
			if (!m_playingBattle4CutScene._0024Xdd())
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public Battle4CutScene _0024nzC(int p1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = _0024ioA(p1);
		if (configDataBattleSceneInfo == null)
		{
			return null;
		}
		m_playingBattle4CutScene = new Battle4CutScene(m_compBasicCtx);
		if (!m_playingBattle4CutScene._0024GWA(configDataBattleSceneInfo, m_owner._0024Aed()._0024Idd()))
		{
			return null;
		}
		return m_playingBattle4CutScene;
	}

	protected ConfigDataBattleSceneInfo _0024ioA(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1);
	}
}
