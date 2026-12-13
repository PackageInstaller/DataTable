using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompCutscene : BattleCompBase, IBattleCompCutscene, IBattleCompBase
{
	protected IBattleCompSceneActionHandler m_compSceneActionHandler;

	protected IBattleCompEventTrigger m_compEventTrigger;

	protected IBattleCompFightBase m_compFight;

	protected Battle4CutScene m_playingBattle4CutScene;

	public BattleCompCutscene(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		m_compFight = m_owner._0024RyC();
		m_compSceneActionHandler = m_owner._0024TyC();
		int sceneActionGroupId = m_compBasicCtx._0024hzc().SceneActionGroupId;
		m_compSceneActionHandler._0024uwC(sceneActionGroupId);
		return true;
	}

	public override void _0024Gzc(uint _1)
	{
		if (m_playingBattle4CutScene != null)
		{
			if (m_playingBattle4CutScene._0024TXC())
			{
				m_playingBattle4CutScene = null;
			}
			else
			{
				m_playingBattle4CutScene._0024DyC(_1);
			}
		}
	}

	public bool _0024JTC()
	{
		if (m_playingBattle4CutScene != null)
		{
			if (m_playingBattle4CutScene._0024uXC())
			{
				return false;
			}
			if (!m_playingBattle4CutScene._0024TXC())
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public Battle4CutScene _0024kTC(int _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = _0024NNA(_1);
		if (configDataBattleSceneInfo == null)
		{
			return null;
		}
		m_playingBattle4CutScene = new Battle4CutScene(m_compBasicCtx);
		if (!m_playingBattle4CutScene._0024lwA(configDataBattleSceneInfo, m_owner._0024WyC()._0024FXC()))
		{
			return null;
		}
		return m_playingBattle4CutScene;
	}

	protected ConfigDataBattleSceneInfo _0024NNA(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
	}
}
