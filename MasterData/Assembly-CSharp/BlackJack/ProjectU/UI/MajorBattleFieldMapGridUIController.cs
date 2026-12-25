using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldMapGridUIController : UIControllerBase
{
	private int m_gridId;

	private MajorBattleFieldInitialOwner m_displayOwner;

	private int m_displayEnemyId;

	private MajorBattleFieldMapEnemyUIController m_enemy;

	private GameObjectPool<MajorBattleFieldMapEnemyUIController> m_enemyPool;

	private bool m_isOutpost;

	private MajorBattleFieldMapModelUIController m_modelController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./TypeState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_type;

	[AutoBind("./TypeState/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_gridIcon;

	[AutoBind("./OutpostFlagState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_flag;

	[AutoBind("./EffectDummy/ReachabilityState", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_reachable;

	[AutoBind("./EffectDummy/CaptureEffectState", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_capture;

	[AutoBind("./EventState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_eventState;

	[AutoBind("./TeamCountRoot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_teamCountState;

	[AutoBind("./TeamCountRoot/Visual/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_teamCount;

	[AutoBind("./TeamDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_teamRoot;

	[AutoBind("./EnemyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_enemyRoot;

	public MajorBattleFieldInitialOwner DisplayOwner => m_displayOwner;

	public int DisplayEnemyId => m_displayEnemyId;

	public event Action<int> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_button", OnClick);
		m_capture.SetToUIStateExtra("Idle", p2: true);
	}

	public void BindGrid(int p1, ConfigDataMajorBattleFieldMapGridInfo p2, bool p3, GameObjectPool<MajorBattleFieldMapEnemyUIController> p4, MajorBattleFieldMapModelUIController p5)
	{
		ClearEnemyDisplay();
		m_gridId = p1;
		m_enemyPool = p4;
		m_modelController = p5;
		m_isOutpost = p2.Kind == MajorBattleFieldGridKind.MajorBattleFieldGridKind_Stronghold;
		ConfigDataMajorBattleFieldGridIconInfo configDataMajorBattleFieldGridIconInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldGridIconInfo((int)p2.Kind);
		m_gridIcon.SetSpriteSafely(configDataMajorBattleFieldGridIconInfo?.Icon);
		m_type.SetToUIStateExtra((configDataMajorBattleFieldGridIconInfo != null && !string.IsNullOrEmpty(configDataMajorBattleFieldGridIconInfo.Icon)) ? "Icon" : "Plain");
		m_reachable.SetToUIStateExtra(p3 ? "Reachable" : "Normal");
	}

	public void ShowEventReminder(bool p1)
	{
		m_eventState.SetToUIStateExtra(p1 ? "Visible" : "Hidden");
	}

	public void ApplyDisplay(MajorBattleFieldInitialOwner p1, int p2, int p3)
	{
		ShowOwnershipState(p1);
		ShowEnemyDisplay(p2, p3);
	}

	public void ShowOwnershipState(MajorBattleFieldInitialOwner p1)
	{
		m_displayOwner = p1;
		m_capture.SetToUIStateExtra(GetOwnershipState(p1), p2: true);
		m_flag.SetToUIStateExtra((!m_isOutpost) ? "Hidden" : (p1 switch
		{
			MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Enemy => "Enemy", 
			MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Player => "Friendly", 
			_ => "Hidden", 
		}));
	}

	public void ClearEnemyDisplay()
	{
		if (m_enemy != null && m_enemyPool != null)
		{
			m_enemy.HideModel();
			m_enemyPool.DeactiveGoByComp(m_enemy);
		}
		m_enemy = null;
		m_displayEnemyId = 0;
	}

	private void ShowEnemyDisplay(int p1, int p2)
	{
		if (p1 == 0)
		{
			ClearEnemyDisplay();
			return;
		}
		if (m_enemy == null)
		{
			m_enemy = m_enemyPool.Allocate();
		}
		m_displayEnemyId = p1;
		m_enemy.transform.SetParent(m_enemyRoot, worldPositionStays: false);
		m_enemy.transform.localPosition = Vector3.zero;
		m_enemy.Refresh(p1, p2, m_modelController);
	}

	public UIProcess CreateEnemyMoveProcess(int p1, int p2, MajorBattleFieldMapGridUIController p3, Transform p4, Action<Transform, bool> p5)
	{
		return new MajorBattleFieldMapUIController.DeferredPresentationProcess(() =>
		{
			ShowEnemyDisplay(p1, p2);
			List<Vector3> p6 = new List<Vector3>
			{
				p4.InverseTransformPoint(m_enemy.transform.position),
				p4.InverseTransformPoint(p3.m_enemyRoot.position)
			};
			return new MajorBattleFieldMapMoveProcess(m_enemy.transform, p6, p4, p5, null, () =>
			{
				p3.ClearEnemyDisplay();
				p3.m_enemy = m_enemy;
				p3.m_displayEnemyId = p1;
				m_enemy = null;
				m_displayEnemyId = 0;
				p3.m_enemy.transform.SetParent(p3.m_enemyRoot, worldPositionStays: false);
				p3.m_enemy.transform.localPosition = Vector3.zero;
			});
		});
	}

	public UIProcess CreateOwnershipChangeProcess(MajorBattleFieldInitialOwner p1, MajorBattleFieldInitialOwner p2, CommonUIStateController p3)
	{
		MajorBattleFieldMapUIController.PresentationGroup presentationGroup = new MajorBattleFieldMapUIController.PresentationGroup();
		presentationGroup.AddChild(new CustomUIProcess((Action<bool> action) =>
		{
			ShowOwnershipState(p1);
			p3.transform.position = transform.position;
			action(obj: true);
		}, UIProcess.ProcessExecMode.Serial));
		if (p1 != p2)
		{
			string p4;
			if (p2 == MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Player)
			{
				p4 = ((p1 == MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Enemy) ? "RedToBlue" : "IdleltoBlue");
			}
			else if (p2 != MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Enemy)
			{
				p4 = "Neutral";
			}
			else
			{
				p4 = ((p1 == MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Player) ? "BluetoRed" : "IdletoRed");
			}
			presentationGroup.AddChild(UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_capture, p4, p3: false, p4: true), new UIPlayingEffectInfo(p3, "DigeEffect", p3: false, p4: true)));
		}
		presentationGroup.AddChild(new CustomUIProcess((Action<bool> action) =>
		{
			p3.gameObject.SetActiveSafely(p2: false);
			ShowOwnershipState(p2);
			action(obj: true);
		}, UIProcess.ProcessExecMode.Serial));
		return presentationGroup;
	}

	public UIProcess CreateEnemyExitProcess(int p1, int p2, bool p3)
	{
		return new MajorBattleFieldMapUIController.DeferredPresentationProcess(() =>
		{
			ShowEnemyDisplay(p1, p2);
			MajorBattleFieldMapUIController.PresentationGroup presentationGroup = new MajorBattleFieldMapUIController.PresentationGroup();
			presentationGroup.AddChild(m_enemy.CreateExitProcess(p3));
			presentationGroup.AddChild(new CustomUIProcess((Action<bool> action) =>
			{
				ClearEnemyDisplay();
				action(obj: true);
			}, UIProcess.ProcessExecMode.Serial));
			return presentationGroup;
		});
	}

	public UIProcess CreateEnemyEnterProcess(int p1, int p2)
	{
		return new MajorBattleFieldMapUIController.DeferredPresentationProcess(() =>
		{
			ShowEnemyDisplay(p1, p2);
			return m_enemy.CreateEnterProcess();
		});
	}

	public void SetTeamCount(int p1)
	{
		m_teamCount.SetTextSafely("×" + p1);
		m_teamCountState.SetToUIStateExtra((p1 > 1) ? "Multiple" : "Hidden", p2: true);
	}

	public static string GetOwnershipState(MajorBattleFieldInitialOwner p1)
	{
		return p1 switch
		{
			MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Enemy => "Enemy", 
			MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Player => "Friendly", 
			_ => "Neutral", 
		};
	}

	private void OnClick(UIControllerBase p1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(m_gridId);
		}
	}

	public override void Clear()
	{
		ClearEnemyDisplay();
		m_enemyPool = null;
		m_modelController = null;
		EventOnClick = null;
		base.Clear();
	}
}
