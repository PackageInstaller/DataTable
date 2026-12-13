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

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		m_compFight = m_owner._0024TCd();
		m_compSceneActionHandler = m_owner._0024VCd();
		int sceneActionGroupId = m_compBasicCtx._0024dDC().SceneActionGroupId;
		m_compSceneActionHandler._0024wAd(sceneActionGroupId);
		return true;
	}

	public override void _0024CDC(uint _1)
	{
		if (m_playingBattle4CutScene != null)
		{
			if (m_playingBattle4CutScene._0024Vcd())
			{
				m_playingBattle4CutScene = null;
			}
			else
			{
				m_playingBattle4CutScene._0024FCd(_1);
			}
		}
	}

	public bool _0024myC()
	{
		if (m_playingBattle4CutScene != null)
		{
			if (m_playingBattle4CutScene._0024wcd())
			{
				return false;
			}
			if (!m_playingBattle4CutScene._0024Vcd())
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public Battle4CutScene _0024MyC(int _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = _0024sNA(_1);
		if (configDataBattleSceneInfo == null)
		{
			return null;
		}
		m_playingBattle4CutScene = new Battle4CutScene(m_compBasicCtx);
		if (!m_playingBattle4CutScene._0024MwA(configDataBattleSceneInfo, m_owner._0024YCd()._0024Hcd()))
		{
			return null;
		}
		return m_playingBattle4CutScene;
	}

	protected ConfigDataBattleSceneInfo _0024sNA(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
	}
}
