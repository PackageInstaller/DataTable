using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldMapEnemyUIController : UIControllerBase
{
	private MajorBattleFieldMapModelUIController m_modelController;

	private bool m_isCommander;

	[AutoBind("./Visual", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_visual;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	[AutoBind("./Visual/HeroIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_portrait;

	public bool HasModel { get; private set; }

	public bool IsMoving { get; private set; }

	public Vector2 MoveDirection { get; private set; }

	public void Refresh(int p1, int p2, MajorBattleFieldMapModelUIController p3)
	{
		SetMovement(p1: false, Vector2.zero);
		ConfigDataMajorBattleFieldEnemyUnitInfo configDataMajorBattleFieldEnemyUnitInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEnemyUnitInfo(p1);
		MajorBattleFieldEnemyMemberItem majorBattleFieldEnemyMemberItem = null;
		foreach (MajorBattleFieldEnemyMemberItem member in configDataMajorBattleFieldEnemyUnitInfo.Members)
		{
			if (member.Difficulty == p2 && (majorBattleFieldEnemyMemberItem == null || member.Slot < majorBattleFieldEnemyMemberItem.Slot))
			{
				majorBattleFieldEnemyMemberItem = member;
			}
		}
		m_isCommander = configDataMajorBattleFieldEnemyUnitInfo.Kind == MajorBattleFieldEnemyKind.MajorBattleFieldEnemyKind_Boss;
		m_modelController = p3;
		HasModel = m_isCommander && majorBattleFieldEnemyMemberItem != null && p3 != null && p3.BindEnemyModel(this, p1, majorBattleFieldEnemyMemberItem.CharacterId);
		CommonUIStateController state = m_state;
		string p4;
		if (HasModel)
		{
			p4 = "ModelIdle";
		}
		else
		{
			p4 = (m_isCommander ? "IdleCommander" : "IdleElite");
		}
		state.SetToUIStateExtra(p4, p2: true);
		m_portrait.SetSpriteSafely((majorBattleFieldEnemyMemberItem == null) ? null : ConfigDataLoader.Instance.GetConfigDataCharacterInfo(majorBattleFieldEnemyMemberItem.CharacterId).GetCharacterCircleHeadIconPath());
	}

	public UIProcess CreateEnterProcess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_state, HasModel ? "ModelAppear" : (m_isCommander ? "AppearCommander" : "AppearElite"), p3: false, p4: true));
	}

	public UIProcess CreateExitProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_state, HasModel ? "ModelExit" : ((!p1) ? (m_isCommander ? "WithdrawCommander" : "WithdrawElite") : (m_isCommander ? "DefeatedCommander" : "DefeatedElite")), p3: false, p4: true));
	}

	public void HideModel()
	{
		SetMovement(p1: false, Vector2.zero);
		HasModel = false;
		if (m_modelController != null)
		{
			m_modelController.HideEnemyModel(this);
		}
		m_state.SetToUIStateExtra("Hidden", p2: true);
	}

	public void SetMovement(bool p1, Vector2 p2)
	{
		IsMoving = p1;
		if (!p1 || p2.sqrMagnitude > 0.0001f)
		{
			MoveDirection = p2;
		}
	}
}
